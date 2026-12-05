using System;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Utils;

namespace CSharpScript.ThirdParty.UniTaskExtensions;

[StaticVariableRuleIgnore]
public class UnobservedExceptionHandler
{
	private static int MainThreadId;

	private static bool InMainThread => MainThreadId == Environment.CurrentManagedThreadId;

	public static void Initialize(UGameInstance gameInstance)
	{
		MainThreadId = Environment.CurrentManagedThreadId;
		UniTaskScheduler.UnobservedTaskException += OnUniTaskUnobservedException;
		AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionEvent;
	}

	public static void Clear()
	{
		UniTaskScheduler.UnobservedTaskException -= OnUniTaskUnobservedException;
		AppDomain.CurrentDomain.UnhandledException -= UnhandledExceptionEvent;
	}

	private static void OnUniTaskUnobservedException(Exception ex)
	{
		HandleUnobservedException(ex);
	}

	private static void UnhandledExceptionEvent(object sender, UnhandledExceptionEventArgs args)
	{
		HandleUnobservedException((Exception)args.ExceptionObject);
	}

	private static void HandleUnobservedException(Exception ex)
	{
		if (InMainThread)
		{
			LauncherLog.Instance.ErrorWithStack("UnobservedException", ex, default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UnrealLogger.Error("UnobservedException: \n " + ex.Message + " \n StackTrace: " + ex.StackTrace);
		}
	}
}
