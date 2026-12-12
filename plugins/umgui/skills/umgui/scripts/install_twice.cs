// Runs an installer twice: the first report lists what it changed, the second must read "nothing left to do".
// Replace __INSTALLER__ with the class (e.g. <Game>.EditorTools.SaveSlotsInstaller) and __OUT__, then run with:
//   unity command eval_file --file <absolute path of this copy>
// Leave Play mode first (ask the owner): installers refuse to run in it.
string first = __INSTALLER__.Install();
string second = __INSTALLER__.Install();
System.IO.File.WriteAllText("__OUT__", "FIRST:\n  " + first + "\nSECOND:\n  " + second);
return "ok";
