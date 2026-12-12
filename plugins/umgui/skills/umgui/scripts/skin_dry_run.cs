// Runs the skin painter (UiSkinApplier's private Painter) on a loaded copy of __PREFAB__, never saved, and lists
// every Image, text, button colour and icon line it would change. "lines N vs N" with nothing under it means the skin
// leaves the prefab alone, which every deslop must reach. Replace __GAME__ (the namespace), __PREFAB__ and __OUT__, then run with:
//   unity command eval_file --file <absolute path of this copy>
var path = "__PREFAB__";
var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
var sb = new System.Text.StringBuilder();
System.Func<string> snap = () => {
  var s = new System.Text.StringBuilder();
  foreach (var img in root.GetComponentsInChildren<UnityEngine.UI.Image>(true))
    s.Append(img.transform.parent ? img.transform.parent.name + "/" : "").Append(img.transform.name).Append('|')
     .Append(img.sprite ? img.sprite.name : "null").Append('|').Append(UnityEngine.ColorUtility.ToHtmlStringRGBA(img.color)).Append('|')
     .Append(img.type).Append('|').Append(img.enabled).Append('|').Append(img.material ? img.material.name : "").Append('\n');
  foreach (var t in root.GetComponentsInChildren<TMPro.TMP_Text>(true))
    s.Append("T:").Append(t.transform.parent.name).Append('/').Append(t.name).Append('|').Append(UnityEngine.ColorUtility.ToHtmlStringRGBA(t.color)).Append('|')
     .Append(t.fontSize).Append('|').Append(t.fontSharedMaterial ? t.fontSharedMaterial.name : "null").Append('|').Append(t.text).Append('\n');
  foreach (var b in root.GetComponentsInChildren<UnityEngine.UI.Selectable>(true))
    s.Append("C:").Append(b.name).Append('|').Append(b.colors.normalColor).Append('|').Append(b.colors.highlightedColor).Append('\n');
  foreach (var r in root.GetComponentsInChildren<UnityEngine.RectTransform>(true))
    if (r.name == "Icon" || r.name == "Label" || r.name == "Window")
      s.Append("R:").Append(r.parent.name).Append('/').Append(r.name).Append('|').Append(r.sizeDelta).Append('|').Append(r.anchoredPosition).Append('|').Append(r.offsetMin).Append('\n');
  return s.ToString();
};
try {
  string before = snap();
  var skin = __GAME__.EditorTools.UiSkinApplier.LoadOrCreateSkin();
  var type = typeof(__GAME__.EditorTools.UiSkinApplier).GetNestedType("Painter", System.Reflection.BindingFlags.NonPublic);
  var painter = System.Activator.CreateInstance(type, skin, root, false);
  type.GetMethod("Run").Invoke(painter, null);
  string after = snap();
  var b = before.Split('\n'); var a = after.Split('\n');
  sb.Append("lines " + b.Length + " vs " + a.Length + "\n");
  for (int i = 0; i < System.Math.Min(a.Length, b.Length); i++) if (a[i] != b[i]) sb.Append("- " + b[i] + "\n+ " + a[i] + "\n");
} finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
System.IO.File.WriteAllText("__OUT__", sb.ToString());
return "ok";
