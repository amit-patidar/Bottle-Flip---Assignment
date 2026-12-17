using System;
using System.IO;
using FlipStrike;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Creates native, editable keyframe assets once. Reapplying preserves edited clips.</summary>
public static class BottleAnimationAuthoring
{
    const string Folder = "Assets/FlipStrike/Animations";
    const string BottlePath = "BottleFlight/FlipBottle";
    [MenuItem("Flip Strike/Author Cap Grip Animations")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var player = Object.FindAnyObjectByType<BottleThrowPlayer>();
        if (!player) throw new InvalidOperationException("Open the FlipStrike gameplay scene.");
        Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
        Undo.RegisterFullObjectHierarchyUndo(player.gameObject, "Cap grip animation rig");
        var data = new SerializedObject(player);
        var bottle = (Transform)data.FindProperty("bottle").objectReferenceValue;
        var flight = Node(player.transform, "BottleFlight");
        bottle.SetParent(flight, false); bottle.localPosition = Vector3.zero; bottle.localRotation = Quaternion.identity;
        Node(player.transform, "HandPose"); Node(player.transform, "GripSwing"); Node(player.transform, "Travel");
        var idle = Clip("CapGripIdle", 1.2f, c =>
        {
            Curve(c,"HandPose","localPosition.y",new Vector2(0,0),new Vector2(.6f,.006f),new Vector2(1.2f,0));
        }, true);
        var scoop = Clip("CapScoop", .42f, c =>
        {
            Curve(c,"HandPose","localPosition.y",new Vector2(0,0),new Vector2(.13f,-.14f),new Vector2(.24f,-.08f),new Vector2(.42f,.10f));
            Curve(c,"HandPose","localPosition.z",new Vector2(0,0),new Vector2(.13f,-.10f),new Vector2(.24f,.02f),new Vector2(.42f,.18f));
            Curve(c,"GripSwing","localEulerAnglesRaw.x",new Vector2(0,0),new Vector2(.13f,15),new Vector2(.24f,0),new Vector2(.42f,-28));
            Fingers(c,.42f,0,1,.29f);
        });
        var one = Flight("ReverseFlipOne",.92f,1,.10f);
        var two = Flight("ReverseFlipTwo",1.15f,2,.12f);
        var land = Clip("BottleLand",.65f,c =>
        {
            Curve(c,"Travel","localPosition.y",new Vector2(0,0),new Vector2(.05f,-.008f),new Vector2(.13f,.010f),new Vector2(.24f,0),new Vector2(.65f,0));
            Curve(c,BottlePath,"localEulerAnglesRaw.x",new Vector2(0,0),new Vector2(.07f,5),new Vector2(.16f,-3),new Vector2(.3f,0),new Vector2(.65f,0));
            Fingers(c,.65f,1,1);
        });
        var miss = Clip("BottleMiss",.65f,c =>
        {
            Curve(c,"Travel","localPosition.y",new Vector2(0,0),new Vector2(.65f,-.15f));
            Curve(c,BottlePath,"localEulerAnglesRaw.z",new Vector2(0,0),new Vector2(.4f,72),new Vector2(.65f,72));
            Fingers(c,.65f,1,1);
        });
        var retrieve = Clip("CapRetrieve",.35f,c =>
        {
            Curve(c,"Travel","localPosition.x",new Vector2(0,0),new Vector2(.35f,1));
            Curve(c,"Travel","localPosition.y",new Vector2(0,0),new Vector2(.175f,.08f),new Vector2(.35f,0));
            Fingers(c,.35f,1,0);
        });
        string controllerPath = Folder + "/CapGripAnimator.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var machine = controller.layers[0].stateMachine;
        var clips = new[] { idle, scoop, one, two, land, miss, retrieve };
        for (int i=0;i<clips.Length;i++)
        {
            AnimatorState state = null;
            foreach(var child in machine.states) if(child.state.name==clips[i].name) state=child.state;
            if (!state) state=machine.AddState(clips[i].name,new Vector3(260+(i%3)*260,(i/3)*110,0));
            state.motion=clips[i]; state.writeDefaultValues=true;
            if(i==0) machine.defaultState=state;
        }
        var animator = player.GetComponent<Animator>();
        if (!animator) animator=player.gameObject.AddComponent<Animator>();
        if (animator.runtimeAnimatorController && animator.runtimeAnimatorController!=controller)
            throw new InvalidOperationException("The player already has another Animator controller; preserve it.");
        animator.runtimeAnimatorController=controller; animator.applyRootMotion=false; animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        Bind(data,"animator",animator); Bind(data,"bottleFlight",flight);
        Bind(data,"handPose",player.transform.Find("HandPose")); Bind(data,"gripSwing",player.transform.Find("GripSwing")); Bind(data,"travel",player.transform.Find("Travel"));
        string[] fields={"idleClip","scoopClip","oneFlipClip","twoFlipClip","landingClip","missClip","retrieveClip"};
        for(int i=0;i<fields.Length;i++) Bind(data,fields[i],clips[i]);
        data.ApplyModifiedPropertiesWithoutUndo(); player.ResetPlayer();
        EditorUtility.SetDirty(player); EditorUtility.SetDirty(animator); EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(player.gameObject.scene); EditorSceneManager.SaveScene(player.gameObject.scene); AssetDatabase.SaveAssets();
        Selection.activeGameObject=player.gameObject;
    }
    static AnimationClip Flight(string name,float duration,int flips,float height) => Clip(name,duration,c =>
    {
        c.SetCurve("Travel",typeof(Transform),"localPosition.x",AnimationCurve.Linear(0,0,duration,1));
        Curve(c,"Travel","localPosition.y",new Vector2(0,0),new Vector2(duration*.45f,height),new Vector2(duration,0));
        Curve(c,"HandPose","localPosition.y",new Vector2(0,.10f),new Vector2(.3f,0),new Vector2(duration,0));
        Curve(c,"HandPose","localPosition.z",new Vector2(0,.18f),new Vector2(.3f,0),new Vector2(duration,0));
        var keys = new Keyframe[flips*8+1]; float speed=-360*flips/duration;
        for(int i=0;i<keys.Length;i++) keys[i]=new Keyframe(duration*i/(keys.Length-1),-45*i,speed,speed);
        c.SetCurve(BottlePath,typeof(Transform),"localEulerAnglesRaw.x",new AnimationCurve(keys));
        Fingers(c,duration,1,1);
    });
    static AnimationClip Clip(string name,float duration,Action<AnimationClip> author,bool loop=false)
    {
        string path=Folder+"/"+name+".anim";
        var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if(clip) return clip; // The user's subsequent keyframe edits are authoritative.
        clip=new AnimationClip { name=name,frameRate=60 };
        foreach(string node in new[]{"HandPose","Travel"}) foreach(string axis in new[]{"x","y","z"})
            Curve(clip,node,"localPosition."+axis,new Vector2(0,0),new Vector2(duration,0));
        foreach(string node in new[]{"GripSwing",BottlePath}) foreach(string axis in new[]{"x","y","z"})
            Curve(clip,node,"localEulerAnglesRaw."+axis,new Vector2(0,0),new Vector2(duration,0));
        Fingers(clip,duration,0,0); author(clip);
        var settings=AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime=loop; AnimationUtility.SetAnimationClipSettings(clip,settings);
        AssetDatabase.CreateAsset(clip,path); return clip;
    }
    static void Fingers(AnimationClip clip,float duration,float from,float to,float hold=0)
    {
        for(int i=0;i<4;i++)
        {
            string finger="RightArm/Hand/Finger"+i,tip="RightArm/Hand/Fingertip"+i;
            Curve(clip,finger,"localEulerAnglesRaw.x",new Vector2(0,Mathf.Lerp(48,10,from)),new Vector2(hold>0?hold:duration*.25f,Mathf.Lerp(48,10,from)),new Vector2(duration,Mathf.Lerp(48,10,to)));
            Curve(clip,tip,"localEulerAnglesRaw.x",new Vector2(0,Mathf.Lerp(100,12,from)),new Vector2(hold>0?hold:duration*.25f,Mathf.Lerp(100,12,from)),new Vector2(duration,Mathf.Lerp(100,12,to)));
        }
    }
    static void Curve(AnimationClip clip,string path,string property,params Vector2[] values)
    {
        var keys=new Keyframe[values.Length];
        for(int i=0;i<keys.Length;i++) keys[i]=new Keyframe(values[i].x,values[i].y);
        clip.SetCurve(path,typeof(Transform),property,new AnimationCurve(keys));
    }
    static Transform Node(Transform parent,string name)
    {
        var t=parent.Find(name); if(t) return t;
        t=new GameObject(name).transform; t.SetParent(parent,false); return t;
    }
    static void Bind(SerializedObject data,string field,Object value) => data.FindProperty(field).objectReferenceValue=value;
}
