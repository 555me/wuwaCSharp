using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskFindCliffJumpArea.TsTaskFindCliffJumpArea_C")]
public class TsTaskFindCliffJumpArea : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string DEFAULT_TAKEOFF_ENTITY_KEY = "CliffJumpTakeoff";

	private const string DEFAULT_TARGET_LOCATION_KEY = "CliffJumpTarget";

	private const string DEFAULT_LAND_ENTITY_KEY = "CliffJumpLand";

	private readonly List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private readonly List<(Entity entity, double distSquared)> Candidates = new List<(Entity, double)>();

	private readonly Vector SampledTarget = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskFindCliffJumpArea.TsTaskFindCliffJumpArea_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SearchRadius;

	private static int __PropertyOffset_TakeoffEntityKey;

	private static int __PropertyOffset_TargetLocationKey;

	private static int __PropertyOffset_LandEntityKey;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SearchRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TakeoffEntityKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TakeoffEntityKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TakeoffEntityKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetLocationKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetLocationKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetLocationKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LandEntityKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LandEntityKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LandEntityKey), value);
		}
	}

	private string TakeoffEntityBlackboardKey
	{
		get
		{
			if (!string.IsNullOrEmpty(TakeoffEntityKey))
			{
				return TakeoffEntityKey;
			}
			return "CliffJumpTakeoff";
		}
	}

	private string TargetLocationBlackboardKey
	{
		get
		{
			if (!string.IsNullOrEmpty(TargetLocationKey))
			{
				return TargetLocationKey;
			}
			return "CliffJumpTarget";
		}
	}

	private string LandEntityBlackboardKey
	{
		get
		{
			if (!string.IsNullOrEmpty(LandEntityKey))
			{
				return LandEntityKey;
			}
			return "CliffJumpLand";
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			object item;
			if (ownerController == null)
			{
				item = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				item = val.GetName();
			}
			(string, object) reference = ("Type", item);
			instance.Error((ELogModule)27, (ELogAuthor)116, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent? charActorComp = aiController.CharActorComp;
		Entity val2 = ((charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null);
		if (val2 == null || !((ObjectBase)val2).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (!float.IsFinite(SearchRadius) || SearchRadius <= 0f)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)116, "[TsTaskFindCliffJumpArea] 参数非法", new ReadOnlySpan<(string, object)>(("SearchRadius", (object)SearchRadius)));
			ClearStaleOutputs(val2);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp2 = aiController.CharActorComp;
		TsBaseCharacter actor = charActorComp2.Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			ClearStaleOutputs(val2);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else if (FindTakeoffArea(charActorComp2, val2))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
		else
		{
			ClearStaleOutputs(val2);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
	}

	private void ClearStaleOutputs(Entity entity)
	{
		BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, TakeoffEntityBlackboardKey);
		BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, TargetLocationBlackboardKey);
		BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, LandEntityBlackboardKey);
	}

	private bool FindTakeoffArea(CharacterActorComponent animal, Entity entity)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Invalid comparison between Unknown and I4
		Vector actorLocationProxy = animal.ActorLocationProxy;
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(actorLocationProxy, SearchRadius, (EEntityTypeQuery)15, TmpHandles);
		List<(Entity, double)> candidates = Candidates;
		candidates.Clear();
		foreach (EntityHandle tmpHandle in TmpHandles)
		{
			WorldEntity entity2 = tmpHandle.Entity;
			if (entity2 == null || !((ObjectBase)entity2).Valid || !((Entity)entity2).Active || (object)entity2 == entity)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)entity2).GetComponent<CreatureDataComponent>();
			if (component == null)
			{
				continue;
			}
			BaseInfoComponent? baseInfo = component.GetBaseInfo();
			Nullable val;
			if (baseInfo == null)
			{
				val = null;
			}
			else
			{
				IEntityCategory category = baseInfo.Category;
				val = ((category != null) ? category.MechanismType : ((Nullable)null));
			}
			Nullable val2 = val;
			if ((int)val2.GetValueOrDefault() != 12)
			{
				continue;
			}
			BaseActorComponent component2 = ((Entity)entity2).GetComponent<BaseActorComponent>();
			if (component2 != null)
			{
				AActor? owner = component2.Owner;
				if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true)
				{
					double item = Vector.DistSquared(actorLocationProxy, component2.ActorLocationProxy);
					candidates.Add(((Entity)(object)entity2, item));
				}
			}
		}
		if (candidates.Count == 0)
		{
			return false;
		}
		candidates.Sort(((Entity entity, double distSquared) a, (Entity entity, double distSquared) b) => a.distSquared.CompareTo(b.distSquared));
		Vector sampledTarget = SampledTarget;
		foreach (var item3 in candidates)
		{
			Entity item2 = item3.Item1;
			RangeComponent component3 = item2.GetComponent<RangeComponent>();
			if (component3 == null || !AiRangeHelper.TrySampleGround(component3, animal, sampledTarget) || Math.Abs(entity.GetComponent<BaseActorComponent>().ActorLocationProxy.Z - sampledTarget.Z) > 250.0)
			{
				continue;
			}
			CreatureDataComponent component4 = item2.GetComponent<CreatureDataComponent>();
			object obj;
			if (component4 == null)
			{
				obj = null;
			}
			else
			{
				BaseInfoComponent? baseInfo2 = component4.GetBaseInfo();
				obj = ((baseInfo2 != null) ? baseInfo2.ChildEntityIds : null);
			}
			List<int> list = (List<int>)obj;
			int? num = null;
			if (list != null)
			{
				foreach (int item4 in list)
				{
					WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(item4)?.Entity;
					if (worldEntity == null || !((ObjectBase)worldEntity).Valid || !((Entity)worldEntity).Active)
					{
						continue;
					}
					CreatureDataComponent component5 = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
					if (component5 != null)
					{
						BaseInfoComponent? baseInfo3 = component5.GetBaseInfo();
						Nullable val3;
						if (baseInfo3 == null)
						{
							val3 = null;
						}
						else
						{
							IEntityCategory category2 = baseInfo3.Category;
							val3 = ((category2 != null) ? category2.MechanismType : ((Nullable)null));
						}
						Nullable val2 = val3;
						if ((int)val2.GetValueOrDefault() == 13 && ((Entity)worldEntity).GetComponent<RangeComponent>() != null)
						{
							num = ((ObjectBase)worldEntity).Id;
							break;
						}
					}
				}
			}
			if (num.HasValue)
			{
				BlackboardController.Instance.SetEntityIdByEntity(((ObjectBase)entity).Id, LandEntityBlackboardKey, num.Value);
			}
			else
			{
				BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, LandEntityBlackboardKey);
			}
			BlackboardController.Instance.SetEntityIdByEntity(((ObjectBase)entity).Id, TakeoffEntityBlackboardKey, ((ObjectBase)item2).Id);
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)entity).Id, TargetLocationBlackboardKey, sampledTarget.X, sampledTarget.Y, sampledTarget.Z);
			return true;
		}
		return false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskFindCliffJumpArea.TsTaskFindCliffJumpArea_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFindCliffJumpArea()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFindCliffJumpArea(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFindCliffJumpArea(nint NativeObjectPtr)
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
