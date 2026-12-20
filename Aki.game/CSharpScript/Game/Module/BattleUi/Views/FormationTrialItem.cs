using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationTrialItem : UiPanelBase
{
	private enum EFormationTrialItem
	{
		NameText,
		IconImg
	}

	private readonly bool[] ModeStates = new bool[2];

	private readonly string?[] ModeIcons = new string[2];

	private EFormationTrialItemMode CurrentMode = EFormationTrialItemMode.MaxCount;

	private string? NameHandle;

	private string? IconHandle;

	private bool TargetActive;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (!string.IsNullOrEmpty(NameHandle))
		{
			SetNameTextInternal(NameHandle);
		}
		NameHandle = null;
		if (!string.IsNullOrEmpty(IconHandle))
		{
			SetTrialIconInternal(IconHandle);
		}
		IconHandle = null;
		RefreshDisplayMode();
	}

	public override void SetActive(bool visibility)
	{
		if (TargetActive != visibility)
		{
			TargetActive = visibility;
			base.SetActive(visibility);
		}
	}

	public void EnableMode(EFormationTrialItemMode mode)
	{
		if (IsValidMode(mode))
		{
			ModeStates[(int)mode] = true;
			RefreshDisplayMode();
		}
	}

	public void DisableMode(EFormationTrialItemMode mode)
	{
		if (IsValidMode(mode))
		{
			ModeStates[(int)mode] = false;
			RefreshDisplayMode();
		}
	}

	public void SetMode(EFormationTrialItemMode mode, bool enable)
	{
		if (enable)
		{
			EnableMode(mode);
		}
		else
		{
			DisableMode(mode);
		}
	}

	public void SetNameText(string name)
	{
		ApplyNameText(name);
	}

	public void SetTrialIcon(string resourceId, EFormationTrialItemMode mode = EFormationTrialItemMode.Trail)
	{
		if (IsValidMode(mode))
		{
			ModeIcons[(int)mode] = resourceId;
			if (mode == CurrentMode)
			{
				ApplyTrialIcon(resourceId);
			}
		}
	}

	private void RefreshDisplayMode(bool isStart = false)
	{
		EFormationTrialItemMode topEnabledMode = GetTopEnabledMode();
		if (topEnabledMode != CurrentMode || (isStart && topEnabledMode != EFormationTrialItemMode.MaxCount))
		{
			CurrentMode = topEnabledMode;
			if (CurrentMode == EFormationTrialItemMode.MaxCount)
			{
				SetActive(visibility: false);
				return;
			}
			SetActive(visibility: true);
			ApplyTrialIcon(ModeIcons[(int)CurrentMode]);
		}
	}

	private EFormationTrialItemMode GetTopEnabledMode()
	{
		for (int num = 1; num >= 0; num--)
		{
			if (ModeStates[num])
			{
				return (EFormationTrialItemMode)num;
			}
		}
		return EFormationTrialItemMode.MaxCount;
	}

	private static bool IsValidMode(EFormationTrialItemMode mode)
	{
		if (mode >= EFormationTrialItemMode.Trail)
		{
			return mode < EFormationTrialItemMode.MaxCount;
		}
		return false;
	}

	private void ApplyNameText(string? name)
	{
		string text = name ?? string.Empty;
		if (InAsyncLoading())
		{
			NameHandle = text;
		}
		else
		{
			SetNameTextInternal(text);
		}
	}

	private void ApplyTrialIcon(string? resourceId)
	{
		if (!string.IsNullOrEmpty(resourceId))
		{
			if (InAsyncLoading())
			{
				IconHandle = resourceId;
			}
			else
			{
				SetTrialIconInternal(resourceId);
			}
		}
	}

	private void SetNameTextInternal(string name)
	{
		GetText(0).SetText(name, true);
	}

	private void SetTrialIconInternal(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
	}
}
