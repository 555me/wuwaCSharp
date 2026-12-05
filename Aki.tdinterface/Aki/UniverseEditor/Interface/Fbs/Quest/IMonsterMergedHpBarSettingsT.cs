using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMonsterMergedHpBarSettingsT
{
	public List<long> DisplayBuffIds { get; set; }

	public byte NullMask { get; set; }

	public IMonsterMergedHpBarSettingsT()
	{
		DisplayBuffIds = null;
		NullMask = 0;
	}
}
