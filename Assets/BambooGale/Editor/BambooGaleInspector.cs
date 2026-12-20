using UnityEngine;
using UnityEditor;

namespace BambooGale.Editor
{
    [CustomEditor(typeof(BambooGaleEffect))]
    public sealed class BambooGaleInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(BambooGaleEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,BambooGaleEffect.Duration);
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
                if(GUILayout.Button("竹林")) fx.Seek(1.25f);
                if(GUILayout.Button("停叶")) fx.Seek(2.12f);
                if(GUILayout.Button("风斩")) fx.Seek(2.87f);
                if(GUILayout.Button("余韵")) fx.Seek(3.84f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
