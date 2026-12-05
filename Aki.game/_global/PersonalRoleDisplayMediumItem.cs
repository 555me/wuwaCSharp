using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PersonalRoleDisplayMediumItem : GridProxyAbstract<PersonalRoleDisplayContentData>
{
	public enum EComponent
	{
		EmptyItem,
		ItemBaseItem
	}

	private int RoleId;

	private MediumItemGrid? ItemBaseItem;

	private Action<int>? ClickItemCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ItemBaseItem = new MediumItemGrid();
		ItemBaseItem.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		ItemBaseItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		ItemBaseItem.BindOnExtendToggleRelease(OnClickItemBaseItem);
	}

	public override void Refresh(PersonalRoleDisplayContentData data, bool isSelected, int gridIndex)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		RoleId = data.RoleId;
		if (RoleId < 0)
		{
			GetItem(0).SetUIActive(true);
			ItemBaseItem.SetUiActive(visibility: false);
			return;
		}
		GetItem(0).SetUIActive(false);
		ItemBaseItem.SetUiActive(visibility: true);
		RoleSkinData roleOriginalSkinData = RoleSkinModel.Instance.GetRoleOriginalSkinData(RoleId, !data.IfOtherData);
		CharacterMediumItemGrid parameters = new CharacterMediumItemGrid
		{
			Data = RoleId,
			SkinId = roleOriginalSkinData.GetItemId(),
			ItemConfigId = RoleId,
			BottomText = RoleConfig.Instance.GetRoleName(roleOriginalSkinData.GetName())
		};
		ItemBaseItem.Apply(parameters);
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		ItemBaseItem.GetItemGridExtendToggle().SetToggleStateForce(val, false, false, false);
	}

	public void BindClickItemCallBack(Action<int> callback)
	{
		ClickItemCallBack = callback;
	}

	private void OnClickItemBaseItem(MediumItemGridExtendCallback _)
	{
		if (ClickItemCallBack != null)
		{
			ClickItemCallBack(RoleId);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		ItemBaseItem.GetItemGridExtendToggle().SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		ItemBaseItem.GetItemGridExtendToggle().SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
