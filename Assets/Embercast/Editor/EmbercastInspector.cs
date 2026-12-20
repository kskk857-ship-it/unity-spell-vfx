using UnityEngine;
using UnityEditor;

namespace Embercast.Editor
{
    [CustomEditor(typeof(EmbercastEffect))]
    public sealed class EmbercastInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(EmbercastEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在施法位置，Target 指向敌人胸口。留空时沿本地 +Z 发射。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,EmbercastEffect.Duration);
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
                if(GUILayout.Button("成阵")) fx.Seek(0.29f);
                if(GUILayout.Button("火球")) fx.Seek(0.61f);
                if(GUILayout.Button("发射")) fx.Seek(1.02f);
                if(GUILayout.Button("爆燃")) fx.Seek(1.39f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
