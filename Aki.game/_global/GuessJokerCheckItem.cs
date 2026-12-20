using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerCheckItem : UiPanelBase
{
	private ULTweener? CurrentTweener;

	private TimerHandle? StayTimerHandle;

	private bool IsMoving;

	private Action? MoveCompleteCallback;

	protected FLTweenFloatSetterDynamic? Delegate;

	private FVector2D StartPosition = new FVector2D();

	private FVector2D TargetPosition = new FVector2D();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	protected override void OnBeforeShow()
	{
		SetUiActive(visibility: false);
	}

	protected override void OnStart()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(UpdateMoveProgress));
	}

	protected override void OnBeforeDestroy()
	{
		StopMove();
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(UpdateMoveProgress));
			Delegate = null;
		}
	}

	public void ShowAndMoveToCards(List<GuessJokerCardItem> cardItemList, Action? onComplete = null)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (cardItemList.Count == 0)
		{
			onComplete?.Invoke();
			return;
		}
		StopMove();
		ClearStayTimer();
		GuessJokerCardItem guessJokerCardItem = cardItemList[0];
		if (guessJokerCardItem == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)79, "第一张卡牌不存在", default(ReadOnlySpan<(string, object)>));
			onComplete?.Invoke();
			return;
		}
		FVector2D currentPosition = guessJokerCardItem.GetCurrentPosition();
		Vector2D val = new Vector2D((double)currentPosition.X, (double)(currentPosition.Y + 200f));
		RootItem.SetAnchorOffset(val.ToUeVector2D(false));
		SetUiActive(visibility: true);
		if (cardItemList.Count == 1)
		{
			StayAndComplete(cardItemList[0], onComplete);
			return;
		}
		StayAndMoveToNext(cardItemList, 1, () =>
		{
			onComplete?.Invoke();
		});
	}

	private void StayAndMoveToNext(List<GuessJokerCardItem> cardItemList, int currentIndex, Action? onComplete = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		ClearStayTimer();
		StayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			MoveToNextCard(cardItemList, currentIndex, onComplete);
		}), (float)GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCheckItemStayTime.ToString()), (Stat)null, (string)null, true, 1f);
	}

	private void MoveToNextCard(List<GuessJokerCardItem> cardItemList, int currentIndex, Action? onComplete = null)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		if (currentIndex >= cardItemList.Count)
		{
			StayAndComplete(cardItemList[cardItemList.Count - 1], onComplete);
			return;
		}
		GuessJokerCardItem guessJokerCardItem = cardItemList[currentIndex];
		if (guessJokerCardItem == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)79, $"卡牌索引{currentIndex}不存在", default(ReadOnlySpan<(string, object)>));
			StayAndComplete(cardItemList[cardItemList.Count - 1], onComplete);
		}
		else
		{
			FVector2D currentPosition = guessJokerCardItem.GetCurrentPosition();
			Vector2D targetPosition = new Vector2D((double)currentPosition.X, (double)(currentPosition.Y + 200f));
			SmoothMoveTo(targetPosition, () =>
			{
				StayAndMoveToNext(cardItemList, currentIndex + 1, onComplete);
			}, GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCheckItemMoveTime.ToString()));
		}
	}

	private void SmoothMoveTo(Vector2D targetPosition, Action? onComplete = null, float duration = 0f)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (duration == 0f)
		{
			duration = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCheckItemMoveTime.ToString());
		}
		if (IsMoving)
		{
			StopMove();
		}
		MoveCompleteCallback = onComplete;
		IsMoving = true;
		FVector2D currentPosition = GetCurrentPosition();
		FVector2D val = targetPosition.ToUeVector2D(false);
		if (Math.Abs(currentPosition.X - val.X) < 0.01f && Math.Abs(currentPosition.Y - val.Y) < 0.01f)
		{
			OnMoveComplete();
			return;
		}
		StartPosition.X = currentPosition.X;
		StartPosition.Y = currentPosition.Y;
		TargetPosition.X = val.X;
		TargetPosition.Y = val.Y;
		CurrentTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, 0f, 1f, duration / 1000f, 0f, (LTweenEase)6);
		if (CurrentTweener != null)
		{
			CurrentTweener.OnCompleteCallBack.Bind((Action)OnMoveComplete);
		}
	}

	private void UpdateMoveProgress(float progress)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			float num = StartPosition.X + (TargetPosition.X - StartPosition.X) * progress;
			float num2 = StartPosition.Y + (TargetPosition.Y - StartPosition.Y) * progress;
			RootItem.SetAnchorOffset(new FVector2D(num, num2));
		}
	}

	private void StayAndComplete(GuessJokerCardItem cardItem, Action? onComplete = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		ClearStayTimer();
		FVector2D currentPosition = cardItem.GetCurrentPosition();
		Vector2D targetPos = new Vector2D((double)currentPosition.X, (double)currentPosition.Y);
		StayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SmoothMoveTo(targetPos, () =>
			{
				onComplete?.Invoke();
				cardItem.SetCheckCardItem(isCheck: true);
				HideItem();
			});
		}), (float)GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCheckItemStayTime.ToString()), (Stat)null, (string)null, true, 1f);
	}

	private void OnMoveComplete()
	{
		IsMoving = false;
		MoveCompleteCallback?.Invoke();
	}

	public void StopMove()
	{
		if (CurrentTweener != null)
		{
			CurrentTweener.Kill(false);
			((FScriptDelegate)CurrentTweener.OnCompleteCallBack).Unbind();
			CurrentTweener = null;
		}
		IsMoving = false;
		MoveCompleteCallback = null;
	}

	private FVector2D GetCurrentPosition()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			return RootItem.GetAnchorOffset();
		}
		return new FVector2D(0f, 0f);
	}

	public void HideItem()
	{
		StopMove();
		ClearStayTimer();
		SetUiActive(visibility: false);
	}

	private void ClearStayTimer()
	{
		if (StayTimerHandle != null)
		{
			if (TimerSystem.Instance.Has(StayTimerHandle))
			{
				TimerSystem.Instance.Remove(StayTimerHandle);
			}
			StayTimerHandle = null;
		}
	}

	public GuessJokerCheckItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
