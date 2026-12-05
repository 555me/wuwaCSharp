using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBattleTagT
{
	public ESetBattleStateType Type { get; set; }

	public List<ISetEntityTagT> SetTags { get; set; }

	public ISetBattleTagT()
	{
		Type = ESetBattleStateType.SetBattleTag;
		SetTags = null;
	}
}
