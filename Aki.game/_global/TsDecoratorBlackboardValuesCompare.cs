using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/Npc/LevelAiDecorator/TsDecoratorBlackboardValuesCompare.TsDecoratorBlackboardValuesCompare_C")]
public class TsDecoratorBlackboardValuesCompare : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private Dictionary<string, string>? TsStringMap;

	private Dictionary<string, float>? TsFloatMap;

	private Dictionary<string, int>? TsIntMap;

	private Dictionary<string, bool>? TsBooleanMap;

	private Dictionary<string, FVector>? TsVectorMap;

	private int? EntityId;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/Npc/LevelAiDecorator/TsDecoratorBlackboardValuesCompare.TsDecoratorBlackboardValuesCompare_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_StringMap;

	private TMap<string, string>? _StringMap;

	private static int __PropertyOffset_FloatMap;

	private TMap<string, float>? _FloatMap;

	private static int __PropertyOffset_IntMap;

	private TMap<string, int>? _IntMap;

	private static int __PropertyOffset_BooleanMap;

	private TMap<string, bool>? _BooleanMap;

	private static int __PropertyOffset_VectorMap;

	private TMap<string, FVector>? _VectorMap;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, string> StringMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StringMap ?? (_StringMap = new TMap<string, string>(((UnrealObject)this).NativePtr + __PropertyOffset_StringMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, string>(StringMap, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, float> FloatMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FloatMap ?? (_FloatMap = new TMap<string, float>(((UnrealObject)this).NativePtr + __PropertyOffset_FloatMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, float>(FloatMap, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, int> IntMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IntMap ?? (_IntMap = new TMap<string, int>(((UnrealObject)this).NativePtr + __PropertyOffset_IntMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, int>(IntMap, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, bool> BooleanMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BooleanMap ?? (_BooleanMap = new TMap<string, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_BooleanMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, bool>(BooleanMap, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, FVector> VectorMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VectorMap ?? (_VectorMap = new TMap<string, FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_VectorMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, FVector>(VectorMap, value);
		}
	}

	private void InitTsVariables()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitTsVariables && !GlobalData.IsPlayInEditor)
		{
			return;
		}
		IsInitTsVariables = true;
		TsStringMap = new Dictionary<string, string>(StringMap.Num());
		TsFloatMap = new Dictionary<string, float>(FloatMap.Num());
		TsIntMap = new Dictionary<string, int>(IntMap.Num());
		TsBooleanMap = new Dictionary<string, bool>(BooleanMap.Num());
		TsVectorMap = new Dictionary<string, FVector>(VectorMap.Num());
		Enumerator<string, string> enumerator = StringMap.GetEnumerator();
		string value;
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out var key, out value);
				string key2 = key;
				string value2 = value;
				TsStringMap.Add(key2, value2);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<string, float> enumerator2 = FloatMap.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Deconstruct(out value, out var value3);
				string key3 = value;
				float value4 = value3;
				TsFloatMap.Add(key3, value4);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<string, int> enumerator3 = IntMap.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Deconstruct(out value, out var value5);
				string key4 = value;
				int value6 = value5;
				TsIntMap.Add(key4, value6);
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<string, bool> enumerator4 = BooleanMap.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				enumerator4.Current.Deconstruct(out value, out var value7);
				string key5 = value;
				bool value8 = value7;
				TsBooleanMap.Add(key5, value8);
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<string, FVector> enumerator5 = VectorMap.GetEnumerator();
		try
		{
			while (enumerator5.MoveNext())
			{
				enumerator5.Current.Deconstruct(out value, out var value9);
				string key6 = value;
				FVector value10 = value9;
				TsVectorMap.Add(key6, value10);
			}
		}
		finally
		{
			((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private bool ExecuteStringMapCompare()
	{
		foreach (var (key, text3) in TsStringMap)
		{
			if (BlackboardController.Instance.GetStringValueByEntity(EntityId.Value, key) != text3)
			{
				return false;
			}
		}
		return true;
	}

	private bool ExecuteFloatMapCompare()
	{
		foreach (KeyValuePair<string, float> item in TsFloatMap)
		{
			item.Deconstruct(out var key, out var value);
			string key2 = key;
			float num = value;
			float? floatValueByEntity = BlackboardController.Instance.GetFloatValueByEntity(EntityId.Value, key2);
			value = num;
			if (floatValueByEntity != value)
			{
				return false;
			}
		}
		return true;
	}

	private bool ExecuteIntMapCompare()
	{
		foreach (KeyValuePair<string, int> item in TsIntMap)
		{
			item.Deconstruct(out var key, out var value);
			string key2 = key;
			int num = value;
			int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(EntityId.Value, key2);
			value = num;
			if (intValueByEntity != value)
			{
				return false;
			}
		}
		return true;
	}

	private bool ExecuteBooleanMapCompare()
	{
		foreach (KeyValuePair<string, bool> item in TsBooleanMap)
		{
			item.Deconstruct(out var key, out var value);
			string key2 = key;
			bool flag = value;
			bool? booleanValueByEntity = BlackboardController.Instance.GetBooleanValueByEntity(EntityId.Value, key2);
			value = flag;
			if (booleanValueByEntity != value)
			{
				return false;
			}
		}
		return true;
	}

	private bool ExecuteVectorMapCompare()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, FVector> item in TsVectorMap)
		{
			var (key, val2) = item;
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(EntityId.Value, key);
			if (vectorValueByEntity == null)
			{
				return false;
			}
			FVector val3 = vectorValueByEntity.ToFVector();
			if (!val3.Equals(ref val2, 0.0001f))
			{
				return false;
			}
		}
		return true;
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
		if (((object)this).GetType() == typeof(TsDecoratorBlackboardValuesCompare) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		InitTsVariables();
		EntityId = ((ObjectBase)((EntityComponent)aiController.CharActorComp).Entity).Id;
		if (ExecuteIntMapCompare() && ExecuteStringMapCompare() && ExecuteBooleanMapCompare() && ExecuteFloatMapCompare())
		{
			return ExecuteVectorMapCompare();
		}
		return false;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/Npc/LevelAiDecorator/TsDecoratorBlackboardValuesCompare.TsDecoratorBlackboardValuesCompare_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorBlackboardValuesCompare()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorBlackboardValuesCompare(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorBlackboardValuesCompare(nint NativeObjectPtr)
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
