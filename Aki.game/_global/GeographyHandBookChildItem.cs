using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GeographyHandBookChildItem : GridProxyAbstract<HandBookCommonItemData>
{
	private HandBookCommonItemData? HandBookCommonItemData;

	public GeographyHandBookChildItem(UUIItem? uiItem = null)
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
	}

	protected override void OnStart()
	{
		GetTog().SetToggleStateForce((EToggleState)0, false, true, false);
	}

	public override void Refresh(HandBookCommonItemData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItemData = data;
		GeographyHandBook val = (GeographyHandBook)HandBookCommonItemData.Config;
		bool isNew = data.IsNew;
		bool isLock = data.IsLock;
		SetTextureByPath(val.Texture, GetTexture(0));
		GetText(1).ShowTextNew(val.Name);
		GetItem(2).SetUIActive(isNew);
		((UUIItem)GetTexture(0)).SetUIActive(!isLock);
		GetItem(3).SetUIActive(isLock);
		ClearToggleEvent();
		AddToggleEvent();
		UUIExtendToggle? tog = GetTog();
		if (tog != null)
		{
			((ULGUIBehaviour)tog).SetEnable(!isLock);
		}
	}

	private void OnTextureToggleClick(EToggleState state)
	{
		ToggleClick();
	}

	public void ToggleClick()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		GeographyHandBook val = (GeographyHandBook)HandBookCommonItemData.Config;
		if (HandBookCommonItemData.IsLock)
		{
			ScrollingTipsController.Instance.ShowTipsById("CurGeographyHandBookLock");
			SetToggleState((EToggleState)0);
			return;
		}
		ReadHandBook();
		List<GeographyHandBook> list = ConfigCommon.ToList<GeographyHandBook>(HandBookConfig.Instance.GetGeographyHandBookConfigByTabType(val.GeographyTabType));
		list.Sort(SortIndex);
		int count = list.Count;
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		List<string> list6 = new List<string>();
		List<int> list7 = new List<int>();
		int index = 0;
		for (int i = 0; i < count; i++)
		{
			GeographyHandBook val2 = list[i];
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Geography, val2.Id);
			if (handBookInfo != null)
			{
				list2.Add(val2.Texture);
				list6.Add(handBookInfo.CreateTime);
				list3.Add(ConfigMultiTextLang.GetLocalTextNew(val2.Descrtption, (string)null));
				list4.Add(ConfigMultiTextLang.GetLocalTextNew(val2.Name, (string)null));
				Nullable geographyTypeConfig = HandBookConfig.Instance.GetGeographyTypeConfig(val2.Type);
				GeographyType value = geographyTypeConfig.Value;
				list5.Add(ConfigMultiTextLang.GetLocalTextNew(value.TypeDescription, (string)null));
				list7.Add(val2.Id);
				if (val2.Id == val.Id)
				{
					index = list2.Count - 1;
				}
			}
		}
		HandBookPhotoData handBookPhotoData = new HandBookPhotoData();
		handBookPhotoData.DescrtptionText = list3;
		handBookPhotoData.TypeText = list5;
		handBookPhotoData.NameText = list4;
		handBookPhotoData.HandBookType = EHandBookTabType.Geography;
		handBookPhotoData.Index = index;
		handBookPhotoData.TextureList = list2;
		handBookPhotoData.DateText = list6;
		handBookPhotoData.ConfigId = list7.ToArray();
		UiManager.Instance.OpenView(EUiViewName.HandBookPhotoView, handBookPhotoData);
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
		GetExtendToggle(4).SetToggleStateForce(state, false, true, false);
		if ((int)state == 1)
		{
			ReadHandBook();
		}
	}

	private void ReadHandBook()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (HandBookCommonItemData.IsNew)
		{
			GeographyHandBook val = (GeographyHandBook)HandBookCommonItemData.Config;
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Geography, val.Id);
		}
	}

	private int SortIndex(GeographyHandBook a, GeographyHandBook b)
	{
		if (a.Type == b.Type)
		{
			return a.Id - b.Id;
		}
		return a.Type - b.Type;
	}

	protected override void OnBeforeDestroy()
	{
		HandBookCommonItemData = null;
	}

	public UUIExtendToggle? GetTog()
	{
		return GetExtendToggle(4);
	}

	public bool GetIsUnlock()
	{
		if (HandBookCommonItemData == null)
		{
			return false;
		}
		return !HandBookCommonItemData.IsLock;
	}

	private void ClearToggleEvent()
	{
		UUIExtendToggle? tog = GetTog();
		if (tog != null)
		{
			((FMulticastScriptDelegate)tog.OnStateChange).Clear();
		}
		if (tog != null)
		{
			((FScriptDelegate)tog.CanExecuteChange).Unbind();
		}
	}

	private void AddToggleEvent()
	{
		UUIExtendToggle? tog = GetTog();
		if (tog != null)
		{
			tog.OnStateChange.Add((Action<EToggleState>)OnTextureToggleClick);
		}
	}
}
