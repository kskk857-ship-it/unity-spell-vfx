using UnityEngine;
using UnityEditor;

namespace Tidebreaker.Editor
{
    [CustomEditor(typeof(TidebreakerEffect))]
    public sealed class TidebreakerInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(TidebreakerEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点置于施法端，Target 可指定目标胸口，进入 Play 模式后可在这里拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,TidebreakerEffect.Duration);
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
                if(GUILayout.Button("蓄压")) fx.Seek(.61f);
                if(GUILayout.Button("发射")) fx.Seek(.85f);
                if(GUILayout.Button("冲击")) fx.Seek(1.16f);
                if(GUILayout.Button("散落")) fx.Seek(3.88f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
