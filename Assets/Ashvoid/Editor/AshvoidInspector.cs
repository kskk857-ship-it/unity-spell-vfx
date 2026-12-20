using UnityEngine;
using UnityEditor;

namespace Ashvoid.Editor
{
    [CustomEditor(typeof(AshvoidEffect))]
    public sealed class AshvoidInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(AshvoidEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,AshvoidEffect.Duration);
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
                if(GUILayout.Button("星环")) fx.Seek(0.45f);
                if(GUILayout.Button("吞噬")) fx.Seek(1.66f);
                if(GUILayout.Button("坍缩")) fx.Seek(2.8f);
                if(GUILayout.Button("冲击")) fx.Seek(3.09f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
