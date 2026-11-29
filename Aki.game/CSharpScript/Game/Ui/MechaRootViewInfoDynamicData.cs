using System;
using Aki.Config;

namespace CSharpScript.Game.Ui;

public class MechaRootViewInfoDynamicData : ViewInfoDynamicData, IViewInfoDynamicSceneData
{
	public string? GetSceneId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int currentSceneId = MechaSystemModel.Instance.GetCurrentSceneId();
		Nullable mechaSceneConfig = MechaSystemConfig.Instance.GetMechaSceneConfig(currentSceneId);
		if (mechaSceneConfig.HasValue)
		{
			MechaScene value = mechaSceneConfig.Value;
			return value.SceneId;
		}
		return null;
	}
}
