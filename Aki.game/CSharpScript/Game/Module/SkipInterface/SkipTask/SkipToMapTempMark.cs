using System;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToMapTempMark : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		int num = ((data[0] is string s) ? int.Parse(s) : ((int)data[0]));
		Nullable configMark = MapConfig.Instance.GetConfigMark(num);
		if (!configMark.HasValue)
		{
			Log.Instance.Error((ELogModule)222, (ELogAuthor)64, "跳转失败，静态标记配置不存在", new ReadOnlySpan<(string, object)>(("mapMarkId", (object)num)));
			Finish();
			return;
		}
		MapModel.Instance.CreateTempMapMark(num);
		WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
		{
			MarkId = num
		};
		MapMark value = configMark.Value;
		worldMapViewOpenParams.MarkType = (EMarkType)value.ObjectType;
		WorldMapViewOpenParams data2 = worldMapViewOpenParams;
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
		Finish();
	}
}
