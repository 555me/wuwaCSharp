using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionHasItem : ActivityConditionProgressBase
{
	private int ItemId;

	private int TargetCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		ItemId = p.GetInt("ItemId");
		TargetCount = p.GetInt("Count", 1);
		return true;
	}

	public override int GetCurrent()
	{
		return SolarSchoolGamePlayModel.Instance.InventoryData.GetItemCount(ItemId);
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
	}

	protected override void OnClear()
	{
		ItemId = 0;
		TargetCount = 0;
	}

	private void OnItemChanged(int itemId)
	{
		if (itemId == ItemId)
		{
			FinishExecute();
		}
	}
}
