using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchRandomEventItem : GridProxyAbstract<int>
{
	private class EItemComponent
	{
		public const int Toggle = 0;

		public const int Desc = 1;
	}

	private Action<int, int> ClickCallback;

	private int ChoiceId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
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
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			Style = ETermExplanationViewStyle.FloroRanch,
			ReportType = ETermExplanationReportType.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	public override void Refresh(int choiceId, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		ChoiceId = choiceId;
		Nullable floroRanchWeeklyChoiceById = FloroRanchConfig.Instance.GetFloroRanchWeeklyChoiceById(ChoiceId);
		if (floroRanchWeeklyChoiceById.HasValue)
		{
			FloroRanchWeeklyChoice value = floroRanchWeeklyChoiceById.Value;
			string desc = value.Desc;
			if (!string.IsNullOrEmpty(desc))
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(1);
				value = floroRanchWeeklyChoiceById.Value;
				instance.SetLocalTextNew(text, desc, value.NameParam());
			}
			else
			{
				UUIText? text2 = GetText(1);
				if (text2 != null)
				{
					text2.SetText(ChoiceId.ToString(), true);
				}
			}
		}
		else
		{
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.ShowTextNew("Farm_Skip");
			}
		}
	}

	public void BindClickCallback(Action<int, int> callback)
	{
		ClickCallback = callback;
	}

	private void OnClickToggle(EToggleState state)
	{
		ClickCallback(GridIndex, ChoiceId);
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(1));
	}
}
