using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorActorsLocation.TsDecoratorActorsLocation_C")]
public class TsDecoratorActorsLocation : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const string CURRENT_PLAYER = "_currentPlayer";

	private bool IsInitTsVariables;

	private string TsKeyActorA = "";

	private string TsKeyActorB = "";

	private FastUeFloatRange? TsDistanceRange;

	private FastUeFloatRange? TsAngleRange;

	private FastUeFloatRange? TsHeightRange;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorActorsLocation.TsDecoratorActorsLocation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_KeyActorA;

	private static int __PropertyOffset_KeyActorB;

	private static int __PropertyOffset_DistanceRange;

	private static int __PropertyOffset_AngleRange;

	private static int __PropertyOffset_HeightRange;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string KeyActorA
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyActorA));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyActorA), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string KeyActorB
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyActorB));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyActorB), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FFloatRange DistanceRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRange), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FFloatRange AngleRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngleRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngleRange), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FFloatRange HeightRange
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightRange));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightRange), value);
		}
	}

	private void InitTsVariables()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsKeyActorA = KeyActorA;
			TsKeyActorB = KeyActorB;
			TsDistanceRange = new FastUeFloatRange(DistanceRange);
			TsAngleRange = new FastUeFloatRange(AngleRange);
			TsHeightRange = new FastUeFloatRange(HeightRange);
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
		if (((object)this).GetType() == typeof(TsDecoratorActorsLocation) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		CharacterActorComponent? charActorComp = aiController.CharActorComp;
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		CharacterActorComponent characterActorComponent = charActorComp;
		if (!string.IsNullOrEmpty(TsKeyActorA))
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(id, TsKeyActorA);
			if (!entityIdByEntity.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Key", TsKeyActorA);
				buffer[1] = ("AI", (ownerController != null) ? ((UnrealUObject)ownerController).GetName() : null);
				instance2.Warn((ELogModule)27, (ELogAuthor)6, "不存在BlackboardKey", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			CharacterActorComponent characterActorComponentById = CharacterController.Instance.GetCharacterActorComponentById(entityIdByEntity.Value);
			if (characterActorComponentById == null)
			{
				Log.Instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在Entity", new ReadOnlySpan<(string, object)>(("Id", (object)entityIdByEntity)));
				return false;
			}
			characterActorComponent = characterActorComponentById;
		}
		EntityHandle? currentTarget = aiController.AiHateList.GetCurrentTarget();
		object obj;
		if (currentTarget == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentTarget.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseCharacterComponent>() : null);
		}
		BaseCharacterComponent baseCharacterComponent = (BaseCharacterComponent)obj;
		if (TsKeyActorB == "_currentPlayer")
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj2;
			if (baseCharacter == null)
			{
				obj2 = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent2 = baseCharacter.CharacterActorComponent;
				if (characterActorComponent2 == null)
				{
					obj2 = null;
				}
				else
				{
					Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
					obj2 = ((entity2 != null) ? entity2.GetComponent<BaseCharacterComponent>() : null);
				}
			}
			BaseCharacterComponent baseCharacterComponent2 = (BaseCharacterComponent)obj2;
			if (baseCharacterComponent2 == null)
			{
				Log.Instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在玩家", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			baseCharacterComponent = baseCharacterComponent2;
		}
		else if (!string.IsNullOrEmpty(TsKeyActorB))
		{
			int? entityIdByEntity2 = BlackboardController.Instance.GetEntityIdByEntity(id, TsKeyActorB);
			if (!entityIdByEntity2.HasValue)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Key", TsKeyActorB);
				buffer2[1] = ("AI", (ownerController != null) ? ((UnrealUObject)ownerController).GetName() : null);
				instance3.Warn((ELogModule)27, (ELogAuthor)6, "不存在BlackboardKey", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
			BaseCharacterComponent component = EntitySystem.Instance.GetComponent<BaseCharacterComponent>(entityIdByEntity2.Value);
			if (component == null)
			{
				Log.Instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在Entity", new ReadOnlySpan<(string, object)>(("Id", (object)entityIdByEntity2)));
				return false;
			}
			baseCharacterComponent = component;
		}
		if (baseCharacterComponent == null)
		{
			return false;
		}
		Vector val2 = null;
		val2 = ((!(baseCharacterComponent is CharacterActorComponent characterActorComponent3)) ? baseCharacterComponent.ActorLocationProxy : characterActorComponent3.FloorLocation);
		return MathUtils.Instance.LocationInFastUeRange(characterActorComponent.FloorLocation, characterActorComponent.ActorRotationProxy, val2, (double)(characterActorComponent.ScaledRadius + baseCharacterComponent.ScaledRadius), TsDistanceRange, TsAngleRange, TsHeightRange);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorActorsLocation.TsDecoratorActorsLocation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorActorsLocation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorActorsLocation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorActorsLocation(nint NativeObjectPtr)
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
