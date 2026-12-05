using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolExamOptionItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int TogOption = 0;

		public const int TxtContent = 1;

		public const int SpriteBg = 2;

		public const int PanelCorrect = 3;

		public const int PanelWrong = 4;
	}

	public Action<int, int>? OnClickChoiceBack;

	public Func<bool>? CanSelectFunc;

	private int ChoiceId;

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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogOptionStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanChoiceChange);
	}

	private bool OnCanChoiceChange()
	{
		return CanSelectFunc?.Invoke() ?? true;
	}

	public override void Refresh(int choiceId, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		ChoiceId = choiceId;
		Nullable examChoice = SolarSchoolConfig.Instance.GetExamChoice(ChoiceId);
		if (examChoice.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			SolarSchoolExamChoice value = examChoice.Value;
			instance.SetLocalTextNew(text, value.TextKey);
			SetToggleState(isSelected);
		}
	}

	public void ShowCorrectness()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable examChoice = SolarSchoolConfig.Instance.GetExamChoice(ChoiceId);
		if (examChoice.HasValue)
		{
			SolarSchoolExamChoice value = examChoice.Value;
			bool isCorrect = value.IsCorrect;
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(isCorrect);
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(!isCorrect);
			}
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnTogOptionStateChanged(EToggleState state)
	{
		OnClickChoiceBack?.Invoke(GridIndex, ChoiceId);
	}
}
