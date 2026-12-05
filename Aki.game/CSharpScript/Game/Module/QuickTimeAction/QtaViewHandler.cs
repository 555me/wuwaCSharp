using System;

namespace CSharpScript.Game.Module.QuickTimeAction;

public class QtaViewHandler
{
	private EQtaResult QtaResult;

	public QtaViewParam? QtaViewParam;

	public QtaViewHandler(QtaViewParam? qtaViewParam)
	{
		if (qtaViewParam == null || qtaViewParam.QtaHandleId == 0)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)97, "QtaViewParam:参数无效", default(ReadOnlySpan<(string, object)>));
		}
		QtaViewParam = qtaViewParam;
	}

	public void SetResult(EQtaResult result)
	{
		QtaResult = result;
	}

	public void Finish()
	{
		if (QtaViewParam != null)
		{
			QtaViewParam.FinishCallback?.Invoke(QtaViewParam.QtaHandleId, QtaResult);
		}
	}
}
