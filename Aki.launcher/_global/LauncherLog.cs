using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSharpScript.Launcher.Util;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;
using UnrealEngine.Utils;

public class LauncherLog : Singleton
{
	public enum ELogLevel
	{
		Error,
		Warn,
		Info,
		Debug
	}

	private readonly Dictionary<ELogLevel, bool> LevelTrace = new Dictionary<ELogLevel, bool>
	{
		{
			ELogLevel.Error,
			true
		},
		{
			ELogLevel.Warn,
			false
		},
		{
			ELogLevel.Info,
			false
		},
		{
			ELogLevel.Debug,
			false
		}
	};

	private readonly Dictionary<ELogLevel, string> LevelName = new Dictionary<ELogLevel, string>
	{
		{
			ELogLevel.Error,
			"E"
		},
		{
			ELogLevel.Warn,
			"W"
		},
		{
			ELogLevel.Info,
			"I"
		},
		{
			ELogLevel.Debug,
			"D"
		}
	};

	private ELogLevel Level = ELogLevel.Debug;

	private readonly bool Serialization;

	private int Increment;

	private string JsDebugId = string.Empty;

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder LogBuilder;

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder ValueBuilder;

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder StackContentBuilder;

	private static LauncherLog? _instance;

	public static LauncherLog Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherLog();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetJsDebugId(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			JsDebugId = "(" + id + ")";
		}
	}

	public void SetLevel(ELogLevel level)
	{
		Level = level;
	}

	public bool CheckError()
	{
		return Level >= ELogLevel.Error;
	}

	public bool CheckWarn()
	{
		return Level >= ELogLevel.Warn;
	}

	public bool CheckInfo()
	{
		return Level >= ELogLevel.Info;
	}

	public bool CheckDebug()
	{
		return Level >= ELogLevel.Debug;
	}

	public void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Print(ELogLevel.Error, message, pairs, LevelTrace[ELogLevel.Error]);
	}

	public void ErrorWithStack(string message, Exception error, params ReadOnlySpan<(string, object?)> pairs)
	{
		Print(ELogLevel.Error, message, pairs, LevelTrace[ELogLevel.Error], error);
	}

	public void Warn(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Print(ELogLevel.Warn, message, pairs, LevelTrace[ELogLevel.Warn]);
	}

	public void Info(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Print(ELogLevel.Info, message, pairs, LevelTrace[ELogLevel.Info]);
	}

	public void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Print(ELogLevel.Debug, message, pairs, LevelTrace[ELogLevel.Debug]);
	}

	private void Print(ELogLevel level, string message, ReadOnlySpan<(string, object?)> pairs, bool trace, Exception? error = null)
	{
		Increment++;
		if (level > Level)
		{
			return;
		}
		UnsafeStringBuilder logBuilder = LogBuilder;
		logBuilder.Clear();
		logBuilder.Append("[");
		logBuilder.Append<int>(Increment);
		logBuilder.Append("][");
		logBuilder.Append(LevelName[level]);
		logBuilder.Append("][Launcher][");
		logBuilder.Append(GetTime());
		logBuilder.Append("] ");
		logBuilder.Append(message);
		if (pairs.Length > 0)
		{
			logBuilder.Append(' ');
			ReadOnlySpan<(string, object)> readOnlySpan = pairs;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				(string, object) tuple = readOnlySpan[i];
				logBuilder.Append('[');
				logBuilder.Append(tuple.Item1);
				logBuilder.Append(": ");
				AppendValueToBuilder(logBuilder, tuple.Item2);
				logBuilder.Append(']');
			}
		}
		if (trace)
		{
			UnsafeStringBuilder stackContentBuilder = StackContentBuilder;
			stackContentBuilder.Clear();
			GetStack(stackContentBuilder, error, (error == null) ? 3 : 0);
			logBuilder.Append(stackContentBuilder);
		}
		LogMessage(level, ((object)logBuilder).ToString());
	}

	private string GetTime()
	{
		DateTime now = DateTime.Now;
		return $"{now.Hour}.{now.Minute}.{now.Second}:{now.Millisecond}";
	}

	private void AppendValueToBuilder(UnsafeStringBuilder builder, object? value)
	{
		if (value == null)
		{
			builder.Append("null");
		}
		else if (value is string text)
		{
			builder.Append(text);
		}
		else if (Serialization && value.GetType().IsClass)
		{
			string text2 = Encode(value);
			builder.Append(text2 ?? "");
		}
		else
		{
			builder.Append(value.ToString());
		}
	}

	private string? Encode(object target)
	{
		try
		{
			return LauncherJson.Stringify(target);
		}
		catch (Exception ex)
		{
			ErrorWithStack("Log 序列化异常", ex, ("error", (object)ex.Message));
		}
		return null;
	}

	private void GetStack(UnsafeStringBuilder contentBuilder, Exception? error, int firstStackIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AppendInterpolatedStringHandler val = new AppendInterpolatedStringHandler(8, 1, contentBuilder);
		val.AppendLiteral("\nC# 堆栈");
		val.AppendFormatted(JsDebugId);
		val.AppendLiteral(":\n");
		contentBuilder.Append(ref val);
		if (error != null)
		{
			contentBuilder.Append<Exception>(error);
			if (error is InvalidCastException)
			{
				StackTrace stackTrace = new StackTrace(firstStackIndex, fNeedFileInfo: true);
				contentBuilder.Append("\nC# InvalidCastException:\n");
				contentBuilder.Append<StackTrace>(stackTrace);
			}
		}
		else
		{
			StackTrace stackTrace2 = new StackTrace(firstStackIndex, fNeedFileInfo: true);
			contentBuilder.Append<StackTrace>(stackTrace2);
		}
		string blueprintCallstack = UKuroStaticLibrary.GetBlueprintCallstack();
		if (!string.IsNullOrEmpty(blueprintCallstack))
		{
			contentBuilder.Append("\nBP 堆栈:\n");
			contentBuilder.Append(blueprintCallstack);
		}
	}

	private void LogMessage(ELogLevel level, string message)
	{
		switch (level)
		{
		case ELogLevel.Error:
			UnrealLogger.Error(message);
			break;
		case ELogLevel.Warn:
			UnrealLogger.Warn(message);
			break;
		case ELogLevel.Info:
			UnrealLogger.Info(message);
			break;
		case ELogLevel.Debug:
			UnrealLogger.Info(message);
			break;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherLog? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherLog()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		LogBuilder = new UnsafeStringBuilder(128);
		ValueBuilder = new UnsafeStringBuilder(128);
		StackContentBuilder = new UnsafeStringBuilder(128);
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
