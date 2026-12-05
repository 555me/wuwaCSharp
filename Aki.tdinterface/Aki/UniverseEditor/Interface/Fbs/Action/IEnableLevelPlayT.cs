using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableLevelPlayT
{
	public List<IEnableLevelPlayConfigT> Configs { get; set; }

	public EPlayerType TargetPlayer { get; set; }

	public byte NullMask { get; set; }

	public IEnableLevelPlayT()
	{
		Configs = null;
		TargetPlayer = EPlayerType.P1;
		NullMask = 0;
	}
}
