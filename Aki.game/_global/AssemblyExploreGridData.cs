using CSharpScript.Game.Common;

public class AssemblyExploreGridData : AssemblyGridData
{
	public string IconPath;

	public bool HasNew => NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RouletteAssemblyItemRedDot, Id);

	public AssemblyExploreGridData()
	{
		IconPath = "";
	}
}
