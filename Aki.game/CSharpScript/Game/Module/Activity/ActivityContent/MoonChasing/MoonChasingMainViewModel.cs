namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public class MoonChasingMainViewModel
{
	public EMoonChasingSkipDefine SkipTarget;

	public bool BuildingBackToBusiness;

	public int RefreshBuildingId;

	public bool IsInBuildingModule;

	public EMoonChasingTaskType TaskType = EMoonChasingTaskType.MainLine;

	public bool IsLastTask;
}
