using UnityEngine;
using UnityEditor;

namespace Briarthrust.Editor
{
    [CustomEditor(typeof(BriarthrustEffect))]
    public sealed class BriarthrustInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(BriarthrustEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地破土。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,BriarthrustEffect.Duration);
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
                if(GUILayout.Button("地裂")) fx.Seek(0.43f);
                if(GUILayout.Button("破土")) fx.Seek(0.72f);
                if(GUILayout.Button("突刺")) fx.Seek(1.03f);
                if(GUILayout.Button("消散")) fx.Seek(1.88f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
