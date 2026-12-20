using UnityEngine;
using UnityEditor;

namespace Strata.Editor
{
    [CustomEditor(typeof(StrataEffect))]
    public sealed class StrataInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(StrataEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放到地面，Target 指定敌人胸口，进入 Play 模式后可在这里拖动时间轴。", MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,StrataEffect.Duration);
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
                if(GUILayout.Button("聚石")) fx.Seek(1.31f);
                if(GUILayout.Button("成球")) fx.Seek(2.24f);
                if(GUILayout.Button("投射")) fx.Seek(2.96f);
                if(GUILayout.Button("炸裂")) fx.Seek(StrataEffect.ImpactTime+.22f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
