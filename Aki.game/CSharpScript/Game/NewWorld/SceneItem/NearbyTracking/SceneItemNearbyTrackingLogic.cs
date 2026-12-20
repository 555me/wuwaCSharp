using System;
using Aki.Config;

namespace CSharpScript.Game.NewWorld.SceneItem.NearbyTracking;

public static class SceneItemNearbyTrackingLogic
{
	public static string? GetNearbyTrackingTexturePath(string name)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("ENearbyTrackingTexture." + name, true);
		if (!config.HasValue)
		{
			return null;
		}
		GlobalConfigFromCsv valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Value;
	}
}
