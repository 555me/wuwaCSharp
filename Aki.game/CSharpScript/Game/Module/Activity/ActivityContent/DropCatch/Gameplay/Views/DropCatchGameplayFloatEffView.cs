using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayFloatEffView : DropCatchGameplayPoolPanelBase
{
	private static readonly float TWEENTIME = 1.2f;

	private ULTweener? PosTweener;

	private FLTweenVector2SetterDynamic? PosDelegate;

	private readonly Vector2D StartPos = Vector2D.Create();

	private readonly Vector2D EndPos = Vector2D.Create();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIArtText))
		};
	}

	protected override void OnStart()
	{
		PosDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnPosTweenUpdate));
	}

	protected override void OnBeforeShow()
	{
		IDropCatchGameplayFloatEffViewParams dropCatchGameplayFloatEffViewParams = OpenParam as IDropCatchGameplayFloatEffViewParams;
		InitPos(dropCatchGameplayFloatEffViewParams.Pos);
		if (!StringUtils.IsEmpty(dropCatchGameplayFloatEffViewParams.Icon))
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			TrySetSpriteByPath(dropCatchGameplayFloatEffViewParams.Icon, GetSprite(0), setSize: true);
		}
		else
		{
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		if (dropCatchGameplayFloatEffViewParams.Score.HasValue)
		{
			if (dropCatchGameplayFloatEffViewParams.IsOrangeScore)
			{
				UUIItem? item3 = GetItem(3);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				UUIItem? item4 = GetItem(4);
				if (item4 != null)
				{
					item4.SetUIActive(true);
				}
				UUIArtText? artText = GetArtText(5);
				if (artText != null)
				{
					artText.SetText(dropCatchGameplayFloatEffViewParams.Score.Value.ToString());
				}
			}
			else
			{
				UUIItem? item5 = GetItem(3);
				if (item5 != null)
				{
					item5.SetUIActive(true);
				}
				UUIItem? item6 = GetItem(4);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				UUIArtText? artText2 = GetArtText(1);
				if (artText2 != null)
				{
					artText2.SetText(dropCatchGameplayFloatEffViewParams.Score.Value.ToString());
				}
			}
			AudioSystem.Instance.PostEvent("play_ui_goldcatch_efx_buff_time");
		}
		else
		{
			UUIItem? item7 = GetItem(3);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			UUIItem? item8 = GetItem(4);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
		}
	}

	private void OnPosTweenUpdate(FVector2D targetPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAnchorOffset(targetPos);
	}

	protected void InitPos(Vector2D pos)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		StartPos.Set(pos.X, pos.Y);
		EndPos.Set(pos.X, pos.Y + 100.0);
		GetRootItem().SetAnchorOffset(pos.ToUeVector2D(false));
	}

	protected override void OnAfterShow()
	{
		PlayPosTween(StartPos, EndPos, TWEENTIME, (LTweenEase)5);
		PlayAlphaTween();
	}

	private void PlayPosTween(Vector2D startPos, Vector2D endPos, float tweenTime, LTweenEase tweenEase)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		KillPosTweener();
		PosTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, PosDelegate, startPos.ToUeVector2D(false), endPos.ToUeVector2D(false), tweenTime, 0f, tweenEase);
		PosTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			OnRecycle?.Invoke(this);
		}));
	}

	private void PlayAlphaTween()
	{
		GetRootItem().PlayUIItemAlphaTween(1f, 0f, TWEENTIME);
	}

	private void KillPosTweener()
	{
		if (PosTweener != null)
		{
			PosTweener.Kill(false);
			PosTweener = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		KillPosTweener();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnPosTweenUpdate));
	}
}
