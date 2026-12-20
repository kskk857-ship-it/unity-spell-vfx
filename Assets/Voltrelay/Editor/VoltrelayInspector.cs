using UnityEngine;
using UnityEditor;

namespace Voltrelay.Editor
{
    [CustomEditor(typeof(VoltrelayEffect))]
    public sealed class VoltrelayInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(VoltrelayEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在施法位置。依次指定 Target、Second Target、Third Target。未指定的位置采用预设的演示坐标。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,VoltrelayEffect.Duration);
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
                if(GUILayout.Button("蓄电")) fx.Seek(0.35f);
                if(GUILayout.Button("一跳")) fx.Seek(0.63f);
                if(GUILayout.Button("二跳")) fx.Seek(0.9f);
                if(GUILayout.Button("三跳")) fx.Seek(1.19f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
