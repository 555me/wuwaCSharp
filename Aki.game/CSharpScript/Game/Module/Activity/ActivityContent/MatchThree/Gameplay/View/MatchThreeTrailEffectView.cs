using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeTrailEffectView : UiPanelBase
{
	private readonly Vector2D TempLocation = Vector2D.Create();

	private readonly Vector2D TempFrom = Vector2D.Create();

	private ULTweener? Tweener;

	private AutoResetUniTaskCompletionSource? Tcs;

	private FLTweenVector2SetterDynamic? MoveSetter;

	private FLTweenFloatSetterDynamic? ProgressSetter;

	private Action? CompleteAction;

	private UCurveFloat? CurveX;

	private UCurveFloat? CurveY;

	private float FromX;

	private float FromY;

	private float ToX;

	private float ToY;

	private float BoardOriginX;

	private float BoardOriginY;

	private float CellStepX;

	private float CellStepY;

	public void SetCurves(UCurveFloat? curveX, UCurveFloat? curveY)
	{
		CurveX = curveX;
		CurveY = curveY;
	}

	public void BindBoard(float originX, float originY, float stepX, float stepY)
	{
		BoardOriginX = originX;
		BoardOriginY = originY;
		CellStepX = stepX;
		CellStepY = stepY;
	}

	public void ResetForReuse(GridPosition origin)
	{
		KillTween();
		MoveToAbs(BoardOriginX + (float)origin.Col * CellStepX, BoardOriginY - (float)origin.Row * CellStepY);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	public void ResetForReuseAt(UUIItem from)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		KillTween();
		FVector lGUISpaceCenterAbsolutePosition = from.GetLGUISpaceCenterAbsolutePosition();
		MoveToAbs(lGUISpaceCenterAbsolutePosition.X, lGUISpaceCenterAbsolutePosition.Y);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	public void RecycleToPool()
	{
		KillTween();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}

	public UniTask FlyToAsync(GridPosition target, int extraMs = 0)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return FlyToAbsAsync(BoardOriginX + (float)target.Col * CellStepX, BoardOriginY - (float)target.Row * CellStepY, extraMs);
	}

	public UniTask FlyToAsync(UUIItem target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		FVector lGUISpaceCenterAbsolutePosition = target.GetLGUISpaceCenterAbsolutePosition();
		return FlyToAbsAsync(lGUISpaceCenterAbsolutePosition.X, lGUISpaceCenterAbsolutePosition.Y);
	}

	private UniTask FlyToAbsAsync(float centerAbsX, float centerAbsY, int extraMs = 0)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		KillTween();
		if (RootItem == null)
		{
			return UniTask.CompletedTask;
		}
		AbsToOffset(centerAbsX, centerAbsY, out var offsetX, out var offsetY);
		return FlyToOffsetAsync(RootItem.GetAnchorOffsetX(), RootItem.GetAnchorOffsetY(), offsetX, offsetY, extraMs);
	}

	private UniTask FlyToOffsetAsync(float fromX, float fromY, float toX, float toY, int extraMs)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		int num = FlyMs(fromX, fromY, toX, toY) + extraMs;
		if (num <= 0)
		{
			SetLocalOffset(toX, toY);
			return UniTask.CompletedTask;
		}
		Tweener = ((CurveX != null && CurveY != null) ? StartCurveTween(fromX, fromY, toX, toY, num) : StartLineTween(fromX, fromY, toX, toY, num));
		if (Tweener == null)
		{
			SetLocalOffset(toX, toY);
			return UniTask.CompletedTask;
		}
		Tcs = AutoResetUniTaskCompletionSource.Create();
		Tweener.OnCompleteCallBack.Bind((Action)OnTweenComplete);
		return Tcs.Task;
	}

	private ULTweener? StartLineTween(float fromX, float fromY, float toX, float toY, int durationMs)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (MoveSetter == null)
		{
			MoveSetter = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenLocation));
		}
		TempFrom.Set((double)fromX, (double)fromY);
		TempLocation.Set((double)toX, (double)toY);
		return ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, MoveSetter, TempFrom.ToUeVector2D(true), TempLocation.ToUeVector2D(true), (float)durationMs / 1000f, 0f, (LTweenEase)1);
	}

	private ULTweener? StartCurveTween(float fromX, float fromY, float toX, float toY, int durationMs)
	{
		FromX = fromX;
		FromY = fromY;
		ToX = toX;
		ToY = toY;
		if (ProgressSetter == null)
		{
			ProgressSetter = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnTweenProgress));
		}
		return ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, ProgressSetter, 0f, 1f, (float)durationMs / 1000f, 0f, (LTweenEase)0);
	}

	private void MoveToAbs(float centerAbsX, float centerAbsY)
	{
		if (RootItem != null)
		{
			AbsToOffset(centerAbsX, centerAbsY, out var offsetX, out var offsetY);
			SetLocalOffset(offsetX, offsetY);
		}
	}

	private void AbsToOffset(float centerAbsX, float centerAbsY, out float offsetX, out float offsetY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FVector relativeLocation = ((USceneComponent)RootItem).RelativeLocation;
		float num = 0f;
		float num2 = 0f;
		UUIItem parentAsUIItem = RootItem.GetParentAsUIItem();
		if (parentAsUIItem != null)
		{
			FVector lGUISpaceAbsolutePosition = parentAsUIItem.GetLGUISpaceAbsolutePosition();
			num = lGUISpaceAbsolutePosition.X;
			num2 = lGUISpaceAbsolutePosition.Y;
		}
		FVector2D pivot = RootItem.GetPivot();
		offsetX = centerAbsX - (0.5f - pivot.X) * RootItem.GetWidth() - num - (relativeLocation.X - RootItem.GetAnchorOffsetX());
		offsetY = centerAbsY - (0.5f - pivot.Y) * RootItem.GetHeight() - num2 - (relativeLocation.Y - RootItem.GetAnchorOffsetY());
	}

	private void SetLocalOffset(float x, float y)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		TempLocation.Set((double)x, (double)y);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(TempLocation.ToUeVector2D(true));
		}
	}

	private static int FlyMs(float fromX, float fromY, float toX, float toY)
	{
		return (int)((Math.Abs(toX - fromX) + Math.Abs(toY - fromY)) / 2500f * 1000f);
	}

	private void OnTweenLocation(FVector2D value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(value);
		}
	}

	private void OnTweenProgress(float t)
	{
		SetLocalOffset(FromX + (ToX - FromX) * CurveX.GetFloatValue(t), FromY + (ToY - FromY) * CurveY.GetFloatValue(t));
	}

	private void OnTweenComplete()
	{
		Tweener = null;
		AutoResetUniTaskCompletionSource? tcs = Tcs;
		Tcs = null;
		if (tcs != null)
		{
			tcs.TrySetResult();
		}
	}

	private void KillTween()
	{
		ULTweener? tweener = Tweener;
		if (tweener != null && ((UnrealObject)tweener).IsValid())
		{
			Tweener.Kill(false);
		}
		Tweener = null;
		AutoResetUniTaskCompletionSource? tcs = Tcs;
		Tcs = null;
		if (tcs != null)
		{
			tcs.TrySetResult();
		}
	}

	protected override void OnBeforeDestroy()
	{
		KillTween();
		FLTweenVector2SetterDynamic? moveSetter = MoveSetter;
		if (moveSetter != null && ((FScriptDelegate)moveSetter).IsBound())
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenLocation));
		}
		MoveSetter = null;
		FLTweenFloatSetterDynamic? progressSetter = ProgressSetter;
		if (progressSetter != null && ((FScriptDelegate)progressSetter).IsBound())
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnTweenProgress));
		}
		ProgressSetter = null;
	}
}
