using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class DarkCoastDeliveryLevelItem : UiPanelBase
{
	private static class EComponent
	{
		public const int MonsterTexture = 0;

		public const int LevelIcon = 1;

		public const int LevelSelectIcon = 2;

		public const int RedDotItem = 3;

		public const int Toggle = 4;

		public const int ArrowItem = 5;
	}

	public readonly DarkCoastDeliveryLevelData LevelData;

	public UiBehaviorLevelSequence? UiLevelSequence;

	private Action<DarkCoastDeliveryLevelData, DarkCoastDeliveryLevelItem>? ClickToggleCallBack;

	private bool IsFirstShow = true;

	public DarkCoastDeliveryLevelItem(DarkCoastDeliveryLevelData data)
	{
		LevelData = data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(OnClickToggleCallback)) };
	}

	protected override void OnBeforeCreateImplement()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
		GetExtendToggle(4).CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			return (int)GetExtendToggle(4).GetToggleState() == 0;
		}));
		GetItem(5).SetUIActive(false);
	}

	protected override void OnStart()
	{
		RefreshUi();
	}

	protected override void OnBeforeShow()
	{
		if (IsFirstShow)
		{
			PlaySequence(skipToLastFrame: true);
			IsFirstShow = false;
		}
	}

	public void RefreshUi()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DarkCoastDelivery config = LevelData.Config;
		MingSuDefine.EDarkCoastDeliveryLevelDataState darkCoastDeliveryGuardState = LevelData.GetDarkCoastDeliveryGuardState();
		SetTextureShowUntilLoaded(config.Icon, GetTexture(0));
		SetSpriteByPath(config.LevelIcon, GetSprite(1), setSize: false);
		SetSpriteByPath(config.LevelSelectIcon, GetSprite(2), setSize: false);
		GetItem(3).SetUIActive(darkCoastDeliveryGuardState == MingSuDefine.EDarkCoastDeliveryLevelDataState.Passed);
	}

	public void PlaySequence(bool skipToLastFrame)
	{
		switch (LevelData.GetDarkCoastDeliveryGuardState())
		{
		case MingSuDefine.EDarkCoastDeliveryLevelDataState.Lock:
			UiLevelSequence.PlaySequence("Lock");
			break;
		case MingSuDefine.EDarkCoastDeliveryLevelDataState.UnLock:
			UiLevelSequence.PlaySequence("Unlock");
			break;
		case MingSuDefine.EDarkCoastDeliveryLevelDataState.Passed:
			UiLevelSequence.PlaySequence("Receive");
			break;
		case MingSuDefine.EDarkCoastDeliveryLevelDataState.Received:
			UiLevelSequence.PlaySequence("Done");
			break;
		}
		if (skipToLastFrame)
		{
			UiLevelSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		}
	}

	public void SetSelect(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(4).SetToggleStateForce(val, false, false, false);
	}

	public void JumpUnCheckedToCheckedAnim()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(4);
		FToggleAnimationPlayInfo val = extendToggle.StateSwitchAnimations.Get((EToggleStateSwitch)2);
		if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			FSoftObjectPath levelSequence = val.Animation.LevelSequence;
			AActor owner = ((UActorComponent)extendToggle).GetOwner();
			((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).SequenceJumpToEnd(ref levelSequence);
		}
	}

	private void OnClickToggleCallback(EToggleState state)
	{
		if (ClickToggleCallBack != null)
		{
			ClickToggleCallBack(LevelData, this);
		}
	}

	public void SetClickToggleCallback(Action<DarkCoastDeliveryLevelData, DarkCoastDeliveryLevelItem> callback)
	{
		ClickToggleCallBack = callback;
	}
}
