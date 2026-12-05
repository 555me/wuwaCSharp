using System;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskRouletteAssembly : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string text = (string)data[1];
		_ = (string)data[2];
		int num = int.Parse(s);
		int? selectGridId = ((text != null) ? new int?(int.Parse(text)) : ((int?)null));
		if (!RouletteConfig.Instance.GetExploreRouletteTypeById(num).HasValue)
		{
			Log.Instance.Error((ELogModule)219, (ELogAuthor)38, "探索工具界面跳转失败,轮盘类型不存在", new ReadOnlySpan<(string, object)>(("Type", (object)num)));
			Finish();
		}
		else
		{
			RouletteController.Instance.OpenAssemblyView((ERouletteType)num, null, null, selectGridId);
			Finish();
		}
	}
}
