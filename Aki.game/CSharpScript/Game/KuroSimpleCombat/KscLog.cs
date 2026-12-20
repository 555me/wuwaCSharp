using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat;

public class KscLog
{
	private enum ELogType
	{
		Debug,
		Info,
		Warn,
		Error
	}

	public enum EModule
	{
		Common,
		Load,
		Attr,
		Input,
		Skill
	}

	[StaticVariableRuleIgnore]
	private static readonly StringBuilder Sb = new StringBuilder(256);

	private static void Log(ELogType logType, ELogAuthor logAuthor, EModule flag, UObject? obj, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		string text = $"[KSC][{flag}][Object:{((obj != null) ? ((UnrealUObject)obj).GetName() : null)}] {log}";
		switch (logType)
		{
		case ELogType.Info:
			Log.Instance.Info((ELogModule)147, logAuthor, text, pairs);
			break;
		case ELogType.Warn:
			Log.Instance.Warn((ELogModule)147, logAuthor, text, pairs);
			break;
		case ELogType.Error:
			Log.Instance.Error((ELogModule)147, logAuthor, text, pairs);
			break;
		case ELogType.Debug:
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Conditional("DEBUG")]
	public static void Debug(EModule flag, ELogAuthor author, UObject? obj, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void Info(EModule flag, ELogAuthor author, UObject? obj, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Log(ELogType.Info, author, flag, obj, log, pairs);
	}

	public static void Warn(EModule flag, ELogAuthor author, UObject? obj, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Log(ELogType.Warn, author, flag, obj, log, pairs);
	}

	public static void Error(EModule flag, ELogAuthor author, UObject? obj, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Log(ELogType.Error, author, flag, obj, log, pairs);
	}

	[Conditional("DEBUG")]
	private static void PrintOnScreen(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}
}
