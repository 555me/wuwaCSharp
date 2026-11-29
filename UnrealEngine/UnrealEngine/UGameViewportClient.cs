using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.GameViewportClient")]
[UnrealStructLayout(968, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 968)]
public class UGameViewportClient : UScriptViewportClient, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.GameViewportClient";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxSplitscreenPlayers;

	internal static int __PropertyOffset_World;

	internal static int __PropertyOffset_GameInstance;

	public unsafe int MaxSplitscreenPlayers
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxSplitscreenPlayers);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxSplitscreenPlayers) = value;
		}
	}

	public unsafe UWorld? World
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWorld>((void**)(NativePtr + __PropertyOffset_World));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_World), value);
		}
	}

	public unsafe UGameInstance? GameInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGameInstance>((void**)(NativePtr + __PropertyOffset_GameInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GameInstance), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGameViewportClient()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameViewportClient(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SSSwapControllers()
	{
		__SSSwapControllers_Internal(NativePtr);
	}

	public void ShowTitleSafeArea()
	{
		__ShowTitleSafeArea_Internal(NativePtr);
	}

	public void SetConsoleTarget(int PlayerIndex)
	{
		__SetConsoleTarget_Internal(NativePtr, PlayerIndex);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SSSwapControllers_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowTitleSafeArea_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConsoleTarget_Internal(nint @this, int PlayerIndex);

	static UGameViewportClient()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.GameViewportClient");
	}

	protected UGameViewportClient(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
