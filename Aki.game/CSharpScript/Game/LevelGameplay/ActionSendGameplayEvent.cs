using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionSendGameplayEvent : ActionParams
{
	public Nullable Tag;

	public bool Both;
}
