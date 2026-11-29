using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnrealEngine.Bulitin.Utils;

namespace UnrealEngine.Utils;

public class UnrealLogger
{
	private static readonly ThreadLocal<UnsafeStringBuilder> LocalSb = new ThreadLocal<UnsafeStringBuilder>(() => new UnsafeStringBuilder(1024));

	private const int MAX_CONTAINER_DEPTH = 4;

	[ThreadStatic]
	private static HashSet<object>? _visitedContainers;

	[ThreadStatic]
	private static int _containerDepth;

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void Print(int logVerbosity, void* message);

	public static void Info(string message, params ReadOnlySpan<(string, object)> args)
	{
		Print(EUeLogVerbosity.Display, message, trace: false, args);
	}

	public static void Info(string message)
	{
		Print(EUeLogVerbosity.Display, message, trace: false);
	}

	public static void Warn(string message, params ReadOnlySpan<(string, object)> args)
	{
		Print(EUeLogVerbosity.Warning, message, trace: false, args);
	}

	public static void Warn(string message)
	{
		Print(EUeLogVerbosity.Warning, message, trace: false);
	}

	public static void Error(string message, params ReadOnlySpan<(string, object)> args)
	{
		Print(EUeLogVerbosity.Error, message, trace: true, args);
	}

	public static void Error(string message)
	{
		Print(EUeLogVerbosity.Error, message, trace: true);
	}

	public static void ErrorNoTrace(string message, params ReadOnlySpan<(string, object)> args)
	{
		Print(EUeLogVerbosity.Error, message, trace: false, args);
	}

	public static void ErrorNoTrace(string message)
	{
		Print(EUeLogVerbosity.Error, message, trace: false);
	}

	private unsafe static void Print(EUeLogVerbosity logVerbosity, string message, bool trace, params ReadOnlySpan<(string, object)> args)
	{
		if ((args.Length > 0) | trace)
		{
			UnsafeStringBuilder value = LocalSb.Value;
			value.Clear();
			value.Append(message);
			if (args.Length > 0)
			{
				value.Append(' ');
				ReadOnlySpan<(string, object)> readOnlySpan = args;
				for (int i = 0; i < readOnlySpan.Length; i++)
				{
					(string, object) tuple = readOnlySpan[i];
					UnsafeStringBuilder unsafeStringBuilder = value;
					UnsafeStringBuilder.AppendInterpolatedStringHandler handler = new UnsafeStringBuilder.AppendInterpolatedStringHandler(3, 1, unsafeStringBuilder);
					handler.AppendLiteral("[");
					handler.AppendFormatted(tuple.Item1);
					handler.AppendLiteral(": ");
					unsafeStringBuilder.Append(ref handler);
					AppendValueToBuilder(value, tuple.Item2);
					value.Append(']');
				}
			}
			if (trace)
			{
				StackTrace value2 = new StackTrace(1);
				value.Append(value2);
			}
			Print((int)logVerbosity, value.GetBuffer());
		}
		else if (message != null && message.Length != 0)
		{
			fixed (char* message2 = message)
			{
				Print((int)logVerbosity, message2);
			}
		}
	}

	private static void AppendValueToBuilder(UnsafeStringBuilder builder, object? value)
	{
		if (value == null)
		{
			builder.Append("null");
		}
		else if (value is string s)
		{
			builder.Append(s);
		}
		else if (value is ValueType)
		{
			builder.Append(value.ToString());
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
			Type type = value.GetType();
			builder.Append(type.FullName ?? type.Name);
		}
	}

	private unsafe static void Print(EUeLogVerbosity logVerbosity, string message, bool trace)
	{
		if (trace)
		{
			UnsafeStringBuilder value = LocalSb.Value;
			value.Clear();
			value.Append(message);
			StackTrace value2 = new StackTrace(1);
			value.Append(value2);
			Print((int)logVerbosity, value.GetBuffer());
		}
		else if (message != null && message.Length != 0)
		{
			fixed (char* message2 = message)
			{
				Print((int)logVerbosity, message2);
			}
		}
	}

	public unsafe static void Print(EUeLogVerbosity logVerbosity, UnsafeStringBuilder sb)
	{
		if (sb.Length > 0)
		{
			Print((int)logVerbosity, sb.GetBuffer());
		}
	}
}
