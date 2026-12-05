using System;
using CSharpScript.Game.Module.Map.Controller;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToEnrichmentArea : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int num = ((data.Length > 3 && data[3] != null) ? ((int)data[3]) : 0);
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)219, (ELogAuthor)64, "跳转富集区失败,道具Id为空->", new ReadOnlySpan<(string, object)>(("itemId:", (object)num)));
		}
		else
		{
			MapController.Instance.RequestTrackEnrichmentArea(num);
		}
	}
}
