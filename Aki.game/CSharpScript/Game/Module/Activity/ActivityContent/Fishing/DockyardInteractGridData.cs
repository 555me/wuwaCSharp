namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractGridData
{
	private int TargetIdInternal;

	public bool IsFinish;

	protected readonly IPanelPos PosData;

	public int TargetId => TargetIdInternal;

	public DockyardInteractGridData(IPanelPos posData)
	{
		PosData = posData;
		TargetIdInternal = -1;
		IsFinish = false;
	}

	public void SetTargetId(int id)
	{
		TargetIdInternal = id;
	}
}
