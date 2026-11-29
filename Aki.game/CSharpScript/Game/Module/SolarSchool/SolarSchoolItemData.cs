namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolItemData
{
	public int ItemId { get; }

	public int Count { get; private set; }

	public SolarSchoolItemData(int itemId, int count)
	{
		ItemId = itemId;
		Count = count;
	}

	internal void SetCount(int count)
	{
		Count = count;
	}
}
