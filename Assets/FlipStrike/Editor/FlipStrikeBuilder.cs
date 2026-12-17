using System.IO;
using FlipStrike;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed class FlipStrikeBuilder
{
    const string Root="Assets/FlipStrike";
    TMP_FontAsset font;
    Transform canvas;

    [MenuItem("Flip Strike/Create Assignment Scene")]
    public static void Create() => new FlipStrikeBuilder().Build();
    void Build()
    {
        if(File.Exists(Root+"/Scenes/FlipStrike.unity"))
            throw new System.InvalidOperationException("Scene already exists. Open the saved scene instead of regenerating it.");
        Directory.CreateDirectory(Root+"/Scenes"); Directory.CreateDirectory(Root+"/Prefabs"); Directory.CreateDirectory(Root+"/Materials");
        TMP_PackageResourceImporter.ImportResources(true,false,false);
        AssetDatabase.Refresh();
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if(font==null) throw new System.InvalidOperationException("TMP Essentials font is not imported yet. Run Create again after import completes.");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("CourtCamera",typeof(Camera)).GetComponent<Camera>();
        camera.tag="MainCamera"; camera.orthographic=true; camera.orthographicSize=5.4f;
        camera.transform.position=new Vector3(0,0,-10); camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=Palette.Ink;
        var root=new GameObject("FlipStrike",typeof(FlipStrikeController));
        var c=new GameObject("CourtCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        c.transform.SetParent(root.transform,false); canvas=c.transform;
        var cn=c.GetComponent<Canvas>(); cn.renderMode=RenderMode.ScreenSpaceCamera; cn.worldCamera=camera; cn.planeDistance=1;
        var scaler=c.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
        var court=Rect("Court",canvas,0,0,1920,1080);
        var water=Image("AnimatedWater",court,0,0,1920,1080,Palette.White);
        var mat=new Material(Shader.Find("FlipStrike/CourtWater"));
        mat.SetColor("_Deep",Palette.Panel); mat.SetColor("_Shallow",Palette.Water); mat.SetColor("_Foam",Palette.Cyan);
        AssetDatabase.CreateAsset(mat,Root+"/Materials/CourtWater.mat"); water.material=mat;
        Image("TopHUDBand",court,0,440,1920,200,Palette.Alpha(Palette.Ink,.65f));
        Image("BottomHUDBand",court,0,-440,1920,200,Palette.Alpha(Palette.Ink,.65f));
        // Lane marks frame the play area without competing with the landing target.
        Image("TopRail",court,0,340,1824,2,Palette.Alpha(Palette.Cyan,.25f));
        Image("BottomRail",court,0,-340,1824,2,Palette.Alpha(Palette.Cyan,.25f));
        for(int i=0;i<8;i++)
        {
            Image("LaneMarkLeft"+i,court,-912,-280+i*80,10,2,Palette.Alpha(Palette.Cyan,.35f));
            Image("LaneMarkRight"+i,court,912,-280+i*80,10,2,Palette.Alpha(Palette.Cyan,.35f));
        }
        var game=Group("Gameplay",court);
        var target=Rect("MovingTarget",game.transform,0,-30,340,340);
        var wake=Rect("Wake",target,0,-10,390,390);
        Glyph("OuterRipple",wake,0,0,390,390,CourtGraphic.Form.Ring,Palette.Alpha(Palette.Cyan,.25f),.009f);
        Glyph("InnerRipple",wake,0,0,365,365,CourtGraphic.Form.Ring,Palette.Alpha(Palette.Cyan,.4f),.012f);
        Glyph("Shadow",target,0,-16,324,324,CourtGraphic.Form.Disc,Palette.Alpha(Palette.Ink,.6f));
        var art=Rect("TargetArt",target,0,0,320,320);
        Glyph("OuterRim",art,0,0,320,320,CourtGraphic.Form.Disc,Palette.Ink);
        Glyph("HighContrastRim",art,0,0,302,302,CourtGraphic.Form.Disc,Palette.White);
        Glyph("LimeLandingArea",art,0,0,276,276,CourtGraphic.Form.Disc,Palette.Lime);
        Glyph("InnerRing",art,0,0,214,214,CourtGraphic.Form.Ring,Palette.Ink,.065f);
        Glyph("InnerDisc",art,0,0,127,127,CourtGraphic.Form.Disc,Palette.Ink);
        Glyph("BottleMark",art,0,0,63,82,CourtGraphic.Form.Bottle,Palette.White);
        for(int i=0;i<4;i++)
        {
            var m=Rect("AimMark"+i,art,0,0,310,310); m.localRotation=Quaternion.Euler(0,0,i*90);
            Image("Tick",m,0,145,5,15,Palette.Ink);
        }
        var prefab=PrefabUtility.SaveAsPrefabAsset(target.gameObject,Root+"/Prefabs/MovingTarget.prefab");
        // Keep the authored target as a connected prefab instance.
        Object.DestroyImmediate(target.gameObject);
        target=((GameObject)PrefabUtility.InstantiatePrefab(prefab,game.transform)).GetComponent<RectTransform>();
        art=target.Find("TargetArt").GetComponent<RectTransform>(); wake=target.Find("Wake").GetComponent<RectTransform>();

        var brand=Rect("Brand",game.transform,-662,435,500,140);
        Label("Wordmark",brand,"FLIP <color=#D5FA48>STRIKE</color>",0,0,500,90,58,Palette.White,TextAlignmentOptions.Left,FontStyles.Bold|FontStyles.Italic);
        Label("BrandCaption",brand,"BOTTLE FLIP CHALLENGE",0,-51,500,32,21,Palette.Muted,TextAlignmentOptions.Left);
        Label("LevelCaption",game.transform,"LEVEL",0,482,300,35,24,Palette.Muted);
        Label("Level",game.transform,"01 <size=35><color=#97BBC8>/ 05</color></size>",0,424,300,80,64,Palette.White,TextAlignmentOptions.Center,FontStyles.Bold);
        var clock=Rect("Clock",game.transform,780,430,260,170);
        Glyph("TimerTrack",clock,78,0,156,156,CourtGraphic.Form.Ring,Palette.Alpha(Palette.Cyan,.18f),.06f);
        var arc=Glyph("TimerArc",clock,78,0,156,156,CourtGraphic.Form.Ring,Palette.Lime,.06f);
        var timer=Label("Seconds",clock,"30",78,1,142,100,69,Palette.White,TextAlignmentOptions.Center,FontStyles.Bold);
        Label("TimeCaption",clock,"TIME\nLEFT",-66,0,120,80,24,Palette.Muted,TextAlignmentOptions.Left);
        Label("ScoreCaption",game.transform,"SCORE",-730,-399,360,38,25,Palette.Muted,TextAlignmentOptions.Left);
        var score=Label("Score",game.transform,"000",-730,-466,360,100,84,Palette.White,TextAlignmentOptions.Left,FontStyles.Bold);
        var flipLabel=Label("FlipCaption",game.transform,"CORRECT FLIPS",0,-392,420,38,24,Palette.Muted);
        var bottles=new CourtGraphic[2]; var slots=new RectTransform[2];
        for(int i=0;i<2;i++)
        {
            slots[i]=Rect("FlipSlot"+(i+1),game.transform,-76+i*96,-466,76,84);
            Image("SlotBacking",slots[i],0,0,76,84,Palette.Ink);
            Image("SlotUnderline",slots[i],0,-42,76,3,Palette.Cyan);
            bottles[i]=Glyph("Bottle",slots[i],0,1,66,70,CourtGraphic.Form.Bottle,Palette.Muted);
        }
        var flips=Label("FlipCount",game.transform,"0 <color=#97BBC8>/ 2</color>",161,-466,190,80,60,Palette.White,TextAlignmentOptions.Left,FontStyles.Bold);
        var prompt=Label("StartPrompt",game.transform,"PRESS SPACE TO START",693,-447,450,70,26,Palette.Lime);
        // Pooled impact geometry sits above the moving target and beneath the result.
        var fxRoot=Rect("LandingEffects",game.transform,0,0,1920,1080);
        var fx=fxRoot.gameObject.AddComponent<StrikeEffects>();
        var rings=new RectTransform[3]; var drops=new CourtGraphic[18];
        for(int i=0;i<rings.Length;i++) rings[i]=Glyph("SplashRing"+i,fxRoot,0,0,100,100,CourtGraphic.Form.Ring,Palette.Cyan,.015f).rectTransform;
        for(int i=0;i<drops.Length;i++) drops[i]=Glyph("Droplet"+i,fxRoot,0,0,8+i%3*3,8+i%3*3,CourtGraphic.Form.Disc,Palette.Cyan);
        var popup=Label("LandingPopup",fxRoot,"+100",0,0,400,100,74,Palette.Lime,TextAlignmentOptions.Center,FontStyles.Bold|FontStyles.Italic);
        fx.Configure(rings,drops,popup);
        PrefabUtility.SaveAsPrefabAsset(fxRoot.gameObject,Root+"/Prefabs/LandingEffects.prefab");
        fxRoot.gameObject.SetActive(false);

        var result=Group("LevelComplete",court);
        Image("DimCourt",result.transform,0,0,1920,1080,Palette.Alpha(Palette.Ink,.96f));
        var card=Rect("ResultCard",result.transform,0,0,1720,980);
        Image("Accent",card,-800,260,8,235,Palette.Lime);
        Label("ResultEyebrow",card,"FLIP STRIKE   /   LEVEL 01",-222,424,1100,45,25,Palette.Cyan,TextAlignmentOptions.Left);
        Label("CompleteTitle",card,"LEVEL\nCOMPLETE",-214,240,1120,300,118,Palette.White,TextAlignmentOptions.Left,FontStyles.Bold|FontStyles.Italic);
        Label("FlipsCaption",card,"CORRECT FLIPS",603,383,340,45,25,Palette.Muted);
        var rf=Label("ResultFlips",card,"2 / 2",603,280,380,130,112,Palette.Lime,TextAlignmentOptions.Center,FontStyles.Bold);
        Image("ScoreDivider",card,0,61,1600,2,Palette.Alpha(Palette.Muted,.25f));
        Label("BaseLabel",card,"FLIP POINTS",-640,7,320,40,24,Palette.Muted,TextAlignmentOptions.Left);
        var rb=Label("BaseScore",card,"200",-640,-63,320,100,68,Palette.White,TextAlignmentOptions.Left,FontStyles.Bold);
        Label("BonusLabel",card,"TIME BONUS",-149,7,400,40,24,Palette.Muted,TextAlignmentOptions.Left);
        var bonus=Label("TimeBonus",card,"+000",-149,-63,400,100,68,Palette.Lime,TextAlignmentOptions.Left,FontStyles.Bold);
        Label("TotalLabel",card,"TOTAL SCORE",595,7,400,40,24,Palette.Muted,TextAlignmentOptions.Right);
        var total=Label("TotalScore",card,"000",595,-65,400,110,88,Palette.White,TextAlignmentOptions.Right,FontStyles.Bold);
        // Static future-level information, never playable levels.
        Label("PathLabel",card,"THE CHALLENGE",-640,-178,320,36,22,Palette.Muted,TextAlignmentOptions.Left);
        Image("PathTrack",card,-290,-261,1010,3,Palette.Alpha(Palette.Muted,.23f));
        var nodes=new RectTransform[5];
        for(int i=0;i<5;i++)
        {
            float x=-735+i*225;
            nodes[i]=Rect("LevelNode"+(i+1),card,x,-261,80,80);
            Glyph("Node",nodes[i],0,0,80,80,CourtGraphic.Form.Disc,i<2?Palette.Lime:Palette.Panel);
            if(i==0) Glyph("Done",nodes[i],0,0,47,47,CourtGraphic.Form.Check,Palette.Ink);
            else if(i==1) Label("Number",nodes[i],"2",0,0,65,65,39,Palette.Ink,TextAlignmentOptions.Center,FontStyles.Bold);
            else Glyph("Locked",nodes[i],0,0,40,40,CourtGraphic.Form.Lock,Palette.Muted);
            Label("NodeCaption",nodes[i],i==0?"DONE":i==1?"NEXT":"LEVEL "+(i+1),0,-68,170,35,20,i<2?Palette.White:Palette.Muted);
        }
        var next=Rect("NextLevelInfo",card,609,-250,390,170);
        Image("NextRule",next,-220,0,3,158,Palette.Cyan);
        Label("NextTitle",next,"UP NEXT  /  LEVEL 2",0,63,390,40,24,Palette.Cyan,TextAlignmentOptions.Left,FontStyles.Bold);
        Label("NextRules",next,"3 FLIPS    /    30 SEC",0,9,390,45,31,Palette.White,TextAlignmentOptions.Left,FontStyles.Bold);
        Label("NextTarget",next,"FASTER + SMALLER TARGET",0,-44,390,42,22,Palette.Muted,TextAlignmentOptions.Left);
        var ready=Label("GetReady",card,"GET READY",0,-440,1400,60,29,Palette.Lime,TextAlignmentOptions.Center,FontStyles.Bold);
        var controller=root.GetComponent<FlipStrikeController>();
        var so=new SerializedObject(controller);
        Bind(so,"court",court);
        Bind(so,"gameplay",game); Bind(so,"completion",result); Bind(so,"resultCard",card); Bind(so,"effects",fx);
        Bind(so,"score",score); Bind(so,"timer",timer); Bind(so,"flips",flips); Bind(so,"prompt",prompt); Bind(so,"timerArc",arc);
        BindArray(so,"bottles",bottles); BindArray(so,"slots",slots); BindArray(so,"pathNodes",nodes);
        Bind(so,"resultFlips",rf); Bind(so,"resultBase",rb); Bind(so,"resultBonus",bonus); Bind(so,"resultTotal",total); Bind(so,"ready",ready);
        so.ApplyModifiedPropertiesWithoutUndo();
        result.gameObject.SetActive(false);
        new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
        PlayerSettings.companyName="Flip Strike"; PlayerSettings.productName="Flip Strike";
        PlayerSettings.defaultWebScreenWidth=1920; PlayerSettings.defaultWebScreenHeight=1080;
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.template="PROJECT:FlipStrike";
        if(!PlayerSettings.WebGL.emscriptenArgs.Contains("-lembind"))
            PlayerSettings.WebGL.emscriptenArgs=(PlayerSettings.WebGL.emscriptenArgs+" -lembind").Trim();
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),Root+"/Scenes/FlipStrike.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Root+"/Scenes/FlipStrike.unity",true)};
        AssetDatabase.SaveAssets();
        Selection.activeGameObject=root;
        TabletopSceneBuilder.Convert();
        BottlePlayerSceneBuilder.Apply();
    }
    RectTransform Rect(string name,Transform parent,float x,float y,float w,float h)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(w,h); return r;
    }
    UnityEngine.UI.Image Image(string n,Transform p,float x,float y,float w,float h,Color color)
    {
        var i=Rect(n,p,x,y,w,h).gameObject.AddComponent<UnityEngine.UI.Image>(); i.color=color; i.raycastTarget=false; return i;
    }
    CourtGraphic Glyph(string n,Transform p,float x,float y,float w,float h,CourtGraphic.Form form,Color color,float thickness=.08f)
    {
        var g=Rect(n,p,x,y,w,h).gameObject.AddComponent<CourtGraphic>(); g.Shape=form; g.Thickness=thickness; g.color=color; g.raycastTarget=false; return g;
    }
    TextMeshProUGUI Label(string n,Transform p,string text,float x,float y,float w,float h,float size,Color color,TextAlignmentOptions align=TextAlignmentOptions.Center,FontStyles style=FontStyles.Normal)
    {
        var t=Rect(n,p,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>(); t.font=font; t.text=text; t.fontSize=size; t.color=color;
        t.alignment=align; t.fontStyle=style; t.raycastTarget=false; t.textWrappingMode=TextWrappingModes.NoWrap; t.overflowMode=TextOverflowModes.Overflow; return t;
    }
    CanvasGroup Group(string name,Transform parent) => Rect(name,parent,0,0,1920,1080).gameObject.AddComponent<CanvasGroup>();
    static void Bind(SerializedObject so,string name,Object value) => so.FindProperty(name).objectReferenceValue=value;
    static void BindArray<T>(SerializedObject so,string name,T[] values) where T:Object
    {
        var a=so.FindProperty(name); a.arraySize=values.Length;
        for(int i=0;i<values.Length;i++) a.GetArrayElementAtIndex(i).objectReferenceValue=values[i];
    }
}
