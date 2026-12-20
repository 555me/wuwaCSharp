using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Scene/Item/SceneInteractionDebugActor.SceneInteractionDebugActor_C")]
public class SceneInteractionDebugActor : AActor, IUnrealUObject, IUnrealObject
{
	public ESceneInteractionEffect? EffectKey;

	public Nullable InitState;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Scene/Item/SceneInteractionDebugActor.SceneInteractionDebugActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	private static int __PropertyOffset_HandleId;

	private static int __PropertyOffset_DebugActorRef;

	private static int __PropertyOffset_DebugActorKey;

	private static int __PropertyOffset_NeedTransition;

	private static int __PropertyOffset_Force;

	private static int __PropertyOffset_LevelName;

	private static int __PropertyOffset_CountNumber;

	private static int __PropertyOffset_BaseForce;

	private static int __PropertyOffset_OriginOffset;

	private static int __PropertyOffset_DamageRadius;

	private static int __PropertyOffset_ImpluseFactor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int HandleId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HandleId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HandleId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? DebugActorRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActorRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActorRef), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string DebugActorKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActorKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActorKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NeedTransition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedTransition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedTransition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Force
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Force);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Force) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LevelName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CountNumber
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CountNumber);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CountNumber) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BaseForce
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseForce);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseForce) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector OriginOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DamageRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DamageRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DamageRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ImpluseFactor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ImpluseFactor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ImpluseFactor) = value;
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		HandleId = -1;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState1()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState1"), StaticClass(), ref num, ref num2))
		{
			ChangeState1_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState1_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state1", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)0, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState2()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState2"), StaticClass(), ref num, ref num2))
		{
			ChangeState2_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState2_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state2", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)1, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState3()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState3"), StaticClass(), ref num, ref num2))
		{
			ChangeState3_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState3_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state3", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)2, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState4()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState4"), StaticClass(), ref num, ref num2))
		{
			ChangeState4_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState4_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state4", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)3, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState5()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState5"), StaticClass(), ref num, ref num2))
		{
			ChangeState5_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState5_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state5", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)4, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState6()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState6"), StaticClass(), ref num, ref num2))
		{
			ChangeState6_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState6_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state6", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)5, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState7()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState7"), StaticClass(), ref num, ref num2))
		{
			ChangeState7_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState7_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state7", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)6, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeState8()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeState8"), StaticClass(), ref num, ref num2))
		{
			ChangeState8_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeState8_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "change state8", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().SwitchSceneInteractionToState(HandleId, (EKuroSceneInteractionState)7, NeedTransition, Force);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Create()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Create"), StaticClass(), ref num, ref num2))
		{
			Create_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Create_Implementation()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "create", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				Remove();
			}
			string text = LevelName;
			if (text.StartsWith("World'"))
			{
				text = LevelName.Replace("World'", "");
				text = text.Split('.')[0];
			}
			HandleId = SceneInteractionManager.Get().CreateSceneInteractionLevel(text, InitState, ((AActor)this).D_K2_GetActorLocation(), ((AActor)this).K2_GetActorRotation(), () =>
			{
				Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "level streaming complete", default(ReadOnlySpan<(string, object)>));
			});
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Remove()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Remove"), StaticClass(), ref num, ref num2))
		{
			Remove_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Remove_Implementation()
	{
		if (RenderModuleController.Instance.IsRuntime())
		{
			Log.Instance.Info((ELogModule)81, (ELogAuthor)11, "remove", default(ReadOnlySpan<(string, object)>));
			if (HandleId >= 0)
			{
				SceneInteractionManager.Get().DestroySceneInteraction(HandleId);
				HandleId = -1;
				DebugActorRef = null;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void PrintState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PrintState"), StaticClass(), ref num, ref num2))
		{
			PrintState_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void PrintState_Implementation()
	{
		_ = HandleId;
		_ = 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void PlaySceneEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PlaySceneEffect"), StaticClass(), ref num, ref num2))
		{
			PlaySceneEffect_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void PlaySceneEffect_Implementation()
	{
		if (HandleId >= 0)
		{
			SceneInteractionManager.Get().PlaySceneInteractionEffect(HandleId, EffectKey.Value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeDirection()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeDirection"), StaticClass(), ref num, ref num2))
		{
			ChangeDirection_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeDirection_Implementation()
	{
		if (HandleId >= 0)
		{
			CountNumber++;
			SceneInteractionManager.Get().ChangeSceneInteractionPlayDirection(HandleId, CountNumber % 2f == 0f);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void GetDebugActorRefByKey()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugActorRefByKey"), StaticClass(), ref num, ref num2))
		{
			GetDebugActorRefByKey_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void GetDebugActorRefByKey_Implementation()
	{
		if (HandleId >= 0)
		{
			AActor sceneInteractionActorByKey = SceneInteractionManager.Get().GetSceneInteractionActorByKey(HandleId, DebugActorKey);
			HandleId = -1;
			DebugActorRef = sceneInteractionActorByKey;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Scene/Item/SceneInteractionDebugActor.SceneInteractionDebugActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SceneInteractionDebugActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SceneInteractionDebugActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SceneInteractionDebugActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState1_Implementation()
	{
		ChangeState1_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState2_Implementation()
	{
		ChangeState2_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState3_Implementation()
	{
		ChangeState3_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState4_Implementation()
	{
		ChangeState4_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState5_Implementation()
	{
		ChangeState5_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState6_Implementation()
	{
		ChangeState6_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState7_Implementation()
	{
		ChangeState7_Implementation();
	}

	protected virtual void __CPPCALL_ChangeState8_Implementation()
	{
		ChangeState8_Implementation();
	}

	protected virtual void __CPPCALL_Create_Implementation()
	{
		Create_Implementation();
	}

	protected virtual void __CPPCALL_Remove_Implementation()
	{
		Remove_Implementation();
	}

	protected virtual void __CPPCALL_PrintState_Implementation()
	{
		PrintState_Implementation();
	}

	protected virtual void __CPPCALL_PlaySceneEffect_Implementation()
	{
		PlaySceneEffect_Implementation();
	}

	protected virtual void __CPPCALL_ChangeDirection_Implementation()
	{
		ChangeDirection_Implementation();
	}

	protected virtual void __CPPCALL_GetDebugActorRefByKey_Implementation()
	{
		GetDebugActorRefByKey_Implementation();
	}
}
