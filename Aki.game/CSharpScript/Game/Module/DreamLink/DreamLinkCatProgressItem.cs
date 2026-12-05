using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkCatProgressItem : UiPanelBase
{
	private class EDreamLinkCatProgressItemDefine
	{
		public const int SpriteBlueBar = 0;

		public const int SpriteRedBar = 1;

		public const int TxtBlueProgress = 2;

		public const int TxtRedProgress = 3;

		public const int SpriteWhiteBar = 4;

		public const int SpriteGlowBar = 5;

		public const int AnimItem = 6;
	}

	private ULTweener? AddTween;

	private ULTweener? AddEffectTween;

	private FLTweenFloatSetterDynamic? Delegate;

	private FLTweenFloatSetterDynamic? EffectDelegate;

	private int MaxValue;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnTweenUpdate));
		EffectDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnEffectTweenUpdate));
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		ULTweener? addTween = AddTween;
		if (addTween != null && ((UnrealObject)addTween).IsValid())
		{
			AddTween.Kill(false);
			AddTween = null;
		}
		ULTweener? addEffectTween = AddEffectTween;
		if (addEffectTween != null && ((UnrealObject)addEffectTween).IsValid())
		{
			AddEffectTween.Kill(false);
			AddEffectTween = null;
		}
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnTweenUpdate));
			Delegate = null;
		}
		if (EffectDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnEffectTweenUpdate));
			EffectDelegate = null;
		}
	}

	protected void RefreshView()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			RogueWhiteCat activityConfig = currentActivityData.GetActivityConfig();
			MaxValue = activityConfig.DungeonMaxProgress;
			int dungeonProgressRecord = currentActivityData.DungeonProgressRecord;
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				sprite.SetFillAmount((float)dungeonProgressRecord / (float)MaxValue);
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(dungeonProgressRecord.ToString(), true);
			}
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText((MaxValue - dungeonProgressRecord).ToString(), true);
			}
			UUISprite? sprite2 = GetSprite(1);
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(1f - (float)dungeonProgressRecord / (float)MaxValue);
			}
		}
	}

	public void PlayAddProgressAnim()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		int dungeonProgressRecord = currentActivityData.DungeonProgressRecord;
		int currentCatProgress = currentActivityData.GetCurrentCatProgress();
		if (dungeonProgressRecord == currentCatProgress)
		{
			return;
		}
		float num = (float)dungeonProgressRecord / (float)MaxValue * 360f;
		Rotator val = Rotator.Create(0f, 0f - num, 0f);
		UUISprite? sprite = GetSprite(4);
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		AUIBaseActor val2 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		UUISprite? sprite2 = GetSprite(5);
		AActor obj2 = ((sprite2 != null) ? ((UActorComponent)sprite2).GetOwner() : null);
		AActor obj3 = ((obj2 is AUIBaseActor) ? obj2 : null);
		if (val2 != null)
		{
			UUIItem uIItem = val2.GetUIItem();
			if (uIItem != null)
			{
				FRotator val3 = val.ToUeRotator();
				uIItem.SetUIRelativeRotation(ref val3);
			}
		}
		if (obj3 != null)
		{
			UUIItem uIItem2 = ((AUIBaseActor)obj3).GetUIItem();
			if (uIItem2 != null)
			{
				FRotator val3 = val.ToUeRotator();
				uIItem2.SetUIRelativeRotation(ref val3);
			}
		}
		UUISprite? sprite3 = GetSprite(5);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetAlpha(1f);
		}
		UUISprite? sprite4 = GetSprite(4);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetAlpha(1f);
		}
		UUIItem? item = GetItem(6);
		object obj4;
		if (item == null)
		{
			obj4 = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj4 = ((owner != null) ? owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		TArray<UActorComponent> val4 = (TArray<UActorComponent>)obj4;
		for (int i = 0; i < val4.Count; i++)
		{
			UActorComponent val5 = val4.Get(i);
			UActorComponent obj5 = ((val5 is ULGUIPlayTweenComponent) ? val5 : null);
			if (obj5 != null)
			{
				((ULGUIPlayTweenComponent)obj5).Play();
			}
		}
		DreamLinkController.Instance.RoguelikeSetDungeonProgressRequest(currentCatProgress);
		AddTween = ULTweenBPLibrary.FloatTo((UObject)(object)RootActor, Delegate, (float)dungeonProgressRecord, (float)currentCatProgress, 1f, 0f, (LTweenEase)0);
		AddEffectTween = ULTweenBPLibrary.FloatTo((UObject)(object)RootActor, EffectDelegate, 0f, (float)(currentCatProgress - dungeonProgressRecord), 1f, 0f, (LTweenEase)0);
	}

	private void OnTweenUpdate(float value)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(value / (float)MaxValue);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(1f - value / (float)MaxValue);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(Math.Floor(value).ToString(), true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(Math.Floor((float)MaxValue - value).ToString(), true);
		}
	}

	private void OnEffectTweenUpdate(float value)
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			sprite.SetFillAmount(value / (float)MaxValue);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(value / (float)MaxValue);
		}
	}
}
