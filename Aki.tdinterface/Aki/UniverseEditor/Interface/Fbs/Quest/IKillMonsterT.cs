using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKillMonsterT
{
	public int NormalAddTime { get; set; }

	public List<IKillSingleMonsterT> SpecialTime { get; set; }

	public byte NullMask { get; set; }

	public IKillMonsterT()
	{
		NormalAddTime = 0;
		SpecialTime = null;
		NullMask = 0;
	}
}
