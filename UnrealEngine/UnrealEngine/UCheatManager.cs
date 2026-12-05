using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CheatManager")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UCheatManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CheatManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCheatManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCheatManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Walk()
	{
		__Walk_Internal(NativePtr);
	}

	public void ViewSelf()
	{
		__ViewSelf_Internal(NativePtr);
	}

	public unsafe void ViewPlayer(string S)
	{
		FString S2 = FString.AllocTemp(S);
		__ViewPlayer_Internal(NativePtr, in S2);
		FString.NativeDestruct(&S2);
	}

	public void ViewClass(TSubclassOf<AActor> DesiredClass)
	{
		__ViewClass_Internal(NativePtr, DesiredClass._NativePtr);
	}

	public void ViewActor(FName ActorName)
	{
		__ViewActor_Internal(NativePtr, ActorName);
	}

	public void UpdateSafeArea()
	{
		__UpdateSafeArea_Internal(NativePtr);
	}

	public void ToggleServerStatReplicatorUpdateStatNet()
	{
		__ToggleServerStatReplicatorUpdateStatNet_Internal(NativePtr);
	}

	public void ToggleServerStatReplicatorClientOverwrite()
	{
		__ToggleServerStatReplicatorClientOverwrite_Internal(NativePtr);
	}

	public void ToggleDebugCamera()
	{
		__ToggleDebugCamera_Internal(NativePtr);
	}

	public void ToggleAILogging()
	{
		__ToggleAILogging_Internal(NativePtr);
	}

	public void TestCollisionDistance()
	{
		__TestCollisionDistance_Internal(NativePtr);
	}

	public void Teleport()
	{
		__Teleport_Internal(NativePtr);
	}

	public unsafe void Summon(string ClassName)
	{
		FString ClassName2 = FString.AllocTemp(ClassName);
		__Summon_Internal(NativePtr, in ClassName2);
		FString.NativeDestruct(&ClassName2);
	}

	public void StreamLevelOut(FName PackageName)
	{
		__StreamLevelOut_Internal(NativePtr, PackageName);
	}

	public void StreamLevelIn(FName PackageName)
	{
		__StreamLevelIn_Internal(NativePtr, PackageName);
	}

	public void SpawnServerStatReplicator()
	{
		__SpawnServerStatReplicator_Internal(NativePtr);
	}

	public void Slomo(float NewTimeDilation)
	{
		__Slomo_Internal(NativePtr, NewTimeDilation);
	}

	public void SetWorldOrigin()
	{
		__SetWorldOrigin_Internal(NativePtr);
	}

	public void SetMouseSensitivityToDefault()
	{
		__SetMouseSensitivityToDefault_Internal(NativePtr);
	}

	public void ServerToggleAILogging()
	{
		__ServerToggleAILogging_Internal(NativePtr);
	}

	public void ReSetWorldOrigin()
	{
		__ReSetWorldOrigin_Internal(NativePtr);
	}

	public virtual void ReceiveInitCheatManager()
	{
		__ReceiveInitCheatManager_Internal(NativePtr);
	}

	public virtual void ReceiveEndPlay()
	{
		__ReceiveEndPlay_Internal(NativePtr);
	}

	public void PlayersOnly()
	{
		__PlayersOnly_Internal(NativePtr);
	}

	public void OnlyLoadLevel(FName PackageName)
	{
		__OnlyLoadLevel_Internal(NativePtr, PackageName);
	}

	public void LogLoc()
	{
		__LogLoc_Internal(NativePtr);
	}

	public void InvertMouse()
	{
		__InvertMouse_Internal(NativePtr);
	}

	public void God()
	{
		__God_Internal(NativePtr);
	}

	public void Ghost()
	{
		__Ghost_Internal(NativePtr);
	}

	public void FreezeFrame(float Delay)
	{
		__FreezeFrame_Internal(NativePtr, Delay);
	}

	public void Fly()
	{
		__Fly_Internal(NativePtr);
	}

	public void FlushLog()
	{
		__FlushLog_Internal(NativePtr);
	}

	public void EnableDebugCamera()
	{
		__EnableDebugCamera_Internal(NativePtr);
	}

	public void DumpVoiceMutingState()
	{
		__DumpVoiceMutingState_Internal(NativePtr);
	}

	public void DumpPartyState()
	{
		__DumpPartyState_Internal(NativePtr);
	}

	public void DumpOnlineSessionState()
	{
		__DumpOnlineSessionState_Internal(NativePtr);
	}

	public void DumpChatState()
	{
		__DumpChatState_Internal(NativePtr);
	}

	public void DoPatchTest()
	{
		__DoPatchTest_Internal(NativePtr);
	}

	public void DisableDebugCamera()
	{
		__DisableDebugCamera_Internal(NativePtr);
	}

	public void DestroyTarget()
	{
		__DestroyTarget_Internal(NativePtr);
	}

	public void DestroyServerStatReplicator()
	{
		__DestroyServerStatReplicator_Internal(NativePtr);
	}

	public void DestroyPawns(TSubclassOf<APawn> aClass)
	{
		__DestroyPawns_Internal(NativePtr, aClass._NativePtr);
	}

	public void DestroyAllPawnsExceptTarget()
	{
		__DestroyAllPawnsExceptTarget_Internal(NativePtr);
	}

	public void DestroyAll(TSubclassOf<AActor> aClass)
	{
		__DestroyAll_Internal(NativePtr, aClass._NativePtr);
	}

	public void DebugCapsuleSweepSize(float HalfHeight, float Radius)
	{
		__DebugCapsuleSweepSize_Internal(NativePtr, HalfHeight, Radius);
	}

	public void DebugCapsuleSweepPawn()
	{
		__DebugCapsuleSweepPawn_Internal(NativePtr);
	}

	public void DebugCapsuleSweepComplex(bool bTraceComplex)
	{
		__DebugCapsuleSweepComplex_Internal(NativePtr, bTraceComplex);
	}

	public void DebugCapsuleSweepClear()
	{
		__DebugCapsuleSweepClear_Internal(NativePtr);
	}

	public void DebugCapsuleSweepChannel(ECollisionChannel Channel)
	{
		__DebugCapsuleSweepChannel_Internal(NativePtr, Channel);
	}

	public void DebugCapsuleSweepCapture()
	{
		__DebugCapsuleSweepCapture_Internal(NativePtr);
	}

	public void DebugCapsuleSweep()
	{
		__DebugCapsuleSweep_Internal(NativePtr);
	}

	public void DamageTarget(float DamageAmount)
	{
		__DamageTarget_Internal(NativePtr, DamageAmount);
	}

	public unsafe void CheatScript(string ScriptName)
	{
		FString ScriptName2 = FString.AllocTemp(ScriptName);
		__CheatScript_Internal(NativePtr, in ScriptName2);
		FString.NativeDestruct(&ScriptName2);
	}

	public void ChangeSize(float F)
	{
		__ChangeSize_Internal(NativePtr, F);
	}

	public unsafe void BugItStringCreator(FVector ViewLocation, FRotator ViewRotation, ref string GoString, ref string LocString)
	{
		FString GoString2 = FString.AllocTemp(GoString);
		FString LocString2 = FString.AllocTemp(LocString);
		__BugItStringCreator_Internal(NativePtr, ViewLocation, ViewRotation, ref GoString2, ref LocString2);
		GoString = FString.ToString(in GoString2);
		FString.NativeDestruct(&GoString2);
		LocString = FString.ToString(in LocString2);
		FString.NativeDestruct(&LocString2);
	}

	public void BugItGo(float X, float Y, float Z, float Pitch, float Yaw, float Roll)
	{
		__BugItGo_Internal(NativePtr, X, Y, Z, Pitch, Yaw, Roll);
	}

	public unsafe void BugIt(string ScreenShotDescription = "")
	{
		FString ScreenShotDescription2 = FString.AllocTemp(ScreenShotDescription);
		__BugIt_Internal(NativePtr, in ScreenShotDescription2);
		FString.NativeDestruct(&ScreenShotDescription2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Walk_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ViewSelf_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ViewPlayer_Internal(nint @this, in FString S);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ViewClass_Internal(nint @this, nint DesiredClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ViewActor_Internal(nint @this, FName ActorName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateSafeArea_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleServerStatReplicatorUpdateStatNet_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleServerStatReplicatorClientOverwrite_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleDebugCamera_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleAILogging_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestCollisionDistance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Teleport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Summon_Internal(nint @this, in FString ClassName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StreamLevelOut_Internal(nint @this, FName PackageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StreamLevelIn_Internal(nint @this, FName PackageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SpawnServerStatReplicator_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Slomo_Internal(nint @this, float NewTimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldOrigin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMouseSensitivityToDefault_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerToggleAILogging_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReSetWorldOrigin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveInitCheatManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveEndPlay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayersOnly_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnlyLoadLevel_Internal(nint @this, FName PackageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LogLoc_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InvertMouse_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __God_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Ghost_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FreezeFrame_Internal(nint @this, float Delay);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Fly_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushLog_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableDebugCamera_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DumpVoiceMutingState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DumpPartyState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DumpOnlineSessionState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DumpChatState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DoPatchTest_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DisableDebugCamera_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyServerStatReplicator_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyPawns_Internal(nint @this, nint aClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyAllPawnsExceptTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyAll_Internal(nint @this, nint aClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweepSize_Internal(nint @this, float HalfHeight, float Radius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweepPawn_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweepComplex_Internal(nint @this, bool bTraceComplex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweepClear_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweepChannel_Internal(nint @this, TEnumAsByte<ECollisionChannel> Channel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweepCapture_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCapsuleSweep_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DamageTarget_Internal(nint @this, float DamageAmount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CheatScript_Internal(nint @this, in FString ScriptName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeSize_Internal(nint @this, float F);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BugItStringCreator_Internal(nint @this, FVector ViewLocation, FRotator ViewRotation, ref FString GoString, ref FString LocString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BugItGo_Internal(nint @this, float X, float Y, float Z, float Pitch, float Yaw, float Roll);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BugIt_Internal(nint @this, in FString ScreenShotDescription);

	static UCheatManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CheatManager");
	}

	protected UCheatManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
