using UnityEngine;
using UnityEditor;

namespace Floracut.Editor
{
    [CustomEditor(typeof(FloracutEffect))]
    public sealed class FloracutInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(FloracutEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点对准胸口，进入 Play 模式后可在这里拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,FloracutEffect.Duration);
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
                if(GUILayout.Button("召唤")) fx.Seek(1.12f);
                if(GUILayout.Button("环切")) fx.Seek(1.84f);
                if(GUILayout.Button("双刃")) fx.Seek(2.67f);
                if(GUILayout.Button("终击")) fx.Seek(FloracutEffect.ImpactTime+.12f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
