using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.RoleDevelopWorldDropEnoughTips;

public class RoleDevelopWorldDropEnoughTipsController : IStaticVariableResetter
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TTimerAction _003C0_003E__OnWaitTick;
	}

	private const float WAIT_INTERVAL_MS = 500f;

	private static TimerHandle? WaitTimerHandle;

	static RoleDevelopWorldDropEnoughTipsController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		WaitTimerHandle = null;
	}

	public static void ResetStaticDefaultValue()
	{
		WaitTimerHandle = null;
	}

	public static void TryShow(int itemId, int displayItemId)
	{
		if (RoleDevelopModel.Instance.EnqueueWorldDropTip(itemId, displayItemId))
		{
			TryOpenView();
		}
	}

	private static void TryOpenView()
	{
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		if (!instance.IsWorldDropTipShowing && instance.HasPendingWorldDropTip())
		{
			if (!CanOpenNow())
			{
				StartWaitTimer();
			}
			else if (instance.AdvanceWorldDropTipToNext())
			{
				UiManager.Instance.OpenView(EUiViewName.RoleDevelopWorldDropEnoughTips);
			}
		}
	}

	private static bool CanOpenNow()
	{
		ItemModel instance = ItemModel.Instance;
		if (instance.IsWaitItemListEmpty() && instance.IsWaitPhantomListEmpty() && instance.IsWaitVillageInfrTreeListEmpty() && !UiManager.Instance.IsViewOpen(EUiViewName.NewItemTipsView) && !UiManager.Instance.IsViewOpen(EUiViewName.PhantomTipsView))
		{
			return !UiManager.Instance.IsViewOpen(EUiViewName.VillageInfrNewTipsView);
		}
		return false;
	}

	private static void StartWaitTimer()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (WaitTimerHandle == null)
		{
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val = _003C_003EO._003C0_003E__OnWaitTick;
			if (val == null)
			{
				TTimerAction val2 = OnWaitTick;
				_003C_003EO._003C0_003E__OnWaitTick = val2;
				val = val2;
			}
			WaitTimerHandle = instance.Forever(val, 500f, 1f, (Stat)null, "RoleDevelopWorldDropEnoughTips.WaitNewItemTips", true);
		}
	}

	private static void StopWaitTimer()
	{
		TimerHandle waitTimerHandle = WaitTimerHandle;
		if (waitTimerHandle != null)
		{
			WaitTimerHandle = null;
			waitTimerHandle.Remove();
		}
	}

	private static void OnWaitTick(float delta)
	{
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		if (instance == null || !instance.HasPendingWorldDropTip())
		{
			StopWaitTimer();
		}
		else if (CanOpenNow())
		{
			StopWaitTimer();
			TryOpenView();
		}
	}

	public static int? GetCurrentDisplayItemId()
	{
		return RoleDevelopModel.Instance.GetWorldDropTipCurrentEntry()?.DisplayItemId;
	}

	public static void TryShowNext()
	{
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		if (instance != null)
		{
			instance.IsWorldDropTipShowing = false;
		}
		TryOpenView();
	}
}
