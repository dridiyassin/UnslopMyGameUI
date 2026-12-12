// Dumps a prefab's tree: names, active state, anchors, pivot, position, size, components, Image sprites and colours,
// TMP sizes, colours, materials, alignment and text, LayoutElement values. Replace __PREFAB__ (asset path, e.g.
// Assets/<Game>/UI/Prefabs/SaveSlotsPanel.prefab) and __OUT__ (absolute path of the text file to write), then run:
//   unity command eval_file --file <absolute path of this copy>
var path = "__PREFAB__";
var root = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
if (root == null) return "not found: " + path;
var sb = new System.Text.StringBuilder();
System.Action<UnityEngine.Transform, int> walk = null;
walk = (t, d) => {
  var rt = t as UnityEngine.RectTransform;
  sb.Append(new string(' ', d * 2)).Append(t.name).Append(t.gameObject.activeSelf ? "" : " (off)");
  if (rt != null) sb.Append($" a[{rt.anchorMin.x:0.##},{rt.anchorMin.y:0.##}-{rt.anchorMax.x:0.##},{rt.anchorMax.y:0.##}] p[{rt.pivot.x:0.##},{rt.pivot.y:0.##}] pos[{rt.anchoredPosition.x:0},{rt.anchoredPosition.y:0}] sz[{rt.sizeDelta.x:0},{rt.sizeDelta.y:0}]");
  sb.Append(" {");
  foreach (var c in t.GetComponents<UnityEngine.Component>()) {
    if (c is UnityEngine.Transform) continue;
    sb.Append(c == null ? "MISSING" : c.GetType().Name).Append(' ');
    var img = c as UnityEngine.UI.Image;
    if (img != null) sb.Append($"(spr={(img.sprite ? img.sprite.name : "null")} col={UnityEngine.ColorUtility.ToHtmlStringRGBA(img.color)} en={img.enabled}) ");
    var tx = c as TMPro.TMP_Text;
    if (tx != null) sb.Append($"(fs={tx.fontSize} col={UnityEngine.ColorUtility.ToHtmlStringRGBA(tx.color)} mat={(tx.fontSharedMaterial ? tx.fontSharedMaterial.name : "null")} align={tx.alignment} text='{tx.text}') ");
    var le = c as UnityEngine.UI.LayoutElement;
    if (le != null) sb.Append($"(ignore={le.ignoreLayout} min={le.minWidth:0}x{le.minHeight:0} pref={le.preferredWidth:0}x{le.preferredHeight:0} flex={le.flexibleWidth:0.#}x{le.flexibleHeight:0.#}) ");
  }
  sb.Append("}\n");
  foreach (UnityEngine.Transform ch in t) walk(ch, d + 1);
};
walk(root.transform, 0);
System.IO.File.WriteAllText("__OUT__", sb.ToString());
return "ok";
