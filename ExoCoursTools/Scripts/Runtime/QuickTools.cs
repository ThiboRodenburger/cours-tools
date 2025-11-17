using System;
using UnityEditor;
using UnityEngine;

public class QuickTools : MonoBehaviour
{

    [SerializeField] WizardObjectCollector collector = new WizardObjectCollector();
    public WizardObjectCollector WizardObjectCollector => collector;
    public string[] GetPrimitives => GetEnumNames<PrimitiveType>();
    public string[] GetLights => GetEnumNames<LightType>();
    string[] GetEnumNames<T>() where T : Enum
    {
        return Enum.GetNames(typeof(T));
    }

    public void Creat3DPrimitives(int _index)
    {
        PrimitiveType _type = (PrimitiveType)_index;
        GameObject _new = GameObject.CreatePrimitive(_type);
        collector.Add(_new, WizardObjectType.PRIMITIVE);
    }

    public void Create3DLights(int _index)
    {
        LightType _type = (LightType)_index;
        string _name = _type == LightType.Rectangle ? "Area" : _type.ToString();
        GameObject _new = new GameObject($"{_name}Light");
        Light _lightComponent = _new.AddComponent<Light>();
        _lightComponent.type = _type;
        collector.Add(_new, WizardObjectType.LIGHT);
    }

    public void Destroy3DLights(int _index)
    {
        
    }
}

[Serializable]
public class WizardSection
{
    [SerializeField] string title = "";
    [SerializeField] string[] names = null;

    public string Title => title;
    public string[] Names => names;

    public WizardSection(string _name,string[] _callback)
    {
        title = _name;
        names = _callback;
    }
}