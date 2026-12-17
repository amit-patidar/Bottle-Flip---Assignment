using FlipStrike;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Authors the first-person player and metre-scale table in the existing scene.</summary>
public static class BottlePlayerSceneBuilder
{
    const string Root = "Assets/FlipStrike";
    [MenuItem("Flip Strike/Add First Person Bottle Player")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play Mode before authoring.");
        var court = Object.FindAnyObjectByType<TabletopCourt>();
        if (!court) throw new System.InvalidOperationException("Open the FlipStrike 3D scene first.");
        Undo.RegisterFullObjectHierarchyUndo(court.gameObject, "First person bottle table");
        court.transform.localScale = Vector3.one * .24f;
        court.transform.Find("StudioFloor").localPosition = new Vector3(0, -3.4f, 0);
        for (int i = 0; i < 4; i++)
        {
            var leg = court.transform.Find("TableLeg" + i);
            var p = leg.localPosition; p.y = -2.15f; leg.localPosition = p;
            leg.localScale = new Vector3(.45f, 2.9f, .45f);
        }
        var camera = court.View;
        Undo.RecordObject(camera.transform, "One metre table viewpoint");
        Undo.RecordObject(camera, "First person framing");
        camera.transform.position = new Vector3(0, 1, -2.7f);
        camera.transform.LookAt(new Vector3(0, -.3f, 0));
        camera.fieldOfView = 64; camera.nearClipPlane = .025f;
        // Keep the existing deliberately static camera. No orbit, movement or additional controls.
        foreach (var ps in court.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = ps.main; main.startSpeed = new ParticleSystem.MinMaxCurve(.25f, .7f);
            main.startSize = new ParticleSystem.MinMaxCurve(.009f, .022f); main.gravityModifier = .15f;
        }
        var fill = court.transform.Find("AquaFill").GetComponent<Light>();
        fill.range = 6; fill.intensity = 1.1f;

        var previous = GameObject.Find("FirstPersonPlayer");
        if (previous) Undo.DestroyObjectImmediate(previous);
        var rig = new GameObject("FirstPersonPlayer");
        Undo.RegisterCreatedObjectUndo(rig, "First person bottle player");
        var player = rig.AddComponent<BottleThrowPlayer>();
        var softFill = new GameObject("PlayerSoftFill", typeof(Light)).GetComponent<Light>();
        softFill.transform.SetParent(rig.transform, false); softFill.transform.position = new Vector3(-.4f,1.2f,-2.1f);
        softFill.type = LightType.Point; softFill.color = Palette.White; softFill.intensity = .25f; softFill.range = 4;
        softFill.shadows = LightShadows.None;
        var floor = court.transform.Find("StudioFloor").GetComponent<Renderer>().sharedMaterial;
        floor.shader = Shader.Find("Universal Render Pipeline/Unlit"); floor.SetColor("_BaseColor",Palette.Hex("071A29"));
        EditorUtility.SetDirty(floor);
        Material sleeve = Material("PlayerSleeve", Palette.Panel, .25f);
        Material skin = Material("PlayerSkin", Palette.Hex("D99D7B"), .28f);
        Material cuff = Material("PlayerCuff", Palette.Cyan, .4f);
        Material ivory = Material("BottleLabel", Palette.White, .3f);
        Material ink = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/TableGraphite.mat");
        Material glass = Material("BottleGlass", new Color(.62f, .88f, .92f, .23f), .85f);
        glass.SetFloat("_Surface", 1); glass.SetFloat("_Blend", 0);
        glass.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); glass.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        glass.SetFloat("_ZWrite", 0); glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        glass.renderQueue = (int)RenderQueue.Transparent;
        Material water = Material("BottleWater", Palette.Hex("2498B1"), .85f);

        var right = Arm("Right", rig.transform, sleeve, skin, cuff, false);
        var left = Arm("Left", rig.transform, sleeve, skin, cuff, true);
        var bottle = new GameObject("FlipBottle").transform; bottle.SetParent(rig.transform, false);
        var body = Lathe("BottleBody", bottle, glass,
            new Vector2(.044f,-.185f), new Vector2(.055f,-.175f), new Vector2(.058f,-.15f),
            new Vector2(.058f,.065f), new Vector2(.054f,.10f), new Vector2(.038f,.13f),
            new Vector2(.023f,.145f), new Vector2(.023f,.172f));
        body.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        Lathe("OneThirdWaterFill", bottle, water, new Vector2(0,-.174f), new Vector2(.050f,-.174f),
            new Vector2(.051f,-.065f), new Vector2(0,-.065f));
        Lathe("LabelBand", bottle, ivory, new Vector2(.059f,-.044f), new Vector2(.059f,.035f));
        Lathe("LabelAquaStripe", bottle, cuff, new Vector2(.0595f,-.044f), new Vector2(.0595f,-.033f));
        Lathe("Cap", bottle, cuff, new Vector2(0,.169f), new Vector2(.029f,.169f), new Vector2(.029f,.193f), new Vector2(0,.193f));
        for (int i = 0; i < 3; i++)
            Lathe("BodyRib" + i, bottle, glass, new Vector2(.0585f,-.135f+i*.025f), new Vector2(.060f,-.132f+i*.025f), new Vector2(.0585f,-.129f+i*.025f));
        // Simple original brand mark on both sides of the bottle label.
        for (int i = 0; i < 2; i++)
        {
            var mark = Primitive("LabelMark" + i, bottle, PrimitiveType.Cube, ink);
            mark.localPosition = new Vector3(0, -.002f, i == 0 ? -.0593f : .0593f);
            mark.localScale = new Vector3(.014f, .040f, .0015f); mark.localRotation = Quaternion.Euler(0,0,-14);
            var dash = Primitive("LabelDash" + i, bottle, PrimitiveType.Cube, ink);
            dash.localPosition = new Vector3(.012f, .009f, i == 0 ? -.0595f : .0595f);
            dash.localScale = new Vector3(.027f,.009f,.0015f); dash.localRotation = Quaternion.Euler(0,0,-14);
        }
        var s = new SerializedObject(player);
        s.FindProperty("bottle").objectReferenceValue = bottle;
        s.FindProperty("court").objectReferenceValue = court;
        BindArm(s.FindProperty("rightArm"), right); BindArm(s.FindProperty("leftArm"), left);
        s.ApplyModifiedPropertiesWithoutUndo();
        // Establish the grip in Edit Mode as well as at runtime.
        player.ResetPlayer();
        var controller = Object.FindAnyObjectByType<FlipStrikeController>();
        var controllerData = new SerializedObject(controller);
        controllerData.FindProperty("player").objectReferenceValue = player;
        controllerData.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller); EditorUtility.SetDirty(camera); EditorUtility.SetDirty(fill);
        EditorSceneManager.MarkSceneDirty(court.gameObject.scene);
        EditorSceneManager.SaveScene(court.gameObject.scene); AssetDatabase.SaveAssets();
        Selection.activeGameObject = rig;
        BottleAnimationAuthoring.Apply();
    }
    static Transform[] Arm(string side, Transform parent, Material sleeve, Material skin, Material cuff, bool left)
    {
        var root = new GameObject(side + "Arm").transform; root.SetParent(parent, false);
        var upper = Primitive("Sleeve", root, PrimitiveType.Capsule, sleeve);
        var forearm = Primitive("Forearm", root, PrimitiveType.Capsule, skin);
        var band = Primitive("AquaCuff", root, PrimitiveType.Cylinder, cuff); band.localScale = new Vector3(.135f,.026f,.135f);
        var hand = new GameObject("Hand").transform; hand.SetParent(root, false);
        var palm = Primitive("Palm", hand, PrimitiveType.Sphere, skin);
        palm.localPosition = new Vector3(0,.023f,.015f); palm.localScale = new Vector3(.115f,.105f,.070f);
        for (int i = 0; i < 4; i++)
        {
            float x = -.041f + i * .027f;
            var finger = Primitive("Finger" + i, hand, PrimitiveType.Capsule, skin);
            finger.localPosition = new Vector3(x,.082f,.040f); finger.localScale = new Vector3(.024f,.035f,.025f);
            finger.localRotation = Quaternion.Euler(48,0,0);
            var tip = Primitive("Fingertip" + i, hand, PrimitiveType.Capsule, skin);
            tip.localPosition = new Vector3(x,.098f,.071f); tip.localScale = new Vector3(.023f,.023f,.023f);
            tip.localRotation = Quaternion.Euler(100,0,0);
        }
        var thumb = Primitive("Thumb", hand, PrimitiveType.Capsule, skin);
        thumb.localPosition = new Vector3(left ? .06f : -.06f,.035f,.06f);
        thumb.localScale = new Vector3(.030f,.043f,.030f);
        thumb.localRotation = Quaternion.Euler(40,0,left ? -42 : 42);
        return new[] { upper, forearm, band, hand };
    }
    static void BindArm(SerializedProperty p, Transform[] arm)
    {
        string[] names = { "sleeve", "forearm", "cuff", "hand" };
        for (int i = 0; i < names.Length; i++) p.FindPropertyRelative(names[i]).objectReferenceValue = arm[i];
    }
    static Material Material(string name, Color color, float smoothness)
    {
        string path = Root + "/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m,path); }
        m.name = name; m.SetColor("_BaseColor",color); m.SetFloat("_Smoothness",smoothness);
        EditorUtility.SetDirty(m); return m;
    }
    static Transform Primitive(string name, Transform parent, PrimitiveType type, Material material)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name; g.transform.SetParent(parent,false);
        Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial = material;
        return g.transform;
    }
    static Transform Lathe(string name, Transform parent, Material material, params Vector2[] profile)
    {
        const int sides = 48;
        var vertices = new Vector3[profile.Length * (sides+1)];
        var triangles = new int[(profile.Length-1)*sides*6];
        for (int y = 0; y < profile.Length; y++) for (int i = 0; i <= sides; i++)
        {
            float a = i * Mathf.PI * 2 / sides;
            vertices[y*(sides+1)+i] = new Vector3(Mathf.Sin(a)*profile[y].x,profile[y].y,Mathf.Cos(a)*profile[y].x);
        }
        for (int y = 0; y < profile.Length-1; y++) for (int i = 0; i < sides; i++)
        {
            int v = y*(sides+1)+i, n=(y*sides+i)*6;
            triangles[n]=v; triangles[n+1]=v+1; triangles[n+2]=v+sides+1;
            triangles[n+3]=v+1; triangles[n+4]=v+sides+2; triangles[n+5]=v+sides+1;
        }
        string path = Root + "/Meshes/" + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!mesh) { mesh = new Mesh(); AssetDatabase.CreateAsset(mesh,path); } else mesh.Clear();
        mesh.name = name; mesh.vertices = vertices; mesh.triangles = triangles;
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); EditorUtility.SetDirty(mesh);
        var g = new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)); g.transform.SetParent(parent,false);
        g.GetComponent<MeshFilter>().sharedMesh = mesh; g.GetComponent<MeshRenderer>().sharedMaterial = material;
        return g.transform;
    }
}
