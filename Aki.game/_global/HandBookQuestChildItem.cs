using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookQuestChildItem : GridProxyAbstract<HandBookCommonItemData>
{
	private HandBookCommonItemData? HandBookCommonItemData;

	private int GirdIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUITexture)),
			(3, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action<EToggleState>(OnTextureToggleClick)) };
	}

	public override void Refresh(HandBookCommonItemData data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SetUiActive(visibility: false);
		HandBookCommonItemData = data;
		GirdIndex = gridIndex;
		PhotographHandBook val = (PhotographHandBook)HandBookCommonItemData.Config;
		bool isNew = data.IsNew;
		bool isLock = data.IsLock;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		SetTextureByPath((playerGender == EPlayerGender.Male) ? val.MaleTexture : val.FemaleTexture, GetTexture(0), null, (bool success) =>
		{
			SetUiActive(visibility: true);
		});
		GetText(1).ShowTextNew(val.Name);
		GetItem(2).SetUIActive(isNew);
		((UUIItem)GetTexture(0)).SetUIActive(!isLock);
		UUIExtendToggle? tog = GetTog();
		if (tog != null)
		{
			((ULGUIBehaviour)tog).SetEnable(!isLock);
		}
		if (string.IsNullOrEmpty(val.AreaIcon) && string.IsNullOrEmpty(val.AreaNumber))
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			SetSpriteByPath(val.AreaIcon, GetSprite(6), setSize: false);
			SetTextureByPath(val.AreaNumber, GetTexture(7));
		}
		if (string.IsNullOrEmpty(val.RoleName))
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), val.RoleName);
	}

	private void OnTextureToggleClick(EToggleState toggleState)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (Nullable)(HandBookCommonItemData?.Config);
		if (val.HasValue)
		{
			PhotographHandBook value = val.Value;
			if (value.QuestId != 0)
			{
				value = val.Value;
				OnPressQuest(value.Type);
			}
			else
			{
				value = val.Value;
				OnPressPhoto(value.Type);
			}
		}
	}

	public HandBookCommonItemData? GetData()
	{
		return HandBookCommonItemData;
	}

	public void SetNewState(bool isNew)
	{
		GetItem(2).SetUIActive(isNew);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		GetExtendToggle(3).SetToggleStateForce(state, false, true, false);
		if ((int)state == 1)
		{
			ReadHandBook();
		}
	}

	private void ReadHandBook()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (HandBookCommonItemData.IsNew)
		{
			PhotographHandBook val = (PhotographHandBook)HandBookCommonItemData.Config;
			int type = val.Type;
			Nullable plotTypeConfig = HandBookConfig.Instance.GetPlotTypeConfig(type);
			int? num;
			if (!plotTypeConfig.HasValue)
			{
				num = null;
			}
			else
			{
				PlotType valueOrDefault = plotTypeConfig.GetValueOrDefault();
				num = valueOrDefault.Type;
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				HandBookController.Instance.SendIllustratedReadRequest((EHandBookTabType)num2.Value, val.Id);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		HandBookCommonItemData = null;
	}

	public UUIExtendToggle? GetTog()
	{
		return GetExtendToggle(3);
	}

	public bool GetIsUnlock()
	{
		if (HandBookCommonItemData == null)
		{
			return false;
		}
		return !HandBookCommonItemData.IsLock;
	}

	private void OnPressPhoto(int subType)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		ReadHandBook();
		List<PhotographHandBook> list = ConfigCommon.ToList<PhotographHandBook>(HandBookConfig.Instance.GetPlotHandBookConfigByType(subType));
		list?.Sort(SortIndex);
		Nullable plotTypeConfig = HandBookConfig.Instance.GetPlotTypeConfig(subType);
		if (!plotTypeConfig.HasValue)
		{
			return;
		}
		int num = list?.Count ?? 0;
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		List<string> list6 = new List<string>();
		List<int> list7 = new List<int>();
		for (int i = 0; i < num; i++)
		{
			PhotographHandBook val = list[i];
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Quest, val.Id);
			if (handBookInfo != null)
			{
				EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
				list2.Add((playerGender == EPlayerGender.Male) ? val.MaleTexture : val.FemaleTexture);
				list6.Add(handBookInfo.CreateTime);
				list3.Add(ConfigMultiTextLang.GetLocalTextNew(val.Descrtption, (string)null));
				list4.Add(ConfigMultiTextLang.GetLocalTextNew(val.Name, (string)null));
				PlotType value = plotTypeConfig.Value;
				list5.Add(ConfigMultiTextLang.GetLocalTextNew(value.TypeDescription, (string)null));
				list7.Add(val.Id);
			}
		}
		HandBookPhotoData handBookPhotoData = new HandBookPhotoData();
		handBookPhotoData.DescrtptionText = list3;
		handBookPhotoData.TypeText = list5;
		handBookPhotoData.NameText = list4;
		handBookPhotoData.HandBookType = EHandBookTabType.Quest;
		handBookPhotoData.Index = GirdIndex;
		handBookPhotoData.TextureList = list2;
		handBookPhotoData.DateText = list6;
		handBookPhotoData.ConfigId = list7.ToArray();
		UiManager.Instance.OpenView(EUiViewName.HandBookPhotoView, handBookPhotoData);
	}

	private void OnPressQuest(int subType)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		ReadHandBook();
		Nullable val = (Nullable)(HandBookCommonItemData?.Config);
		int? num;
		if (!val.HasValue)
		{
			num = null;
		}
		else
		{
			PhotographHandBook valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.QuestId;
		}
		int? num2 = num;
		List<PhotographHandBook> list = ConfigCommon.ToList<PhotographHandBook>(HandBookConfig.Instance.GetPlotHandBookConfigByType(subType));
		list?.Sort((PhotographHandBook a, PhotographHandBook b) => a.Id - b.Id);
		Nullable plotTypeConfig = HandBookConfig.Instance.GetPlotTypeConfig(subType);
		if (!plotTypeConfig.HasValue)
		{
			return;
		}
		int num3 = list?.Count ?? 0;
		List<int> list2 = new List<int>();
		HandBookQuestViewOpenParam handBookQuestViewOpenParam = new HandBookQuestViewOpenParam();
		for (int num4 = 0; num4 < num3; num4++)
		{
			PhotographHandBook val2 = list[num4];
			HandBookModel instance = HandBookModel.Instance;
			PlotType value = plotTypeConfig.Value;
			if (instance.GetHandBookInfo((EHandBookTabType)value.Type, val2.Id) != null)
			{
				list2.Add(val2.Id);
				if (num2 == val2.QuestId)
				{
					handBookQuestViewOpenParam.Index = list2.IndexOf(val2.Id);
				}
			}
		}
		handBookQuestViewOpenParam.ConfigIdList = list2.ToArray();
		UiManager.Instance.OpenView(EUiViewName.HandBookQuestPlotView, handBookQuestViewOpenParam);
	}

	private int SortIndex(PhotographHandBook a, PhotographHandBook b)
	{
		return a.Id - b.Id;
	}
}
