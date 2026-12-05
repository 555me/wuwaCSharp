public class AssemblyGridData
{
	public int Id;

	public int Index;

	public ERouletteGridType GridType;

	public string Name;

	public EAssemblyGridState State;

	public int SortId;

	public int RelativeIndex;

	public AssemblyGridData()
	{
		Id = 0;
		Index = -1;
		GridType = ERouletteGridType.Explore;
		Name = "";
		State = EAssemblyGridState.UnEquip;
		SortId = 0;
		RelativeIndex = 0;
	}
}
