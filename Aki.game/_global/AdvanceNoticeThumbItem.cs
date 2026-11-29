using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AdvanceNoticeThumbItem : GridProxyAbstract<AdvanceNoticeThumbItemData>
{
	private class EComponent
	{
		public const int ItemToggle = 0;

		public const int ItemTexture = 1;

		public const int NameText = 2;

		public const int LineItem = 3;

		public const int SpriteArrow = 4;

		public const int SpriteSele = 5;
	}

	private AdvanceNoticeThumbItemData? Data;

	public Action<AdvanceNoticeThumbItemData, int>? OnItemToggleClickDelegate;

	public Func<AdvanceNoticeThumbItemData, int, bool>? CanItemToggleChangeDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnItemToggleClickInternal)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanItemToggleChangeInternal);
	}

	public override void Refresh(AdvanceNoticeThumbItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		SetTextureByPath(data.BgTexturePath, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.NameTextId);
		GetItem(3).SetUIActive(data.ShowLine);
		RefreshToggleState(data.IsSelected);
	}

	private void OnItemToggleClickInternal(EToggleState _)
	{
		if (Data != null)
		{
			OnItemToggleClickDelegate?.Invoke(Data, GridIndex);
		}
	}

	public void RefreshToggleState(bool isSelected)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(4)).SetUIActive(isSelected);
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
	}

	private bool CanItemToggleChangeInternal()
	{
		if (Data == null)
		{
			return false;
		}
		return CanItemToggleChangeDelegate?.Invoke(Data, GridIndex) ?? true;
	}
}
