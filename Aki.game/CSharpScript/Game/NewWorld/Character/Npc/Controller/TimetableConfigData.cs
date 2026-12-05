using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.NewWorld.Character.Npc.Controller;

public class TimetableConfigData
{
	public string BehaviorTreePath = "";

	public ICommonBtOverride? CommonBtOverride;

	public int StartTime;

	public int SplineId;
}
