using UnityEngine;
using UnityEditor;

namespace Frostspike.Editor
{
    [CustomEditor(typeof(FrostspikeEffect))]
    public sealed class FrostspikeInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(FrostspikeEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在施法位置，Target 指向敌人胸口。留空时沿本地 +Z 发射，默认距离 8 米。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,FrostspikeEffect.Duration);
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
                if(GUILayout.Button("凝冰")) fx.Seek(0.28f);
                if(GUILayout.Button("齐备")) fx.Seek(0.57f);
                if(GUILayout.Button("连射")) fx.Seek(0.94f);
                if(GUILayout.Button("碎冰")) fx.Seek(1.56f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
