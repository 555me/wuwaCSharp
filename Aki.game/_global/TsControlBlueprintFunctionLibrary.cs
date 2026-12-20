using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsControlBlueprintFunctionLibrary.TsControlBlueprintFunctionLibrary_C")]
public class TsControlBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMoveVectorCache_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector2D __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMoveDirectionCache_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector2D __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetWorldMoveDirectionCache_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector2D __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetWorldMoveDirectionCacheWithAiInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector2D __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMoveVector_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector2D __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMoveDirection_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector2D __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PlayKuroForceFeedback_FunctionParams
	{
		[FieldOffset(0)]
		public nint forceFeedbackEffect;

		[FieldOffset(8)]
		public FName tag;

		[FieldOffset(20)]
		public bool bLooping;

		[FieldOffset(21)]
		public bool bIgnoreTimeDilation;

		[FieldOffset(22)]
		public bool bPlayWhilePaused;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __StopKuroForceFeedback_FunctionParams
	{
		[FieldOffset(0)]
		public nint forceFeedbackEffect;

		[FieldOffset(8)]
		public FName tag;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __BpInputReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetUseControllerRotationYaw_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool value;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetBpInputComponent_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint bpInputComp;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LoadAiConfigs_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int aiId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetEntityPossessedByAi_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString reason;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEntityPossessedByPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StaticVariableRuleIgnore]
	private static FVector2D _tmpVector2D = new FVector2D();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsControlBlueprintFunctionLibrary.TsControlBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector2D GetMoveVectorCache(int entityId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component == null)
		{
			return FVector2D.ZeroVector;
		}
		Vector moveVectorCache = component.GetMoveVectorCache();
		_tmpVector2D.X = (float)moveVectorCache.X;
		_tmpVector2D.Y = (float)moveVectorCache.Y;
		return _tmpVector2D;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector2D GetMoveDirectionCache(int entityId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component == null)
		{
			return FVector2D.ZeroVector;
		}
		Vector moveDirectionCache = component.GetMoveDirectionCache();
		_tmpVector2D.X = (float)moveDirectionCache.X;
		_tmpVector2D.Y = (float)moveDirectionCache.Y;
		return _tmpVector2D;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector2D GetWorldMoveDirectionCache(int entityId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component == null)
		{
			return FVector2D.ZeroVector;
		}
		Vector worldMoveDirectionCache = component.GetWorldMoveDirectionCache();
		_tmpVector2D.X = (float)worldMoveDirectionCache.X;
		_tmpVector2D.Y = (float)worldMoveDirectionCache.Y;
		return _tmpVector2D;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector2D GetWorldMoveDirectionCacheWithAiInput(int entityId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null && component2 == null)
		{
			return FVector2D.ZeroVector;
		}
		if (component != null && ((EntityComponent)component).Active)
		{
			Vector worldMoveDirectionCache = component.GetWorldMoveDirectionCache();
			_tmpVector2D.X = (float)worldMoveDirectionCache.X;
			_tmpVector2D.Y = (float)worldMoveDirectionCache.Y;
			return _tmpVector2D;
		}
		if (component2 != null && ((EntityComponent)component2).Active)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			_tmpVector2D.X = (float)inputDirectProxy.X;
			_tmpVector2D.Y = (float)inputDirectProxy.Y;
			return _tmpVector2D;
		}
		return FVector2D.ZeroVector;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector2D GetMoveVector(int entityId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component == null)
		{
			return FVector2D.ZeroVector;
		}
		component.GetMoveVector(TmpVector);
		_tmpVector2D.X = (float)TmpVector.X;
		_tmpVector2D.Y = (float)TmpVector.Y;
		return _tmpVector2D;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector2D GetMoveDirection(int entityId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component == null)
		{
			return FVector2D.ZeroVector;
		}
		component.GetMoveDirection(TmpVector);
		_tmpVector2D.X = (float)TmpVector.X;
		_tmpVector2D.Y = (float)TmpVector.Y;
		return _tmpVector2D;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void PlayKuroForceFeedback(UKuroForceFeedbackEffect forceFeedbackEffect, FName tag, bool bLooping, bool bIgnoreTimeDilation, bool bPlayWhilePaused)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad() && Global.CharacterController != null)
		{
			((ABasePlayerController)Global.CharacterController).PlayKuroForceFeedback(forceFeedbackEffect, tag, bLooping, bIgnoreTimeDilation, bPlayWhilePaused);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StopKuroForceFeedback(UKuroForceFeedbackEffect forceFeedbackEffect, FName tag)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (Global.CharacterController != null)
		{
			((ABasePlayerController)Global.CharacterController).StopKuroForceFeedback(forceFeedbackEffect, tag);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void BpInputReceiveEndPlay(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && !val.IsEnd && !UKuroStaticLibrary.IsWorldTearingDown(Info.Instance.World))
		{
			Log instance = Log.Instance;
			CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
			object item;
			if (component == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = component.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			(string, object) reference = ("Actor", item);
			instance.Error((ELogModule)86, (ELogAuthor)6, "Bp Input Destroy at Wrong Time.", new ReadOnlySpan<(string, object)>(in reference));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetUseControllerRotationYaw(int entityId, bool value)
	{
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null)
		{
			component.UseControllerRotation = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetBpInputComponent(int entityId, BP_InputBase_C bpInputComp)
	{
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null)
		{
			component.SetBpInputComp(bpInputComp);
			if (component2 != null && component2.Actor != null)
			{
				bpInputComp.OwnerActor = (ABaseCharacter?)(object)component2.Actor;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LoadAiConfigs(int entityId, int aiId)
	{
		EntitySystem.Instance.GetComponent<CharacterAiComponent>(entityId)?.LoadAiConfigs(aiId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetEntityPossessedByAi(int entityId, string reason)
	{
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityById(entityId);
		if (entityHandle != null)
		{
			CharacterUtils.SetEntityPossessedByAi(entityHandle, reason);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetEntityPossessedByPlayer(int entityId)
	{
		CharacterAiComponent component = EntitySystem.Instance.GetComponent<CharacterAiComponent>(entityId);
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		CharacterInputComponent component3 = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		CharacterMoveComponent component4 = EntitySystem.Instance.GetComponent<CharacterMoveComponent>(entityId);
		if (component2 == null || component3 == null || component4 == null)
		{
			return;
		}
		component?.SetAiEnableByPlayerControl(enable: false);
		TsCharacterController characterController = Global.CharacterController;
		TsBaseCharacter actor = component2.Actor;
		if ((object)((AController)characterController).Pawn != actor)
		{
			((UActorComponent)((ACharacter)actor).Mesh).AddTickPrerequisiteActor((AActor)(object)characterController);
			((AController)characterController).Possess((APawn)(object)actor);
			component4.StopMove(isStop: false, "SetEntityPossessedByPlayer");
			if (!((EntityComponent)component3).Active)
			{
				component3.SetActive(value: true);
			}
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsControlBlueprintFunctionLibrary.TsControlBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsControlBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsControlBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsControlBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetMoveVectorCache_Implementation(__GetMoveVectorCache_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetMoveVectorCache(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetMoveDirectionCache_Implementation(__GetMoveDirectionCache_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetMoveDirectionCache(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetWorldMoveDirectionCache_Implementation(__GetWorldMoveDirectionCache_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetWorldMoveDirectionCache(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetWorldMoveDirectionCacheWithAiInput_Implementation(__GetWorldMoveDirectionCacheWithAiInput_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetWorldMoveDirectionCacheWithAiInput(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetMoveVector_Implementation(__GetMoveVector_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetMoveVector(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetMoveDirection_Implementation(__GetMoveDirection_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetMoveDirection(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_PlayKuroForceFeedback_Implementation(__PlayKuroForceFeedback_FunctionParams* __Params)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		PlayKuroForceFeedback(BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroForceFeedbackEffect>(__Params->forceFeedbackEffect), __Params->tag, __Params->bLooping, __Params->bIgnoreTimeDilation, __Params->bPlayWhilePaused);
	}

	protected unsafe static void __CPPCALL_StopKuroForceFeedback_Implementation(__StopKuroForceFeedback_FunctionParams* __Params)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		StopKuroForceFeedback(BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroForceFeedbackEffect>(__Params->forceFeedbackEffect), __Params->tag);
	}

	protected unsafe static void __CPPCALL_BpInputReceiveEndPlay_Implementation(__BpInputReceiveEndPlay_FunctionParams* __Params)
	{
		BpInputReceiveEndPlay(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetUseControllerRotationYaw_Implementation(__SetUseControllerRotationYaw_FunctionParams* __Params)
	{
		SetUseControllerRotationYaw(__Params->entityId, __Params->value);
	}

	protected unsafe static void __CPPCALL_SetBpInputComponent_Implementation(__SetBpInputComponent_FunctionParams* __Params)
	{
		BP_InputBase_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_InputBase_C>(__Params->bpInputComp);
		SetBpInputComponent(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_LoadAiConfigs_Implementation(__LoadAiConfigs_FunctionParams* __Params)
	{
		LoadAiConfigs(__Params->entityId, __Params->aiId);
	}

	protected unsafe static void __CPPCALL_SetEntityPossessedByAi_Implementation(__SetEntityPossessedByAi_FunctionParams* __Params)
	{
		string reason = FString.ToString((void*)(&__Params->reason));
		SetEntityPossessedByAi(__Params->entityId, reason);
	}

	protected unsafe static void __CPPCALL_SetEntityPossessedByPlayer_Implementation(__SetEntityPossessedByPlayer_FunctionParams* __Params)
	{
		SetEntityPossessedByPlayer(__Params->entityId);
	}

	static TsControlBlueprintFunctionLibrary()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
