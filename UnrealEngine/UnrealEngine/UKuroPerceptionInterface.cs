using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroPerceptionInterface")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPerceptionInterface : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroPerceptionInterface";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPerceptionInterface()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPerceptionInterface(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdatePerceptionRange(uint RangeToken, float Range);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdatePerceptionEventDistance(uint Token, float EnterDistance, float LeaveDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterPlayerPerceptionEvent(uint Token);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RemovePerceptionRange(uint RangeToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RefreshDynamicPerceptionRange(uint RangeToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MarkElementDisable(uint Token, bool bIsDisable);

	public static void InitializeEnvironment(ushort GridWidth, ushort GridHeight, in TMap<FName, uint>? Groups, bool OnlyPlayer, bool OnlyCSharpEnv)
	{
		__InitializeEnvironment_Internal(GridWidth, GridHeight, (Groups ?? new TMap<FName, uint>()).NativeMapPtr, OnlyPlayer, OnlyCSharpEnv);
	}

	public unsafe static string GetPlayerPerceptionDebugString(uint Token)
	{
		return FString.ToStringAndDeleteNativePtr(__GetPlayerPerceptionDebugString_Internal(Token));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeEnvironment_Internal(ushort GridWidth, ushort GridHeight, nint Groups, bool OnlyPlayer, bool OnlyCSharpEnv);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPlayerPerceptionDebugString_Internal(uint Token);

	static UKuroPerceptionInterface()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroPerceptionInterface");
	}

	protected UKuroPerceptionInterface(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
