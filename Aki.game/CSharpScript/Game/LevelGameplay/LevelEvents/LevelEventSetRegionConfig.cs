using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.RenderData;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetRegionConfig : LevelEventBase
{
	public LevelEventSetRegionConfig(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		SetRegionConfig val = (SetRegionConfig)(object)((inParams is SetRegionConfig) ? inParams : null);
		if ((int)val.Type != 0)
		{
			FinishExecute(value: true);
			return;
		}
		Nullable config = ConfigAreaMpcById.GetConfig(((ISetRegionMpc)((val is ISetRegionMpc) ? val : null)).RegionMpcId, true);
		AreaMpc value = config.Value;
		string mpcData = value.MpcData;
		if (string.IsNullOrEmpty(mpcData) || mpcData == "None" || mpcData == "Empty")
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			value = config.Value;
			reference = ("AreaId", value.RegionId);
			buffer[1] = ("MpcData", mpcData);
			instance.Error((ELogModule)119, (ELogAuthor)7, "[SetRegionConfig]未配置对应区域的MPCData", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(value: true);
			return;
		}
		ResourceSystem.Instance.LoadAsync<ItemMaterialControllerMPCData_C>(mpcData, (Action<ItemMaterialControllerMPCData_C, string>)((ItemMaterialControllerMPCData_C? data, string _) =>
		{
			if (data == null || !((UnrealObject)data).IsValid())
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)7, "[SetRegionConfig]: MPCData无效", default(ReadOnlySpan<(string, object)>));
				FinishExecute(value: true);
			}
			else
			{
				RenderModuleModel.Instance.UpdateItemMaterialParameterCollection(data);
				FinishExecute(value: true);
			}
		}), 100, "js_undefined");
	}
}
