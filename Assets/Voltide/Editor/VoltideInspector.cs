using UnityEngine;
using UnityEditor;

namespace Voltide.Editor
{
    [CustomEditor(typeof(VoltideEffect))]
    public sealed class VoltideInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(VoltideEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,VoltideEffect.Duration);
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
                if(GUILayout.Button("水球")) fx.Seek(0.64f);
                if(GUILayout.Button("雷闪")) fx.Seek(1.29f);
                if(GUILayout.Button("连击")) fx.Seek(2.21f);
                if(GUILayout.Button("溃散")) fx.Seek(3.18f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
