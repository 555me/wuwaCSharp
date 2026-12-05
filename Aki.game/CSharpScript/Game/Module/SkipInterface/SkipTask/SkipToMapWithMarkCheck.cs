using System;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToMapWithMarkCheck : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string value = (string)data[0];
		int num = int.Parse((string)data[1]);
		if (num != 0 && !MapModel.Instance.IsConfigMarkIdUnlock(num))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return;
		}
		WorldMapViewOpenParams data2 = new WorldMapViewOpenParams
		{
			MarkId = num,
			MarkType = Enum.Parse<EMarkType>(value),
			OpenFogId = 0
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
		Finish();
	}
}
