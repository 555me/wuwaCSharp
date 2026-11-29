using System.Collections.Generic;
using Aki.Protocol;

public class VisionEquipGroupData
{
	private int Index;

	private string Name;

	private List<int> IncIdList;

	public VisionEquipGroupData()
	{
		Name = "";
		IncIdList = new List<int>();
	}

	public int GetIndex()
	{
		return Index;
	}

	public string GetName()
	{
		return Name;
	}

	public int[] GetVisionUniqueIdList()
	{
		return IncIdList.ToArray();
	}

	public void Phrase(int index, PhantomEquipGroupInfo data)
	{
		Index = index;
		Name = data.Name;
		IncIdList = ((data.IncId != null) ? new List<int>((IEnumerable<int>)data.IncId) : new List<int>());
	}
}
