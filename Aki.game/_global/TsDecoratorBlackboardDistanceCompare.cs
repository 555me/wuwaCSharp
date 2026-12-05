using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorBlackboardDistanceCompare.TsDecoratorBlackboardDistanceCompare_C")]
public class TsDecoratorBlackboardDistanceCompare : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const float MAX_ERROR = 10f;

	private Vector LocationCache = Vector.Create();

	private Vector OtherLocationCache = Vector.Create();

	private bool IsInitTsVariables;

	private EArithmeticKeyOperation TsCompareType;

	private string TsOtherLocationKey = "";

	private float TsCompareValue;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorBlackboardDistanceCompare.TsDecoratorBlackboardDistanceCompare_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CompareType;

	private static int __PropertyOffset_OtherLocationKey;

	private static int __PropertyOffset_CompareValue;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<EArithmeticKeyOperation> CompareType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EArithmeticKeyOperation>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompareType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompareType), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string OtherLocationKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherLocationKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherLocationKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CompareValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompareValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompareValue) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsCompareType = TEnumAsByte<EArithmeticKeyOperation>.op_Implicit(CompareType);
			TsOtherLocationKey = OtherLocationKey;
			TsCompareValue = CompareValue;
			LocationCache = Vector.Create();
			OtherLocationCache = Vector.Create();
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
		if (((object)this).GetType() == typeof(TsDecoratorBlackboardDistanceCompare) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected I4, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		UClassStackOnlyPtr val;
		if ((ownerController as TsAiController).AiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Entity entity = (ownerController as TsAiController).GetEntity();
		if (!entity)
		{
			return false;
		}
		InitTsVariables();
		CharacterActorComponent charActorComp = (ownerController as TsAiController).AiController.CharActorComp;
		LocationCache.DeepCopy(charActorComp.ActorLocationProxy);
		if (TsOtherLocationKey != "")
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)entity).Id, TsOtherLocationKey);
			if (vectorValueByEntity == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Key", TsOtherLocationKey);
				buffer[1] = ("Tree", ((UBTNode)this).TreeAsset);
				instance2.Error((ELogModule)27, (ELogAuthor)30, "不存在BlackboardKey", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			OtherLocationCache.DeepCopy((IVector)(object)vectorValueByEntity);
		}
		else
		{
			Vector initLocation = charActorComp.CreatureData.GetInitLocation();
			if (initLocation == null)
			{
				return false;
			}
			OtherLocationCache.DeepCopy((IVector)(object)initLocation);
		}
		if (LocationCache == null || OtherLocationCache == null)
		{
			return false;
		}
		double num = Vector.DistSquared(LocationCache, OtherLocationCache);
		float num2 = TsCompareValue * TsCompareValue;
		EArithmeticKeyOperation tsCompareType = TsCompareType;
		switch ((int)tsCompareType)
		{
		case 0:
			return Math.Abs(num - (double)num2) <= 10.0;
		case 1:
			return Math.Abs(num - (double)num2) > 10.0;
		case 2:
			return num < (double)num2;
		case 3:
			return num <= (double)num2;
		case 4:
			return num > (double)num2;
		case 5:
			return num >= (double)num2;
		default:
		{
			Log instance3 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance3.Error((ELogModule)27, (ELogAuthor)30, "不支持的比较类型", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorBlackboardDistanceCompare.TsDecoratorBlackboardDistanceCompare_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorBlackboardDistanceCompare()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorBlackboardDistanceCompare(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorBlackboardDistanceCompare(nint NativeObjectPtr)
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
