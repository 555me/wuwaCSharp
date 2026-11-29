using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffActivityData : ActivityBaseData
{
	private const int SHERIFF_UNLOCK_RED_DOT_CACHE_KEY = 100;

	private const int SHERIFF_TERMINAL_FIRST_OPEN_RED_DOT_CACHE_KEY = 101;

	protected override void OnInit(ActivityData data)
	{
	}

	protected override void PhraseEx(ActivityData data)
	{
		if (GetIfFirstOpen() && ActivityModel.Instance.GetActivityCacheData(Id, 0, 101, 0, 0) == 0)
		{
			ActivityModel.Instance.SaveActivityData(Id, 101, 0, 0, 1);
		}
	}

	public override ERedDotName? GetExternalButtonRedPointName()
	{
		return ERedDotName.CommonActivityPage;
	}

	public override int GetExternalButtonRedPointId()
	{
		return Id;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (SheriffModel.Instance.CheckShopRedDot())
		{
			return true;
		}
		return IsUnlockRedDotActive();
	}

	public bool GetTerminalRedPointShowState()
	{
		if (!CheckIfInShowTime())
		{
			return false;
		}
		if (IsHiddenByConfig())
		{
			return false;
		}
		if (IsTerminalFirstOpenRedDotActive())
		{
			return true;
		}
		return GetExDataRedPointShowState();
	}

	public bool IsTerminalFirstOpenRedDotActive()
	{
		if (!IsUnLock())
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 101, 0, 0) == 1;
	}

	public bool IsUnlockRedDotActive()
	{
		if (!IsUnLock())
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, 0, 0) == 0;
	}

	public void ReadTerminalFirstOpenRedDot()
	{
		if (MarkTerminalFirstOpenRedDotRead())
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void ReadRedDot()
	{
		if (IsUnLock())
		{
			ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
			MarkTerminalFirstOpenRedDotRead();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	private bool MarkTerminalFirstOpenRedDotRead()
	{
		if (!IsTerminalFirstOpenRedDotActive())
		{
			return false;
		}
		ActivityModel.Instance.SaveActivityData(Id, 101, 0, 0, 2);
		return true;
	}
}
