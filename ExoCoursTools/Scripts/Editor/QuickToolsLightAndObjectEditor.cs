using UnityEngine;
using System;
using UnityEditor;


[CustomEditor(typeof(QuickTools))]
public class QuickToolsLightAndObject : Editor
{
    public event Action OnInspectorOverride = null;


    QuickTools editorTarget = null;

    const string TOOL_NAME = "[UNITY WIZARD]";

    
    private void OnEnable()
    {
        editorTarget = (QuickTools)target;
        editorTarget.name = TOOL_NAME;
        OnInspectorOverride += () =>
        {
            DrawSectionGUIHorizontal(new WizardSection("3D Primitives", editorTarget.GetPrimitives), editorTarget.GetPrimitives.Length, editorTarget.Creat3DPrimitives);

            DrawSectionGUIHorizontal(new WizardSection("3D Lights", editorTarget.GetLights), editorTarget.GetLights.Length - 5, editorTarget.Create3DLights);

            DrawCollectorUI();
        };
    }

    private void OnDisable()
    {
        OnInspectorOverride = null;
    }

    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        OnInspectorOverride?.Invoke();
    }


    void DrawSectionGUIHorizontal(WizardSection _section, int _count, Action<int> _callback)
    {
        EditorGUILayout.HelpBox(_section.Title , MessageType.None);
        EditorGUILayout.BeginHorizontal();
        for(int i = 0 ; i < _count; i++)
        {
            GUI.color = Color.white;
            string _name = _section.Names[i];
            if (GUILayout.Button(_name))
                _callback?.Invoke(i);
        }
        EditorGUILayout.EndHorizontal();

        
    }


    void DrawCollectorUI()
    {
        EditorGUILayout.HelpBox("collector", MessageType.None);
        WizardObjectCollector _collector = editorTarget.Collector;
        int _count = _collector.Count;
        if (_count == 0) return;


        GUI.color = Color.red;
        if (GUILayout.Button("ClearAll"))
            ClearItemUI(_collector);
        GUI.color = Color.white ;


        for(int i =0 ; i< _count; i++)
        {
            WizardObject _object = _collector.Get(i);
            if (!_object) continue;


                EditorGUILayout.BeginHorizontal();
                    GUI.color = _object.Color;
                    EditorGUILayout.LabelField(_object.ToString() + " - " + _object.Name, EditorStyles.helpBox, GUILayout.Width(150f));
                    GUI.color = Color.white;

                GUI.color = Color.cyan;
                if (GUILayout.Button("Selection"))
                    SelectItemUI(_object);

                GUI.color = Color.red ;
                if (GUILayout.Button("[X]"))
                    DeleteItemUI(_object);
                GUI.color = Color.white ;

            EditorGUILayout.EndHorizontal();


            if (!_collector.Exist(i))
                _collector.Remove(i);
        }
       
    }

    void ClearItemUI(WizardObjectCollector _collector)
    {
        int _count = _collector.Count;
        for (int i = 0; i < _count; i++)
        {
            WizardObject _object = _collector.Get(i);
            DeleteItemUI(_object);
        }
        _collector.Clear();
    }


    void SelectItemUI(WizardObject _object)
    {
        Selection.activeGameObject = _object.RefObject;
    }

    void DeleteItemUI(WizardObject _object)
    {
        DestroyImmediate(_object.RefObject);
    }
    
    
}



