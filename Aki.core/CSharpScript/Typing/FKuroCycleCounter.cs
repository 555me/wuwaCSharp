using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FKuroCycleCounter
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void InitializeEnvironment_Internal();

	public static void InitializeEnvironment()
	{
		InitializeEnvironment_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int CreateCycleCounter_Internal(string Name);

	public static int CreateCycleCounter(string statName)
	{
		return CreateCycleCounter_Internal(statName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void StartCycleCounter_Internal(int StatIndex);

	public static void StartCycleCounter(int statIndex)
	{
		StartCycleCounter_Internal(statIndex);
	}

	public static void StartCycleCounterByName(FName statName)
	{
		StartCycleCounter_Internal(CreateCycleCounter_Internal(((object)statName/*cast due to constrained. prefix*/).ToString()));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void StopCycleCounter_Internal();

	public static void StopCycleCounter()
	{
		StopCycleCounter_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void DestroyEnvironment_Internal();

	public static void DestroyEnvironment()
	{
		DestroyEnvironment_Internal();
	}
}
