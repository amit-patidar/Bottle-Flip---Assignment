using System;
using FlipStrike;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Wires the saved animation assets without generating or replacing keyframes.</summary>
public static class BottleAnimationAuthoring
{
    const string Folder = "Assets/FlipStrike/Animations";
    [MenuItem("Flip Strike/Configure Bottle Animations")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var player = Object.FindAnyObjectByType<BottleThrowPlayer>();
        if (!player) throw new InvalidOperationException("Open the FlipStrike gameplay scene.");
        string[] names = { "CapGripIdle", "ReverseFlipOne", "ReverseFlipTwo", "BottleLand", "BottleMiss", "CapRetrieve" };
        string[] fields = { "idleClip", "oneFlipClip", "twoFlipClip", "landingClip", "missClip", "retrieveClip" };
        var clips = new AnimationClip[names.Length];
        for (int i=0;i<names.Length;i++)
        {
            clips[i] = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "/" + names[i] + ".anim");
            if (!clips[i]) throw new InvalidOperationException("Missing authored clip: " + names[i]);
        }
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder + "/CapGripAnimator.controller");
        if (!controller) throw new InvalidOperationException("The saved bottle Animator controller is missing.");
        var animator = player.GetComponent<Animator>();
        if (animator && animator.runtimeAnimatorController && animator.runtimeAnimatorController != controller)
            throw new InvalidOperationException("Preserve the player's other Animator controller.");
        Undo.RegisterFullObjectHierarchyUndo(player.gameObject, "Configure direct bottle flip");
        if (!animator) animator = player.gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var machine = controller.layers[0].stateMachine;
        foreach (var child in machine.states)
            if (child.state.name == "CapScoop") machine.RemoveState(child.state);
        for (int i=0;i<clips.Length;i++)
        {
            AnimatorState state = null;
            foreach (var child in machine.states) if (child.state.name == names[i]) state = child.state;
            if (!state) state = machine.AddState(names[i], new Vector3(260+(i%3)*260,(i/3)*110,0));
            state.motion = clips[i]; state.writeDefaultValues = true;
            if (i == 0) machine.defaultState = state;
        }
        var data = new SerializedObject(player);
        var bottle = (Transform)data.FindProperty("bottle").objectReferenceValue;
        var flight = Node(player.transform, "BottleFlight");
        if (bottle.parent != flight)
        {
            bottle.SetParent(flight,false); bottle.localPosition=Vector3.zero; bottle.localRotation=Quaternion.identity;
        }
        Bind(data,"animator",animator); Bind(data,"bottleFlight",flight);
        Bind(data,"handPose",Node(player.transform,"HandPose")); Bind(data,"travel",Node(player.transform,"Travel"));
        for (int i=0;i<fields.Length;i++) Bind(data,fields[i],clips[i]);
        data.ApplyModifiedPropertiesWithoutUndo(); player.ResetPlayer();
        EditorUtility.SetDirty(player); EditorUtility.SetDirty(animator); EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        EditorSceneManager.SaveScene(player.gameObject.scene); AssetDatabase.SaveAssets();
        Selection.activeGameObject = player.gameObject;
    }
    static Transform Node(Transform parent,string name)
    {
        var t=parent.Find(name); if(t) return t;
        t=new GameObject(name).transform; t.SetParent(parent,false); return t;
    }
    static void Bind(SerializedObject data,string field,Object value) => data.FindProperty(field).objectReferenceValue=value;
}
