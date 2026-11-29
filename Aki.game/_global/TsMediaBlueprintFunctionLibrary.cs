using System;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMediaBlueprintFunctionLibrary.TsMediaBlueprintFunctionLibrary_C")]
public class TsMediaBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAffectedByP1orP3_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __PostAkEventByTs_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint charAkComponent;

		[FieldOffset(16)]
		public nint eventPtr;

		[FieldOffset(24)]
		public FString attachName;

		[FieldOffset(40)]
		public byte switchDataRef;

		[FieldOffset(56)]
		public bool bFollow;

		[FieldOffset(64)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __PostAkEventByTsWithoutData_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint charAkComponent;

		[FieldOffset(16)]
		public nint eventPtr;

		[FieldOffset(24)]
		public FString attachName;

		[FieldOffset(40)]
		public byte switchData;

		[FieldOffset(56)]
		public bool bFollow;

		[FieldOffset(64)]
		public nint __WorldContext;

		[FieldOffset(72)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool bDebug;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetAkComponentBySocketName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString socketName;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetFootSwitch_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString footSwitch;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetFootSwitch_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetWaterDepth_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PostRoleAudioEvent_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString action;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetMechaAttackAudioLevel_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int level;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __EmitFootOnTheGroundEvent_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMediaBlueprintFunctionLibrary.TsMediaBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetAffectedByP1orP3(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId)?.IsP1 ?? true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void PostAkEventByTs(int entityId, UAkComponent charAkComponent, UAkAudioEvent eventPtr, string attachName, ref TArray<string> switchDataRef, bool bFollow)
	{
		CharacterAkComponent component = EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId);
		if (component != null)
		{
			TArray<string> switchData = switchDataRef;
			component.PostAkEvent(charAkComponent, eventPtr, attachName, switchData, bFollow);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float PostAkEventByTsWithoutData(int entityId, UAkComponent charAkComponent, UAkAudioEvent eventPtr, string attachName, ref TArray<string> switchData, bool bFollow)
	{
		CharacterAkComponent component = EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId);
		if (component == null)
		{
			return -1f;
		}
		return component.PostAkEvent(charAkComponent, eventPtr, attachName, switchData, bFollow);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDebug(int entityId, bool bDebug)
	{
		EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId)?.SetDebug(bDebug);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static UAkComponent? GetAkComponentBySocketName(int entityId, string socketName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId)?.GetAkComponentBySocketName(FNameUtil.GetDynamicFName(socketName).Value);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetFootSwitch(int entityId, string footSwitch)
	{
		CharacterAkComponent component = EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId);
		if (component != null)
		{
			component.FootSwitch = footSwitch;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetFootSwitch(int entityId)
	{
		CharacterAkComponent component = EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		return component.FootSwitch;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetWaterDepth(int entityId)
	{
		CharacterAkComponent component = EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId);
		if (component == null)
		{
			return 0f;
		}
		return (float)component.WaterDepth;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void PostRoleAudioEvent(int entityId, string action)
	{
		EntitySystem.Instance.GetComponent<CharacterAkComponent>(entityId)?.PostAudioEvent(action);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetMechaAttackAudioLevel(int entityId, int level)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		AActor val = EntitySystem.Instance.GetComponent<MechaAudioComponent>(entityId)?.GetAudioOwner();
		if (val != null)
		{
			AudioSystem.Instance.SetRtpcValue("role_suikai_attack05_em_level", (float)level, (Nullable)new SetRtpcValueArgs
			{
				Actor = val
			});
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EmitFootOnTheGroundEvent()
	{
		EventSystem.Instance.Emit(EEventName.OnCharFootOnTheGround, p1: false);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMediaBlueprintFunctionLibrary.TsMediaBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsMediaBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsMediaBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsMediaBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetAffectedByP1orP3_Implementation(__GetAffectedByP1orP3_FunctionParams* __Params)
	{
		__Params->__Result = GetAffectedByP1orP3(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_PostAkEventByTs_Implementation(__PostAkEventByTs_FunctionParams* __Params)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		UAkComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(__Params->charAkComponent);
		UAkAudioEvent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkAudioEvent>(__Params->eventPtr);
		string attachName = FString.ToString((void*)(&__Params->attachName));
		TArray<string> switchDataRef = new TArray<string>((nint)(&__Params->switchDataRef), true, true);
		PostAkEventByTs(__Params->entityId, orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, attachName, ref switchDataRef, __Params->bFollow);
		if (switchDataRef != null)
		{
			((UnrealProxyObject)switchDataRef).CopyTo((nint)(&__Params->switchDataRef), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_PostAkEventByTsWithoutData_Implementation(__PostAkEventByTsWithoutData_FunctionParams* __Params)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UAkComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(__Params->charAkComponent);
		UAkAudioEvent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkAudioEvent>(__Params->eventPtr);
		string attachName = FString.ToString((void*)(&__Params->attachName));
		TArray<string> switchData = new TArray<string>((nint)(&__Params->switchData), true, true);
		__Params->__Result = PostAkEventByTsWithoutData(__Params->entityId, orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, attachName, ref switchData, __Params->bFollow);
		if (switchData != null)
		{
			((UnrealProxyObject)switchData).CopyTo((nint)(&__Params->switchData), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_SetDebug_Implementation(__SetDebug_FunctionParams* __Params)
	{
		SetDebug(__Params->entityId, __Params->bDebug);
	}

	protected unsafe static void __CPPCALL_GetAkComponentBySocketName_Implementation(__GetAkComponentBySocketName_FunctionParams* __Params)
	{
		string socketName = FString.ToString((void*)(&__Params->socketName));
		nint* num = &__Params->__Result;
		UAkComponent? akComponentBySocketName = GetAkComponentBySocketName(__Params->entityId, socketName);
		*num = ((akComponentBySocketName != null) ? ((UnrealObject)akComponentBySocketName).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_SetFootSwitch_Implementation(__SetFootSwitch_FunctionParams* __Params)
	{
		string footSwitch = FString.ToString((void*)(&__Params->footSwitch));
		SetFootSwitch(__Params->entityId, footSwitch);
	}

	protected unsafe static void __CPPCALL_GetFootSwitch_Implementation(__GetFootSwitch_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetFootSwitch(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetWaterDepth_Implementation(__GetWaterDepth_FunctionParams* __Params)
	{
		__Params->__Result = GetWaterDepth(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_PostRoleAudioEvent_Implementation(__PostRoleAudioEvent_FunctionParams* __Params)
	{
		string action = FString.ToString((void*)(&__Params->action));
		PostRoleAudioEvent(__Params->entityId, action);
	}

	protected unsafe static void __CPPCALL_SetMechaAttackAudioLevel_Implementation(__SetMechaAttackAudioLevel_FunctionParams* __Params)
	{
		SetMechaAttackAudioLevel(__Params->entityId, __Params->level);
	}

	protected unsafe static void __CPPCALL_EmitFootOnTheGroundEvent_Implementation(__EmitFootOnTheGroundEvent_FunctionParams* __Params)
	{
		EmitFootOnTheGroundEvent();
	}
}
