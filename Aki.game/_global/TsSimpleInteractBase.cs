using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Core.World;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractBase.TsSimpleInteractBase_C")]
public class TsSimpleInteractBase : AKuroEffectActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetBestTransform_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public FVector moveOffset;

		[FieldOffset(20)]
		public float halfHeight;

		[FieldOffset(24)]
		public float radius;

		[FieldOffset(28)]
		public SSimpleInteractResult __Result;
	}

	private const float CHECK_DRAW_PERIODIC = 0.45f;

	private const float CHECK_DRAW_THREADHOLD = 25000000f;

	private float CheckDrawTime;

	private bool LastCheckDrawResult;

	protected bool IsLegal;

	protected Transform? SelfTransform;

	protected Vector? SelfLocation;

	protected SSimpleInteractResult TmpResult;

	protected Vector? ActorLocation;

	protected Vector? SelfToActor;

	protected Vector? MoveOffset;

	protected Vector? TmpVector1;

	protected Vector? TmpVector2;

	protected Vector? TmpVector3;

	protected Vector? TmpVector4;

	protected UTraceLineElement? LineTrace;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractBase.TsSimpleInteractBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TypeId;

	private static int __PropertyOffset_Text;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int TypeId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TypeId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TypeId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UTextRenderComponent? Text
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextRenderComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Text));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Text), (IUnrealUObject)(object)value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleInteractBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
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
		OnBeginPlay();
	}

	protected virtual void OnBeginPlay()
	{
		WorldModel.Instance.AddTsSimpleInteractItem(this);
		SelfTransform = Transform.Create();
		SelfLocation = Vector.Create();
		TmpResult = default;
		ActorLocation = Vector.Create();
		SelfToActor = Vector.Create();
		MoveOffset = Vector.Create();
		TmpVector1 = Vector.Create();
		TmpVector2 = Vector.Create();
		TmpVector3 = Vector.Create();
		TmpVector4 = Vector.Create();
		((USceneComponent)Text).SetHiddenInGame(true, false);
		((UActorComponent)Text).SetComponentTickEnabled(false);
		InitTraceInfo();
		UpdateData();
	}

	protected virtual void UpdateData()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Transform? selfTransform = SelfTransform;
		FTransformDouble val = ((AActor)this).D_GetTransform();
		selfTransform.FromUeTransform(ref val);
		SelfLocation.DeepCopy(SelfTransform.GetLocation());
	}

	protected void InitTraceInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).bIsSingle = true;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleInteractBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(EndPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)EndPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		WorldModel.Instance.RemoveTsSimpleInteractItem(this);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void EditorInit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleInteractBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EditorInit"), StaticClass(), ref num, ref num2))
		{
			EditorInit_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void EditorInit_Implementation()
	{
		((AKuroEffectActor)this).bEditorTickBySelected = false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void EditorTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleInteractBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EditorTick"), StaticClass(), ref num, ref num2))
		{
			EditorTick_Implementation(deltaSeconds);
			return;
		}
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__EditorTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void EditorTick_Implementation(float deltaSeconds)
	{
		if (CheckDraw(deltaSeconds))
		{
			OnDraw();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual SSimpleInteractResult GetBestTransform(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleInteractBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetBestTransform"), StaticClass(), ref num, ref num2))
		{
			return GetBestTransform_Implementation(actor, moveOffset, halfHeight, radius);
		}
		__GetBestTransform_FunctionParams* ptr = (__GetBestTransform_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->actor = ((actor != null) ? ((UnrealObject)actor).NativePtr : 0);
		Unsafe.Write(&ptr->moveOffset, moveOffset);
		ptr->halfHeight = halfHeight;
		ptr->radius = radius;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		SSimpleInteractResult _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected SSimpleInteractResult GetBestTransform_Implementation(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return OnGetBestTransform(actor, moveOffset, halfHeight, radius);
	}

	protected virtual SSimpleInteractResult OnGetBestTransform(AActor actor, FVector moveOffset, float halfHeight, float radius)
	{
		TmpResult.Success = false;
		return TmpResult;
	}

	private bool CheckDraw(float deltaSeconds)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (CheckDrawTime == 0f)
		{
			CheckDrawTime = 0f;
		}
		CheckDrawTime -= deltaSeconds;
		if (CheckDrawTime < 0f)
		{
			CheckDrawTime = 0.45f;
			FVector val = new FVector();
			FRotator val2 = new FRotator();
			UKuroRenderingRuntimeBPPluginBPLibrary.GetLevelEditorCameraLocationAndForward((UObject)(object)this, ref val, ref val2);
			FVectorDouble val3 = ((AActor)this).D_K2_GetActorLocation();
			FVector text = val;
			text.X -= (float)val3.X;
			text.Y -= (float)val3.Y;
			text.Z -= (float)val3.Z;
			LastCheckDrawResult = text.SizeSquared() < 25000000f;
			IsLegal = CheckLegal();
			SetText(text);
			return LastCheckDrawResult;
		}
		return LastCheckDrawResult;
	}

	protected virtual bool CheckLegal()
	{
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Draw()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleInteractBase) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Draw"), StaticClass(), ref num, ref num2))
		{
			Draw_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Draw_Implementation()
	{
		OnDraw();
	}

	protected virtual void OnDraw()
	{
	}

	protected virtual void SetText(FVector offset)
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/SceneItem/SimpleBlueprintItem/TsSimpleInteractBase.TsSimpleInteractBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSimpleInteractBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSimpleInteractBase(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSimpleInteractBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}

	protected virtual void __CPPCALL_EditorInit_Implementation()
	{
		EditorInit_Implementation();
	}

	protected unsafe virtual void __CPPCALL_EditorTick_Implementation(__EditorTick_FunctionParams* __Params)
	{
		EditorTick_Implementation(((__EditorTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe virtual void __CPPCALL_GetBestTransform_Implementation(__GetBestTransform_FunctionParams* __Params)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		Unsafe.Write(&__Params->__Result, GetBestTransform_Implementation(orCreateUObjectByNativePointer, __Params->moveOffset, __Params->halfHeight, __Params->radius));
	}

	protected virtual void __CPPCALL_Draw_Implementation()
	{
		Draw_Implementation();
	}
}
