using System;
using Cysharp.Threading.Tasks;

public abstract class UnitTestBase
{
	public abstract string Name { get; }

	public abstract UniTask<bool> Run(params object[] args);

	protected void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Debug((ELogModule)84, (ELogAuthor)3, "[测试用例] [" + Name + "] " + message, pairs);
	}

	protected void Info(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "[测试用例] [" + Name + "] " + message, pairs);
	}

	protected void Warn(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Warn((ELogModule)84, (ELogAuthor)3, "[测试用例] [" + Name + "] " + message, pairs);
	}

	protected void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Error((ELogModule)84, (ELogAuthor)3, "[测试用例] [" + Name + "] " + message, pairs);
	}
}
