using UnityEngine;
using UnityEditor;

namespace Rillburst.Editor
{
    [CustomEditor(typeof(RillburstEffect))]
    public sealed class RillburstInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(RillburstEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在施法位置，Target 指向敌人胸口。留空时沿本地 +Z 发射。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,RillburstEffect.Duration);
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
                if(GUILayout.Button("凝水")) fx.Seek(0.29f);
                if(GUILayout.Button("首发")) fx.Seek(0.46f);
                if(GUILayout.Button("连射")) fx.Seek(1.19f);
                if(GUILayout.Button("溅射")) fx.Seek(1.86f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
