using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class PhantomCardItem : GridProxyAbstract<int>
{
	private class ECardComponent
	{
		public const int Button = 0;

		public const int ItemLock = 1;

		public const int PanelNormal = 2;

		public const int TexBg = 3;

		public const int TexQuality1 = 4;

		public const int TxtName = 5;

		public const int TexMonster = 6;

		public const int ItemDone = 7;

		public const int ItemNew = 8;

		public const int TexQuality3 = 9;

		public const int TexQuality2 = 10;

		public const int TexQuality4 = 11;
	}

	protected int PhantomId;

	private LevelSequencePlayer LevelSequencePlayer;

	protected ActivityMapTravelData ActivityBaseData;

	public PhantomCardItem(ActivityMapTravelData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(8).SetUIActive(false);
	}

	public override void Refresh(int phantomId, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		PhantomId = phantomId;
		PhantomGain value = ActivityMapTravelConfig.Instance.GetPhantomConfig(PhantomId).Value;
		MonsterInfo value2 = MonsterInfoConfig.Instance.GetMonsterInfoConfig(value.MonsterInfoId).Value;
		bool valueOrDefault = ActivityBaseData.PhantomDataMap.GetValueOrDefault(phantomId, defaultValue: false);
		GetItem(1).SetUIActive(!valueOrDefault);
		GetItem(2).SetUIActive(valueOrDefault);
		GetItem(7).SetUIActive(valueOrDefault);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.Name);
		SetTextureShowUntilLoaded(value.TexPhantom, GetTexture(6));
		RefreshTexture(value2.RarityId);
		if (valueOrDefault)
		{
			TryUnlockItem();
		}
	}

	private void RefreshTexture(int rarity)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"T_TravelMapAct_PhantomRarity{rarity}");
		SetTextureShowUntilLoaded(resourcePath, GetTexture(3), (bool _) =>
		{
			((UUITextureBase)GetTexture(3)).SetSizeFromTexture();
		});
		(int, int)[] array = new (int, int)[4]
		{
			(4, 1),
			(10, 2),
			(9, 3),
			(11, 4)
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (name, num2) = array[num];
			((UUIItem)GetTexture(name)).SetUIActive(rarity == num2);
		}
	}

	private void TryUnlockItem()
	{
		if (!ActivityBaseData.SaveFirstCheckRedDotState(EMapTravelSaveFlag.PhantomCollectNewUnlock, PhantomId))
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Unlock");
		}
	}

	private void OnClickedButton()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomConfig = ActivityMapTravelConfig.Instance.GetPhantomConfig(PhantomId);
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
		AdventureGuideController instance = AdventureGuideController.Instance;
		int[] detectionArr = Array.Empty<int>();
		PhantomGain value = phantomConfig.Value;
		instance.RequestForDetection((DetectionType)0, detectionArr, value.MonsterInfoId);
	}
}
