using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoSpecialView : UiPanelBase
{
	private class EComponent
	{
		public const int SpecialItemLayout = 0;
	}

	private GenericLayout<RoguelikeSelectSpecialItem, RogueGainEntry>? SpecialItemLayout;

	public UiBehaviorLevelSequence? UiViewSequence;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	protected override void OnStart()
	{
		SpecialItemLayout = new GenericLayout<RoguelikeSelectSpecialItem, RogueGainEntry>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateSpecialItem);
	}

	public void Refresh(List<RogueGainEntry> specialDataList)
	{
		List<RogueGainEntry> list = NoLinq.ToList<RogueGainEntry>((IEnumerable<RogueGainEntry>)specialDataList);
		list.Sort(SortSpecialItem);
		SpecialItemLayout.RefreshByData(list);
	}

	private int SortSpecialItem(RogueGainEntry a, RogueGainEntry b)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Nullable roguelikeSpecialConfig = RoguelikeConfig.Instance.GetRoguelikeSpecialConfig(a.ConfigId);
		Nullable roguelikeSpecialConfig2 = RoguelikeConfig.Instance.GetRoguelikeSpecialConfig(b.ConfigId);
		Nullable val;
		RougeMiraclecreation value;
		if (!roguelikeSpecialConfig.HasValue)
		{
			val = null;
		}
		else
		{
			RoguelikeConfig instance = RoguelikeConfig.Instance;
			value = roguelikeSpecialConfig.Value;
			val = instance.GetRoguelikeMiraclecreationColorConfig(value.ColorType);
		}
		Nullable val2 = val;
		Nullable val3;
		if (!roguelikeSpecialConfig2.HasValue)
		{
			val3 = null;
		}
		else
		{
			RoguelikeConfig instance2 = RoguelikeConfig.Instance;
			value = roguelikeSpecialConfig2.Value;
			val3 = instance2.GetRoguelikeMiraclecreationColorConfig(value.ColorType);
		}
		Nullable val4 = val3;
		int num;
		RougeMiraclecreationColor valueOrDefault;
		if (!val2.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = val2.GetValueOrDefault();
			num = valueOrDefault.Sort;
		}
		int num2 = num;
		int num3;
		if (!val4.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = val4.GetValueOrDefault();
			num3 = valueOrDefault.Sort;
		}
		return num3 - num2;
	}

	private RoguelikeSelectSpecialItem CreateSpecialItem()
	{
		return new RoguelikeSelectSpecialItem(OnClickRoguelikeSpecialItem);
	}

	private void OnClickRoguelikeSpecialItem(RoguelikeSelectSpecialItem item, RogueGainEntry data)
	{
		item.SetSelect(state: false);
		UiManager.Instance.OpenView(EUiViewName.RoguelikeSpecialDetailView, new object[2] { data, null });
	}
}
