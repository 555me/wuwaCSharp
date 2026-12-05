using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class BuffInfo
{
	public int BuffUId;

	public int SourceFighterUId;

	public int TargetFighterUId;

	public int BuffConfigId;

	public int Stack;

	public int RemainingMs;

	public int SourceItemUId;

	public void CopyFromChangeInfo(DangoBrawlFightActionBuffChangeInfo info)
	{
		BuffUId = info.BuffUId;
		SourceFighterUId = info.SourceFighterUId;
		TargetFighterUId = info.TargetFighterUId;
		BuffConfigId = info.BuffConfigId;
		Stack = info.Stack;
		RemainingMs = info.RemainingMs;
		SourceItemUId = info.SourceItemUId;
	}
}
