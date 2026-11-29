using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeModeRowView : UiPanelBase
{
	public class EChildType
	{
		public const int RowToggle = 0;

		public const int RowSprite = 1;

		public const int TextA = 2;

		public const int TextB = 3;
	}

	public ChangeKeyModeRowData? ChangeKeyModeRowData;

	private Action<ChangeModeRowView>? OnSelected;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		OnSelected = null;
		ChangeKeyModeRowData = null;
	}

	public void Refresh(ChangeKeyModeRowData changeKeyModeRowData)
	{
		ChangeKeyModeRowData = changeKeyModeRowData;
		RefreshRawSprite();
		RefreshDescription();
	}

	private void RefreshRawSprite()
	{
		if (ChangeKeyModeRowData != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(ChangeKeyModeRowData.SpriteResourceId);
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
		}
	}

	private void RefreshDescription()
	{
		if (ChangeKeyModeRowData != null)
		{
			UUIText text = GetText(2);
			UUIText text2 = GetText(3);
			LguiUtil.Instance.SetLocalTextNew(text, ChangeKeyModeRowData.DescriptionA, ChangeKeyModeRowData.DescriptionParametersA ?? Array.Empty<object>());
			LguiUtil.Instance.SetLocalTextNew(text2, ChangeKeyModeRowData.DescriptionB, ChangeKeyModeRowData.DescriptionParametersB ?? Array.Empty<object>());
		}
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (ChangeKeyModeRowData != null && (int)state == 1)
		{
			OnSelected?.Invoke(this);
		}
	}

	public void BindOnSelected(Action<ChangeModeRowView> onSelected)
	{
		OnSelected = onSelected;
	}

	public void SetSelected(bool bSelected)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (bSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}
}
