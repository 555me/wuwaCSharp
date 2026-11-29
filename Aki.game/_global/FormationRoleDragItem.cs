using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class FormationRoleDragItem : UiPanelBase
{
	private enum EChildType
	{
		RoleIconSpine = 2,
		RoleItem
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public virtual void RefreshRoleIcon(int configId, int roleSkinId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(configId);
		if (roleConfig.HasValue)
		{
			Nullable val = ((roleSkinId != 0) ? SkinConfig.Instance.GetRoleSkinConfig(roleSkinId) : ((Nullable)null));
			RoleInfo value;
			string formationSpineAtlas;
			RoleSkin value2;
			if (!val.HasValue)
			{
				value = roleConfig.Value;
				formationSpineAtlas = value.FormationSpineAtlas;
			}
			else
			{
				value2 = val.Value;
				formationSpineAtlas = value2.FormationSpineAtlas;
			}
			string atlasPath = formationSpineAtlas;
			string formationSpineSkeletonData;
			if (!val.HasValue)
			{
				value = roleConfig.Value;
				formationSpineSkeletonData = value.FormationSpineSkeletonData;
			}
			else
			{
				value2 = val.Value;
				formationSpineSkeletonData = value2.FormationSpineSkeletonData;
			}
			string skeletonPath = formationSpineSkeletonData;
			float[] array;
			if (!val.HasValue)
			{
				array = new float[3] { 0f, 0f, 1f };
			}
			else
			{
				value2 = val.Value;
				array = value2.SpineParam();
			}
			float[] param = array;
			UUIItem roleItem = GetItem(3);
			USpineSkeletonAnimationComponent roleSpine = GetSpine(2);
			UniTaskExtensions.ContinueWith(SetSpineAssetByPath(atlasPath, skeletonPath, roleSpine), (Action)(() =>
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				roleItem.SetAlpha(1f);
				roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				roleItem.SetAnchorOffsetX(param[0]);
				roleItem.SetAnchorOffsetY(param[1]);
				roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
			}));
		}
	}
}
