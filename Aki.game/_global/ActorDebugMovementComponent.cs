using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

public class ActorDebugMovementComponent : EntityComponent
{
	private const float WARNING_THRESHOLD_SQUARED = 25000000f;

	public BaseActorComponent? ActorComp;

	public UKuroDebugMovementComponent? UeDebugComp;

	public bool IsDebug;

	public Vector LastRecordLocation = Vector.Create();

	private bool InspectionType;

	private readonly List<EEntityType> InspectionTypeList = new List<EEntityType>
	{
		(EEntityType)2,
		(EEntityType)0,
		(EEntityType)1,
		(EEntityType)10
	};

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		IsDebug = false;
		if (ActorComp != null)
		{
			InspectionType = InspectionTypeList.Contains(ActorComp.CreatureData.GetEntityType());
			LastRecordLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		return true;
	}

	public void SetDebug(bool newDebug)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (IsDebug == newDebug)
		{
			return;
		}
		IsDebug = newDebug;
		if (IsDebug)
		{
			if (ActorComp?.Owner != null)
			{
				UActorComponent val = ActorComp.Owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroDebugMovementComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
				UeDebugComp = (UKuroDebugMovementComponent?)(object)((val is UKuroDebugMovementComponent) ? val : null);
			}
			UeDebugComp.Resigter();
		}
	}

	public void MarkDebugRecord(string context, Nullable type = (Nullable)15, bool noInspection = false)
	{
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		if (InspectionType && ActorComp != null)
		{
			if (!noInspection && Vector.DistSquared(LastRecordLocation, ActorComp.ActorLocationProxy) > 25000000.0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)ActorComp).Entity).Id);
				buffer[2] = ("Context", context);
				buffer[3] = ("From", LastRecordLocation);
				buffer[4] = ("To", ActorComp.ActorLocationProxy);
				buffer[5] = ("Actor", ActorComp.Owner);
				instance.Warn((ELogModule)85, (ELogAuthor)6, "MarkDebugRecord 移动距离超五十米", (ReadOnlySpan<(string, object)>)buffer);
			}
			LastRecordLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		if (IsDebug)
		{
			string text = "[PbDataId:" + ActorComp?.CreatureData.GetPbDataId().ToString() + "][CreatureDataId:" + ActorComp?.CreatureData.GetCreatureDataId().ToString() + "]";
			UeDebugComp.RecordModifyInfo(context + text, default(FVector), (EKDMRecordType)(((Nullable)type) ?? 15));
		}
	}

	public static void StaticMarkDebugRecord(Entity entity, string context, EKDMRecordType type = (EKDMRecordType)15, Vector customVector = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		entity.GetComponent<ActorDebugMovementComponent>().MarkDebugRecord(context, type);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		ActorDebugMovementComponent actorDebugMovementComponent = (ActorDebugMovementComponent)(object)componentTemplate;
		if (actorDebugMovementComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (actorDebugMovementComponent.UeDebugComp == null)
		{
			UeDebugComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeDebugComp), "UeDebugComp"))
		{
			return false;
		}
		IsDebug = actorDebugMovementComponent.IsDebug;
		if (actorDebugMovementComponent.LastRecordLocation == null)
		{
			LastRecordLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastRecordLocation), "LastRecordLocation"))
		{
			return false;
		}
		InspectionType = actorDebugMovementComponent.InspectionType;
		if (actorDebugMovementComponent.InspectionTypeList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InspectionTypeList), "InspectionTypeList"))
		{
			return false;
		}
		return true;
	}
}
