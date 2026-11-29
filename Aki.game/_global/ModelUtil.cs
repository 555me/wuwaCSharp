using System;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.UiModel.Struct;
using UnrealEngine;

public static class ModelUtil
{
	public static SModelConfig? GetModelConfig(int modelId)
	{
		return DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, modelId.ToString());
	}

	public static SUiModelRotateSetting? GetUiModelRotateSettings(string rowName)
	{
		return DataTableUtil.GetDataTableRowFromName<SUiModelRotateSetting>(EDataTable.UiModelRotateSettings, rowName);
	}

	public static TSoftObjectPtr<USkeletalMesh>? GetSoftSkeletalMesh(int modelId)
	{
		SModelConfig modelConfig = GetModelConfig(modelId);
		if ((UnrealScriptStructProxy)(object)modelConfig != (UnrealScriptStructProxy)null)
		{
			return modelConfig.网格体;
		}
		Log.Instance.Error((ELogModule)95, (ELogAuthor)10, "加载模型配置数据失败", new ReadOnlySpan<(string, object)>(("ModelId", (object)modelId)));
		return null;
	}
}
