using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlterMarksView : BattleChildView
{
	private AlertMarkPresentationCoordinator? PresentationCoordinator;

	private bool IsCountdown;

	private long EndTimeStamp;

	private double CountdownTime;

	private double CurTimeStamp;

	private AlterTime? TimeItem;

	private bool HudVisible;

	public override void Initialize(object? param = null)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		SetActive(visibility: false);
		PresentationCoordinator = new AlertMarkPresentationCoordinator(RootItem, RefreshActiveState);
		PresentationCoordinator.Initialize();
		EventSystem.Instance.Add<bool, long>(EEventName.OnSneakFoundChange, OnFoundStateChange);
		EventSystem.Instance.Add(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Add(EEventName.SneakEnd, (Action)OnSneakEnd);
		TimeItem = new AlterTime();
		UniTaskExtensions.Forget(TimeItem.CreateByResourceIdAsync("UiItem_Sneakshijian", RootItem));
		RefreshActiveState();
	}

	public override void Reset()
	{
		EventSystem.Instance.Remove(EEventName.OnSneakFoundChange, (Delegate)new Action<bool, long>(OnFoundStateChange));
		EventSystem.Instance.Remove(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Remove(EEventName.SneakEnd, (Action)OnSneakEnd);
		if (EventSystem.Instance.Has(EEventName.OnChildQuestNodeFinish, OnFinish))
		{
			EventSystem.Instance.Remove(EEventName.OnChildQuestNodeFinish, (Action)OnFinish);
		}
		PresentationCoordinator?.Reset();
		PresentationCoordinator = null;
		TimeItem?.Destroy();
		TimeItem = null;
		ResetCountdown();
		base.Reset();
	}

	public void Update(float delta)
	{
		PresentationCoordinator?.Tick();
		UpdateCountdown();
	}

	public void OnBattleHudVisibleChanged(bool visible)
	{
		HudVisible = visible;
		PresentationCoordinator?.SetHudVisible(visible);
		RefreshActiveState();
	}

	private void UpdateCountdown()
	{
		if (IsCountdown)
		{
			CurTimeStamp = TimeUtil.Instance.GetServerTimeStamp() / (double)TimeUtil.Instance.InverseMillisecond;
			CountdownTime = ((double)EndTimeStamp - CurTimeStamp) * (double)TimeUtil.Instance.InverseMillisecond;
			if (CountdownTime < 0.0)
			{
				HideCountdown();
			}
			else
			{
				TimeItem?.SetCountdownText(CountdownTime);
			}
		}
	}

	private void HideCountdown()
	{
		if (IsCountdown)
		{
			IsCountdown = false;
			TimeItem?.SetVisible(visible: false);
			RefreshActiveState();
		}
	}

	private void ResetCountdown()
	{
		IsCountdown = false;
		EndTimeStamp = 0L;
		CountdownTime = 0.0;
		CurTimeStamp = 0.0;
	}

	private bool ShouldShowScreenPresentation()
	{
		if (!SneakController.Instance.IsSneaking && !IsCountdown)
		{
			return PresentationCoordinator?.HasScreenMarks() ?? false;
		}
		return true;
	}

	private void OnFoundStateChange(bool isFound, long endTimeStamp)
	{
		if (isFound)
		{
			AlertMarkModel.Instance.RemoveAllByType(EAlertnessType.Sneak);
			IsCountdown = true;
			EndTimeStamp = endTimeStamp;
			if (!EventSystem.Instance.Has(EEventName.OnChildQuestNodeFinish, OnFinish))
			{
				EventSystem.Instance.Add(EEventName.OnChildQuestNodeFinish, (Action)OnFinish);
			}
		}
		else
		{
			IsCountdown = false;
		}
		TimeItem?.SetVisible(IsCountdown);
		RefreshActiveState();
	}

	private void OnFinish()
	{
		HideCountdown();
	}

	private void RefreshActiveState()
	{
		SetActive(HudVisible && ShouldShowScreenPresentation());
	}

	private void OnSneakStart()
	{
		RefreshActiveState();
	}

	private void OnSneakEnd()
	{
		RefreshActiveState();
	}
}
