using System;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskWorldMap : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string value = (string)data[0];
		string s = (string)data[1];
		Enum.TryParse<EMarkType>(value, out var result);
		int.TryParse(s, out var result2);
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			WorldMapModel instance = WorldMapModel.Instance;
			if (instance.CurrentFocalMarkType == result && instance.CurrentFocalMarkId == result2)
			{
				GenericPromptController.Instance.ShowPromptByCode("IsInView");
			}
			else
			{
				WorldMapController.Instance.FocalMarkItem(result, result2);
			}
			Finish();
		}
		else
		{
			WorldMapController.Instance.FocalMarkItem(result, result2);
			Finish();
		}
	}
}
