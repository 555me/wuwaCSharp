using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiSceneRoleActor.TsUiSceneRoleActor_C")]
public class TsUiSceneRoleActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __NotifyNatureStart_FunctionParams
	{
		[FieldOffset(0)]
		public nint sourceAnimInstance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsShowUiWepaonEffect_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public UiModelBase? Model;

	private int RoleActorIndex;

	private FVectorDouble BeforeMoveOutPos = Vector.ZeroVectorDouble;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiSceneRoleActor.TsUiSceneRoleActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	public event Action<UAnimInstance>? NatureStarted;

	public void Init(int roleActorIndex, EUiModelUseWay useWay)
	{
		RoleActorIndex = roleActorIndex;
		((AActor)this).SetTickableWhenPaused(true);
		((AActor)this).SetActorTickEnabled(true);
		((AActor)this).CustomTimeDilation = CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		UKuroRenderingRuntimeBPPluginBPLibrary.SetActorUISceneRendering((AActor)(object)this, true);
		Model = UiModelSystem.Instance.CreateUiModelByUseWay(useWay, (AActor)(object)this);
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
		if (((object)this).GetType() == typeof(TsUiSceneRoleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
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

	public int GetRoleActorIndex()
	{
		return RoleActorIndex;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public void NotifyNatureStart(UAnimInstance sourceAnimInstance)
	{
		Model?.GetComponent<UiRoleDataComponent>();
		UiModelActorComponent uiModelActorComponent = Model?.GetComponent<UiModelActorComponent>();
		USkeletalMeshComponent val = uiModelActorComponent?.MainMeshComponent;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			uiModelActorComponent.GetAnimInstanceFromSkeletalMesh(val);
		}
		NatureStarted?.Invoke(sourceAnimInstance);
	}

	public void Destroy()
	{
		NatureStarted = null;
		Model?.End();
		Model?.Clear();
		Model = null;
		RoleActorIndex = 0;
		UKuroActorManager.DestroyActor((AActor)(object)this);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool IsShowUiWepaonEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiSceneRoleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("IsShowUiWepaonEffect"), StaticClass(), ref num, ref num2))
		{
			return IsShowUiWepaonEffect_Implementation();
		}
		__IsShowUiWepaonEffect_FunctionParams* ptr = (__IsShowUiWepaonEffect_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool IsShowUiWepaonEffect_Implementation()
	{
		return true;
	}

	public void SetMoveOutActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		BeforeMoveOutPos = ((AActor)this).D_K2_GetActorLocation();
		FHitResult val = null;
		((AActor)this).D_K2_SetActorLocation(Vector.ZeroVectorDouble, false, ref val, false);
	}

	public void SetMoveInActor()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = null;
		((AActor)this).D_K2_SetActorLocation(BeforeMoveOutPos, false, ref val, false);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiSceneRoleActor.TsUiSceneRoleActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiSceneRoleActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiSceneRoleActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiSceneRoleActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe virtual void __CPPCALL_NotifyNatureStart_Implementation(__NotifyNatureStart_FunctionParams* __Params)
	{
		UAnimInstance orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__Params->sourceAnimInstance);
		NotifyNatureStart(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_IsShowUiWepaonEffect_Implementation(__IsShowUiWepaonEffect_FunctionParams* __Params)
	{
		__Params->__Result = IsShowUiWepaonEffect_Implementation();
	}
}
