using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckInbound.TsDecoratorCheckInbound_C")]
public class TsDecoratorCheckInbound : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "TsDecoratorCheckInbound";

	private const int MIN_CEHCK_TIME_INTERVAL = 200;

	private bool IsInitTsVariables;

	private Dictionary<string, float>? SocketHeightInternal;

	private UTraceLineElement? TsTraceElement;

	private bool LastCheckResult;

	private double LastCheckTimeStamp;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckInbound.TsDecoratorCheckInbound_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SocketHeight;

	private TMap<string, float>? _SocketHeight;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, float> SocketHeight
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SocketHeight ?? (_SocketHeight = new TMap<string, float>(((UnrealObject)this).NativePtr + __PropertyOffset_SocketHeight, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, float>(SocketHeight, value);
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			LastCheckResult = true;
			LastCheckTimeStamp = 0.0;
			InitData();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool PerformConditionCheckAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorCheckInbound) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
		{
			return PerformConditionCheckAI_Implementation(ownerController, controlledPawn);
		}
		__PerformConditionCheckAI_FunctionParams* ptr = (__PerformConditionCheckAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__PerformConditionCheckAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__PerformConditionCheckAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__PerformConditionCheckAI_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool PerformConditionCheckAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if ((ownerController as TsAiController).AiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		InitTsVariables();
		InitTraceElement();
		if (Time.Instance.WorldTime < LastCheckTimeStamp + 200.0)
		{
			return LastCheckResult;
		}
		LastCheckTimeStamp = Time.Instance.WorldTime;
		USkeletalMeshComponent skeletalMesh = (ownerController as TsAiController).AiController.CharActorComp.SkeletalMesh;
		Vector val2 = Vector.Create();
		bool flag = true;
		foreach (var (text2, height) in SocketHeightInternal)
		{
			FVectorDouble val3 = ((USceneComponent)skeletalMesh).D_GetSocketLocation(FNameUtil.GetDynamicFName(text2).Value);
			val2.FromUeVector(ref val3);
			flag = flag && CheckInbound(val2, height);
		}
		LastCheckResult = flag;
		return flag;
	}

	private void InitTraceElement()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (TsTraceElement == null)
		{
			TsTraceElement = new UTraceLineElement();
			((UTraceBaseElement)TsTraceElement).bIsSingle = true;
			((UTraceBaseElement)TsTraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)TsTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		}
		((UTraceBaseElement)TsTraceElement).WorldContextObject = (UObject)(object)UObjectExtensions.GetWorld((UObject)(object)this);
	}

	private void InitData()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (SocketHeightInternal != null)
		{
			return;
		}
		int num = SocketHeight.Num();
		SocketHeightInternal = new Dictionary<string, float>(num);
		if (num <= 0)
		{
			return;
		}
		Enumerator<string, float> enumerator = SocketHeight.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (key, value) = enumerator.Current;
				SocketHeightInternal.Add(key, value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private bool CheckInbound(Vector location, float height)
	{
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TsTraceElement, (IVector)(object)location);
		Vector val = Vector.Create();
		Vector.DownVectorProxy.Multiply((double)height, val);
		val.AdditionEqual(location);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TsTraceElement, (IVector)(object)val);
		if (!TraceElementCommon.Instance.LineTrace(TsTraceElement, "TsDecoratorCheckInbound") || !((UTraceBaseElement)TsTraceElement).HitResult.bBlockingHit)
		{
			return false;
		}
		return true;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckInbound.TsDecoratorCheckInbound_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorCheckInbound()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorCheckInbound(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorCheckInbound(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_PerformConditionCheckAI_Implementation(__PerformConditionCheckAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__PerformConditionCheckAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__PerformConditionCheckAI_FunctionParams)__Params).ControlledPawn);
		((__PerformConditionCheckAI_FunctionParams)__Params).__Result = PerformConditionCheckAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
