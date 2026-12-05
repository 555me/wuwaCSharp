using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Service/TsServiceSimpleSense.TsServiceSimpleSense_C")]
public class TsServiceSimpleSense : UBTService_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const string NRARER_PLAYER_INT_ID = "NearerPlayerIntId";

	private bool IsEnter;

	private bool IsInit;

	private double MinRangeSquared;

	private double MaxRangeSquared;

	private bool IsSetNearerPlayerId;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Service/TsServiceSimpleSense.TsServiceSimpleSense_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SenseRadius;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FFloatRange SenseRadius
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SenseRadius));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SenseRadius), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsServiceSimpleSense) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveTickAI_Implementation(ownerController, controlledPawn, deltaSeconds);
			return;
		}
		__ReceiveTickAI_FunctionParams* ptr = (__ReceiveTickAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTickAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTickAI_Implementation(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!(ownerController is TsAiController))
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		AiController aiController = (ownerController as TsAiController).AiController;
		if (aiController == null)
		{
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			return;
		}
		Entity entity = ((EntityComponent)charActorComp).Entity;
		PawnSensoryInfoComponent component = entity.GetComponent<PawnSensoryInfoComponent>();
		if (component == null)
		{
			return;
		}
		if (!IsInit)
		{
			IsInit = true;
			float value = SenseRadius.LowerBound.Value;
			float value2 = SenseRadius.UpperBound.Value;
			MinRangeSquared = value * value;
			MaxRangeSquared = value2 * value2;
			component.SetLogicRange(value2);
		}
		double playerDistSquared = component.PlayerDistSquared;
		int num = 0;
		if (playerDistSquared > MaxRangeSquared)
		{
			num = 0;
			if (IsEnter)
			{
				IsEnter = false;
			}
		}
		else if (playerDistSquared > MinRangeSquared)
		{
			num = (IsEnter ? ((ObjectBase)((EntityComponent)baseCharacter.CharacterActorComponent).Entity).Id : 0);
		}
		else
		{
			num = ((ObjectBase)((EntityComponent)baseCharacter.CharacterActorComponent).Entity).Id;
			if (!IsEnter)
			{
				IsEnter = true;
			}
		}
		if (num == 0)
		{
			if (IsSetNearerPlayerId)
			{
				IsSetNearerPlayerId = false;
				BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, ENpcBlackBoardKeys.NearerPlayerId.ToString());
			}
		}
		else
		{
			BlackboardController.Instance.SetEntityIdByEntity(((ObjectBase)entity).Id, ENpcBlackBoardKeys.NearerPlayerId.ToString(), num);
			IsSetNearerPlayerId = true;
		}
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, "NearerPlayerIntId", num);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Service/TsServiceSimpleSense.TsServiceSimpleSense_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsServiceSimpleSense()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsServiceSimpleSense(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsServiceSimpleSense(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
