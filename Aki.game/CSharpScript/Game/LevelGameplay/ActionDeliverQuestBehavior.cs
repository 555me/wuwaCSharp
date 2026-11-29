using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionDeliverQuestBehavior : ActionParams
{
	public List<IHandInItem>? Items;

	public string DescText = "";

	public int EntityId;

	public bool? RepeatItems;
}
