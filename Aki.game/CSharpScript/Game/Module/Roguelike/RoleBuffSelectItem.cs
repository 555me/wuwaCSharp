using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoleBuffSelectItem : GridProxyAbstract<RogueGainEntry>
{
	public static class ERoleBuffSelectItemCom
	{
		public const int SelfToggle = 0;

		public const int DescText = 1;

		public const int SpriteIcon = 2;

		public const int TxtName = 3;

		public const int NewItem = 4;

		public const int BtnDetail = 5;

		public const int TxtClassify = 6;
	}

	public RogueGainEntry? RogueGainEntry;

	private Action<int, bool>? ToggleStateChangeCallback;

	public Action<int>? OnClickBtnDetailCallback;

	public override void Refresh(RogueGainEntry data, bool isSelected, int gridIndex)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Update(data);
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
	}

	public void Update(RogueGainEntry rogueGainEntry)
	{
		RogueGainEntry = rogueGainEntry;
		RefreshPanel();
	}

	public void SetToggleStateChangeCallback(Action<int, bool> callback)
	{
		ToggleStateChangeCallback = callback;
	}

	public bool IsSelect()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(0).GetToggleState() == 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(SelfToggle));
		num++;
		span2[num] = (5, new Action(OnClickBtnDetail));
		BtnBindInfo = list2;
	}

	private void SelfToggle(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ToggleStateChangeCallback?.Invoke(GridIndex, (int)state == 1);
	}

	private void OnClickBtnDetail()
	{
		OnClickBtnDetailCallback?.Invoke(GridIndex);
	}

	public void RefreshPanel()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueCharacterBuffConfig = RoguelikeConfig.Instance.GetRogueCharacterBuffConfig(RogueGainEntry.ConfigId);
		if (!rogueCharacterBuffConfig.HasValue)
		{
			return;
		}
		RogueCharacterBuff value;
		if (RoguelikeModel.Instance.GetDescModel() == EDescModel.SIMPLE)
		{
			UUIText? text = GetText(1);
			value = rogueCharacterBuffConfig.Value;
			text.ShowTextNew(value.AffixDescSimple);
		}
		else
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = rogueCharacterBuffConfig.Value;
			string affixDesc = value.AffixDesc;
			value = rogueCharacterBuffConfig.Value;
			instance.SetLocalTextNew(text2, affixDesc, value.AffixDescParam());
		}
		UUIText? text3 = GetText(3);
		value = rogueCharacterBuffConfig.Value;
		text3.ShowTextNew(value.AffixTitle);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("RogueCharacterBuff_Type", (string)null);
		StringBuilder stringBuilder = new StringBuilder();
		value = rogueCharacterBuffConfig.Value;
		foreach (string item in value.AffixTypeListIter())
		{
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(item, (string)null);
			stringBuilder.Append(StringUtils.Format(localTextNew, new string[1] { localTextNew2 }));
		}
		value = rogueCharacterBuffConfig.Value;
		if (value.AffixTypeListLength > 0)
		{
			GetText(6).ShowTextNew(stringBuilder.ToString());
			((UUIItem)GetText(6)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetText(6)).SetUIActive(false);
		}
		value = rogueCharacterBuffConfig.Value;
		SetSpriteByPath(value.AffixIcon, GetSprite(2), setSize: false);
		GetItem(4).SetUIActive(RogueGainEntry.IsNew);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}
}
