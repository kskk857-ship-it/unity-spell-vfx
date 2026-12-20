using UnityEngine;
using UnityEditor;

namespace Caldera.Editor
{
    [CustomEditor(typeof(CalderaEffect))]
    public sealed class CalderaInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(CalderaEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点置于地面，进入 Play 模式后可在这里拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,CalderaEffect.Duration);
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
                if(GUILayout.Button("蓄势")) fx.Seek(.72f);
                if(GUILayout.Button("喷射")) fx.Seek(1.61f);
                if(GUILayout.Button("落地")) fx.Seek(2.26f);
                if(GUILayout.Button("灼烧")) fx.Seek(CalderaEffect.ImpactTime+2.1f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
