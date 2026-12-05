using System;
using Aki.Protocol;

[FloroRanchEntityComponent(EFloroRanchEntityComponent.FloroRanchTerrainDataComponent)]
public class FloroRanchTerrainDataComponent : FloroRanchEntityDataBaseComponent
{
	public FloroRanchTerrainData? TerrainData;

	public override void RefreshEntityData(FloroRanchPlayUnit entityData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((int)entityData.Type != 0)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanchTerrainDataComponent刷新数据类型错误", new ReadOnlySpan<(string, object)>(("EntityType", (object)entityData.Type)));
			return;
		}
		FloroRanchTerrainData floroRanchTerrain = FloroRanchModel.Instance.GetFloroRanchTerrain(entityData.Id);
		TerrainData = floroRanchTerrain;
	}

	public override string Info()
	{
		return "Name:" + TerrainData.Name;
	}

	public override string DebugInfo()
	{
		return TerrainData.Name ?? "";
	}
}
