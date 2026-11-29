using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskCommonView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string text = ((data.Length != 0) ? (data[0] as string) : null);
		string text2 = ((data.Length > 1) ? (data[1] as string) : null);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		EUiViewName name = (EUiViewName)text;
		if (UiConfig.Instance.TryGetViewInfo(name) == null)
		{
			Log.Instance.Error((ELogModule)222, (ELogAuthor)91, "[SkipTaskCommonView.OnRun] 未找到界面信息，检查界面名称拼写：" + text, default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (text2 != null)
		{
			if (int.TryParse(text2, out var result))
			{
				UiManager.Instance.OpenView(name, result);
			}
			else
			{
				UiManager.Instance.OpenView(name, text2);
			}
		}
		else
		{
			UiManager.Instance.OpenView(name);
		}
		Finish();
	}
}
