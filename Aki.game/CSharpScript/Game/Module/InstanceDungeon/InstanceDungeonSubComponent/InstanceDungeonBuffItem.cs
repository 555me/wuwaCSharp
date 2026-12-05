using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonBuffItem : UiPanelBase
{
	public enum EBuffInfoType
	{
		Buff,
		Resistance
	}

	private enum EChildType
	{
		BuffText,
		BtnMonsterPreView,
		TitleText
	}

	private InstanceDungeonBuffItemData? ItemDataHandle;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnMonster));
		BtnBindInfo = list2;
	}

	public void RefreshItem(string? buffText, bool showMonsterPreview, EBuffInfoType buffInfoType = EBuffInfoType.Buff)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		ItemDataHandle = new InstanceDungeonBuffItemData
		{
			BuffText = buffText,
			ShowMonsterPreview = showMonsterPreview,
			BuffInfoType = buffInfoType
		};
		switch (ItemDataHandle.BuffInfoType)
		{
		case EBuffInfoType.Buff:
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "PrefabTextItem_3585581324_Text");
			break;
		case EBuffInfoType.Resistance:
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "WeeklyBossInfo_OuterTitle");
			break;
		}
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(showMonsterPreview);
		if (string.IsNullOrEmpty(buffText))
		{
			((UUIItem)GetText(0)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(0)).SetUIActive(true);
		GetText(0).ShowTextNew(buffText);
	}

	private void OnClickBtnMonster()
	{
		int selectInstanceId = InstanceDungeonEntranceModel.Instance.SelectInstanceId;
		InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam param = new InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam
		{
			InstanceId = selectInstanceId,
			InfoType = (ItemDataHandle?.BuffInfoType ?? EBuffInfoType.Buff)
		};
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, param);
	}
}
