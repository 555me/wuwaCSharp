using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionItemCountRange : ActivityConditionBase
{
	private int ItemId;

	private int MinCount;

	private int MaxCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		ItemId = p.GetInt("ItemId");
		MinCount = p.GetInt("Min");
		MaxCount = p.GetInt("Max", int.MaxValue);
		return true;
	}

	protected override bool OnCheck()
	{
		int itemCount = SolarSchoolGamePlayModel.Instance.InventoryData.GetItemCount(ItemId);
		if (itemCount >= MinCount)
		{
			return itemCount <= MaxCount;
		}
		return false;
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
		MinCount = 0;
		MaxCount = 0;
	}

	private void OnItemChanged(int itemId)
	{
		if (itemId == ItemId)
		{
			FinishExecute();
		}
	}
}
