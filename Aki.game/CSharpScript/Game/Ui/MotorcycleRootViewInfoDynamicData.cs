using System;
using Aki.Config;

namespace CSharpScript.Game.Ui;

public class MotorcycleRootViewInfoDynamicData : ViewInfoDynamicData, IViewInfoDynamicSceneData
{
	public string? GetSceneId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int currentSceneId = MotorcycleDiyModel.Instance.GetCurrentSceneId();
		Nullable motorSceneConfig = MotorDiyConfig.Instance.GetMotorSceneConfig(currentSceneId);
		if (motorSceneConfig.HasValue)
		{
			MotorScene value = motorSceneConfig.Value;
			return value.SceneId;
		}
		return null;
	}
}
