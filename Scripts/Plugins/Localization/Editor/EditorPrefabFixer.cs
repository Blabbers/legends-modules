using Blabbers.Game00;
using TMPro;
using UnityEditor;
using UnityEngine;

public class EditorPrefabFixer
{
    #region TextMesh <->TextLocalized
    private static TextMeshProUGUI textMesh;
    private static TextLocalized textLocalized;
    private static GameObject gameObject => Selection.activeGameObject;

    [MenuItem("LocalizedString/PrefabFixer/Fix: TextMeshProUGUI to TextLocalized on Selected %L")]
    static void TextMeshProUGuiToTextLocalized()
    {
        GameObject[] gos = Selection.gameObjects;
        TextMeshProUGuiToText(gos);
    }

    [MenuItem("LocalizedString/PrefabFixer/Fix: TextMeshProUGUI to TextLocalized ON ENTIRE SCENE")]
    static void TextMeshProUGuiToTextLocalizedAll()
    {
        //GameObject[] gos = Selection.gameObjects;
        TextMeshProUGUI[] textMeshs = Object.FindObjectsOfType<TextMeshProUGUI>(true);
        GameObject[] gos = new GameObject[textMeshs.Length];

        for (int i = 0; i < textMeshs.Length; i++)
        {
            gos[i] = textMeshs[i].gameObject;
        }

        TextMeshProUGuiToText(gos);
    }

    //[MenuItem("PrefabFixer/Fix: TextMeshProUGUI to TextLocalized On all Children %&L")]
    [MenuItem("LocalizedString/PrefabFixer/Fix: TextMeshProUGUI to TextLocalized On all Children")]
    static void TextMeshProUGuiToTextLocalizedChildren()
    {
        //GameObject[] gos = Selection.gameObjects;
        TextMeshProUGUI[] textMeshs = gameObject.GetComponentsInChildren<TextMeshProUGUI>();
        GameObject[] gos = new GameObject[textMeshs.Length];

        for (int i = 0; i < textMeshs.Length; i++)
        {
            gos[i] = textMeshs[i].gameObject;
        }

        TextMeshProUGuiToText(gos);
    }

    [MenuItem(
        "LocalizedString/PrefabFixer/Revert: TextLocalized to TextMeshProUGUI on Selected %&L"
    )]
    static void TextLocalizedToTextMeshProUGui()
    {
        GameObject[] gos = Selection.gameObjects;
        TextLocalizedToTextMeshProUGui(gos);
    }

    static void TextMeshProUGuiToText(GameObject[] gos)
    {
        for (int i = 0; i < gos.Length; i++)
        {
            Debug.Log(
                $"TMProToLocalizedFixer".Colored("cyan")
                    + $"\nReplacing TextMeshProUGUI with TextLocalized on: "
                    + $"{gos[i].name}".Colored("white"),
                gos[i]
            );

            textMesh = null;
            textLocalized = null;

            textMesh = gos[i].GetComponent<TextMeshProUGUI>();
            if (textMesh != null)
            {
                TransferTextMeshInfo(textMesh, textLocalized, gos[i]);
                EditorUtility.SetDirty(gos[i].gameObject);
            }
            else
            {
                Debug.Log($"{gos[i].name} has no TextMeshProUGUI component.\n".Colored("red"));
            }
        }
    }

    static void TextLocalizedToTextMeshProUGui(GameObject[] gos)
    {
        for (int i = 0; i < gos.Length; i++)
        {
            Debug.Log(
                $"TMProToLocalizedFixer".Colored("orange")
                    + $"\nReverting TextLocalized with TextMeshProUGUIon: "
                    + $"{gos[i].name}".Colored("white")
            );

            textMesh = null;
            textLocalized = null;

            textLocalized = gos[i].GetComponent<TextLocalized>();

            if (textLocalized != null)
            {
                TransferTextLocalizedInfo(textLocalized, textMesh, gos[i]);
                EditorUtility.SetDirty(gos[i].gameObject);
            }
            else
            {
                Debug.Log($"{gos[i].name} has no TextLocalized component.\n".Colored("red"));
            }
        }
    }

    static void TransferTextMeshInfo(
        TextMeshProUGUI textMesh,
        TextLocalized textLocalized,
        GameObject gameObject
    )
    {
        var fontAsset = textMesh.font;
        var text = textMesh.text;
        //var materialPreset = textMesh.material;
        var fontStyle = textMesh.fontStyle;

        var autoSize = textMesh.enableAutoSizing;
        var fontSize = textMesh.fontSize;
        var fontSizeMin = textMesh.fontSizeMin;
        var fontSizeMax = textMesh.fontSizeMax;

        var vertexColor = textMesh.color;
        var colorGrad = textMesh.colorGradient;

        var charSpacing = textMesh.characterSpacing;
        var lineSpacing = textMesh.lineSpacing;
        var wordSpacing = textMesh.wordSpacing;
        var parSpacing = textMesh.paragraphSpacing;

        var verticalAlignment = textMesh.verticalAlignment;
        var horizontalAlignment = textMesh.horizontalAlignment;

        var wrapping = textMesh.enableWordWrapping;
        var overflow = textMesh.overflowMode;
        var horizontalMap = textMesh.horizontalMapping;

        var margins = textMesh.margin;
        var raycastTarget = textMesh.raycastTarget;
        var material = textMesh.material;

        GameObject.DestroyImmediate(textMesh);
        //Destroy(this.GetComponent<TextMeshProUGUI>());

        #region Add Text Localized

        textLocalized = gameObject.GetComponent<TextLocalized>();

        if (textLocalized == null)
        {
            gameObject.AddComponent<TextLocalized>();
            textLocalized = gameObject.GetComponent<TextLocalized>();
        }
        #endregion

        textLocalized.font = fontAsset;
        textLocalized.fontStyle = fontStyle;
        textLocalized.text = text;

        textLocalized.enableAutoSizing = autoSize;
        textLocalized.fontSize = fontSize;
        textLocalized.fontSizeMin = fontSizeMin;
        textLocalized.fontSizeMax = fontSizeMax;

        textLocalized.color = vertexColor;
        textLocalized.colorGradient = colorGrad;

        textLocalized.characterSpacing = charSpacing;
        textLocalized.lineSpacing = lineSpacing;
        textLocalized.wordSpacing = wordSpacing;
        textLocalized.paragraphSpacing = parSpacing;

        textLocalized.verticalAlignment = verticalAlignment;
        textLocalized.horizontalAlignment = horizontalAlignment;

        textLocalized.enableWordWrapping = wrapping;
        textLocalized.overflowMode = overflow;
        textLocalized.horizontalMapping = horizontalMap;

        textLocalized.margin = margins;
        textLocalized.raycastTarget = raycastTarget;
        textLocalized.material = material;

        LocalizedString loc = new LocalizedString();
        loc.OverrideLocKey(LocalizedString.GenerateLocKey());
        loc.Text = textLocalized.text;

        textLocalized.SetLocalization(loc);

        LocalizationExtensions.EditorSaveToLanguageJson(
            textLocalized.Localization.Key,
            textLocalized.text
        );
        EditorUtility.SetDirty(gameObject);
    }

    static void TransferTextLocalizedInfo(
        TextLocalized textLocalized,
        TextMeshProUGUI textMesh,
        GameObject gameObject
    )
    {
        var fontAsset = textLocalized.font;
        var text = textLocalized.text;
        var fontStyle = textLocalized.fontStyle;

        var autoSize = textLocalized.enableAutoSizing;
        var fontSize = textLocalized.fontSize;
        var fontSizeMin = textLocalized.fontSizeMin;
        var fontSizeMax = textLocalized.fontSizeMax;

        var vertexColor = textLocalized.color;
        var colorGrad = textLocalized.colorGradient;

        var charSpacing = textLocalized.characterSpacing;
        var lineSpacing = textLocalized.lineSpacing;
        var wordSpacing = textLocalized.wordSpacing;
        var parSpacing = textLocalized.paragraphSpacing;

        var verticalAlignment = textLocalized.verticalAlignment;
        var horizontalAlignment = textLocalized.horizontalAlignment;

        var wrapping = textLocalized.enableWordWrapping;
        var overflow = textLocalized.overflowMode;
        var horizontalMap = textLocalized.horizontalMapping;

        var margins = textLocalized.margin;
        var raycastTarget = textLocalized.raycastTarget;
        var material = textLocalized.material;

        GameObject.DestroyImmediate(textLocalized);

        #region Add Text Localized

        textMesh = gameObject.GetComponent<TextMeshProUGUI>();

        if (textMesh == null)
        {
            gameObject.AddComponent<TextMeshProUGUI>();
            textMesh = gameObject.GetComponent<TextMeshProUGUI>();
        }
        #endregion

        textMesh.font = fontAsset;
        textMesh.fontStyle = fontStyle;
        textMesh.text = text;

        textMesh.enableAutoSizing = autoSize;
        textMesh.fontSize = fontSize;
        textMesh.fontSizeMin = fontSizeMin;
        textMesh.fontSizeMax = fontSizeMax;

        textMesh.color = vertexColor;
        textMesh.colorGradient = colorGrad;

        textMesh.characterSpacing = charSpacing;
        textMesh.lineSpacing = lineSpacing;
        textMesh.wordSpacing = wordSpacing;
        textMesh.paragraphSpacing = parSpacing;

        textMesh.verticalAlignment = verticalAlignment;
        textMesh.horizontalAlignment = horizontalAlignment;

        textMesh.enableWordWrapping = wrapping;
        textMesh.overflowMode = overflow;
        textMesh.horizontalMapping = horizontalMap;

        textMesh.margin = margins;
        textMesh.raycastTarget = raycastTarget;
        textMesh.material = material;

        EditorUtility.SetDirty(gameObject);
    }
    #endregion


    static GameObject LoadPrefab(string assetPath)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogError("Prefab not found at path: " + assetPath);
        }
        else
        {
            Debug.Log("Prefab loaded successfully.");
        }
        return prefab;
    }
}
