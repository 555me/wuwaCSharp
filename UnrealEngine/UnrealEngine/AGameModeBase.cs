#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.GameModeBase")]
[UnrealStructLayout(1208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1208)]
public class AGameModeBase : AInfo, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SpawnDefaultPawnFor_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayer;

		[FieldOffset(8)]
		public nint StartSpot;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SpawnDefaultPawnAtTransform_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayer;

		[FieldOffset(16)]
		public FTransform SpawnTransform;

		[FieldOffset(64)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ShouldReset_FunctionParams
	{
		[FieldOffset(0)]
		public nint ActorToReset;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PlayerCanRestart_FunctionParams
	{
		[FieldOffset(0)]
		public nint Player;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __MustSpectate_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayerController;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_PostLogin_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __K2_OnSwapPlayerControllers_FunctionParams
	{
		[FieldOffset(0)]
		public nint OldPC;

		[FieldOffset(8)]
		public nint NewPC;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_OnRestartPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_OnLogout_FunctionParams
	{
		[FieldOffset(0)]
		public nint ExitingController;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __K2_OnChangeName_FunctionParams
	{
		[FieldOffset(0)]
		public nint Other;

		[FieldOffset(8)]
		public FString NewName;

		[FieldOffset(24)]
		public bool bNameChange;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InitStartSpot_FunctionParams
	{
		[FieldOffset(0)]
		public nint StartSpot;

		[FieldOffset(8)]
		public nint NewPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InitializeHUDForPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HandleStartingNewPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDefaultPawnClassForController_FunctionParams
	{
		[FieldOffset(0)]
		public nint InController;

		[FieldOffset(8)]
		public UClassStackOnlyPtr __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __FindPlayerStart_FunctionParams
	{
		[FieldOffset(0)]
		public nint Player;

		[FieldOffset(8)]
		public FString IncomingName;

		[FieldOffset(24)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ChoosePlayerStart_FunctionParams
	{
		[FieldOffset(0)]
		public nint Player;

		[FieldOffset(8)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.GameModeBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OptionsString;

	internal static int __PropertyOffset_PlayerControllerClass;

	internal static int __PropertyOffset_DefaultPawnClass;

	internal static int __PropertyOffset_ReplaySpectatorPlayerControllerClass;

	internal static int __PropertyOffset_DefaultPlayerName;

	private FText? _DefaultPlayerName;

	internal static int __PropertyOffset_bUseSeamlessTravel;

	internal static byte __PropertyMask_bUseSeamlessTravel;

	internal static int __PropertyOffset_bStartPlayersAsSpectators;

	internal static byte __PropertyMask_bStartPlayersAsSpectators;

	internal static int __PropertyOffset_bPauseable;

	internal static byte __PropertyMask_bPauseable;

	public unsafe string OptionsString
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_OptionsString));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_OptionsString), value);
		}
	}

	public unsafe TSubclassOf<APlayerController> PlayerControllerClass
	{
		get
		{
			return *(TSubclassOf<APlayerController>*)(NativePtr + __PropertyOffset_PlayerControllerClass);
		}
		set
		{
			*(TSubclassOf<APlayerController>*)(NativePtr + __PropertyOffset_PlayerControllerClass) = value;
		}
	}

	public unsafe TSubclassOf<APawn> DefaultPawnClass
	{
		get
		{
			return *(TSubclassOf<APawn>*)(NativePtr + __PropertyOffset_DefaultPawnClass);
		}
		set
		{
			*(TSubclassOf<APawn>*)(NativePtr + __PropertyOffset_DefaultPawnClass) = value;
		}
	}

	public unsafe TSubclassOf<APlayerController> ReplaySpectatorPlayerControllerClass
	{
		get
		{
			return *(TSubclassOf<APlayerController>*)(NativePtr + __PropertyOffset_ReplaySpectatorPlayerControllerClass);
		}
		set
		{
			*(TSubclassOf<APlayerController>*)(NativePtr + __PropertyOffset_ReplaySpectatorPlayerControllerClass) = value;
		}
	}

	public unsafe FText DefaultPlayerName
	{
		get
		{
			FastCheckIsValid();
			return _DefaultPlayerName ?? (_DefaultPlayerName = new FText(NativePtr + __PropertyOffset_DefaultPlayerName, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_DefaultPlayerName), (void*)value.NativePtr);
		}
	}

	public unsafe bool bUseSeamlessTravel
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseSeamlessTravel) & __PropertyMask_bUseSeamlessTravel) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseSeamlessTravel) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseSeamlessTravel) & ~__PropertyMask_bUseSeamlessTravel) | (value ? __PropertyMask_bUseSeamlessTravel : 0));
		}
	}

	public unsafe bool bStartPlayersAsSpectators
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStartPlayersAsSpectators) & __PropertyMask_bStartPlayersAsSpectators) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStartPlayersAsSpectators) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStartPlayersAsSpectators) & ~__PropertyMask_bStartPlayersAsSpectators) | (value ? __PropertyMask_bStartPlayersAsSpectators : 0));
		}
	}

	public unsafe bool bPauseable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPauseable) & __PropertyMask_bPauseable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPauseable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPauseable) & ~__PropertyMask_bPauseable) | (value ? __PropertyMask_bPauseable : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AGameModeBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AGameModeBase(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StartPlay()
	{
		__StartPlay_Internal(NativePtr);
	}

	public virtual APawn? SpawnDefaultPawnFor(AController? NewPlayer, AActor? StartSpot)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__SpawnDefaultPawnFor_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero, StartSpot?.NativePtr ?? IntPtr.Zero));
	}

	protected virtual APawn? SpawnDefaultPawnFor_Implementation(AController? NewPlayer, AActor? StartSpot)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__SpawnDefaultPawnFor_Implementation_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero, StartSpot?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe virtual APawn? SpawnDefaultPawnAtTransform(AController? NewPlayer, in FTransform SpawnTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__SpawnDefaultPawnAtTransform_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero, in reference));
	}

	protected unsafe virtual APawn? SpawnDefaultPawnAtTransform_Implementation(AController? NewPlayer, in FTransform SpawnTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__SpawnDefaultPawnAtTransform_Implementation_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero, in reference));
	}

	public virtual bool ShouldReset(AActor? ActorToReset)
	{
		return __ShouldReset_Internal(NativePtr, ActorToReset?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool ShouldReset_Implementation(AActor? ActorToReset)
	{
		return __ShouldReset_Implementation_Internal(NativePtr, ActorToReset?.NativePtr ?? IntPtr.Zero);
	}

	public void ReturnToMainMenuHost()
	{
		__ReturnToMainMenuHost_Internal(NativePtr);
	}

	public unsafe void RestartPlayerAtTransform(AController? NewPlayer, in FTransform SpawnTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		__RestartPlayerAtTransform_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero, in reference);
	}

	public void RestartPlayerAtPlayerStart(AController? NewPlayer, AActor? StartSpot)
	{
		__RestartPlayerAtPlayerStart_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero, StartSpot?.NativePtr ?? IntPtr.Zero);
	}

	public void RestartPlayer(AController? NewPlayer)
	{
		__RestartPlayer_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public void ResetLevel()
	{
		__ResetLevel_Internal(NativePtr);
	}

	public virtual bool PlayerCanRestart(APlayerController? Player)
	{
		return __PlayerCanRestart_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool PlayerCanRestart_Implementation(APlayerController? Player)
	{
		return __PlayerCanRestart_Implementation_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool MustSpectate(APlayerController? NewPlayerController)
	{
		return __MustSpectate_Internal(NativePtr, NewPlayerController?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool MustSpectate_Implementation(APlayerController? NewPlayerController)
	{
		return __MustSpectate_Implementation_Internal(NativePtr, NewPlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void K2_PostLogin(APlayerController? NewPlayer)
	{
		__K2_PostLogin_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void K2_OnSwapPlayerControllers(APlayerController? OldPC, APlayerController? NewPC)
	{
		__K2_OnSwapPlayerControllers_Internal(NativePtr, OldPC?.NativePtr ?? IntPtr.Zero, NewPC?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void K2_OnRestartPlayer(AController? NewPlayer)
	{
		__K2_OnRestartPlayer_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void K2_OnLogout(AController? ExitingController)
	{
		__K2_OnLogout_Internal(NativePtr, ExitingController?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe virtual void K2_OnChangeName(AController? Other, string NewName, bool bNameChange)
	{
		FString NewName2 = FString.AllocTemp(NewName);
		__K2_OnChangeName_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero, in NewName2, bNameChange);
		FString.NativeDestruct(&NewName2);
	}

	public unsafe AActor? K2_FindPlayerStart(AController? Player, string IncomingName = "")
	{
		FString IncomingName2 = FString.AllocTemp(IncomingName);
		AActor? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__K2_FindPlayerStart_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero, in IncomingName2));
		FString.NativeDestruct(&IncomingName2);
		return orCreateUObjectByNativePointer;
	}

	public virtual void InitStartSpot(AActor? StartSpot, AController? NewPlayer)
	{
		__InitStartSpot_Internal(NativePtr, StartSpot?.NativePtr ?? IntPtr.Zero, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual void InitStartSpot_Implementation(AActor? StartSpot, AController? NewPlayer)
	{
		__InitStartSpot_Implementation_Internal(NativePtr, StartSpot?.NativePtr ?? IntPtr.Zero, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void InitializeHUDForPlayer(APlayerController? NewPlayer)
	{
		__InitializeHUDForPlayer_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual void InitializeHUDForPlayer_Implementation(APlayerController? NewPlayer)
	{
		__InitializeHUDForPlayer_Implementation_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public bool HasMatchStarted()
	{
		return __HasMatchStarted_Internal(NativePtr);
	}

	public bool HasMatchEnded()
	{
		return __HasMatchEnded_Internal(NativePtr);
	}

	public virtual void HandleStartingNewPlayer(APlayerController? NewPlayer)
	{
		__HandleStartingNewPlayer_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual void HandleStartingNewPlayer_Implementation(APlayerController? NewPlayer)
	{
		__HandleStartingNewPlayer_Implementation_Internal(NativePtr, NewPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public int GetNumSpectators()
	{
		return __GetNumSpectators_Internal(NativePtr);
	}

	public int GetNumPlayers()
	{
		return __GetNumPlayers_Internal(NativePtr);
	}

	public virtual UClassStackOnlyPtr GetDefaultPawnClassForController(AController? InController)
	{
		return __GetDefaultPawnClassForController_Internal(NativePtr, InController?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual UClassStackOnlyPtr GetDefaultPawnClassForController_Implementation(AController? InController)
	{
		return __GetDefaultPawnClassForController_Implementation_Internal(NativePtr, InController?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe virtual AActor? FindPlayerStart(AController? Player, string IncomingName)
	{
		FString IncomingName2 = FString.AllocTemp(IncomingName);
		AActor? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__FindPlayerStart_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero, in IncomingName2));
		FString.NativeDestruct(&IncomingName2);
		return orCreateUObjectByNativePointer;
	}

	protected unsafe virtual AActor? FindPlayerStart_Implementation(AController? Player, string IncomingName)
	{
		FString IncomingName2 = FString.AllocTemp(IncomingName);
		AActor? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__FindPlayerStart_Implementation_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero, in IncomingName2));
		FString.NativeDestruct(&IncomingName2);
		return orCreateUObjectByNativePointer;
	}

	public virtual AActor? ChoosePlayerStart(AController? Player)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__ChoosePlayerStart_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero));
	}

	protected virtual AActor? ChoosePlayerStart_Implementation(AController? Player)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__ChoosePlayerStart_Implementation_Internal(NativePtr, Player?.NativePtr ?? IntPtr.Zero));
	}

	public void ChangePlayerController(TSubclassOf<APlayerController> NewPlayerControllerClass)
	{
		__ChangePlayerController_Internal(NativePtr, NewPlayerControllerClass._NativePtr);
	}

	public unsafe void ChangeName(AController? Controller, string NewName, bool bNameChange)
	{
		FString NewName2 = FString.AllocTemp(NewName);
		__ChangeName_Internal(NativePtr, Controller?.NativePtr ?? IntPtr.Zero, in NewName2, bNameChange);
		FString.NativeDestruct(&NewName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartPlay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnDefaultPawnFor_Internal(nint @this, nint NewPlayer, nint StartSpot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnDefaultPawnFor_Implementation_Internal(nint @this, nint NewPlayer, nint StartSpot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnDefaultPawnAtTransform_Internal(nint @this, nint NewPlayer, in FTransform SpawnTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnDefaultPawnAtTransform_Implementation_Internal(nint @this, nint NewPlayer, in FTransform SpawnTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShouldReset_Internal(nint @this, nint ActorToReset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShouldReset_Implementation_Internal(nint @this, nint ActorToReset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReturnToMainMenuHost_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartPlayerAtTransform_Internal(nint @this, nint NewPlayer, in FTransform SpawnTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartPlayerAtPlayerStart_Internal(nint @this, nint NewPlayer, nint StartSpot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartPlayer_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PlayerCanRestart_Internal(nint @this, nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PlayerCanRestart_Implementation_Internal(nint @this, nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MustSpectate_Internal(nint @this, nint NewPlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MustSpectate_Implementation_Internal(nint @this, nint NewPlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_PostLogin_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnSwapPlayerControllers_Internal(nint @this, nint OldPC, nint NewPC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnRestartPlayer_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnLogout_Internal(nint @this, nint ExitingController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnChangeName_Internal(nint @this, nint Other, in FString NewName, bool bNameChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_FindPlayerStart_Internal(nint @this, nint Player, in FString IncomingName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitStartSpot_Internal(nint @this, nint StartSpot, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitStartSpot_Implementation_Internal(nint @this, nint StartSpot, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeHUDForPlayer_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeHUDForPlayer_Implementation_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasMatchStarted_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasMatchEnded_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleStartingNewPlayer_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleStartingNewPlayer_Implementation_Internal(nint @this, nint NewPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumSpectators_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumPlayers_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDefaultPawnClassForController_Internal(nint @this, nint InController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDefaultPawnClassForController_Implementation_Internal(nint @this, nint InController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindPlayerStart_Internal(nint @this, nint Player, in FString IncomingName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindPlayerStart_Implementation_Internal(nint @this, nint Player, in FString IncomingName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ChoosePlayerStart_Internal(nint @this, nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ChoosePlayerStart_Implementation_Internal(nint @this, nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangePlayerController_Internal(nint @this, nint NewPlayerControllerClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeName_Internal(nint @this, nint Controller, in FString NewName, bool bNameChange);

	static AGameModeBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.GameModeBase");
	}

	protected AGameModeBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
