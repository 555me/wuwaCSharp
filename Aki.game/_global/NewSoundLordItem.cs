using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.AdventureGuide.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class NewSoundLordItem : UiPanelBase, INewSoundItem
{
	private enum EChildType
	{
		NameText,
		IconTexture,
		ProgressText,
		ProgressNumberText
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void Update(NewSoundDetectItemData sourceData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		SoundAreaDetectionRecord detectRecordData = sourceData.DetectRecordData;
		if (detectRecordData.Type == ESoundAreaDataType.Dungeon)
		{
			return;
		}
		SilentAreaDetection val = (SilentAreaDetection)detectRecordData.Conf.Value;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, val.Name);
		UUITexture texture = GetTexture(1);
		int gymEntranceId = val.AdditionalId;
		if (detectRecordData.IsLock == true)
		{
			SetTextureShowUntilLoaded(val.LockBigIcon, texture);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "LordGymDifficulty", new _003C_003Ez__ReadOnlySingleElementList<object>("0/" + LordGymModel.Instance.GetGymCanFightMaxLevel(gymEntranceId)));
			return;
		}
		SetTextureShowUntilLoaded(val.BigIcon, texture);
		UniTaskExtensions.ContinueWith<bool>(LordGymController.Instance.LordGymInfoRequest(), (Action<bool>)((bool _) =>
		{
			int? gymCanFightMaxLevelWithoutLockCondition = LordGymModel.Instance.GetGymCanFightMaxLevelWithoutLockCondition(gymEntranceId);
			int hasFinishLord = LordGymModel.Instance.GetHasFinishLord(gymEntranceId);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "NewSoundLordGymDifficulty", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { hasFinishLord, gymCanFightMaxLevelWithoutLockCondition }));
		}));
	}
}
