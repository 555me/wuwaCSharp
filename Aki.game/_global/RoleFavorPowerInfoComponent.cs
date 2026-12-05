using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class RoleFavorPowerInfoComponent : RoleFavorViewComponentBase
{
	private Nullable FavorRoleInfoConfig;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUINiagara)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnSetData(RoleFavorContentDataBase contentData)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (contentData.FavorContentType != EFavorContentType.ExperienceFile)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)79, "不支持的好感度类型", new ReadOnlySpan<(string, object)>(("favorTabType", (object)contentData.FavorContentType)));
		}
		else
		{
			FavorRoleInfoConfig = ((RoleFavorRoleInfoContentData)contentData).ConfigData;
		}
	}

	protected override void OnRefreshView()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (FavorRoleInfoConfig.HasValue)
		{
			UUIText text = GetText(0);
			LguiUtil.Instance.SetLocalText(text, "FavorPowerFile");
			UUIText? text2 = GetText(3);
			FavorRoleInfo value;
			if (text2 != null)
			{
				value = FavorRoleInfoConfig.Value;
				text2.ShowTextNew(value.TalentName);
			}
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				value = FavorRoleInfoConfig.Value;
				text3.ShowTextNew(value.TalentDoc);
			}
			UUIText? text4 = GetText(5);
			if (text4 != null)
			{
				value = FavorRoleInfoConfig.Value;
				text4.ShowTextNew(value.TalentCertification);
			}
		}
	}

	protected override void OnStart()
	{
		UUIText text = GetText(3);
		if (!TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.RegisterTextHyperlink(text, ETermExplanationViewType.Side, ETermExplanationReportType.RoleInfo, ETermExplanationViewAttachDirection.Left);
		}
		UUIText text2 = GetText(4);
		if (!TermExplanationController.Instance.IsUiTextRegistered(text2))
		{
			TermExplanationController.Instance.RegisterTextHyperlink(text2, ETermExplanationViewType.Side, ETermExplanationReportType.RoleInfo, ETermExplanationViewAttachDirection.Left);
		}
		UUIText text3 = GetText(5);
		if (!TermExplanationController.Instance.IsUiTextRegistered(text3))
		{
			TermExplanationController.Instance.RegisterTextHyperlink(text3, ETermExplanationViewType.Side, ETermExplanationReportType.RoleInfo, ETermExplanationViewAttachDirection.Left);
		}
	}

	protected override void OnBeforeDestroy()
	{
		FavorRoleInfoConfig = null;
		UUIText text = GetText(3);
		if (TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(text);
		}
		UUIText text2 = GetText(4);
		if (TermExplanationController.Instance.IsUiTextRegistered(text2))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(text2);
		}
		UUIText text3 = GetText(5);
		if (TermExplanationController.Instance.IsUiTextRegistered(text3))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(text3);
		}
	}
}
