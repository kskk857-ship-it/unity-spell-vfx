using UnityEngine;
using UnityEditor;

namespace Heartfall.Editor
{
    [CustomEditor(typeof(HeartfallEffect))]
    public sealed class HeartfallInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(HeartfallEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点对准胸口，进入 Play 模式后可在这里拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,HeartfallEffect.Duration);
            if(EditorGUI.EndChangeCheck()) fx.Seek(seconds);
            using(new EditorGUILayout.HorizontalScope())
            {
                if(GUILayout.Button("重播")) fx.Play();
                if(GUILayout.Button(fx.IsPlaying?"暂停":"继续"))
                {
                    if(fx.IsPlaying) fx.Pause(); else fx.Resume();
                }
                if(GUILayout.Button("停止")) fx.Stop();
            }
            using(new EditorGUILayout.HorizontalScope())
            {
                if(GUILayout.Button("列阵")) fx.Seek(1.28f);
                if(GUILayout.Button("贯心")) fx.Seek(2.29f);
                if(GUILayout.Button("聚气")) fx.Seek(2.97f);
                if(GUILayout.Button("终击")) fx.Seek(HeartfallEffect.ImpactTime+.12f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
