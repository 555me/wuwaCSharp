using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Monster.Controller;

public class PendingEcologyGroup : IPendingEcologyGroup
{
	public GroupAiComponent GroupComp { get; set; }

	public HashSet<int> RegisteredPbDataIds { get; set; } = new HashSet<int>();
}
