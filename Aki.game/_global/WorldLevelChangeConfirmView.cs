using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WorldLevelChangeConfirmView : UiViewBase
{
	public WorldLevelChangeConfirmView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnCloseBtnClick));
		num++;
		span2[num] = (4, new Action(OnCancelBtnClick));
		num++;
		span2[num] = (5, new Action(OnConfirmBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SetTitleText();
		SetWorldLevelChangeText();
		SetDescribeText();
	}

	private void SetTitleText()
	{
		GetText(6).SetText(WorldLevelModel.Instance.WorldLevelMultilingualText, true);
	}

	private void SetWorldLevelChangeText()
	{
		LguiUtil.Instance.SetLocalText(GetText(0), "LvString", new _003C_003Ez__ReadOnlySingleElementList<object>(WorldLevelModel.Instance.CurWorldLevel));
		LguiUtil.Instance.SetLocalText(GetText(1), "LvString", new _003C_003Ez__ReadOnlySingleElementList<object>(WorldLevelModel.Instance.WorldLevelChangeTarget));
	}

	private void SetDescribeText()
	{
		string textById = TextConfig.Instance.GetTextById("WorldLevelINotice");
		GetText(2).SetText(textById ?? "", true);
	}

	private void OnCloseBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.WorldLevelChangeConfirmView);
	}

	private void OnCancelBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.WorldLevelChangeConfirmView);
	}

	private void OnConfirmBtnClick()
	{
		if (WorldLevelModel.Instance.CurWorldLevel > WorldLevelModel.Instance.WorldLevelChangeTarget)
		{
			if (((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity.GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
			{
				ScrollingTipsController.Instance.ShowTipsByText(TextConfig.Instance.GetTextById("WorldLevelDownReject") ?? "");
			}
			else
			{
				WorldLevelController.Instance.SendWorldLevelDownRequest();
			}
		}
		else
		{
			WorldLevelController.Instance.SendWorldLevelRegainRequest();
		}
		UiManager.Instance.CloseView(EUiViewName.WorldLevelChangeConfirmView);
	}
}
