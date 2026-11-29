using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerRoleAvatarItem : UiPanelBase
{
	private static class EChildType
	{
		public const int Btn = 0;

		public const int TexRole = 1;

		public const int PnlCost = 2;

		public const int TxtNum = 3;

		public const int PnlUpArrow = 4;

		public const int PnlAvatar = 5;

		public const int PnlEmpty = 6;

		public const int PnlWarning = 7;

		public const int PnlEmptyRole = 8;

		public const int SprBuff = 9;

		public const int SprRoleTrial = 10;

		public const int PnlRedDot = 11;

		public const int SprCostIcon = 12;
	}

	private const string FatigueLackColorHex = "#ff4040";

	private const int TrialRoleMinId = 10000;

	private Nullable CostIconDefaultColor;

	private Action? ClickCallback;

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(12, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	protected override void OnStart()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(10);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUIItem? item4 = GetItem(11);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUISprite? sprite3 = GetSprite(12);
		CostIconDefaultColor = ((sprite3 != null) ? new Nullable(((UUIItem)sprite3).GetColor()) : ((Nullable)null));
	}

	public void Refresh(RoleTowerRoleAvatarData data)
	{
		bool flag = data.RoleId > 0;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (!flag)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUISprite? sprite = GetSprite(10);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUISprite? sprite2 = GetSprite(9);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		else
		{
			RefreshRoleIcon(data.RoleId);
			RefreshFatigue(data);
			UUISprite? sprite3 = GetSprite(10);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(RoleUtils.IsTrialRole(data.RoleId));
			}
			RefreshSkillBranch(data.RoleId);
			UUIItem? item5 = GetItem(7);
			if (item5 != null)
			{
				item5.SetUIActive(data.IsEquipLocked);
			}
		}
	}

	private void RefreshSkillBranch(int roleId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(9);
		if (sprite == null)
		{
			return;
		}
		int roleSkillBranchIdInGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInGamePlay(roleId, ESkillBranchCacheType.Mowing);
		int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(roleId, roleSkillBranchIdInGamePlay);
		bool flag = roleBranchIndexById > -1;
		if (flag && !RoleUtils.IsTrialRole(roleId))
		{
			int num;
			if (roleId <= 10000)
			{
				num = roleId;
			}
			else
			{
				TrialRoleInfo value = RoleConfig.Instance.GetTrialRoleConfig(roleId).Value;
				num = value.ParentId;
			}
			int roleId2 = num;
			flag = RoleModel.Instance.IsHasRole(roleId2);
		}
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			int num2 = ((roleBranchIndexById != 0) ? 180 : 0);
			FVector val = new FVector(0f, (float)num2, 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			((UUIItem)sprite).SetUIRelativeRotation(ref val2);
		}
	}

	private void RefreshRoleIcon(int roleId)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (texture == null)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			((UUIItem)texture).SetUIActive(false);
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.RoleAvatarItem 角色配置缺失(TODO 校准头像数据源)", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		int num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId() ?? 0;
		Nullable val = ((num > 0) ? SkinConfig.Instance.GetRoleSkinConfig(num) : ((Nullable)null));
		if (val.HasValue)
		{
			RoleSkin value = val.Value;
			SetRoleIconByRoleIdOrSkinId(value.RoleHeadIconCircle, texture, roleId, num);
		}
		else
		{
			RoleInfo value2 = roleConfig.Value;
			SetRoleIcon(value2.RoleHeadIconCircle, texture, roleId);
		}
	}

	private void RefreshFatigue(RoleTowerRoleAvatarData data)
	{
		UUIItem? item = GetItem(2);
		UUIText text = GetText(3);
		bool flag = data.Slot == ERoleTowerSlotType.Assist1 || data.Slot == ERoleTowerSlotType.Assist2;
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag && text != null)
		{
			text.SetRichText(true);
			text.SetText(data.Fatigue.ToString(), true);
			bool flag2 = data.Fatigue < data.FatigueCost;
			if (flag2)
			{
				text.SetText($"<color={"#ff4040"}>{data.Fatigue}</color>", true);
			}
			RefreshCostIconColor(flag2);
		}
	}

	private void RefreshCostIconColor(bool lack)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(12);
		if (sprite != null)
		{
			if (lack)
			{
				((UUIItem)sprite).SetColor(FColor.FromHex("#ff4040"));
			}
			else if (CostIconDefaultColor.HasValue)
			{
				((UUIItem)sprite).SetColor(CostIconDefaultColor.Value);
			}
		}
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}
}
