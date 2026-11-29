using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.AdventureGuide.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewSoundTowerItem : UiPanelBase, INewSoundItem
{
	private enum EChildType
	{
		NameText,
		IconTexture,
		ProgressText,
		ProgressNumberText,
		SpriteIcon,
		ItemTowerStar
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Update(NewSoundDetectItemData sourceData)
	{
		UpdateCommon(sourceData);
		if (sourceData.DetectRecordData.Secondary == 28)
		{
			UpdateShipTower(sourceData);
		}
		else
		{
			UpdateTower(sourceData);
		}
	}

	private void UpdateCommon(NewSoundDetectItemData sourceData)
	{
		SoundAreaDetectionRecord detectRecordData = sourceData.DetectRecordData;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, detectRecordData.Name);
		UUITexture texture = GetTexture(1);
		string path = ((detectRecordData.IsLock == true) ? detectRecordData.LockBigIcon : detectRecordData.BigIcon);
		SetTextureShowUntilLoaded(path, texture);
		UUIText? text2 = GetText(2);
		UUIText text3 = GetText(3);
		((UUIItem)text2).SetUIActive(detectRecordData.IsLock == false);
		((UUIItem)text3).SetUIActive(detectRecordData.IsLock == false);
	}

	private void UpdateTower(NewSoundDetectItemData sourceData)
	{
		if (sourceData.DetectRecordData.IsLock != true)
		{
			int maxDifficulty = TowerModel.Instance.GetMaxDifficulty();
			string newTowerDifficultTitle = TowerClimbConfig.Instance.GetNewTowerDifficultTitle(maxDifficulty);
			UpdateSubTitle(newTowerDifficultTitle);
			int difficultyMaxStars = TowerModel.Instance.GetDifficultyMaxStars(maxDifficulty);
			int difficultyAllStars = TowerModel.Instance.GetDifficultyAllStars(maxDifficulty);
			string progressStr = $"{difficultyMaxStars}/{difficultyAllStars}";
			UpdateProgressNumber(progressStr);
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
	}

	private void UpdateShipTower(NewSoundDetectItemData sourceData)
	{
		if (sourceData.DetectRecordData.IsLock != true)
		{
			UpdateSubTitle(ShipTowerModel.Instance.GetCurrentStageSeasonName());
			UpdateProgressNumber(ShipTowerModel.Instance.GetRewardProgressText(useColor: false));
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void UpdateSubTitle(string subTitle)
	{
		GetText(2).SetText(subTitle, true);
	}

	private void UpdateProgressNumber(string progressStr)
	{
		GetText(3).SetText(progressStr, true);
	}
}
