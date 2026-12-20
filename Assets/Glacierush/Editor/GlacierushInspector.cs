using UnityEngine;
using UnityEditor;

namespace Glacierush.Editor
{
    [CustomEditor(typeof(GlacierushEffect))]
    public sealed class GlacierushInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(GlacierushEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在施法位置，Target 指向敌人胸口。留空时沿本地 +Z 发射，默认距离 8 米。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,GlacierushEffect.Duration);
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
                if(GUILayout.Button("水柱")) fx.Seek(0.78f);
                if(GUILayout.Button("冻结")) fx.Seek(1.55f);
                if(GUILayout.Button("连爆")) fx.Seek(2.26f);
                if(GUILayout.Button("冰屑")) fx.Seek(2.92f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
