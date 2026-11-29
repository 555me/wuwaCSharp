using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using UnrealEngine;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace Aki.Common;

[ConsoleVariableBool(/*Could not decode attribute arguments.*/)]
[ConsoleVariableBool(/*Could not decode attribute arguments.*/)]
[ConsoleVariableInt(/*Could not decode attribute arguments.*/)]
public class JitProfile
{
	private sealed class JitJobs
	{
		private int NumTotal;

		private int NumJit;

		private readonly CancellationTokenSource? Cts;

		private int Index;

		private int Offset;

		private readonly bool IsFrameSplit;

		private TArray<byte>? Buffer;

		private readonly int FrameSplitBatch = Math.Max(10, Get_cs_JitProfile_FrameSplitBatch());

		private string? LastTypeName;

		private Type? LastType;

		public JitJobs(bool frameSplit, bool async = false, bool drop = false)
		{
			if (async | frameSplit)
			{
				Cts = new CancellationTokenSource();
			}
			IsFrameSplit = frameSplit;
		}

		public void Stop()
		{
			Cts?.Cancel();
			if (NumTotal > 0)
			{
				UnrealLogger.Info($"JitProfile: Finish: {NumJit}/{NumTotal}");
			}
		}

		public void Run(TArray<byte> binProfile)
		{
			try
			{
				ReadOnlySpan<byte> readOnlySpan = TArrayExtensions.AsSpan<byte>(binProfile);
				NumTotal = MemoryMarshal.Read<int>(readOnlySpan);
				if (NumTotal <= 0)
				{
					if (NumTotal < 0)
					{
						UnrealLogger.ErrorNoTrace("JitProfile: Fail bad format NumTotal");
					}
					StopProfileAsync();
					return;
				}
				Offset = 4;
				if (IsFrameSplit)
				{
					Buffer = binProfile;
					Internal_RequestFrameSplit();
				}
				else
				{
					ReadBinBufferAndJitJob(readOnlySpan, ref Index, ref Offset);
					StopProfileAsync();
				}
			}
			catch (Exception value)
			{
				UnrealLogger.ErrorNoTrace($"JitProfile: Fail bad format {value}");
				StopProfileAsync();
			}
		}

		public bool FrameSplitWork()
		{
			try
			{
				if (Cts.IsCancellationRequested || ReadBinBufferAndJitJob(TArrayExtensions.AsSpan<byte>(Buffer), ref Index, ref Offset, FrameSplitBatch))
				{
					StopProfileAsync();
					return true;
				}
			}
			catch (Exception value)
			{
				UnrealLogger.ErrorNoTrace($"JitProfile: FrameSplit Exception {value}");
				StopProfileAsync();
				return true;
			}
			return false;
		}

		private bool ReadBinBufferAndJitJob(ReadOnlySpan<byte> buffer, ref int index, ref int offset, int maxNumToRead = int.MaxValue)
		{
			int num = 0;
			while (index < NumTotal && num < maxNumToRead)
			{
				int num2 = MemoryMarshal.Read<int>(buffer.Slice(offset, 4));
				offset += 4;
				int num3 = MemoryMarshal.Read<int>(buffer.Slice(offset, 4));
				offset += 4;
				string className = Encoding.UTF8.GetString(buffer.Slice(offset, num2));
				offset += num2;
				string method = Encoding.UTF8.GetString(buffer.Slice(offset, num3));
				offset += num3;
				if (JitEntry(className, method))
				{
					NumJit++;
				}
				index++;
				num++;
			}
			return index >= NumTotal;
		}

		private bool JitEntry(string className, string method)
		{
			try
			{
				Type type;
				if (className == LastTypeName)
				{
					type = LastType;
				}
				else
				{
					type = (LastType = Type.GetType(className));
					LastTypeName = className;
				}
				if (type != null)
				{
					RuntimeHelpers.RunClassConstructor(type.TypeHandle);
					return JitJob(type, method);
				}
			}
			catch (Exception value)
			{
				UnrealLogger.Info($"JitProfile: Fail Exception {value}");
			}
			return false;
		}

		private static bool JitJob(Type type, string method)
		{
			if (method == ".ctor")
			{
				ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (constructors.Length != 0)
				{
					ConstructorInfo[] array = constructors;
					for (int i = 0; i < array.Length; i++)
					{
						RuntimeHelpers.PrepareMethod(array[i].MethodHandle);
					}
					return true;
				}
			}
			else
			{
				MemberInfo[] member = type.GetMember(method, MemberTypes.Method, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (member.Length != 0)
				{
					MemberInfo[] array2 = member;
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i] is MethodInfo { ContainsGenericParameters: false } methodInfo)
						{
							RuntimeHelpers.PrepareMethod(methodInfo.MethodHandle);
						}
					}
					return true;
				}
			}
			return false;
		}
	}

	private static bool HasInvoked;

	private static JitJobs? Job;

	public static void LoadProfile(string BinProfilePath)
	{
		if (HasInvoked)
		{
			return;
		}
		HasInvoked = true;
		if (Get_cs_JitProfile_Disable())
		{
			UnrealLogger.Info("JitProfile: Disable by variable");
			return;
		}
		if (UKismetSystemLibrary.GetCommandLine().Contains("-DisableJitProfile", StringComparison.OrdinalIgnoreCase))
		{
			UnrealLogger.Info("JitProfile: Disable by commandLine");
			return;
		}
		UnrealLogger.Info("JitProfile: Start");
		Stopwatch stopwatch = Stopwatch.StartNew();
		TArray<byte> val = LoadBinProfile(BinProfilePath);
		if (val != null && val.Num() != 0)
		{
			bool cs_JitProfile_FrameSplit = Get_cs_JitProfile_FrameSplit();
			bool flag = false;
			bool drop = false;
			ScriptEvent.OnTeardown = (Action)Delegate.Combine(ScriptEvent.OnTeardown, new Action(StopProfileAsync));
			Job = new JitJobs(cs_JitProfile_FrameSplit, flag, drop);
			Job.Run(val);
			stopwatch.Stop();
			UnrealLogger.Info($"JitProfile: Use Time: {stopwatch.ElapsedMilliseconds}ms Async:{flag} FrameSplit:{cs_JitProfile_FrameSplit}");
		}
	}

	public static void StopProfileAsync()
	{
		Interlocked.Exchange(ref Job, null)?.Stop();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern bool Internal_Load(char* Path, nint OutData);

	private unsafe static TArray<byte>? LoadBinProfile(string BinProfilePath)
	{
		if (string.IsNullOrEmpty(BinProfilePath))
		{
			return null;
		}
		TArray<byte> val = new TArray<byte>();
		fixed (char* path = BinProfilePath)
		{
			if (!Internal_Load(path, ((UnrealObject)val).NativePtr))
			{
				((UnrealProxyObject)val).Dispose();
				return null;
			}
		}
		return val;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_RequestFrameSplit();

	internal static void OnFrameSplit(out bool Finish)
	{
		Finish = Job == null || Job.FrameSplitWork();
	}

	public static bool Get_cs_JitProfile_Disable()
	{
		return IConsoleManager.GetConsoleBoolVariable("cs.JitProfile.Disable");
	}

	public static bool Set_cs_JitProfile_Disable(bool Value, EConsoleVariableFlags Flags = (EConsoleVariableFlags)134217728u)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return IConsoleManager.SetConsoleVariable("cs.JitProfile.Disable", Value, Flags);
	}

	public static bool Get_cs_JitProfile_FrameSplit()
	{
		return IConsoleManager.GetConsoleBoolVariable("cs.JitProfile.FrameSplit");
	}

	public static bool Set_cs_JitProfile_FrameSplit(bool Value, EConsoleVariableFlags Flags = (EConsoleVariableFlags)134217728u)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return IConsoleManager.SetConsoleVariable("cs.JitProfile.FrameSplit", Value, Flags);
	}

	public static int Get_cs_JitProfile_FrameSplitBatch()
	{
		return IConsoleManager.GetConsoleIntVariable("cs.JitProfile.FrameSplitBatch");
	}

	public static bool Set_cs_JitProfile_FrameSplitBatch(int Value, EConsoleVariableFlags Flags = (EConsoleVariableFlags)134217728u)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return IConsoleManager.SetConsoleVariable("cs.JitProfile.FrameSplitBatch", Value, Flags);
	}
}
