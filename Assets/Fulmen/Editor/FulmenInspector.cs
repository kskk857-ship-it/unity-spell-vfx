using UnityEngine;
using UnityEditor;

namespace Fulmen.Editor
{
    [CustomEditor(typeof(FulmenEffect))]
    public sealed class FulmenInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(FulmenEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("根节点放在区域中心地面。可指定 Target 或设置 Enemy Layers 检测阵内的 3D 碰撞体。Play 模式下可拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,FulmenEffect.Duration);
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
                if(GUILayout.Button("聚云")) fx.Seek(.97f);
                if(GUILayout.Button("首击")) fx.Seek(1.73f);
                if(GUILayout.Button("连雷")) fx.Seek(3.74f);
                if(GUILayout.Button("终雷")) fx.Seek(5.31f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
