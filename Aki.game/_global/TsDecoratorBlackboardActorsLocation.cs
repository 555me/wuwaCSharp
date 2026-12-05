using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorBlackboardActorsLocation.TsDecoratorBlackboardActorsLocation_C")]
public class TsDecoratorBlackboardActorsLocation : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const string CURRENT_PLAYER = "_currentPlayer";

	private bool IsInitTsVariables;

	private string TsAKey = "";

	private string TsARotationKey = "";

	private string TsARadiusKey = "";

	private string TsBKey = "";

	private string TsBRadiusKey = "";

	private FastUeFloatRange? TsDistanceRange;

	private FastUeFloatRange? TsAngleRange;

	private FastUeFloatRange? TsHeightRange;

	private readonly Vector LocationCacheA = Vector.Create();

	private readonly Rotator RotationCacheA = Rotator.Create();

	private readonly Vector LocationCacheB = Vector.Create();

	private Vector ResultLocationA = Vector.ZeroVectorProxy;

	private Rotator ResultRotationA = Rotator.ZeroRotatorProxy;

	private float ResultRadiusA;

	private Vector ResultLocationB = Vector.ZeroVectorProxy;

	private float ResultRadiusB;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorBlackboardActorsLocation.TsDecoratorBlackboardActorsLocation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AKey;

	private static int __PropertyOffset_ARotationKey;

	private static int __PropertyOffset_ARadiusKey;

	private static int __PropertyOffset_BKey;

	private static int __PropertyOffset_BRadiusKey;

	private static int __PropertyOffset_DistanceRange;

	private static int __PropertyOffset_AngleRange;

	private static int __PropertyOffset_HeightRange;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string AKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ARotationKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ARotationKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ARotationKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ARadiusKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ARadiusKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ARadiusKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BRadiusKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BRadiusKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BRadiusKey), value);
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsAKey = AKey;
			TsARotationKey = ARotationKey;
			TsARadiusKey = ARadiusKey;
			TsBKey = BKey;
			TsBRadiusKey = BRadiusKey;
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
		if (((object)this).GetType() == typeof(TsDecoratorBlackboardActorsLocation) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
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
		int id = ((ObjectBase)((EntityComponent)aiController.CharActorComp).Entity).Id;
		string name = ((UnrealUObject)ownerController).GetName();
		if (!ResolveSideA(aiController, id, name))
		{
			return false;
		}
		if (!ResolveSideB(aiController, id, name))
		{
			return false;
		}
		return MathUtils.Instance.LocationInFastUeRange(ResultLocationA, ResultRotationA, ResultLocationB, (double)(ResultRadiusA + ResultRadiusB), TsDistanceRange, TsAngleRange, TsHeightRange);
	}

	private bool ResolveSideA(AiController aiController, int myEntityId, string aiName)
	{
		if (!string.IsNullOrEmpty(TsAKey) && TsAKey != "_currentPlayer")
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(myEntityId, TsAKey);
			if (vectorValueByEntity != null)
			{
				Rotator val = ResolveRotationA(myEntityId, aiName);
				if (val == null)
				{
					return false;
				}
				LocationCacheA.DeepCopy((IVector)(object)vectorValueByEntity);
				ResultLocationA = LocationCacheA;
				ResultRadiusA = ReadRadiusByKey(myEntityId, TsARadiusKey);
				ResultRotationA = val;
				return true;
			}
		}
		BaseCharacterComponent actorComp = GetActorComp(aiController, myEntityId, TsAKey, aiName, isSideB: false);
		if (actorComp == null)
		{
			return false;
		}
		ResultLocationA = ((actorComp is CharacterActorComponent characterActorComponent) ? characterActorComponent.FloorLocation : actorComp.ActorLocationProxy);
		ResultRotationA = actorComp.ActorRotationProxy;
		ResultRadiusA = actorComp.ScaledRadius;
		return true;
	}

	private Rotator? ResolveRotationA(int myEntityId, string aiName)
	{
		if (string.IsNullOrEmpty(TsARotationKey))
		{
			return Rotator.ZeroRotatorProxy;
		}
		Rotator rotatorValueByEntity = BlackboardController.Instance.GetRotatorValueByEntity(myEntityId, TsARotationKey);
		if (rotatorValueByEntity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", TsARotationKey);
			buffer[1] = ("AI", aiName);
			instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在BlackboardKey", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		RotationCacheA.DeepCopy((IRotator)(object)rotatorValueByEntity);
		return RotationCacheA;
	}

	private float ReadRadiusByKey(int myEntityId, string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return 0f;
		}
		return BlackboardController.Instance.GetFloatValueByEntity(myEntityId, key).GetValueOrDefault();
	}

	private bool ResolveSideB(AiController aiController, int myEntityId, string aiName)
	{
		if (!string.IsNullOrEmpty(TsBKey) && TsBKey != "_currentPlayer")
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(myEntityId, TsBKey);
			if (vectorValueByEntity != null)
			{
				LocationCacheB.DeepCopy((IVector)(object)vectorValueByEntity);
				ResultLocationB = LocationCacheB;
				ResultRadiusB = ReadRadiusByKey(myEntityId, TsBRadiusKey);
				return true;
			}
		}
		BaseCharacterComponent actorComp = GetActorComp(aiController, myEntityId, TsBKey, aiName, isSideB: true);
		if (actorComp == null)
		{
			return false;
		}
		ResultLocationB = ((actorComp is CharacterActorComponent characterActorComponent) ? characterActorComponent.FloorLocation : actorComp.ActorLocationProxy);
		ResultRadiusB = actorComp.ScaledRadius;
		return true;
	}

	private BaseCharacterComponent? GetActorComp(AiController aiController, int myEntityId, string key, string aiName, bool isSideB)
	{
		if (key == "_currentPlayer")
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				if (characterActorComponent == null)
				{
					obj = null;
				}
				else
				{
					Entity entity = ((EntityComponent)characterActorComponent).Entity;
					obj = ((entity != null) ? entity.GetComponent<BaseCharacterComponent>() : null);
				}
			}
			BaseCharacterComponent baseCharacterComponent = (BaseCharacterComponent)obj;
			if (baseCharacterComponent == null)
			{
				Log.Instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在玩家", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return baseCharacterComponent;
		}
		if (string.IsNullOrEmpty(key))
		{
			if (isSideB)
			{
				EntityHandle? currentTarget = aiController.AiHateList.GetCurrentTarget();
				if (currentTarget == null)
				{
					return null;
				}
				WorldEntity? entity2 = currentTarget.Entity;
				if (entity2 == null)
				{
					return null;
				}
				return ((Entity)entity2).GetComponent<BaseCharacterComponent>();
			}
			return aiController.CharActorComp;
		}
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(myEntityId, key);
		if (!entityIdByEntity.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", key);
			buffer[1] = ("AI", aiName);
			instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在BlackboardKey", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		BaseCharacterComponent component = EntitySystem.Instance.GetComponent<BaseCharacterComponent>(entityIdByEntity.Value);
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)6, "不存在Entity", new ReadOnlySpan<(string, object)>(("Id", (object)entityIdByEntity)));
			return null;
		}
		return component;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorBlackboardActorsLocation.TsDecoratorBlackboardActorsLocation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorBlackboardActorsLocation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorBlackboardActorsLocation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorBlackboardActorsLocation(nint NativeObjectPtr)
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
