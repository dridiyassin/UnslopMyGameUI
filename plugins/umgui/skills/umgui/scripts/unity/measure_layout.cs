// Lays out a window of __PREFAB__ with the prefab switched on (a loaded inactive root lays nothing out, every size
// reads 0) and lists, for the window and each child, its preferred height and the size it got. Use it when a window
// grows, shrinks or leaves an empty strip. Replace __PREFAB__, __WINDOW__ (the window's path under the root, e.g.
// "Window") and __OUT__, then run with: unity command eval_file --file <absolute path of this copy>
var root = UnityEditor.PrefabUtility.LoadPrefabContents("__PREFAB__");
var sb = new System.Text.StringBuilder();
try {
  root.SetActive(true);
  var window = (UnityEngine.RectTransform)root.transform.Find("__WINDOW__");
  UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(window);
  sb.AppendLine("window preferred " + UnityEngine.UI.LayoutUtility.GetPreferredHeight(window) + " got " + window.rect.height + " x " + window.rect.width);
  // A ContentSizeFitter asks every layout element on the window (its parchment Image included); LayoutHeightFitter
  // asks the layout group alone. When the two differ, a ContentSizeFitter sizes the window wrong.
  var group = window.GetComponent<UnityEngine.UI.LayoutGroup>();
  if (group != null) sb.AppendLine("layout group wants " + group.preferredHeight);
  foreach (UnityEngine.RectTransform c in window) {
    var le = c.GetComponent<UnityEngine.UI.LayoutElement>();
    sb.AppendLine("  " + c.name + (c.gameObject.activeSelf ? "" : " (off)") + (le != null && le.ignoreLayout ? " (ignores layout)" : "") +
      " preferred " + UnityEngine.UI.LayoutUtility.GetPreferredHeight(c) + " min " + UnityEngine.UI.LayoutUtility.GetMinHeight(c) +
      " flexible " + UnityEngine.UI.LayoutUtility.GetFlexibleHeight(c) + " got " + c.rect.height + " x " + c.rect.width);
  }
} finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
System.IO.File.WriteAllText("__OUT__", sb.ToString());
return "ok";
