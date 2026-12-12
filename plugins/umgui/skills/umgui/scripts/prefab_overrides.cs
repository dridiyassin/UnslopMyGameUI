// Lists the UI prefabs that nest __PREFAB__ and the overrides they keep inside it (transform position, rotation and
// scale left out). An override on a child you restyle masks your in-place edit in that menu. Replace __GAME__ (the game's folder under Assets), __PREFAB__ and
// __OUT__, then run with: unity command eval_file --file <absolute path of this copy>
// Scenes are not searched: grep the prefab's GUID (from its .meta) in Assets/<Game>/LEVELS/*.unity if a scene may
// hold an instance of it directly.
var target = "__PREFAB__";
var sb = new System.Text.StringBuilder();
foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/__GAME__/UI/Prefabs" })) {
  var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
  if (path == target) continue;
  var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
  try {
    foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>(true)) {
      if (!UnityEditor.PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)) continue;
      var source = UnityEditor.PrefabUtility.GetCorrespondingObjectFromOriginalSource(t.gameObject);
      if (source == null || UnityEditor.AssetDatabase.GetAssetPath(source) != target) continue;
      sb.AppendLine(path + " nests it at " + t.name);
      var mods = UnityEditor.PrefabUtility.GetPropertyModifications(t.gameObject);
      // The nested root's own name and RectTransform are always overridden: only what is inside it matters.
      var sourceRoot = (UnityEngine.GameObject)source;
      if (mods != null) foreach (var m in mods) {
        if (m.target == sourceRoot || m.target == sourceRoot.transform) continue;
        if (m.propertyPath.StartsWith("m_LocalPosition") || m.propertyPath.StartsWith("m_LocalRotation") || m.propertyPath.StartsWith("m_LocalScale")) continue;
        sb.AppendLine("  " + (m.target ? m.target.name + ":" + m.target.GetType().Name : "null") + " " + m.propertyPath + " = " + m.value);
      }
      foreach (var a in UnityEditor.PrefabUtility.GetAddedGameObjects(t.gameObject)) sb.AppendLine("  added object " + a.instanceGameObject.name);
      foreach (var a in UnityEditor.PrefabUtility.GetAddedComponents(t.gameObject)) sb.AppendLine("  added " + a.instanceComponent.GetType().Name + " on " + a.instanceComponent.name);
    }
  } finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
}
System.IO.File.WriteAllText("__OUT__", sb.Length > 0 ? sb.ToString() : "no UI prefab nests " + target);
return "ok";
