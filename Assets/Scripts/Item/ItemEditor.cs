#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Item))]
public class ItemEditor : Editor {
    public override void OnInspectorGUI() {
        serializedObject.Update();

        Item item = (Item)target;

        // 绘制基础属性
        DrawPropertiesExcluding(serializedObject, "equipmentSubType", "attackBonus", "defenseBonus", "healthBonus");

        // 如果是装备类型，显示装备相关属性
        if (item.itemType == ItemType.Equipment) {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("装备属性", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(serializedObject.FindProperty("equipmentSubType"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("attackBonus"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("defenseBonus"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("healthBonus"));
        }

        serializedObject.ApplyModifiedProperties();
    }
}
#endif
