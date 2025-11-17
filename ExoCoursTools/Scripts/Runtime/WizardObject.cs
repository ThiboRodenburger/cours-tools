using UnityEngine;
using System;


public enum WizardObjectType
{
    NONE,
    PRIMITIVE,
    LIGHT,
}

public struct WizardColor
{
    public static Color Green => Color.green;
    public static Color Yellow => Color.yellow;
    public static Color Red => Color.red;

    public static Color GetColor(WizardObjectType _type)
    {
        switch (_type)
        {
            case WizardObjectType.PRIMITIVE:
                return Red;
            case WizardObjectType.LIGHT:
                return Yellow;
            default:
                return Green;
        }
    }
}


[Serializable]
public class WizardObject
{

    [SerializeField] GameObject refObject = null;

    public GameObject RefObject => refObject;
    public Color Color { get; set; }
    public bool IsValid => refObject;
    public string Name => IsValid ? RefObject.name : "Null";
    public WizardObjectType Type { get; set; }

    public WizardObject(GameObject _refObject, WizardObjectType _type)
    {
        refObject = _refObject;
        Type = _type;
        Color = WizardColor.GetColor(Type);


    }

    public override string ToString()
    {
        return Type.ToString();
 
    }

    public static
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
