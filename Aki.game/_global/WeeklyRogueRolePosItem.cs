using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueRolePosItem : GridProxyAbstract<IWeeklyRogueRolePosInfo>
{
	private enum EComponents
	{
		BtnSelf,
		TexRole,
		UpItem,
		ItemSkillBranch
	}

	private IWeeklyRogueRolePosInfo Info;

	public Action<RoleDataBase?>? OnBtnClickFunc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClick)) };
	}

	public override void Refresh(IWeeklyRogueRolePosInfo info, bool isSelected, int gridIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Info = info;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (info.Data == null)
		{
			SetRoleShow(bShow: false);
			GetItem(2).SetUIActive(false);
			return;
		}
		RoleDataBase data = info.Data;
		RoleInfo roleConfig = data.GetRoleConfig();
		int itemId = ((data.GetRoleSkinId() > 0) ? data.GetRoleSkinId() : roleConfig.SkinId);
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(itemId);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin value = roleSkinConfig.Value;
			SetTextureShowUntilLoaded(value.RoleHeadIconCircle, GetTexture(1));
			GetItem(2).SetUIActive(info.IsRecommend == true);
			int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(data.GetRoleId());
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(roleSkillBranchIndexInCurrentGamePlay > -1);
			}
			if (roleSkillBranchIndexInCurrentGamePlay > -1)
			{
				SetSkillBranchIconToLeft(roleSkillBranchIndexInCurrentGamePlay == 0);
			}
		}
	}

	private void SetRoleShow(bool bShow)
	{
		((UUIItem)GetTexture(1)).SetUIActive(bShow);
	}

	private void OnBtnClick()
	{
		OnBtnClickFunc?.Invoke(Info.Data);
	}

	private void SetSkillBranchIconToLeft(bool isLeft)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		FVector val = new FVector(0f, (float)((!isLeft) ? 180 : 0), 0f);
		FRotator val2 = FRotator.MakeFromEuler(ref val);
		if (item != null)
		{
			item.SetUIRelativeRotation(ref val2);
		}
	}
}
