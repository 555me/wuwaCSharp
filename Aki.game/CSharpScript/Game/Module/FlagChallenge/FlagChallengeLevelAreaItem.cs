using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeLevelAreaItem : UiPanelBase
{
	private FlagChallengeAreaData? Data;

	private int? Index;

	private int ResIndex;

	private Action<int>? ButtonClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUITexture)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	public void SetResIndex(int resIndex)
	{
		ResIndex = resIndex;
	}

	public void Refresh(FlagChallengeAreaData data, int index)
	{
		Data = data;
		Index = index;
		RefreshView();
	}

	public void RefreshView()
	{
		if (Data == null || !Index.HasValue)
		{
			return;
		}
		FlagChallengeAreaData data = Data;
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(data.ActivityId);
		EFlagChallengeUiStyleType uiStyle = flagChallengeData.GetLevelData(data.GetLevelId()).GetUiStyle();
		if (!FlagChallengeDefine.Instance.flagChallengeStyleRes.TryGetValue(uiStyle, out Dictionary<string, string> value))
		{
			return;
		}
		string dynamicRes = FlagChallengeUtils.GetDynamicRes(uiStyle, "AreaItemMap", ResIndex);
		UiResourceConfig instance = UiResourceConfig.Instance;
		string resourcePath = instance.GetResourcePath(dynamicRes);
		SetTextureByPath(resourcePath, GetTexture(1));
		SetTextureByPath(resourcePath, GetTexture(9));
		SetTextureByPath(instance.GetResourcePath(value["AreaItemBg"]), GetTexture(2));
		SetTextureByPath(data.Config.IconPath, GetTexture(5));
		SetSpriteByPath(instance.GetResourcePath(value["AreaItemLevelBg"]), GetSprite(3), setSize: false);
		SetSpriteByPath(instance.GetResourcePath($"SP_MoraleRome{Data.Config.UiPos}"), GetSprite(6), setSize: false);
		int[] recommendLevel = data.GetRecommendLevel();
		GetArtText(4).SetText(recommendLevel[1].ToString());
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flagChallengeData.IsAreaAllBossStrongholdPass(Data.Id));
		}
		int num = 0;
		int[] strongholds = data.GetStrongholds();
		int[] array = strongholds;
		foreach (int strongholdId in array)
		{
			FlagChallengeStrongholdData strongholdData = flagChallengeData.GetStrongholdData(strongholdId);
			if (strongholdData != null && strongholdData.IsPass)
			{
				num++;
			}
		}
		GetText(7).SetText($"{num}/{strongholds.Length}", true);
	}

	public void SetButtonClickCallback(Action<int> cb)
	{
		ButtonClickCallback = cb;
	}

	private void OnClickButton()
	{
		ButtonClickCallback?.Invoke(Data.Id);
	}
}
