using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeRoleCategoryItem : GridProxyAbstract<FlagChallengeRoleCategoryItemData>
{
	private FlagChallengeRoleCategoryItemData? Data;

	private GenericLayout<FlagChallengeRoleMediumGridItem, RoleDataBase>? RoleLayout;

	private UUIInturnAnimController? AnimationController;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UUIGridLayout gridLayout = GetGridLayout(1);
		RoleLayout = new GenericLayout<FlagChallengeRoleMediumGridItem, RoleDataBase>((UUILayoutBase)(object)gridLayout, CreateRoleItem);
		UActorComponent componentByClass = ((UActorComponent)gridLayout).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		AnimationController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		EventSystem.Instance.Add<int>(EEventName.OnFlagChallengeRoleSelectCategoryUpdate, OnFlagChallengeRoleSelectCategoryUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeRoleSelectCategoryUpdate, (Delegate)new Action<int>(OnFlagChallengeRoleSelectCategoryUpdate));
	}

	public override void Refresh(FlagChallengeRoleCategoryItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, data.TitleKey);
		RoleLayout.RefreshByData(data.RoleList ?? new List<RoleDataBase>());
		UUIInturnAnimController? animationController = AnimationController;
		if (animationController != null)
		{
			animationController.Play("", -1, false);
		}
	}

	private FlagChallengeRoleMediumGridItem CreateRoleItem()
	{
		FlagChallengeRoleMediumGridItem flagChallengeRoleMediumGridItem = new FlagChallengeRoleMediumGridItem();
		flagChallengeRoleMediumGridItem.SetOnSelectRole(OnSelectRole);
		flagChallengeRoleMediumGridItem.SetCanSelectRole(CanSelectRole);
		return flagChallengeRoleMediumGridItem;
	}

	private bool CanSelectRole(int roleId, EToggleState state)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && Data.CanSelectRole != null)
		{
			return Data.CanSelectRole(roleId, state);
		}
		return true;
	}

	private void OnSelectRole(int roleId, EToggleState state)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && Data.OnSelectRole != null)
		{
			Data.OnSelectRole(roleId, state);
		}
		RoleLayout.RefreshWithoutDataSync();
	}

	private void OnFlagChallengeRoleSelectCategoryUpdate(int roleId)
	{
		if (Data == null || Data.RoleList == null)
		{
			return;
		}
		bool flag = false;
		foreach (RoleDataBase role in Data.RoleList)
		{
			if (role.GetDataId() == roleId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			RoleLayout.RefreshWithoutDataSync();
		}
	}

	public override object GetKey(FlagChallengeRoleCategoryItemData data, int displayIndex)
	{
		return (int)data.CategoryType;
	}
}
