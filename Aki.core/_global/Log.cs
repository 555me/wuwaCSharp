using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Aki.Common.Common;
using Aki.Common.Proxy;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;
using UnrealEngine.Utils;

public class Log : Singleton, ILog
{
	private const int DEFAULT_SKIP_INDEX = 2;

	private const int DEFAULT_LOG_BUILDER_CAPACITY = 128;

	private ELogLevel Level = ELogLevel.Debug;

	private const bool All = false;

	private int Increment;

	public Action<int, ELogLevel, ELogModule, ELogAuthor, string, UnsafeStringBuilder?, string?>? Delegate;

	private Stat? PrintStat;

	private Stat? GetStackStat;

	private Stat? GetBpStackStat;

	private string CsDebugId = "";

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder LogBuilder;

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder ContextBuilder;

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder StackContentBuilder;

	[StaticVariableRuleIgnore]
	private static readonly UnsafeStringBuilder ValueBuilder;

	private const int MAX_CONTAINER_DEPTH = 4;

	[StaticVariableRuleIgnore]
	private static HashSet<object>? _visitedContainers;

	[StaticVariableRuleIgnore]
	private static int _containerDepth;

	private static Log? _instance;

	public static Log Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Log();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetCsDebugId(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			CsDebugId = "(" + id + ")";
		}
	}

	public void Initialize()
	{
	}

	protected override bool OnInit()
	{
		return true;
	}

	public void ApplyPostHotPatchVerbosity()
	{
		if (KuroApplication.IsBuildShipping())
		{
			KuroLoggingLibrary.RegisterTerminateDelegate();
			KuroLoggingLibrary.PromoteGlobalLogVerbosity((byte)4);
		}
	}

	public void InitStat()
	{
		PrintStat = Stat.Create("Log.Print");
		GetStackStat = Stat.Create("Log.GetStack");
		GetBpStackStat = Stat.Create("Log.GetBpStack");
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

	public void Error(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(ELogLevel.Error, module, author, message, pairs, trace: true);
	}

	public void ErrorWithLogList(ELogModule module, ELogAuthor author, string message, LogList<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(ELogLevel.Error, module, author, message, CollectionsMarshal.AsSpan((List<(string, object)>?)(object)pairs), trace: true);
	}

	public void ErrorWithStack(ELogModule module, ELogAuthor author, string message, Exception error, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(ELogLevel.Error, module, author, message, pairs, trace: true, error);
	}

	public void Warn(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(ELogLevel.Warn, module, author, message, pairs, trace: false);
	}

	public void Info(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(ELogLevel.Info, module, author, message, pairs, trace: false);
	}

	[Conditional("UE_BUILD_DEBUG")]
	[Conditional("UE_BUILD_DEVELOPMENT")]
	public void Debug(ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(ELogLevel.Debug, module, author, message, pairs, trace: false);
	}

	public void LogWithLevel(ELogLevel Level, ELogModule module, ELogAuthor author, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Print(Level, module, author, message, pairs, Level == ELogLevel.Error);
	}

	private static EUeLogVerbosity ToUeLogLevel(ELogLevel level)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		return level switch
		{
			ELogLevel.Error => (EUeLogVerbosity)2, 
			ELogLevel.Warn => (EUeLogVerbosity)3, 
			ELogLevel.Info => (EUeLogVerbosity)4, 
			ELogLevel.Debug => (EUeLogVerbosity)4, 
			_ => throw new ArgumentOutOfRangeException("level", level, null), 
		};
	}

	private void Print(ELogLevel level, ELogModule module, ELogAuthor author, string message, ReadOnlySpan<(string, object?)> pairs, bool trace, Exception? error = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		if (level > Level || (int)author >= LogDefine.logAuthorInfo.Length)
		{
			return;
		}
		(string, bool) tuple = LogDefine.logAuthorInfo[author];
		var (text, _) = tuple;
		if (!tuple.Item2)
		{
			return;
		}
		Increment++;
		UnsafeStringBuilder logBuilder = LogBuilder;
		logBuilder.Clear();
		logBuilder.Append("[C#][");
		logBuilder.Append<int>(Increment);
		logBuilder.Append("][");
		logBuilder.Append(level.ToEnumString());
		logBuilder.Append("][");
		logBuilder.Append(ELogModuleExtensions.ToEnumString(module));
		logBuilder.Append("][");
		logBuilder.Append(text);
		logBuilder.Append("][");
		logBuilder.Append<int>(Time.Instance.Frame);
		logBuilder.Append("] ");
		logBuilder.Append(message);
		UnsafeStringBuilder val = null;
		if (pairs.Length > 0)
		{
			bool flag = LogAnalyzer.Instance.NeedLogContext(level);
			logBuilder.Append(' ');
			if (flag)
			{
				val = ContextBuilder;
				val.Clear();
				val.Append('{');
			}
			int num = 0;
			ReadOnlySpan<(string, object)> readOnlySpan = pairs;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				var (text2, value) = readOnlySpan[i];
				if (flag && val != null)
				{
					UnsafeStringBuilder valueBuilder = ValueBuilder;
					valueBuilder.Clear();
					AppendValueToBuilder(valueBuilder, value);
					if (num > 0)
					{
						val.Append(',');
					}
					val.Append('"');
					val.Append<int>(num);
					val.Append("\":{\"Key\":\"");
					val.Append(LogRecordJsonWriter.EscapeJsString(text2));
					val.Append("\",\"Value\":\"");
					val.Append(LogRecordJsonWriter.EscapeJsString(((object)valueBuilder).ToString()));
					val.Append("\"}");
					num++;
					logBuilder.Append('[');
					logBuilder.Append(text2);
					logBuilder.Append(": ");
					logBuilder.Append(valueBuilder);
					logBuilder.Append(']');
				}
				else
				{
					logBuilder.Append('[');
					logBuilder.Append(text2);
					logBuilder.Append(": ");
					AppendValueToBuilder(logBuilder, value);
					logBuilder.Append(']');
				}
			}
			if (val != null)
			{
				val.Append('}');
			}
		}
		string arg = null;
		if (trace)
		{
			UnsafeStringBuilder stackContentBuilder = StackContentBuilder;
			stackContentBuilder.Clear();
			GetStack(stackContentBuilder, error, (error == null) ? 2 : 0);
			logBuilder.Append(stackContentBuilder);
			arg = ((object)stackContentBuilder).ToString();
		}
		Delegate?.Invoke(Increment, level, module, author, message, val, arg);
		if (level < ELogLevel.Max)
		{
			UnrealLogger.Print(ToUeLogLevel(level), logBuilder);
		}
	}

	private void AppendValueToBuilder(UnsafeStringBuilder builder, object? value)
	{
		if (value == null)
		{
			builder.Append("null");
			return;
		}
		if (value is string text)
		{
			builder.Append(text);
			return;
		}
		if (value is ValueType)
		{
			builder.Append(value.ToString());
			return;
		}
		ILogFormattedPrint val = (ILogFormattedPrint)((value is ILogFormattedPrint) ? value : null);
		if (val != null)
		{
			val.ToFormattedString(builder);
		}
		else if ((value is IDictionary || value is IEnumerable) ? true : false)
		{
			if (_containerDepth >= 4)
			{
				builder.Append("...");
				return;
			}
			if (_visitedContainers == null)
			{
				_visitedContainers = new HashSet<object>(ReferenceEqualityComparer.Instance);
			}
			if (_visitedContainers.Add(value))
			{
				_containerDepth++;
				try
				{
					if (value is IDictionary dictionary)
					{
						builder.Append('{');
						bool flag = true;
						foreach (DictionaryEntry item in dictionary)
						{
							if (!flag)
							{
								builder.Append(", ");
							}
							flag = false;
							AppendValueToBuilder(builder, item.Key);
							builder.Append(": ");
							AppendValueToBuilder(builder, item.Value);
						}
						builder.Append('}');
						return;
					}
					IEnumerable enumerable = (IEnumerable)value;
					builder.Append('[');
					bool flag2 = true;
					foreach (object item2 in enumerable)
					{
						if (!flag2)
						{
							builder.Append(", ");
						}
						flag2 = false;
						AppendValueToBuilder(builder, item2);
					}
					builder.Append(']');
					return;
				}
				finally
				{
					_visitedContainers.Remove(value);
					_containerDepth--;
				}
			}
			builder.Append("<cycle>");
		}
		else
		{
			UnrealUObject val2 = (UnrealUObject)((value is UnrealUObject) ? value : null);
			if (val2 != null)
			{
				builder.Append(((object)val2).ToString());
				return;
			}
			if (value is Type)
			{
				builder.Append(value.ToString());
				return;
			}
			Type type = value.GetType();
			builder.Append(type.Name);
		}
	}

	private void GetStack(UnsafeStringBuilder contentBuilder, Exception? error, int firstStackIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AppendInterpolatedStringHandler val = new AppendInterpolatedStringHandler(8, 1, contentBuilder);
		val.AppendLiteral("\nC# 堆栈");
		val.AppendFormatted(CsDebugId);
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

	public int GenLogId()
	{
		return ++Increment;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Log? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Log()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		LogBuilder = new UnsafeStringBuilder(128);
		ContextBuilder = new UnsafeStringBuilder(128);
		StackContentBuilder = new UnsafeStringBuilder(128);
		ValueBuilder = new UnsafeStringBuilder(128);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
