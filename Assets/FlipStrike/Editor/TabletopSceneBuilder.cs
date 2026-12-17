using System.IO;
using FlipStrike;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class TabletopSceneBuilder
{
    const string Root="Assets/FlipStrike";
    Transform root;
    Material ink, white, lime, cyan;
    [MenuItem("Flip Strike/Convert To 3D Tabletop")]
    public static void Convert() => new TabletopSceneBuilder().Build();
    void Build()
    {
        if(GameObject.Find("Tabletop3D")) throw new System.InvalidOperationException("The 3D court already exists.");
        Directory.CreateDirectory(Root+"/Meshes");
        var camera=Camera.main;
        camera.orthographic=false; camera.fieldOfView=43;
        camera.transform.position=new Vector3(0,11,-9);
        camera.transform.LookAt(new Vector3(0,0,0));
        camera.backgroundColor=Palette.Ink; camera.nearClipPlane=.1f; camera.farClipPlane=80;
        var canvas=Object.FindAnyObjectByType<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.5f;
        var court=GameObject.Find("Court").transform;
        foreach(string name in new[]{"AnimatedWater","TopRail","BottomRail"}) Object.DestroyImmediate(court.Find(name).gameObject);
        for(int i=court.childCount-1;i>=0;i--) if(court.GetChild(i).name.StartsWith("LaneMark")) Object.DestroyImmediate(court.GetChild(i).gameObject);
        Object.DestroyImmediate(GameObject.Find("MovingTarget"));
        var top=court.Find("TopHUDBand").GetComponent<UnityEngine.UI.Image>(); top.color=Palette.Alpha(Palette.Ink,.93f);
        var bottom=court.Find("BottomHUDBand").GetComponent<UnityEngine.UI.Image>(); bottom.color=Palette.Alpha(Palette.Ink,.93f);
        var controller=Object.FindAnyObjectByType<FlipStrikeController>();
        var effects=controller.GetComponentsInChildren<StrikeEffects>(true)[0]; effects.UseWorldSpaceImpacts();
        root=new GameObject("Tabletop3D").transform;
        var driver=root.gameObject.AddComponent<TabletopCourt>();
        ink=Lit("TableGraphite",Palette.Ink,.3f,.05f); white=Lit("TargetIvory",Palette.White,.35f,.02f);
        lime=Lit("TargetLime",Palette.Lime,.42f,.05f); cyan=Lit("AquaEdge",Palette.Cyan,.55f,.1f);
        var body=Cube("TableBody",root,new Vector3(0,-.65f,0),new Vector3(14.7f,.9f,7.7f),ink);
        Cube("FrontRim",root,new Vector3(0,.10f,-3.69f),new Vector3(14.7f,.3f,.32f),white);
        Cube("BackRim",root,new Vector3(0,.10f,3.69f),new Vector3(14.7f,.3f,.32f),white);
        Cube("LeftRim",root,new Vector3(-7.19f,.10f,0),new Vector3(.32f,.3f,7.15f),white);
        Cube("RightRim",root,new Vector3(7.19f,.10f,0),new Vector3(.32f,.3f,7.15f),white);
        Cube("FrontAquaInset",root,new Vector3(0,-.16f,-3.86f),new Vector3(13.9f,.035f,.018f),cyan);
        for(int i=0;i<4;i++)
            Cube("TableLeg"+i,root,new Vector3(i%2==0?-6.2f:6.2f,-1.65f,i<2?-2.8f:2.8f),new Vector3(.45f,2f,.45f),ink);
        var floor=Lit("StudioFloor",Palette.Hex("041422"),.1f,0);
        Cube("StudioFloor",root,new Vector3(0,-2.75f,0),new Vector3(100,.1f,100),floor);
        var waterObject=new GameObject("WaterSurface",typeof(MeshFilter),typeof(MeshRenderer)); waterObject.transform.SetParent(root,false);
        var mesh=MakeWater(); AssetDatabase.CreateAsset(mesh,Root+"/Meshes/WaterSurface.asset");
        waterObject.GetComponent<MeshFilter>().sharedMesh=mesh;
        var waterMat=new Material(Shader.Find("FlipStrike/TableWater"));
        waterMat.SetColor("_Deep",Palette.Hex("06405C")); waterMat.SetColor("_Shallow",Palette.Water); waterMat.SetColor("_Foam",Palette.Cyan);
        AssetDatabase.CreateAsset(waterMat,Root+"/Materials/TableWater.mat"); waterObject.GetComponent<MeshRenderer>().sharedMaterial=waterMat;
        var target=new GameObject("FloatingTarget3D").transform; target.SetParent(root,false);
        var art=new GameObject("TargetBody").transform; art.SetParent(target,false);
        Cylinder("BuoySidewall",art,new Vector3(0,0,0),1.30f,.21f,ink);
        Cylinder("IvoryDeck",art,new Vector3(0,.11f,0),1.25f,.055f,white);
        Cylinder("LimeLandingDeck",art,new Vector3(0,.145f,0),1.13f,.035f,lime);
        Torus("InnerAimRing",art,new Vector3(0,.17f,0),.84f,.027f,ink);
        Cylinder("CenterMark",art,new Vector3(0,.176f,0),.49f,.012f,ink);
        // The pictogram marks the landing surface; BottlePlayerSceneBuilder adds the throwable bottle.
        var icon=new GameObject("BottlePictogram",typeof(RectTransform),typeof(Canvas)); icon.transform.SetParent(art,false);
        icon.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        icon.GetComponent<RectTransform>().sizeDelta=new Vector2(100,100);
        icon.transform.localPosition=new Vector3(0,.19f,0); icon.transform.localRotation=Quaternion.Euler(90,0,0); icon.transform.localScale=Vector3.one*.008f;
        var glyph=new GameObject("Bottle",typeof(RectTransform),typeof(CourtGraphic)); glyph.transform.SetParent(icon.transform,false);
        glyph.GetComponent<RectTransform>().sizeDelta=new Vector2(65,80); glyph.GetComponent<CourtGraphic>().Shape=CourtGraphic.Form.Bottle; glyph.GetComponent<CourtGraphic>().color=Palette.White;
        for(int i=0;i<4;i++)
        {
            float a=i*Mathf.PI*.5f;
            var tick=Cube("RimAimTick"+i,art,new Vector3(Mathf.Sin(a)*1.19f,.145f,Mathf.Cos(a)*1.19f),new Vector3(.035f,.015f,.13f),ink);
            tick.transform.localRotation=Quaternion.Euler(0,i*90,0);
        }
        var rings=new Transform[3];
        for(int i=0;i<3;i++) { rings[i]=Torus("ImpactRing"+i,root,Vector3.zero,.45f,.018f,cyan).transform; rings[i].gameObject.SetActive(false); }
        var hit=Splash("CorrectSplash",root,40,1.8f,.08f);
        var miss=Splash("MissSplash",root,17,.9f,.06f);
        RenderSettings.skybox=null; RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=Palette.Alpha(Palette.Cyan,1)*.48f;
        RenderSettings.ambientEquatorColor=Palette.Panel*.8f; RenderSettings.ambientGroundColor=Palette.Ink;
        var key=new GameObject("StudioKey",typeof(Light)).GetComponent<Light>(); key.transform.SetParent(root,false);
        key.type=LightType.Directional; key.color=Palette.White; key.intensity=2.1f; key.shadows=LightShadows.Soft;
        key.transform.rotation=Quaternion.Euler(48,148,0); key.shadowStrength=.65f;
        var fill=new GameObject("AquaFill",typeof(Light)).GetComponent<Light>(); fill.transform.SetParent(root,false);
        fill.type=LightType.Point; fill.color=Palette.Cyan; fill.intensity=7; fill.range=18; fill.transform.position=new Vector3(4,5,-3);
        fill.shadows=LightShadows.None;
        var probe=new GameObject("CourtReflections",typeof(ReflectionProbe)).GetComponent<ReflectionProbe>(); probe.transform.SetParent(root,false);
        probe.mode=ReflectionProbeMode.Realtime; probe.refreshMode=ReflectionProbeRefreshMode.OnAwake; probe.size=new Vector3(25,14,20);
        probe.transform.position=new Vector3(0,3,0); probe.resolution=128; probe.clearFlags=ReflectionProbeClearFlags.SolidColor; probe.backgroundColor=Palette.Panel;
        var s=new SerializedObject(driver);
        Bind(s,"view",camera); Bind(s,"floatingTarget",target); Bind(s,"targetBody",art); Bind(s,"water",waterObject.GetComponent<MeshFilter>());
        Bind(s,"hitSplash",hit); Bind(s,"missSplash",miss);
        var array=s.FindProperty("impactRings"); array.arraySize=rings.Length;
        for(int i=0;i<rings.Length;i++) array.GetArrayElementAtIndex(i).objectReferenceValue=rings[i]; s.ApplyModifiedPropertiesWithoutUndo();
        var c=new SerializedObject(controller); Bind(c,"tabletop",driver); c.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(target.gameObject,Root+"/Prefabs/FloatingTarget3D.prefab");
        EditorUtility.SetDirty(effects);
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); AssetDatabase.SaveAssets();
    }
    Material Lit(string name,Color color,float smooth,float metal)
    {
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit")); m.name=name; m.SetColor("_BaseColor",color); m.SetFloat("_Smoothness",smooth); m.SetFloat("_Metallic",metal);
        AssetDatabase.CreateAsset(m,Root+"/Materials/"+name+".mat"); return m;
    }
    static GameObject Cube(string name,Transform parent,Vector3 position,Vector3 scale,Material mat)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=name; g.transform.SetParent(parent,false); g.transform.localPosition=position; g.transform.localScale=scale;
        Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial=mat; return g;
    }
    static GameObject Cylinder(string name,Transform parent,Vector3 position,float radius,float height,Material mat)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name=name; g.transform.SetParent(parent,false); g.transform.localPosition=position; g.transform.localScale=new Vector3(radius*2,height*.5f,radius*2);
        Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial=mat; return g;
    }
    static GameObject Torus(string name,Transform parent,Vector3 position,float radius,float tube,Material mat)
    {
        int count=96, sides=8; var vertices=new Vector3[count*sides]; var normals=new Vector3[vertices.Length]; var indices=new int[count*sides*6];
        for(int i=0;i<count;i++) for(int j=0;j<sides;j++)
        {
            float a=i*Mathf.PI*2/count,b=j*Mathf.PI*2/sides; var outward=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
            normals[i*sides+j]=outward*Mathf.Cos(b)+Vector3.up*Mathf.Sin(b); vertices[i*sides+j]=outward*radius+normals[i*sides+j]*tube;
            int n=(i*sides+j)*6, a0=i*sides+j, a1=((i+1)%count)*sides+j, b0=i*sides+(j+1)%sides, b1=((i+1)%count)*sides+(j+1)%sides;
            indices[n]=a0; indices[n+1]=a1; indices[n+2]=b0; indices[n+3]=a1; indices[n+4]=b1; indices[n+5]=b0;
        }
        var mesh=new Mesh { name=name,vertices=vertices,normals=normals,triangles=indices }; mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,Root+"/Meshes/"+name+".asset");
        var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)); g.transform.SetParent(parent,false); g.transform.localPosition=position;
        g.GetComponent<MeshFilter>().sharedMesh=mesh; g.GetComponent<MeshRenderer>().sharedMaterial=mat; return g;
    }
    static Mesh MakeWater()
    {
        const int xCount=96,zCount=48; var vertices=new Vector3[(xCount+1)*(zCount+1)]; var indices=new int[xCount*zCount*6];
        for(int z=0;z<=zCount;z++) for(int x=0;x<=xCount;x++) vertices[z*(xCount+1)+x]=new Vector3(-7+14f*x/xCount,0,-3.5f+7f*z/zCount);
        for(int z=0;z<zCount;z++) for(int x=0;x<xCount;x++)
        {
            int v=z*(xCount+1)+x,n=(z*xCount+x)*6;
            indices[n]=v; indices[n+1]=v+xCount+1; indices[n+2]=v+1; indices[n+3]=v+1; indices[n+4]=v+xCount+1; indices[n+5]=v+xCount+2;
        }
        var mesh=new Mesh { name="WaterGrid",vertices=vertices,triangles=indices }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }
    ParticleSystem Splash(string name,Transform parent,int count,float speed,float size)
    {
        var g=new GameObject(name); g.transform.SetParent(parent,false); var ps=g.AddComponent<ParticleSystem>(); ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main; main.playOnAwake=false; main.loop=false; main.duration=.65f; main.startLifetime=new ParticleSystem.MinMaxCurve(.35f,.8f); main.startSpeed=new ParticleSystem.MinMaxCurve(speed*.5f,speed); main.startSize=new ParticleSystem.MinMaxCurve(size*.5f,size); main.startColor=Palette.Cyan; main.gravityModifier=.65f; main.simulationSpace=ParticleSystemSimulationSpace.World; main.maxParticles=80;
        var emission=ps.emission; emission.rateOverTime=0; emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
        var shape=ps.shape; shape.shapeType=ParticleSystemShapeType.Cone; shape.angle=45; shape.radius=.18f; shape.rotation=new Vector3(-90,0,0);
        var renderer=ps.GetComponent<ParticleSystemRenderer>(); renderer.renderMode=ParticleSystemRenderMode.Mesh;
        var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere); renderer.mesh=sphere.GetComponent<MeshFilter>().sharedMesh; Object.DestroyImmediate(sphere);
        renderer.sharedMaterial=cyan; renderer.shadowCastingMode=ShadowCastingMode.Off;
        var sizeLife=ps.sizeOverLifetime; sizeLife.enabled=true; sizeLife.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
        return ps;
    }
    static void Bind(SerializedObject s,string field,Object value) => s.FindProperty(field).objectReferenceValue=value;
}
