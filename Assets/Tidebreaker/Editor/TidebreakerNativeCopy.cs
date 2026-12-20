using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Tidebreaker.Editor
{
    // Optional rebuild from materials and stock Shuriken components in a temporary scene.
    public static class TidebreakerNativeCopy
    {
        [MenuItem("Tools/Tidebreaker/Create Native Prefab Copy")]
        public static void Create()
        {
            const string dir = "Assets/Tidebreaker/";
            string[] names = { "Font","Ripple","Jet","Spiral","Spray","Streak","Mist","Halo","Drop" };
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("Tidebreaker");
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,scene);
                var component = root.AddComponent<TidebreakerEffect>();
                var data = new SerializedObject(component);
                var layers = data.FindProperty("layers");
                var mats = data.FindProperty("materials");
                layers.arraySize=names.Length;
                mats.arraySize=names.Length;
                for(int i=0;i<names.Length;i++)
                {
                    var mat = AssetDatabase.LoadAssetAtPath<Material>(dir+"Art/"+names[i]+".mat");
                    if(!mat) throw new System.InvalidOperationException("Cannot find material "+names[i]+" in "+dir+"Art");
                    var child = new GameObject((i+1).ToString("00")+" "+names[i]);
                    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(child,scene);
                    child.transform.SetParent(root.transform,false);
                    var ps = child.AddComponent<ParticleSystem>();
                    ps.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
                    var main=ps.main;
                    main.playOnAwake=false;
                    main.loop=false;
                    main.duration=TidebreakerEffect.Duration;
                    var emission=ps.emission;
                    emission.enabled=false;
                    var shape=ps.shape;
                    shape.enabled=false;
                    child.GetComponent<ParticleSystemRenderer>().sharedMaterial=mat;
                    layers.GetArrayElementAtIndex(i).objectReferenceValue=ps;
                    mats.GetArrayElementAtIndex(i).objectReferenceValue=mat;
                }
                data.ApplyModifiedPropertiesWithoutUndo();
                string dest=AssetDatabase.GenerateUniqueAssetPath(dir+"Tidebreaker_Native.prefab");
                var result=PrefabUtility.SaveAsPrefabAsset(root,dest);
                if(result) EditorGUIUtility.PingObject(result);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
