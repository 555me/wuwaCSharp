using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleTraceWaterCapability : GameCapability
{
	private const string PROFILE_DETECT_WATER_DEPTH = "MotorWaterTrace";

	[StaticVariableRuleIgnore]
	public static FName waterCollisionProfileName = new FName("水体");

	public const int ONE_HUNDRED = 100;

	public const int FIVE_HUNDRED = 500;

	public const string MOTORCYCLE_WATER_DEBUG_KEY = "MotorWater";

	private UTraceSphereElement? WaterTrace;

	public readonly Vector ImpactPoint = Vector.Create();

	public readonly Vector ImpactNormal = Vector.Create();

	private readonly VehicleActorComponent ActorComp;

	public MotorcycleTraceWaterCapability(VehicleActorComponent ActorComp)
	{
		this.ActorComp = ActorComp;
	}

	public override void Activate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		WaterTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		WaterTrace.Radius = 1f;
		((UTraceBaseElement)WaterTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterTrace).bIsSingle = false;
		((UTraceBaseElement)WaterTrace).DrawTime = 0.1f;
		((UTraceBaseElement)WaterTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)WaterTrace, CharacterSwimUtils.DebugColor3);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)WaterTrace, CharacterSwimUtils.DebugColor4);
	}

	public override void Deactivate()
	{
		UTraceSphereElement? waterTrace = WaterTrace;
		if (waterTrace != null)
		{
			((UTraceBaseElement)waterTrace).Dispose();
		}
		WaterTrace = null;
	}

	public TraceWaterResult TraceWater(double relativeStartHeight, double relativeEndHeight)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent actorComp = ActorComp;
		MathUtils.Instance.CommonTempVector.DeepCopy(actorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, MathUtils.Instance.CommonTempVector, relativeStartHeight);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)MathUtils.Instance.CommonTempVector);
		MathUtils.Instance.CommonTempVector.DeepCopy(actorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, MathUtils.Instance.CommonTempVector, relativeEndHeight);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)MathUtils.Instance.CommonTempVector);
		((UTraceBaseElement)WaterTrace).SetDrawDebugTrace((EDrawDebugTrace)((SundryModel.Instance.GetModuleDebugLevel("MotorWater") > 0) ? 2 : 0));
		bool flag = TraceElementCommon.Instance.SphereTrace(WaterTrace, "MotorWaterTrace");
		bool foundWater = false;
		double num = relativeStartHeight + 1.0;
		if (flag)
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)WaterTrace).HitResult;
			int hitCount = hitResult.GetHitCount();
			for (int i = 0; i < hitCount; i++)
			{
				if (hitResult.Actors.Get(i).IsValid(false, false))
				{
					TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)MathUtils.Instance.CommonTempVector);
					MathUtils.Instance.CommonTempVector.SubtractionEqual(actorComp.ActorLocationProxy);
					double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, MathUtils.Instance.CommonTempVector);
					foundWater = true;
					if (znInGravityForActor < num)
					{
						num = znInGravityForActor;
						TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)ImpactPoint);
						TraceElementCommon.Instance.GetImpactNormal(hitResult, i, (IVector)(object)ImpactNormal);
					}
				}
			}
		}
		return new TraceWaterResult
		{
			FoundWater = foundWater,
			MinWaterHeight = (float)num,
			ImpactPoint = ImpactPoint,
			ImpactNormal = ImpactNormal
		};
	}

	public bool CeilingCheck(double relativeHeight)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		VehicleActorComponent actorComp = ActorComp;
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		actorTrace.Radius = 5f;
		MathUtils.Instance.CommonTempVector.DeepCopy(actorComp.ActorLocationProxy);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)MathUtils.Instance.CommonTempVector);
		MathUtils.Instance.CommonTempVector.DeepCopy(actorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, MathUtils.Instance.CommonTempVector, relativeHeight);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)MathUtils.Instance.CommonTempVector);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)actorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "MotorWaterTrace", "MotorWaterTrace"))
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
			int hitCount = hitResult.GetHitCount();
			for (int i = 0; i < hitCount; i++)
			{
				if (!(UKuroCollisionLibrary.GetBodyInstance(hitResult, i).ObjectType == TEnumAsByte<ECollisionChannel>.op_Implicit(KuroCollisionChannel.KuroWater)))
				{
					TWeakObjectPtr<AActor> val = hitResult.Actors.Get(i);
					if (val.IsValid(false, false) && !(val.Get() is TsBaseCharacter) && !(val.Get() is TsBaseVehicle))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	static MotorcycleTraceWaterCapability()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
