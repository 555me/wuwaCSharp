using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class FightPhotoScrollItem : FightPhotoSetupBase
{
	private enum EChildType
	{
		Draggable,
		ItemContent,
		ItemScaleMark,
		TxtAngleNum,
		TxtTitle
	}

	private NoCircleAttachView<int?, FightPhotoAngleItem>? AngleAttachView;

	private int AngleMin;

	private int AngleMax;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		UUIItem item3 = GetItem(2);
		AActor owner = ((UActorComponent)item).GetOwner();
		AngleAttachView = new NoCircleAttachView<int?, FightPhotoAngleItem>((owner is AUIBaseActor) ? owner : null);
		AngleAttachView.SetIfNeedFakeItem(state: false);
		AngleAttachView.SetMoveMultiFactor(0f);
		NoCircleAttachView<int?, FightPhotoAngleItem>? angleAttachView = AngleAttachView;
		AActor owner2 = ((UActorComponent)item3).GetOwner();
		angleAttachView.CreateItems((owner2 is AUIBaseActor) ? owner2 : null, 0f, CreateMarkItem);
		AngleAttachView.SetControllerItem(item2);
		AngleAttachView.SetItemSelectMode(EAttachMode.OnMovingNearest);
		item3.SetUIActive(false);
		EventSystem.Instance.Add<int>(EEventName.OnSyncFightPhotoTiltAngle, OnSyncFightPhotoTiltAngle);
	}

	public override void Refresh()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			FightPhotoSetup value = SetupConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = SetupConfig.Value;
			int num = (int)Math.Round(value.ValueRange(0));
			value = SetupConfig.Value;
			int num2 = (int)Math.Round(value.ValueRange(1));
			AngleMin = num;
			AngleMax = num2;
			int num3 = num2 - num + 1;
			int?[] array = new int?[num3];
			for (int i = 0; i < num3; i++)
			{
				array[i] = num + i;
			}
			FightPhotoModel instance2 = FightPhotoModel.Instance;
			value = SetupConfig.Value;
			int? fightPhotoSetupOption = instance2.GetFightPhotoSetupOption((EFightPhotoSetupOptionType)value.Id);
			float num4;
			if (!fightPhotoSetupOption.HasValue)
			{
				value = SetupConfig.Value;
				num4 = value.ValueRange(2);
			}
			else
			{
				num4 = fightPhotoSetupOption.GetValueOrDefault();
			}
			float num5 = num4;
			int num6 = Math.Min(num2, Math.Max(num, (int)Math.Round(num5)));
			int attachTo = num6 - num;
			RefreshAngleText(num6);
			AngleAttachView?.ReloadView(array.Length, array, attachTo);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (EventSystem.Instance.Has<int>(EEventName.OnSyncFightPhotoTiltAngle, OnSyncFightPhotoTiltAngle))
		{
			EventSystem.Instance.Remove<int>(EEventName.OnSyncFightPhotoTiltAngle, OnSyncFightPhotoTiltAngle);
		}
		AngleAttachView = null;
	}

	private FightPhotoAngleItem CreateMarkItem(AActor actor, int index, int showNum)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FightPhotoAngleItem fightPhotoAngleItem = new FightPhotoAngleItem();
		UniTaskExtensions.Forget(fightPhotoAngleItem.CreateByActorAsync(actor));
		fightPhotoAngleItem.OnSelectCallback = OnAngleSelect;
		return fightPhotoAngleItem;
	}

	private void OnAngleSelect(int angle)
	{
		RefreshAngleText(angle);
		OnSetupValueChange(angle);
	}

	private void RefreshAngleText(int angle)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		MathUtils instance = MathUtils.Instance;
		double num = angle;
		FightPhotoSetup value = SetupConfig.Value;
		string floatPointFloorString = instance.GetFloatPointFloorString(num, value.Digits);
		value = SetupConfig.Value;
		string text = floatPointFloorString + value.Unit;
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnSyncFightPhotoTiltAngle(int angle)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable setupConfig = ref SetupConfig;
		if (setupConfig.HasValue)
		{
			FightPhotoSetup valueOrDefault = setupConfig.GetValueOrDefault();
			if (valueOrDefault.Id == 3 && AngleAttachView != null)
			{
				int num = Math.Min(AngleMax, Math.Max(AngleMin, (int)Math.Round((double)angle)));
				RefreshAngleText(num);
				AngleAttachView.AttachToIndex(num - AngleMin, force: true);
			}
		}
	}
}
