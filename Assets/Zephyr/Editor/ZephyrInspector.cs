using UnityEngine;
using UnityEditor;

namespace Zephyr.Editor
{
    [CustomEditor(typeof(ZephyrEffect))]
    public sealed class ZephyrInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(ZephyrEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放到地面，本地 +Z 为移动方向，Travel Distance 为前进距离，进入 Play 模式后可在这里拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,ZephyrEffect.Duration);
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
                if(GUILayout.Button("召唤")) fx.Seek(.61f);
                if(GUILayout.Button("起旋")) fx.Seek(1.65f);
                if(GUILayout.Button("推进")) fx.Seek(4.48f);
                if(GUILayout.Button("消散")) fx.Seek(7.63f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
