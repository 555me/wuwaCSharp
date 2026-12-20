using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Utils;

public class UiRoleUtils
{
	public static void PlayRoleChangeEffect(TsUiSceneRoleActor roleActor)
	{
		if (roleActor == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)16, "PlayRoleChangeEffect roleActor is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiModelBase model = roleActor.Model;
		if (model != null)
		{
			UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = model.CheckGetComponent<UiModelRenderingMaterialComponent>();
			string effectPath = EffectUtil.GetEffectPath("ChangeRoleMaterialController");
			PD_CharacterControllerData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<PD_CharacterControllerData_C>(effectPath);
			if (loadedAsset != null)
			{
				uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(loadedAsset);
			}
			UiModelUtil.Instance.PlayEffectOnRoot(model, "ChangeRoleEffect");
		}
	}

	public static void PlayRoleLevelUpEffect(TsUiSceneRoleActor roleActor)
	{
		if (roleActor == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)16, "PlayRoleLevelUpEffect roleActor is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiModelBase model = roleActor.Model;
		UiModelUtil.Instance.SetRenderingMaterial(model, "RoleLevelUpMaterialController");
		UiModelUtil.Instance.PlayEffectOnRoot(model, "RoleLevelUpEffect");
	}

	public static void PlayRoleBreachFinishEffect(TsUiSceneRoleActor roleActor)
	{
		if (roleActor == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)16, "PlayRoleBreachFinishEffect roleActor is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiModelBase model = roleActor.Model;
		UiModelUtil.Instance.SetRenderingMaterial(model, "RoleBreachFinishMaterialController");
		UiModelUtil.Instance.PlayEffectOnRoot(model, "RoleBreachFinishEffect");
	}

	public static bool IsAlwaysEnableReflectionRole(int roleId)
	{
		if (roleId <= 0)
		{
			return false;
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("UiRoleAlwaysEnableReflection");
		if (intArrayConfig == null)
		{
			return false;
		}
		for (int i = 0; i < intArrayConfig.Count; i++)
		{
			if (intArrayConfig[i] == roleId)
			{
				return true;
			}
		}
		return false;
	}
}
