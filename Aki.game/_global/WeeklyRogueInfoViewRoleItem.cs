using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueInfoViewRoleItem : GridProxyAbstract<int>
{
	private enum EWeeklyRogueInfoViewRoleItemDefine
	{
		TextureIcon,
		SpriteSelect,
		SpriteHover,
		SpriteNormal,
		ItemSkillBranch,
		ExtendToggle
	}

	public Action<int>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action<EToggleState>(OnClick)) };
	}

	public override void Refresh(int roleConfigId, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleConfigId);
		if (roleDataById != null)
		{
			RoleInfo roleConfig = roleDataById.GetRoleConfig();
			SetRoleSkinIcon(roleConfig.RoleHeadIconBig, GetTexture(0), roleDataById.GetRoleSkinId());
			roleConfig = roleDataById.GetRoleConfig();
			int qualityId = roleConfig.QualityId;
			UUISprite sprite = GetSprite(1);
			UUISprite sprite2 = GetSprite(2);
			UUISprite sprite3 = GetSprite(3);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_RoleIconBgUnCheckedUnHover{qualityId}");
			SetSpriteByPath(resourcePath, sprite3, setSize: false);
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath($"SP_RoleIconBgUnCheckedHover{qualityId}");
			SetSpriteByPath(resourcePath2, sprite2, setSize: false);
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath($"SP_RoleIconBgChecked{qualityId}");
			SetSpriteByPath(resourcePath3, sprite, setSize: false);
			RefreshSkillBranch(roleConfigId);
		}
	}

	private void OnClick(EToggleState toggleState)
	{
		OnSelectedCallback?.Invoke(GridIndex);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(5).SetToggleState((EToggleState)1, false, false, false);
		if (fireEvent)
		{
			OnSelectedCallback?.Invoke(GridIndex);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
	}

	public void RefreshSkillBranch(int roleId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		int roleCurrentBranchIndex = RoleModel.Instance.GetRoleCurrentBranchIndex(roleId);
		if (roleCurrentBranchIndex < 0)
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		int num = roleCurrentBranchIndex * 180;
		FVector val = new FVector(0f, 0f, (float)num);
		FRotator val2 = FRotator.MakeFromEuler(ref val);
		item.SetUIRelativeRotation(ref val2);
	}
}
