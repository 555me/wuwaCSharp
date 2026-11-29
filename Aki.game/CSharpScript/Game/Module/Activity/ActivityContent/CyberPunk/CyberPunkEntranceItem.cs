using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkEntranceItem : UiPanelBase
{
	private static class EEntranceComponent
	{
		public const int Button = 0;

		public const int LockIcon = 1;

		public const int UnLockIcon = 2;

		public const int FinishedIcon = 3;

		public const int TxtNum = 4;

		public const int RedDot = 5;
	}

	private Action? ClickCallback;

	private Action? LockClickCallback;

	private readonly List<ERedDotName> RedDotNames = new List<ERedDotName>();

	private readonly Dictionary<ERedDotName, bool> RedDotStates = new Dictionary<ERedDotName, bool>();

	private bool IsLocked;

	private bool IsFinished;

	private int ConfigId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (ERedDotName redDotName in RedDotNames)
		{
			RedDotController.Instance.UnBindGivenUi(redDotName, GetItem(5));
		}
		RedDotNames.Clear();
		RedDotStates.Clear();
	}

	public void SetOnClick(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetOnLockClick(Action callback)
	{
		LockClickCallback = callback;
	}

	public void SetConfig(EdgeRunnerUnlock config)
	{
		ConfigId = config.Id;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public void SetLocked(bool locked)
	{
		IsLocked = locked;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(locked);
		}
		UpdateIconVisibility();
	}

	public void SetNumText(string text)
	{
		UUIText text2 = GetText(4);
		if (text2 == null)
		{
			return;
		}
		string[] array = text.Split('/');
		if (array.Length != 2)
		{
			text2.SetText(text, true);
			return;
		}
		string text3 = array[0];
		string text4 = array[1];
		int num = int.Parse(text3);
		int num2 = int.Parse(text4);
		string value = EProgressTextColorHelper.ToColorString(EProgressTextColor.InProgress);
		if (num == 0)
		{
			value = EProgressTextColorHelper.ToColorString(EProgressTextColor.Zero);
		}
		else if (num == num2)
		{
			value = EProgressTextColorHelper.ToColorString(EProgressTextColor.Completed);
			SetFinished(finished: true);
		}
		string text5 = $"<color=#{value}>{text3}</color>/{text4}";
		text2.SetText(text5, true);
	}

	public void SetFinished(bool finished)
	{
		IsFinished = finished;
		UpdateIconVisibility();
	}

	public void Refresh(bool locked, string numText)
	{
		SetLocked(locked);
		SetNumText(numText);
	}

	public void BindRedDot(ERedDotName redDotName)
	{
		if (!RedDotNames.Contains(redDotName))
		{
			RedDotNames.Add(redDotName);
			RedDotStates[redDotName] = false;
			RedDotController.Instance.BindRedDot(redDotName, GetItem(5), (bool state, int _) =>
			{
				RedDotStates[redDotName] = state;
				UpdateRedDotVisibility();
			});
		}
	}

	private void UpdateRedDotVisibility()
	{
		bool uIActive = false;
		foreach (bool value in RedDotStates.Values)
		{
			if (value)
			{
				uIActive = true;
				break;
			}
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void UpdateIconVisibility()
	{
		if (IsLocked)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
		else if (IsFinished)
		{
			UUIItem? item4 = GetItem(1);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIItem? item5 = GetItem(2);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(3);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item7 = GetItem(1);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			UUIItem? item8 = GetItem(2);
			if (item8 != null)
			{
				item8.SetUIActive(true);
			}
			UUIItem? item9 = GetItem(3);
			if (item9 != null)
			{
				item9.SetUIActive(false);
			}
		}
	}

	private void OnClickButton()
	{
		if (IsLocked)
		{
			LockClickCallback?.Invoke();
		}
		else
		{
			ClickCallback?.Invoke();
		}
	}
}
