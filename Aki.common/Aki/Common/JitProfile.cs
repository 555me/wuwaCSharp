using System;
using System.Diagnostics;
using System.IO;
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
	public enum EState
	{
		Waiting,
		Disabled,
		Working,
		Done
	}

	private sealed class JitJobs
	{
		private StreamWriter? DropWriter;

		private int NumWriteToDrop;

		private int NumTotal;

		private int NumJit;

		private readonly CancellationTokenSource? Cts;

		private int Index;

		private int Offset;

		private readonly bool IsFrameSplit;

		public readonly bool UsesGameBudget;

		private TArray<byte>? Buffer;

		private readonly int FrameSplitBatch = Math.Max(10, Get_cs_JitProfile_FrameSplitBatch());

		private string? LastTypeName;

		private Type? LastType;

		public int RemainingEntries => Math.Max(NumTotal - Index, 0);

		public JitJobs(bool frameSplit, bool async = false, bool drop = false, bool useGameBudget = false)
		{
			if (async | frameSplit)
			{
				Cts = new CancellationTokenSource();
			}
			IsFrameSplit = frameSplit;
			UsesGameBudget = frameSplit & useGameBudget;
			if (drop)
			{
				FileStream stream = new FileStream(Path.Join(UKismetSystemLibrary.GetProjectSavedDirectory(), "jit_profile.drop.txt"), FileMode.Create);
				DropWriter = new StreamWriter(stream, Encoding.UTF8);
			}
		}

		public void Stop()
		{
			Cts?.Cancel();
			if (DropWriter != null)
			{
				DropWriter.Flush();
				DropWriter.Close();
				DropWriter = null;
				UnrealLogger.Info($"JitProfile: Finish Drop: {NumWriteToDrop}/{NumTotal}");
			}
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
					if (!UsesGameBudget)
					{
						Internal_RequestFrameSplit();
					}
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
			return ConsumeFrameSplit(FrameSplitBatch);
		}

		public bool PumpFor(double budgetMs)
		{
			double deadline = (double)Stopwatch.GetTimestamp() + budgetMs * (double)Stopwatch.Frequency / 1000.0;
			return ConsumeFrameSplit(int.MaxValue, deadline);
		}

		private bool ConsumeFrameSplit(int maxNumToRead, double deadline = 0.0)
		{
			try
			{
				if (Cts.IsCancellationRequested || ReadBinBufferAndJitJob(TArrayExtensions.AsSpan<byte>(Buffer), ref Index, ref Offset, maxNumToRead, deadline))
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

		private bool ReadBinBufferAndJitJob(ReadOnlySpan<byte> buffer, ref int index, ref int offset, int maxNumToRead = int.MaxValue, double deadline = 0.0)
		{
			int num = 0;
			while (index < NumTotal && num < maxNumToRead && (!(deadline > 0.0) || (!Cts.IsCancellationRequested && (num <= 0 || !((double)Stopwatch.GetTimestamp() >= deadline)))))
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
					bool flag = JitJob(type, method);
					if ((DropWriter != null) & flag)
					{
						DropWriter.Write(className + "#" + method + "\n");
						NumWriteToDrop++;
					}
					return flag;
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

	public static EState State;

	private static JitJobs? Job;

	private static long BudgetPumpFrame = -1L;

	private static int BudgetPumpFrameEntries;

	public static int RemainingEntries
	{
		get
		{
			if (State != EState.Working)
			{
				return 0;
			}
			return Job?.RemainingEntries ?? 0;
		}
	}

	public static int CurrentFrameBudgetPumpEntries
	{
		get
		{
			if (BudgetPumpFrame != UKismetSystemLibrary.GetFrameCount())
			{
				return 0;
			}
			return BudgetPumpFrameEntries;
		}
	}

	public static bool IsWaitingExternalPump
	{
		get
		{
			if (State == EState.Working)
			{
				return Job?.UsesGameBudget ?? false;
			}
			return false;
		}
	}

	public static bool PumpFor(double budgetMs)
	{
		JitJobs job = Job;
		if (job == null || !job.UsesGameBudget)
		{
			return true;
		}
		long frameCount = UKismetSystemLibrary.GetFrameCount();
		if (BudgetPumpFrame != frameCount)
		{
			BudgetPumpFrame = frameCount;
			BudgetPumpFrameEntries = 0;
		}
		int remainingEntries = job.RemainingEntries;
		try
		{
			return job.PumpFor(budgetMs);
		}
		finally
		{
			BudgetPumpFrameEntries += Math.Max(remainingEntries - job.RemainingEntries, 0);
		}
	}

	public static void LoadProfile(string BinProfilePath, bool useGameBudget = false)
	{
		if (State != EState.Waiting)
		{
			return;
		}
		if (Get_cs_JitProfile_Disable())
		{
			State = EState.Disabled;
			UnrealLogger.Info("JitProfile: Disable by variable");
			return;
		}
		string commandLine = UKismetSystemLibrary.GetCommandLine();
		if (commandLine.Contains("-DisableJitProfile", StringComparison.OrdinalIgnoreCase))
		{
			State = EState.Disabled;
			UnrealLogger.Info("JitProfile: Disable by commandLine");
			return;
		}
		State = EState.Working;
		UnrealLogger.Info("JitProfile: Start");
		Stopwatch stopwatch = Stopwatch.StartNew();
		TArray<byte> val = LoadBinProfile(BinProfilePath);
		if (val != null && val.Num() != 0)
		{
			bool cs_JitProfile_FrameSplit = Get_cs_JitProfile_FrameSplit();
			bool flag = false;
			bool drop = commandLine.Contains("-JitProfileDrop", StringComparison.OrdinalIgnoreCase);
			ScriptEvent.OnTeardown = (Action)Delegate.Combine(ScriptEvent.OnTeardown, new Action(StopProfileAsync));
			JitJobs jitJobs = (Job = new JitJobs(cs_JitProfile_FrameSplit, flag, drop, useGameBudget));
			jitJobs.Run(val);
			stopwatch.Stop();
			UnrealLogger.Info($"JitProfile: Use Time: {stopwatch.ElapsedMilliseconds}ms Async:{flag} FrameSplit:{cs_JitProfile_FrameSplit} Driver:{(jitJobs.UsesGameBudget ? "GameBudget" : (cs_JitProfile_FrameSplit ? "OnEndFrame" : (flag ? "Async" : "Sync")))}");
		}
	}

	public static void StopProfileAsync()
	{
		Interlocked.Exchange(ref Job, null)?.Stop();
		State = EState.Done;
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

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAutoTraceEnabled(bool bAutoTraceJit, int DeltaTime = 0, in FCSharpStringView GroupName = default(FCSharpStringView));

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
