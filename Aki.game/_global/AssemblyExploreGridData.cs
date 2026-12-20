using CSharpScript.Game.Common;

public class AssemblyExploreGridData : AssemblyGridData
{
	public string IconPath;

	public bool HasNew
	{
		get
		{
			if (Id == 7013)
			{
				return RouletteModel.Instance.HasAnyVehicleIsNew();
			}
			return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RouletteAssemblyItemRedDot, Id);
		}
	}

	public AssemblyExploreGridData()
	{
		IconPath = "";
	}
}
