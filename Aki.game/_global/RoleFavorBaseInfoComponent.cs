using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class RoleFavorBaseInfoComponent : RoleFavorViewComponentBase
{
	private int? RoleId = 0;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUINiagara))
		};
	}

	protected override void OnSetData(RoleFavorContentDataBase contentData)
	{
		RoleId = contentData.RoleId;
	}

	protected override void OnRefreshView()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleId.HasValue || RoleId == 0)
		{
			return;
		}
		UUIText text = GetText(0);
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(RoleId.Value);
		if (favorRoleInfoConfig.HasValue)
		{
			LguiUtil.Instance.SetLocalText(text, "FavorBaseInfo");
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(3);
			FavorRoleInfo value;
			if (text3 != null)
			{
				value = favorRoleInfoConfig.Value;
				text3.ShowTextNew(value.Sex);
			}
			UUIText? text4 = GetText(4);
			if (text4 != null)
			{
				value = favorRoleInfoConfig.Value;
				text4.ShowTextNew(value.Country);
			}
			UUIText? text5 = GetText(5);
			if (text5 != null)
			{
				value = favorRoleInfoConfig.Value;
				text5.ShowTextNew(value.Influence);
			}
			UUIText? text6 = GetText(6);
			if (text6 != null)
			{
				value = favorRoleInfoConfig.Value;
				text6.ShowTextNew(value.Info);
			}
		}
	}

	protected override void OnStart()
	{
		UUIText text = GetText(6);
		if (!TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.RegisterTextHyperlink(text, ETermExplanationViewType.Side, ETermExplanationReportType.RoleInfo, ETermExplanationViewAttachDirection.Left);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RoleId = null;
		UUIText text = GetText(6);
		if (TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(text);
		}
	}
}
