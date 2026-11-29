using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskRandomInt.TsTaskRandomInt_C")]
public class TsTaskRandomInt : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private int TsMode;

	private int TsMin;

	private int TsMax;

	private List<int> TsValues = new List<int>();

	private List<int> TsWeights = new List<int>();

	private int TsTotalWeight;

	private string TsBlackboardKeyWriteTo = "";

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskRandomInt.TsTaskRandomInt_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Mode;

	private static int __PropertyOffset_Min;

	private static int __PropertyOffset_Max;

	private static int __PropertyOffset_IntValueArray;

	private TArray<int>? _IntValueArray;

	private static int __PropertyOffset_IntWeightArray;

	private TArray<int>? _IntWeightArray;

	private static int __PropertyOffset_BlackboardKeyWriteTo;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Mode
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Min
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Min);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Min) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Max
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> IntValueArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IntValueArray ?? (_IntValueArray = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_IntValueArray, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> IntWeightArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IntWeightArray ?? (_IntWeightArray = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_IntWeightArray, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKeyWriteTo
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyWriteTo));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyWriteTo), value);
		}
	}

	private void InitTsVariables()
	{
		if (IsInitTsVariables && !GlobalData.IsPlayInEditor)
		{
			return;
		}
		IsInitTsVariables = true;
		TsMode = Mode;
		TsMin = Min;
		TsMax = Max;
		TsBlackboardKeyWriteTo = BlackboardKeyWriteTo;
		if (TsMode == 1)
		{
			TsValues = new List<int>();
			TsWeights = new List<int>();
			TsTotalWeight = 0;
			int num = IntValueArray.Num();
			int num2 = IntWeightArray.Num();
			for (int i = 0; i < num; i++)
			{
				int item = IntValueArray.Get(i);
				int num3 = ((i >= num2) ? 1 : IntWeightArray.Get(i));
				TsValues.Add(item);
				TsWeights.Add(num3);
				TsTotalWeight += num3;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int value = 0;
		if (TsMode == 1)
		{
			if (TsValues.Count == 0 || TsTotalWeight <= 0)
			{
				Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "TsTaskRandomInt集合为空或权重总和为0", default(ReadOnlySpan<(string, object)>));
				((UBTTask_BlueprintBase)this).FinishExecute(false);
				return;
			}
			double num = MathUtils.Instance.GetRandomRange(0.0, (double)TsTotalWeight);
			for (int i = 0; i < TsValues.Count; i++)
			{
				num -= (double)TsWeights[i];
				if (num <= 0.0)
				{
					value = TsValues[i];
					break;
				}
			}
		}
		else
		{
			value = Math.Min(TsMax, (int)Math.Floor(MathUtils.Instance.GetRandomRange((double)TsMin, (double)(TsMax + 1))));
		}
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsBlackboardKeyWriteTo, value);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskRandomInt.TsTaskRandomInt_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskRandomInt()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskRandomInt(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskRandomInt(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		((UBTTask_BlueprintBase)this).ReceiveExecuteAI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
