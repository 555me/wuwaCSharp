using System;

namespace CSharpScript.Game.HotFix;

public class HotFixUtils
{
	public static void EvalScript(string script)
	{
		Log.Instance.Error((ELogModule)23, (ELogAuthor)20, "该功能暂时不支持", new ReadOnlySpan<(string, object)>(("script", (object)script)));
	}
}
