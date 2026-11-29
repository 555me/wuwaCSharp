using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class HandBookNounToggleItem : UiPanelBase
{
	private TNounToggleFunction? OnToggleCallback;

	private SmallItemGrid? ItemGrid;

	private HandBookCommonItemData? HandBookCommonItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action<EToggleState>(OnToggleClicked)) };
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
	}

	public void Refresh(HandBookCommonItemData data, bool isSelect)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItemData = data;
		NounType val = (NounType)data.Config;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IconPath = data.Icon,
			QualityId = data.QualityId
		};
		ItemGrid.Apply(parameters);
		ItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		bool flag = CheckIsCanShowChildList(val.Id);
		string text = (flag ? HandBookCommonItemData.Title : (ConfigMultiTextLang.GetLocalTextNew("Text_Unknown_Text", (string)null) ?? ""));
		GetText(2).SetText(text, true);
		GetItem(4).SetUIActive(!flag);
		GetItem(1).SetUIActive(flag & isSelect);
		GetItem(6).SetUIActive(flag && !isSelect);
		bool uIActive = CheckNewState(val.Id);
		GetItem(3).SetUIActive(uIActive);
		GetExtendToggle(5).SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
	}

	public bool CheckIsCanShowChildList(int type)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NounHandBook> nounHandBookConfigList = HandBookConfig.Instance.GetNounHandBookConfigList(type);
		int num = nounHandBookConfigList?.Count ?? 0;
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			NounHandBook val = nounHandBookConfigList[i];
			if (HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Noun, val.Id) != null)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckNewState(int type)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NounHandBook> nounHandBookConfigList = HandBookConfig.Instance.GetNounHandBookConfigList(type);
		int num = nounHandBookConfigList?.Count ?? 0;
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			NounHandBook val = nounHandBookConfigList[i];
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Noun, val.Id);
			if (handBookInfo != null && !handBookInfo.IsRead)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void RefreshNewState()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (HandBookCommonItemData != null)
		{
			NounType val = (NounType)HandBookCommonItemData.Config;
			bool uIActive = CheckNewState(val.Id);
			GetItem(3).SetUIActive(uIActive);
		}
	}

	private void OnToggleClicked(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)state == 1;
		if (flag)
		{
			NounType val = (NounType)HandBookCommonItemData.Config;
			bool flag2 = CheckIsCanShowChildList(val.Id);
			GetItem(1).SetUIActive(flag2);
			GetItem(6).SetUIActive(false);
			GetItem(4).SetUIActive(!flag2);
			if ((OnToggleCallback != null) & flag)
			{
				OnToggleCallback(val.Id);
			}
		}
	}

	public void BindToggleCallback(TNounToggleFunction toggleFunction)
	{
		OnToggleCallback = toggleFunction;
	}
}
