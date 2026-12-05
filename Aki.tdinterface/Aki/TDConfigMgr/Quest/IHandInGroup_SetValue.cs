using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IHandInGroup_SetValue
{
	public EHandInItemType HandInType;

	public List<int> ItemIds;

	public int Count;

	public int Slot;

	public IHandInItemRange? ChoiceRange;
}
