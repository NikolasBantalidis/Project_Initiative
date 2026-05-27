using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DamageAbilityData))]
public class DamageAbilityDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        SerializedProperty property = serializedObject.GetIterator();
        bool enterChildren = true;

        while (property.NextVisible(enterChildren))
        {
            enterChildren = false;

            if(property.name == "m_Script") continue;

            if(property.name == "aoeRadius")
            {
                SerializedProperty targetTypeProp = serializedObject.FindProperty("targetType");
                if (targetTypeProp.enumValueIndex != (int)TargetType.AOE)
                {
                    continue;
                }
            }
            if (property.name == "maxTargets")
            {
                SerializedProperty targetTypeProp = serializedObject.FindProperty("targetType");
                    if (targetTypeProp.enumValueIndex != (int)TargetType.Multiple)
                    { 
                        continue;
                    }
            }
                    EditorGUILayout.PropertyField(property, true);
         }
        serializedObject.ApplyModifiedProperties();
    }
}
