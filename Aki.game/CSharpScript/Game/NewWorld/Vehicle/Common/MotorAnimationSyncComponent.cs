using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Vehicle.Motor;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Common;

public class MotorAnimationSyncComponent : CharacterAnimationSyncComponent
{
	private const float ANIMSYNCUDPSENDINTERVAL = 0.1f;

	private const float COLLISIONANIMSYNCUDPSENDINTERVAL = 1f;

	private const float ANIM_SYNC_IMPACT_INTERVAL = 0.1f;

	private static TArray<FMotorWheelDisplayInfo>? WheelInfosRef;

	private static TArray<FMotorWheelDisplayInfo>? WheelInfos;

	public UKuroVehicleMovementComponent? VehicleMovement;

	private VehiclePerformComponent? VehiclePerformComponent;

	public List<MotorAnimInfo> PendingAnimInfos = new List<MotorAnimInfo>();

	private readonly Deque<MotorAnimInfo> ReplaySampleQueue = new Deque<MotorAnimInfo>(4);

	private ABP_Motor_BaseVehicle_C? MotorAnimInstance;

	private double LastPendingTime;

	private double LastSyncImpactTime;

	private double LastReplayBeingImpactedTime;

	private bool LastBeingImpacted;

	public override bool NeedClearInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static MotorAnimationSyncComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override void OnActivate()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		base.OnActivate();
		VehiclePerformComponent = ((EntityComponent)this).Entity.CheckGetComponent<VehiclePerformComponent>();
		UActorComponent componentByClass = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroVehicleMovementComponent.StaticClass()));
		VehicleMovement = (UKuroVehicleMovementComponent?)(object)((componentByClass is UKuroVehicleMovementComponent) ? componentByClass : null);
	}

	protected override void AfterTickInner(float delta)
	{
		base.AfterTickInner(delta);
		TryCollectAnimationParams();
		TryPushAnimationParams();
	}

	protected override void OnTick(float delta)
	{
		ApplyMotorAnimSample();
	}

	private bool TryCollectAnimationParams()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_011e: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		//IL_019f: Expected Obj, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected Obj, but got Unknown
		if (GameModeModel.Instance.IsMulti)
		{
			BaseActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.IsMoveAutonomousProxy && VehicleMovement != null)
			{
				bool flag = VehiclePerformComponent?.IsBeingImpacted ?? false;
				if ((!flag || Time.Instance.NowSeconds - LastSyncImpactTime < 0.10000000149011612) && Time.Instance.NowSeconds - LastPendingTime < 0.10000000149011612)
				{
					return false;
				}
				if (!flag && (int)VehicleMovement.MotorSubState == 0)
				{
					return false;
				}
				MotorAnimInfo val = MotorAnimInfo.Create();
				UMotorWheelDisplayInfoObject wheelDisplayInfosObj = VehicleMovement.WheelDisplayInfosObj;
				if (wheelDisplayInfosObj != null)
				{
					FMotorWheelDisplayInfo val2 = wheelDisplayInfosObj.DisplayInfos.Get(0);
					if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
					{
						val.FrontWheelInfo = new MotorWheelInfo
						{
							Accel = val2.WheelAccel,
							Speed = val2.WheelSpeed,
							Location = new Vector
							{
								X = val2.WheelLocation.X,
								Y = val2.WheelLocation.Y,
								Z = val2.WheelLocation.Z
							}
						};
					}
					FMotorWheelDisplayInfo val3 = wheelDisplayInfosObj.DisplayInfos.Get(1);
					if ((UnrealScriptStructProxy)(object)val3 != (UnrealScriptStructProxy)null)
					{
						val.BackWheelInfo = new MotorWheelInfo
						{
							Accel = val3.WheelAccel,
							Speed = val3.WheelSpeed,
							Location = new Vector
							{
								X = val3.WheelLocation.X,
								Y = val3.WheelLocation.Y,
								Z = val3.WheelLocation.Z
							}
						};
					}
				}
				else
				{
					Log.Instance.Warn((ELogModule)243, (ELogAuthor)36, "MotorAnimParam NoWheelInfoObj", default(ReadOnlySpan<(string, object)>));
				}
				if (VehiclePerformComponent != null && flag != LastBeingImpacted)
				{
					LastBeingImpacted = flag;
					VehiclePerformComponent vehiclePerformComponent = VehiclePerformComponent;
					val.IsBeingImpacted = flag;
					if (flag)
					{
						val.ImpactedVelocity = new Vector
						{
							X = (float)vehiclePerformComponent.ImpactedVelocity.X,
							Y = (float)vehiclePerformComponent.ImpactedVelocity.Y,
							Z = (float)vehiclePerformComponent.ImpactedVelocity.Z
						};
						if ((UnrealScriptStructProxy)(object)vehiclePerformComponent.CacheImpactHitResult != (UnrealScriptStructProxy)null)
						{
							Vector val4 = Vector.Create((IVector)(object)vehiclePerformComponent.CacheImpactHitResult.Normal);
							val.ImpactedNormal = new Vector
							{
								X = (float)val4.X,
								Y = (float)val4.Y,
								Z = (float)val4.Z
							};
						}
						LastSyncImpactTime = Time.Instance.NowSeconds;
					}
				}
				if (MotorAnimInstance == null)
				{
					MotorAnimInstance = MainAnimInstance as ABP_Motor_BaseVehicle_C;
				}
				if (MotorAnimInstance != null)
				{
					val.MoveMix = new Vector
					{
						X = MotorAnimInstance.移动混合.X,
						Y = MotorAnimInstance.移动混合.Y,
						Z = 0f
					};
				}
				PendingAnimInfos.Add(val);
				return true;
			}
		}
		return false;
	}

	private void TryPushAnimationParams()
	{
		if (PendingAnimInfos.Count == 0)
		{
			return;
		}
		MotorAnimEntity val = MotorAnimEntity.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId());
		foreach (MotorAnimInfo pendingAnimInfo in PendingAnimInfos)
		{
			val.MotorAnimInfos.Add(pendingAnimInfo);
		}
		MotorAnimReplaySampleUdpPush val2 = MotorAnimReplaySampleUdpPush.Create();
		val2.MotorAnimEntities.Add(val);
		val2.SceneOwnerId = OnlineModel.Instance.OwnerId;
		Net.Instance.Send((EPushMessageId)18728, (IMessage)(object)val2);
		LastPendingTime = Time.Instance.NowSeconds;
		PendingAnimInfos = new List<MotorAnimInfo>();
	}

	public void ReceiveMotorAnimSample(IList<MotorAnimInfo> data)
	{
		foreach (MotorAnimInfo datum in data)
		{
			ReplaySampleQueue.AddRear(datum);
		}
	}

	private void ApplyMotorAnimSample()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.IsMulti)
		{
			return;
		}
		BaseActorComponent? actorComp = ActorComp;
		if ((actorComp != null && actorComp.IsMoveAutonomousProxy) || VehiclePerformComponent == null || VehicleMovement == null || ReplaySampleQueue.Empty)
		{
			return;
		}
		while (!ReplaySampleQueue.Empty)
		{
			MotorAnimInfo val = ReplaySampleQueue.RemoveFront();
			if (WheelInfos == null)
			{
				WheelInfos = new TArray<FMotorWheelDisplayInfo>();
				WheelInfos.Add(new FMotorWheelDisplayInfo());
				WheelInfos.Add(new FMotorWheelDisplayInfo());
			}
			FMotorWheelDisplayInfo val2 = WheelInfos.Get(0);
			if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
			{
				MotorWheelInfo frontWheelInfo = val.FrontWheelInfo;
				val2.WheelSpeed = frontWheelInfo.Speed;
				val2.WheelAccel = frontWheelInfo.Accel;
				Vector location = frontWheelInfo.Location;
				val2.WheelLocation = new FVector(location.X, location.Y, location.Z);
			}
			FMotorWheelDisplayInfo val3 = WheelInfos.Get(1);
			if ((UnrealScriptStructProxy)(object)val3 != (UnrealScriptStructProxy)null)
			{
				MotorWheelInfo backWheelInfo = val.BackWheelInfo;
				val3.WheelSpeed = backWheelInfo.Speed;
				val3.WheelAccel = backWheelInfo.Accel;
				Vector location2 = backWheelInfo.Location;
				val3.WheelLocation = new FVector(location2.X, location2.Y, location2.Z);
			}
			WheelInfosRef = WheelInfos;
			VehicleMovement.SetSimulatedMotorWheelInfos(ref WheelInfosRef);
			WheelInfosRef = null;
			VehiclePerformComponent vehiclePerformComponent = VehiclePerformComponent;
			vehiclePerformComponent.IsBeingImpacted = val.IsBeingImpacted;
			if (val.IsBeingImpacted && Time.Instance.NowSeconds - LastReplayBeingImpactedTime >= 1.0)
			{
				LastReplayBeingImpactedTime = Time.Instance.NowSeconds;
				Vector impactedVelocity = val.ImpactedVelocity;
				float velocityX = ((impactedVelocity != null) ? impactedVelocity.X : 0f);
				Vector impactedVelocity2 = val.ImpactedVelocity;
				float velocityY = ((impactedVelocity2 != null) ? impactedVelocity2.Y : 0f);
				Vector impactedVelocity3 = val.ImpactedVelocity;
				float velocityZ = ((impactedVelocity3 != null) ? impactedVelocity3.Z : 0f);
				Vector impactedNormal = val.ImpactedNormal;
				float normalX = ((impactedNormal != null) ? impactedNormal.X : 0f);
				Vector impactedNormal2 = val.ImpactedNormal;
				float normalY = ((impactedNormal2 != null) ? impactedNormal2.Y : 0f);
				Vector impactedNormal3 = val.ImpactedNormal;
				vehiclePerformComponent.SimulatedImpactInfo(velocityX, velocityY, velocityZ, normalX, normalY, (impactedNormal3 != null) ? impactedNormal3.Z : 0f);
			}
			if (MotorAnimInstance == null)
			{
				MotorAnimInstance = MainAnimInstance as ABP_Motor_BaseVehicle_C;
			}
			if (MotorAnimInstance != null && val.MoveMix != null)
			{
				MotorAnimInstance.移动混合 = new FVector2D(val.MoveMix.X, val.MoveMix.Y);
			}
		}
	}

	public new static void CreateStaticDefaultValue()
	{
		WheelInfosRef = null;
		WheelInfos = null;
	}

	public new static void ResetStaticDefaultValue()
	{
		WheelInfosRef = null;
		WheelInfos = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorAnimationSyncComponent motorAnimationSyncComponent = (MotorAnimationSyncComponent)(object)componentTemplate;
		if (motorAnimationSyncComponent.VehicleMovement == null)
		{
			VehicleMovement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMovement), "VehicleMovement"))
		{
			return false;
		}
		if (motorAnimationSyncComponent.VehiclePerformComponent == null)
		{
			VehiclePerformComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComponent), "VehiclePerformComponent"))
		{
			return false;
		}
		if (motorAnimationSyncComponent.PendingAnimInfos == null)
		{
			PendingAnimInfos = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingAnimInfos), "PendingAnimInfos"))
		{
			return false;
		}
		if (motorAnimationSyncComponent.ReplaySampleQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReplaySampleQueue), "ReplaySampleQueue"))
		{
			return false;
		}
		if (motorAnimationSyncComponent.MotorAnimInstance == null)
		{
			MotorAnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MotorAnimInstance), "MotorAnimInstance"))
		{
			return false;
		}
		LastPendingTime = motorAnimationSyncComponent.LastPendingTime;
		LastSyncImpactTime = motorAnimationSyncComponent.LastSyncImpactTime;
		LastReplayBeingImpactedTime = motorAnimationSyncComponent.LastReplayBeingImpactedTime;
		LastBeingImpacted = motorAnimationSyncComponent.LastBeingImpacted;
		return true;
	}
}
