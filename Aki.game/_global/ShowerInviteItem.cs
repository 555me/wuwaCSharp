using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShowerInviteItem : GridProxyAbstract<IShowerInviteItemData>
{
	private class EShowerInviteItemComponents
	{
		public const int Toggle = 0;

		public const int RoleNameText = 1;

		public const int FavorDesText = 2;

		public const int RoleItem = 3;

		public const int FavorLevelText = 4;

		public const int NumItem = 5;

		public const int NumText = 6;
	}

	private int RoleId;

	private RoleInstance? RoleInstance;

	private bool IsInFormation;

	private UUIExtendToggle? Toggle;

	private Action<RoleInstance>? RoleSelectCallback;

	private SmallItemGrid? ItemGrid;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(3)).GetOwner());
		Toggle = GetExtendToggle(0);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnStateChange.Add((Action<EToggleState>)OnClickToggle);
		}
	}

	public override void Refresh(IShowerInviteItemData data, bool isSelected, int gridIndex)
	{
		RoleInstance = data.RoleInstance;
		RoleId = data.RoleInstance.GetRoleId();
		IsInFormation = data.IsInFormation;
		RefreshState();
		CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
		{
			Data = RoleInstance,
			SkinId = RoleInstance.GetRoleSkinId(),
			ItemConfigId = RoleId,
			IsBlack = IsInFormation
		};
		ItemGrid?.Apply(parameters);
		ItemGrid?.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(RoleInstance.GetRoleRealName(), true);
		}
		int favorLevel = RoleInstance.GetFavorData().GetFavorLevel();
		((UUIItem)GetText(2)).SetUIActive(!IsInFormation);
		if (IsInFormation)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "CannotInviteInFormation");
			return;
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(favorLevel.ToString() ?? "", true);
		}
	}

	private void RefreshState()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (IsInFormation)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIExtendToggle? toggle = Toggle;
			if (toggle != null)
			{
				toggle.SetToggleStateForce((EToggleState)2, false, false, false);
			}
			return;
		}
		int rolePos = ShowerModel.Instance.GetRolePos(RoleInstance);
		if (rolePos != -1)
		{
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIText? text = GetText(6);
			if (text != null)
			{
				text.SetText((rolePos + 1).ToString(), true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
		if (ShowerModel.Instance.CheckRoleInCurPos(RoleInstance))
		{
			UUIExtendToggle? toggle2 = Toggle;
			if (toggle2 != null)
			{
				toggle2.SetToggleState((EToggleState)1, false, false, false);
			}
			return;
		}
		UUIExtendToggle? toggle3 = Toggle;
		if (toggle3 != null)
		{
			toggle3.SetToggleStateForce((EToggleState)0, false, true, false);
		}
		UUIExtendToggle? toggle4 = Toggle;
		AActor val = ((toggle4 != null) ? ((UActorComponent)toggle4).GetOwner() : null);
		if (val != null)
		{
			val.SetActorScale3D(new FVector(1f, 1f, 1f));
		}
	}

	public void BindRoleSelectCallback(Action<RoleInstance> callback)
	{
		RoleSelectCallback = callback;
	}

	private void OnClickToggle(EToggleState state)
	{
		RoleSelectCallback?.Invoke(RoleInstance);
	}
}
