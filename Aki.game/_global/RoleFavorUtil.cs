using System;
using Aki.Config;
using CSharpScript.Game.Module.RoleLangCustomModel;

public class RoleFavorUtil
{
	public static string GetCurLanguageCvName(int roleId)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(roleId);
		if (!favorRoleInfoConfig.HasValue)
		{
			return "";
		}
		int roleLangType = RoleLangCustomModel.Instance.GetRoleLangType(roleId);
		FavorRoleInfo value;
		switch (LanguageSystem.Instance.GetLanguageDefineByType(roleLangType).AudioCode)
		{
		case "zh":
			value = favorRoleInfoConfig.Value;
			return value.CVNameCn;
		case "ja":
			value = favorRoleInfoConfig.Value;
			return value.CVNameJp;
		case "en":
			value = favorRoleInfoConfig.Value;
			return value.CVNameEn;
		case "ko":
			value = favorRoleInfoConfig.Value;
			return value.CVNameKo;
		default:
			value = favorRoleInfoConfig.Value;
			return value.CVNameCn;
		}
	}
}
