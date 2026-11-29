using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiSceneDangoActor.TsUiSceneDangoActor_C")]
public class TsUiSceneDangoActor : AActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiSceneDangoActor.TsUiSceneDangoActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	public UiModelBase Model { get; private set; }

	private int ActorIndex { get; set; }

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	public void Init(int actorIndex, int useWay)
	{
		ActorIndex = actorIndex;
		((AActor)this).SetTickableWhenPaused(true);
		((AActor)this).SetActorTickEnabled(true);
		((AActor)this).CustomTimeDilation = CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		UKuroRenderingRuntimeBPPluginBPLibrary.SetActorUISceneRendering((AActor)(object)this, true);
		Model = UiModelSystem.Instance.CreateUiModelByUseWay((EUiModelUseWay)useWay, (AActor)(object)this);
		Model?.Init();
		Model?.Start();
		((AActor)this).SetPrimitiveEntityType(1u);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiSceneDangoActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float deltaSeconds)
	{
		Model?.Tick(deltaSeconds);
	}

	public int GetActorIndex()
	{
		return ActorIndex;
	}

	public void SetState(EDangoState state, float stateParam = 0f, float stateParam2 = 0f)
	{
		GetStateMachine()?.SetState(state, stateParam, stateParam2);
	}

	public UiDangoStateMachineComponent GetStateMachine()
	{
		return Model?.CheckGetComponent<UiDangoStateMachineComponent>();
	}

	public void Destroy()
	{
		Model?.End();
		Model?.Clear();
		Model = null;
		ActorIndex = 0;
		ActorSystem.Instance.Put("TsUiSceneDangoActor.Destroy", (AActor)(object)this, (TClearFunction)null);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiSceneDangoActor.TsUiSceneDangoActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiSceneDangoActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiSceneDangoActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiSceneDangoActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}
}
