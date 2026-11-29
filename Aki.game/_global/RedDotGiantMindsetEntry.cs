using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Giant;

public class RedDotGiantMindsetEntry : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<Nullable, double, double>(EEventName.OnGiantStableValueChange, OnGiantStableValueChange);
		EventSystem.Instance.Add<GiantEcoNetType, GiantEcoNetStatus, GiantEcoNetStatus>(EEventName.OnGiantEcoStatusChange, OnGiantEcoStatusChange);
		EventSystem.Instance.Add<int, int, int>(EEventName.OnGiantAccessProgressChange, OnGiantAccessProgressChange);
		EventSystem.Instance.Add<int>(EEventName.OnGetNewItem, OnGetNewItem);
		EventSystem.Instance.Add(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<Nullable, double, double>(EEventName.OnGiantStableValueChange, OnGiantStableValueChange);
		EventSystem.Instance.Remove<GiantEcoNetType, GiantEcoNetStatus, GiantEcoNetStatus>(EEventName.OnGiantEcoStatusChange, OnGiantEcoStatusChange);
		EventSystem.Instance.Remove<int, int, int>(EEventName.OnGiantAccessProgressChange, OnGiantAccessProgressChange);
		EventSystem.Instance.Remove<int>(EEventName.OnGetNewItem, OnGetNewItem);
		EventSystem.Instance.Remove(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return GiantConfig.CanEcoLevelUp((GiantEcoNetType)uId);
	}

	private void OnGiantStableValueChange(Nullable ecology, double oldVal, double newVal)
	{
		EventCheck();
	}

	private void OnGiantEcoStatusChange(GiantEcoNetType ecology, GiantEcoNetStatus oldStatus, GiantEcoNetStatus newStatus)
	{
		EventCheck();
	}

	private void OnGiantAccessProgressChange(int accessId, int curCount, int totalCount)
	{
		EventCheck();
	}

	private void OnGetNewItem(int uniqueId)
	{
		EventCheck();
	}
}
