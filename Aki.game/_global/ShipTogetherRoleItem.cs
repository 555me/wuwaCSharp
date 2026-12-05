using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShipTogetherRoleItem : GridProxyAbstract<IShipTogetherRoleItemData>
{
	private class EChildType
	{
		public const int Toggle = 0;

		public const int NameText = 1;

		public const int FavorDesText = 2;

		public const int FavorLevelText = 3;

		public const int RoleItem = 4;
	}

	private int RoleId;

	private SmallItemGrid? ItemGrid;

	private UUIExtendToggle? Toggle;

	private Action<UUIExtendToggle?, int>? OnClickToggleCallBack;

	private bool IsInFormation;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(4)).GetOwner());
		Toggle = GetExtendToggle(0);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnStateChange.Add((Action<EToggleState>)OnClickToggle);
		}
	}

	public override void Refresh(IShipTogetherRoleItemData data, bool isSelected, int gridIndex)
	{
		RoleInstance roleInstance = data.RoleInstance;
		RoleId = roleInstance.GetRoleId();
		IsInFormation = data.IsInFormation;
		RefreshState();
		CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
		{
			Data = data,
			SkinId = roleInstance.GetRoleSkinId(),
			ItemConfigId = RoleId,
			IsBlack = IsInFormation
		};
		ItemGrid?.Apply(parameters);
		ItemGrid?.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(roleInstance.GetRoleRealName(), true);
		}
		int favorLevel = roleInstance.GetFavorData().GetFavorLevel();
		((UUIItem)GetText(2)).SetUIActive(!IsInFormation);
		if (IsInFormation)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "CannotInviteInFormation");
			return;
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(favorLevel.ToString() ?? "", true);
		}
	}

	public void BindOnClickToggleCallBack(Action<UUIExtendToggle?, int> func)
	{
		OnClickToggleCallBack = func;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			OnClickToggleCallBack?.Invoke(Toggle, RoleId);
		}
		else if ((int)state == 0)
		{
			OnClickToggleCallBack?.Invoke(null, 0);
		}
	}

	private void RefreshState()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (IsInFormation)
		{
			UUIExtendToggle? toggle = Toggle;
			if (toggle != null)
			{
				toggle.SetToggleState((EToggleState)2, false, false, false);
			}
		}
		else if (RoleId == ShipTogetherModel.Instance.CurrentSelectTogetherRoleId)
		{
			UUIExtendToggle? toggle2 = Toggle;
			if (toggle2 != null)
			{
				toggle2.SetToggleStateForce((EToggleState)1, true, false, false);
			}
		}
		else
		{
			UUIExtendToggle? toggle3 = Toggle;
			if (toggle3 != null)
			{
				toggle3.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}
}
