using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.AdventureGuide.Views;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewSoundNormalItem : UiPanelBase, INewSoundItem
{
	private enum EChildType
	{
		NameText,
		IconTexture,
		DesText,
		PhantomLayout,
		SpriteIcon,
		TrackIcon,
		SprIcon
	}

	private GenericLayout<NewSoundNormaPhantomItem, int>? PhantomLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		PhantomLayout = new GenericLayout<NewSoundNormaPhantomItem, int>((UUILayoutBase)(object)GetVerticalLayout(3), OnPhantomInit);
	}

	public void Update(NewSoundDetectItemData sourceData)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		SoundAreaDetectionRecord detectRecordData = sourceData.DetectRecordData;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, detectRecordData.Name);
		UUITexture texture = GetTexture(1);
		UUIText text2 = GetText(2);
		RefreshTraceItemState(sourceData);
		if (detectRecordData.Secondary == 63 || detectRecordData.Secondary == 64)
		{
			bool isDetectionPreOpenByRecord = AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(detectRecordData.SilentAreaDetectionRecord);
			(long, int) tuple = (0L, 0);
			if (isDetectionPreOpenByRecord)
			{
				Nullable preOpenDetectionConf = AdventureGuideModel.Instance.GetPreOpenDetectionConf(detectRecordData.Id, detectRecordData.Type.Value, detectRecordData.PreOpenId);
				AdventureGuideModel instance = AdventureGuideModel.Instance;
				PreOpenDetection value = preOpenDetectionConf.Value;
				tuple = instance.GetNightMarePreOpenTarget(value.InstanceID);
			}
			else
			{
				AdventureGuideModel instance2 = AdventureGuideModel.Instance;
				SilentAreaDetection conf = detectRecordData.SilentAreaDetectionRecord.Conf;
				int? instId = conf.MapId;
				conf = detectRecordData.SilentAreaDetectionRecord.Conf;
				(int, int) nightMareTarget = instance2.GetNightMareTarget(instId, conf.LevelPlayList()[0]);
				tuple = (nightMareTarget.Item1, nightMareTarget.Item2);
			}
			if (tuple.Item2 < 0)
			{
				if (text2 != null)
				{
					text2.SetText("", true);
				}
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text2, "NightMareLeftTimes", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { tuple.Item1, tuple.Item2 }));
			}
			SetTextureShowUntilLoaded(detectRecordData.BigIcon, texture);
		}
		else
		{
			bool isDetectionPreOpenByData = AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(detectRecordData);
			if (detectRecordData.IsLock == true && !isDetectionPreOpenByData)
			{
				SetTextureShowUntilLoaded(detectRecordData.LockBigIcon, texture);
				LguiUtil.Instance.SetLocalTextNew(text2, detectRecordData.AttributesDescriptionUnlock);
				PhantomLayout?.SetActive(bActive: false);
				return;
			}
			SetTextureShowUntilLoaded(detectRecordData.BigIcon, texture);
			LguiUtil.Instance.SetLocalTextNew(text2, detectRecordData.InstanceSubTypeDescription);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(((text2 == null) ? ((int?)null) : text2.text?.Length).GetValueOrDefault() == 0);
		}
		if (detectRecordData.Secondary != 22 || detectRecordData.PhantomId == null || detectRecordData.PhantomId.Length == 0)
		{
			PhantomLayout?.SetActive(bActive: false);
			return;
		}
		PhantomLayout?.SetActive(bActive: true);
		PhantomLayout?.RefreshByData(detectRecordData.PhantomId);
	}

	private void RefreshTraceItemState(NewSoundDetectItemData data)
	{
		bool uIActive = data.TracingList?.Contains(data.DetectRecordData.Id) ?? false;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private NewSoundNormaPhantomItem OnPhantomInit()
	{
		return new NewSoundNormaPhantomItem();
	}
}
