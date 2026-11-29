namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class AreaLayoutItemData
{
	public bool IsTitle;

	public RoadBookAreaData? AreaData;

	public ActivityTaskData? TaskData;

	public float? ExtraHeight;

	public AreaLayoutItemData(bool isTitle, RoadBookAreaData? areaData = null, ActivityTaskData? taskData = null)
	{
		IsTitle = isTitle;
		AreaData = areaData;
		TaskData = taskData;
	}
}
