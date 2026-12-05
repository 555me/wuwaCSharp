using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

public class SetSubLevelVisibleParams
{
	public required ClientPreEnableSubLevels ActionParams;

	public required GeneralContext Context;

	public int ActionId;

	public int GroupId;

	public required Action<bool> FinishCallback;
}
