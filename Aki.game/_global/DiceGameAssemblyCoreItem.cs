using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameAssemblyCoreItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int TexIcon = 1;

		public const int TexIconPoint = 2;

		public const int SprChange = 3;
	}

	private bool Selected;

	internal Action? OnClick;

	internal bool ShowChangeIndicator;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		ApplySelected();
		OnClick?.Invoke();
	}

	internal void Refresh(int configId, bool useEffectiveLevel = true, int activityId = 0, int level = 0)
	{
		UUITexture texture = GetTexture(1);
		string text = (useEffectiveLevel ? DiceGameModel.Instance.GetEffectiveCoreBadgeIcon(configId, activityId) : DiceGamePresentationConfig.GetCoreBadgeIcon(configId, level));
		bool flag = !string.IsNullOrEmpty(text);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(text, texture);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(OnClick != null);
		}
		ApplyMarkVisible();
	}

	internal void SetSelected(bool selected)
	{
		Selected = selected;
		ApplySelected();
	}

	protected override void OnAfterShow()
	{
		ApplyMarkVisible();
		ApplySelected();
	}

	private void ApplySelected()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(Selected ? 1 : 0), false, false, false);
		}
	}

	private void ApplyMarkVisible()
	{
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(ShowChangeIndicator);
		}
	}
}
