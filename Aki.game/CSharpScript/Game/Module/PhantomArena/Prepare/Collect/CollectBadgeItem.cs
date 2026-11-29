using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectBadgeItem : GridProxyAbstract<int>
{
	private static class EComponents
	{
		public const int ToggleBadge = 0;

		public const int PanelLock = 1;

		public const int SpriteLock = 2;

		public const int PanelUnlock = 3;

		public const int SpriteUnlock = 4;

		public const int TextName = 5;
	}

	private int BadgeId;

	public Action<int> CallbackClickBadge;

	public Func<int, EToggleState, bool> CallbackCanChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickBadge)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanChange);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		BadgeId = data;
		bool flag = PhantomArenaModel.Instance.IsBadgeUnlock(data);
		GetItem(1).SetUIActive(!flag);
		GetItem(3).SetUIActive(flag);
		PhantomBattleBadge phantomBattleBadgeById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), phantomBattleBadgeById.Name);
		SetSpriteByPath(phantomBattleBadgeById.ShowIcon, GetSprite(4), setSize: false);
		SetSpriteByPath(phantomBattleBadgeById.ShowIcon, GetSprite(2), setSize: false);
		SetSelected(isSelected);
	}

	private void OnClickBadge(EToggleState toggleState)
	{
		if (CallbackClickBadge != null && BadgeId > 0)
		{
			CallbackClickBadge(BadgeId);
		}
	}

	private bool OnCanChange()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackCanChange != null && BadgeId > 0)
		{
			EToggleState toggleState = GetExtendToggle(0).GetToggleState();
			return CallbackCanChange(BadgeId, toggleState);
		}
		return false;
	}

	private void SetSelected(bool isSelected)
	{
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return BadgeId;
	}
}
