using UnityEngine;
using UnityEditor;

namespace DharmaLotus.Editor
{
    [CustomEditor(typeof(DharmaLotusEffect))]
    public sealed class DharmaLotusInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fx=(DharmaLotusEffect)target;
            EditorGUILayout.Space();
            if(!Application.isPlaying || !fx.isActiveAndEnabled || EditorUtility.IsPersistent(fx))
            {
                EditorGUILayout.HelpBox("将根节点放在地面，局部 Y 轴朝上。Target 可指定敌人脚下的地面点，留空时在原地施放。进入 Play 模式后可拖动时间轴。",MessageType.Info);
                return;
            }
            EditorGUI.BeginChangeCheck();
            float seconds=EditorGUILayout.Slider("时间 / s", fx.TimeSeconds,0,DharmaLotusEffect.Duration);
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
                if(GUILayout.Button("莲台")) fx.Seek(1.16f);
                if(GUILayout.Button("佛轮")) fx.Seek(2.35f);
                if(GUILayout.Button("掌落")) fx.Seek(3.54f);
                if(GUILayout.Button("震地")) fx.Seek(3.89f);
            }
            if(fx.IsPlaying) Repaint();
        }
    }
}
