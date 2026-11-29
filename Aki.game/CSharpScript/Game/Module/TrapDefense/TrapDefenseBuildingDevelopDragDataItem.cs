using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopDragDataItem : CommonDragLogicDataItem<TrapDefenseBuildingDevelopItemData>
{
	private float ClickTime = -1f;

	public override bool CheckIfCanDrag()
	{
		return TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckIfCanDrag();
	}

	public override bool CheckIfCurrentDragIndex(int index)
	{
		return TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckIfCurrentDragIndex(index);
	}

	public override void SetCurrentDragIndex(int index)
	{
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetCurrentDragIndex(index);
	}

	public override void ClearCurrentDragIndex()
	{
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.ClearCurrentDragIndex();
	}

	public override float GetClickTime()
	{
		if (ClickTime == -1f)
		{
			ClickTime = TrapDefenseConfig.Instance.GetDragItemClickTime();
		}
		return ClickTime;
	}
}
