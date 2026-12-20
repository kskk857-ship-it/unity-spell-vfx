using UnityEngine;
using UnityEditor;

namespace AstralDirge.Editor
{
    [CustomEditor(typeof(AstralDirgeEffect))]
    public sealed class AstralDirgeInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(AstralDirgeEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,AstralDirgeEffect.Duration);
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
                if(GUILayout.Button("星图")) fx.Seek(2.31f);
                if(GUILayout.Button("星雨")) fx.Seek(4.05f);
                if(GUILayout.Button("熄灭")) fx.Seek(5.73f);
                if(GUILayout.Button("新星")) fx.Seek(7.41f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
