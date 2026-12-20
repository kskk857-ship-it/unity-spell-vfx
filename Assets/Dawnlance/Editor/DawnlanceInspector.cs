using UnityEngine;
using UnityEditor;

namespace Dawnlance.Editor
{
    [CustomEditor(typeof(DawnlanceEffect))]
    public sealed class DawnlanceInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(DawnlanceEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在施法位置，Target 指向敌人胸口。留空时沿本地 +Z 发射，默认距离 8 米。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,DawnlanceEffect.Duration);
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
                if(GUILayout.Button("凝光")) fx.Seek(0.31f);
                if(GUILayout.Button("长矛")) fx.Seek(0.66f);
                if(GUILayout.Button("贯穿")) fx.Seek(1.12f);
                if(GUILayout.Button("十字")) fx.Seek(1.39f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
