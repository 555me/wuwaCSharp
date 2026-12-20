using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

internal class RoleTeachingPopupDungeonItem(int currentDungeonId, Func<bool> canInteract, Action<int, int> onSelected) : GridProxyAbstract<DungeonDetection>
{
	private enum EComponent
	{
		Toggle,
		NameText,
		StateBackground,
		StateText,
		DungeonIcon
	}

	private const string COMPLETE_TEXT_KEY = "RoleTeaching_PopupComplete";

	private const string IN_PROGRESS_TEXT_KEY = "RoleTeaching_PopupInProgress";

	private const string INCOMPLETE_TEXT_KEY = "RoleTeaching_PopupIncomplete";

	private DungeonDetection Data;

	private bool Selected;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanChange);
		((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("#182B34"));
	}

	public override void Refresh(DungeonDetection data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetSpriteByPath(data.BigIcon, GetSprite(4), setSize: false);
		RefreshCompletion();
		SetSelected(isSelected);
	}

	private void RefreshCompletion()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ExchangeRewardModel.Instance.IsFinishInstance(Data.SubDungeonId);
		bool flag2 = Data.SubDungeonId == currentDungeonId;
		string textStringId;
		string text;
		string text2;
		string text3;
		if (flag)
		{
			textStringId = "RoleTeaching_PopupComplete";
			text = "#FFFFFF";
			text2 = "#242827E3";
			text3 = "#22CB9D";
		}
		else if (flag2)
		{
			textStringId = "RoleTeaching_PopupInProgress";
			text = "#F8FFBD";
			text2 = "#5E3D0EFF";
			text3 = "#E4CE39";
		}
		else
		{
			textStringId = "RoleTeaching_PopupIncomplete";
			text = "#162A32";
			text2 = "#A56566CC";
			text3 = "#E35960";
		}
		UUIText text4 = GetText(3);
		text4.SetFontSize(36f);
		((UUIItem)text4).SetColor(FColor.FromHex(text));
		text4.outlineSize = 2;
		text4.SetFontOutlineColor(FColor.FromHex(text2));
		LguiUtil.Instance.SetLocalTextNew(text4, textStringId);
		((UUIItem)GetSprite(2)).SetColor(FColor.FromHex(text3));
	}

	private bool CanChange()
	{
		if (canInteract())
		{
			return !Selected;
		}
		return false;
	}

	private void OnToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			onSelected(GridIndex, Data.Id);
		}
	}

	private void SetSelected(bool value)
	{
		Selected = value;
		GetExtendToggle(0).SetToggleStateForce((EToggleState)(value ? 1 : 0), false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(value: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(value: false);
	}

	public override object GetKey(DungeonDetection data, int displayIndex)
	{
		return data.Id;
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
	}
}
