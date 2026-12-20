using UnityEngine;
using UnityEditor;

namespace LeviathanDream.Editor
{
    [CustomEditor(typeof(LeviathanDreamEffect))]
    public sealed class LeviathanDreamInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(LeviathanDreamEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,LeviathanDreamEffect.Duration);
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
                if(GUILayout.Button("浮游")) fx.Seek(1.93f);
                if(GUILayout.Button("跃起")) fx.Seek(3.15f);
                if(GUILayout.Button("鲸落")) fx.Seek(5.06f);
                if(GUILayout.Button("万生")) fx.Seek(6.72f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
