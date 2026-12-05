using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class BuffGridItem : GridProxyAbstract<BuffGridItemData>
{
	private class EBuffScrollItemComponent
	{
		public const int Toggle = 0;

		public const int BuffTexture = 1;

		public const int BuffName = 2;

		public const int BuffDesc = 3;

		public const int SelectedTag = 4;
	}

	private BuffScrollItemData? CurrentData;

	[StaticVariableRuleIgnore]
	private static Regex regex = new Regex("\\[(.*?)\\]");

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private bool CanClickLikeToggle()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentData == null)
		{
			return false;
		}
		if ((int)CurrentData.State == 2 && (int)GetExtendToggle(0).GetToggleState() == 0)
		{
			return true;
		}
		return CurrentData.CheckClickAble(CurrentData);
	}

	private void OnClickToggle(EToggleState state)
	{
		CurrentData.OnClickToggle(CurrentData);
	}

	public void SetToggleActiveState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(state);
	}

	public override void Refresh(BuffGridItemData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data.BuffScrollItemData1;
		if ((int)data.BuffScrollItemData1.State != 3)
		{
			BuffScrollItemData? buffScrollItemData = data.BuffScrollItemData1;
			EToggleState val = (EToggleState)((buffScrollItemData != null && buffScrollItemData.Selected) ? 1 : 0);
			GetExtendToggle(0).SetToggleState(val, false, false, false);
			RefreshName();
			RefreshDesc();
			RefreshBuffTexture();
			RefreshSelectedTag();
		}
	}

	private void RefreshSelectedTag()
	{
		GetItem(4).SetUIActive(CurrentData.SelectedAtStart);
	}

	private void RefreshName()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossRushBuffConfigById = BossRushConfig.Instance.GetBossRushBuffConfigById(CurrentData.BuffId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		BossRushBuff value = bossRushBuffConfigById.Value;
		instance.SetLocalTextNew(text, value.Name);
	}

	private void RefreshDesc()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossRushBuffConfigById = BossRushConfig.Instance.GetBossRushBuffConfigById(CurrentData.BuffId);
		List<string> list = new List<string>();
		BossRushBuff value = bossRushBuffConfigById.Value;
		foreach (string item in value.DescriptionParamIter())
		{
			Match match = regex.Match(item);
			if (match.Success && match.Groups.Count > 1)
			{
				list.AddRange(match.Groups[1].Value.Split(','));
			}
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		value = bossRushBuffConfigById.Value;
		instance.SetLocalTextNew(text, value.Description, list.ToArray());
	}

	private void RefreshBuffTexture()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		BossRushBuff value = BossRushConfig.Instance.GetBossRushBuffConfigById(CurrentData.BuffId).Value;
		string texture = value.Texture;
		SetTextureByPath(texture, GetTexture(1));
	}
}
