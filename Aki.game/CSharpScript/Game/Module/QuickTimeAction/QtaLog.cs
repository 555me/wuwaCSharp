using System;
using System.Diagnostics;
using CSharpScript.Game.Module.QuickTimeAction.Context;

namespace CSharpScript.Game.Module.QuickTimeAction;

public class QtaLog
{
	private static void LogInternal(CombatLog.ELogType logType, QtaContextBase? qtaContext, string message, ReadOnlySpan<(string, object?)> pairs, Exception? stack = null)
	{
		int value = qtaContext?.QtaId ?? 0;
		int value2 = qtaContext?.HandleId ?? 0;
		EQtaSource? value3 = qtaContext?.Source;
		EQtaState? value4 = qtaContext?.State;
		EQtaResult? value5 = qtaContext?.PendingResultType;
		string text = $"[qta:{value}|hd:{value2}|src:{value3}|ste:{value4}|ret:{value5}] {message}";
		switch (logType)
		{
		case CombatLog.ELogType.Info:
			Log.Instance.Info((ELogModule)35, (ELogAuthor)97, text, pairs);
			break;
		case CombatLog.ELogType.Warn:
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)97, text, pairs);
			break;
		case CombatLog.ELogType.Error:
			if (stack != null)
			{
				Log.Instance.ErrorWithStack((ELogModule)35, (ELogAuthor)97, text, stack, pairs);
			}
			else
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)97, text, pairs);
			}
			break;
		case CombatLog.ELogType.Debug:
			break;
		}
	}

	[Conditional("DEBUG")]
	public static void Debug(QtaContextBase? qtaContext, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void Info(QtaContextBase? qtaContext, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		LogInternal(CombatLog.ELogType.Info, qtaContext, message, pairs);
	}

	public static void Error(QtaContextBase? qtaContext, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		LogInternal(CombatLog.ELogType.Error, qtaContext, message, pairs);
	}
}
