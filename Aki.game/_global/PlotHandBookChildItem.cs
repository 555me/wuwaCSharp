using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PlotHandBookChildItem : GridProxyAbstract<HandBookCommonItemData>
{
	private class EGeographyHandBookChildItemDefine
	{
		public const int Texture = 0;

		public const int NameText = 1;

		public const int NewItem = 2;

		public const int GrayItem = 3;

		public const int TextureToggle = 4;
	}

	private HandBookCommonItemData? HandBookCommonItemData;

	private int GirdIndex;

	public PlotHandBookChildItem(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(OnClickTextureToggle)) };
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	public override void Refresh(HandBookCommonItemData data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItemData = data;
		GirdIndex = gridIndex;
		PhotographHandBook val = (PhotographHandBook)HandBookCommonItemData.Config;
		bool isNew = data.IsNew;
		bool isLock = data.IsLock;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		SetTextureByPath((playerGender == EPlayerGender.Male) ? val.MaleTexture : val.FemaleTexture, GetTexture(0));
		GetText(1).ShowTextNew(val.Name);
		GetItem(2).SetUIActive(isNew);
		GetItem(3).SetUIActive(isLock);
		((UUIItem)GetTexture(0)).SetUIActive(!isLock);
		UUIExtendToggle? tog = GetTog();
		if (tog != null)
		{
			((ULGUIBehaviour)tog).SetEnable(!isLock);
		}
	}

	private void OnClickTextureToggle(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		PhotographHandBook val = (PhotographHandBook)HandBookCommonItemData.Config;
		if (HandBookCommonItemData.IsLock)
		{
			ScrollingTipsController.Instance.ShowTipsById("CurPlotHandBookLock");
			UUIExtendToggle? tog = GetTog();
			if (tog != null)
			{
				tog.SetToggleStateForce((EToggleState)0, false, true, false);
			}
			return;
		}
		if (HandBookCommonItemData.IsNew)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Quest, val.Id);
		}
		int type = val.Type;
		List<PhotographHandBook> list = ConfigCommon.ToList<PhotographHandBook>(HandBookConfig.Instance.GetPlotHandBookConfigByType(type));
		list.Sort(SortIndex);
		Nullable plotTypeConfig = HandBookConfig.Instance.GetPlotTypeConfig(type);
		int count = list.Count;
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		List<string> list6 = new List<string>();
		List<int> list7 = new List<int>();
		for (int i = 0; i < count; i++)
		{
			PhotographHandBook val2 = list[i];
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Quest, val2.Id);
			if (handBookInfo == null)
			{
				continue;
			}
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			list2.Add((playerGender == EPlayerGender.Male) ? val2.MaleTexture : val2.FemaleTexture);
			list6.Add(handBookInfo.CreateTime);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val2.Descrtption, (string)null);
			if (localTextNew != null)
			{
				list3.Add(localTextNew);
			}
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(val2.Name, (string)null);
			if (localTextNew2 != null)
			{
				list4.Add(localTextNew2);
			}
			if (plotTypeConfig.HasValue)
			{
				PlotType value = plotTypeConfig.Value;
				string localTextNew3 = ConfigMultiTextLang.GetLocalTextNew(value.TypeDescription, (string)null);
				if (localTextNew3 != null)
				{
					list5.Add(localTextNew3);
				}
			}
			list7.Add(val2.Id);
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

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (type != EHandBookTabType.Quest)
		{
			return;
		}
		Nullable val = HandBookCommonItemData?.Config as Nullable;
		int? num;
		if (!val.HasValue)
		{
			num = null;
		}
		else
		{
			PhotographHandBook valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		if (id == num)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private int SortIndex(PhotographHandBook a, PhotographHandBook b)
	{
		return a.Id - b.Id;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
		HandBookCommonItemData = null;
		GirdIndex = 0;
	}

	public UUIExtendToggle? GetTog()
	{
		return GetExtendToggle(4);
	}

	public HandBookCommonItemData? GetData()
	{
		return HandBookCommonItemData;
	}

	public bool GetIsUnlock()
	{
		if (HandBookCommonItemData == null)
		{
			return false;
		}
		return !HandBookCommonItemData.IsLock;
	}
}
