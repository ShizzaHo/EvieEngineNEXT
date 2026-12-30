using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FPCCamera), true)]
public class FPCCameraEditor : Editor
{
    private static readonly string[] Titles = {
        "Ходьба", "Бег", "Прыжок", "Приземление", "Поле зрения при беге",
        "Дыхание", "Боковой наклон", "Наклон при повороте", "Инерция", "Тряска", "Падение"
    };

    private SerializedProperty layers;
    private void OnEnable() => layers = serializedObject.FindProperty("animations");

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "m_Script", "animations");
        EditorGUILayout.Space(10);
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label($"Анимации камеры  ({layers.arraySize})", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("+ Добавить", EditorStyles.miniButton, GUILayout.Width(96)))
            {
                var menu = new GenericMenu();
                for (int i = 0; i < Titles.Length; i++)
                {
                    var kind = (FPCAnimationType)i;
                    menu.AddItem(new GUIContent(Titles[i]), false, () => Add(kind));
                }
                menu.ShowAsContext();
            }
        }

        if (layers.arraySize == 0)
            EditorGUILayout.HelpBox("Добавьте эффект, чтобы настроить движение камеры.", MessageType.Info);

        for (int i = 0; i < layers.arraySize; i++)
        {
            var layer = layers.GetArrayElementAtIndex(i);
            var kind = (FPCAnimationType)layer.FindPropertyRelative("type").enumValueIndex;
            var active = layer.FindPropertyRelative("enabled");
            bool remove;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    active.boolValue = EditorGUILayout.Toggle(active.boolValue, GUILayout.Width(17));
                    GUILayout.Space(10);
                    layer.isExpanded = EditorGUILayout.Foldout(layer.isExpanded, Titles[(int)kind], true);
                    remove = GUILayout.Button(new GUIContent("×", "Удалить эффект"), EditorStyles.miniButton,
                        GUILayout.Width(24));
                }
                if (layer.isExpanded && !remove) DrawLayer(layer, kind);
            }
            if (!remove) continue;
            layers.DeleteArrayElementAtIndex(i);
            break;
        }
        serializedObject.ApplyModifiedProperties();
    }

    private void Add(FPCAnimationType kind)
    {
        serializedObject.Update();
        int index = layers.arraySize++;
        var layer = layers.GetArrayElementAtIndex(index);
        layer.boxedValue = FPCAnimation.Create(kind);
        layer.isExpanded = true;
        serializedObject.ApplyModifiedProperties();
    }

    private void DrawLayer(SerializedProperty layer, FPCAnimationType kind)
    {
        void Field(string name, string label) =>
            EditorGUILayout.PropertyField(layer.FindPropertyRelative(name), new GUIContent(label));

        Field("weight", "Сила");
        Field("smoothing", "Сглаживание");
        switch (kind)
        {
            case FPCAnimationType.Walk:
            case FPCAnimationType.Sprint:
            case FPCAnimationType.Breathing:
            case FPCAnimationType.Shake:
                Field("frequency", "Частота, Гц");
                break;
            case FPCAnimationType.Landing:
                Field("fullStrengthAt", "Макс. при, м/с");
                goto case FPCAnimationType.Jump;
            case FPCAnimationType.Jump:
            case FPCAnimationType.SprintFOV:
                Field("duration", "Длительность, с");
                break;
            case FPCAnimationType.LookTilt:
                Field("fullStrengthAt", "Макс. при, °/с");
                break;
            case FPCAnimationType.Inertia:
                Field("fullStrengthAt", "Макс. при, м/с²");
                break;
            default:
                Field("fullStrengthAt", "Макс. при, м/с");
                break;
        }
        Field("position", "Смещение, м");
        Field("rotation", "Поворот, °");
        Field("fov", "Изменение FOV, °");
        Field("curve", "Кривая");
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Сбросить настройки", EditorStyles.miniButton))
                layer.boxedValue = FPCAnimation.Create(kind);
            if (Application.isPlaying && kind == FPCAnimationType.Shake &&
                GUILayout.Button("Проверить", EditorStyles.miniButton))
                ((FPCAnimation)layer.boxedValue).Shake(1, .3f);
        }
    }
}
