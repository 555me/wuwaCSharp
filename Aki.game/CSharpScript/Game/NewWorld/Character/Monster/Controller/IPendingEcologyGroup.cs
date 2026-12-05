using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Monster.Controller;

public interface IPendingEcologyGroup
{
	GroupAiComponent GroupComp { get; set; }

	HashSet<int> RegisteredPbDataIds { get; set; }
}
