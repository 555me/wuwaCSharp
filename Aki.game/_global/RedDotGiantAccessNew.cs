using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Giant;

public class RedDotGiantAccessNew : RedDotBase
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GiantEcoNetType eco = (GiantEcoNetType)uId;
		if (GiantConfig.HasNewAccessForEco(eco))
		{
			return !GiantConfig.CanEcoLevelUp(eco);
		}
		return false;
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
