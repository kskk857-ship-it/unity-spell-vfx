using UnityEngine;
using UnityEditor;

namespace Pyrespire.Editor
{
    [CustomEditor(typeof(PyrespireEffect))]
    public sealed class PyrespireInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(PyrespireEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,PyrespireEffect.Duration);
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
                if(GUILayout.Button("点燃")) fx.Seek(0.52f);
                if(GUILayout.Button("起旋")) fx.Seek(1.1f);
                if(GUILayout.Button("烈风")) fx.Seek(2.37f);
                if(GUILayout.Button("余烬")) fx.Seek(3.26f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
