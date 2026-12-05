using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Module.Teleport;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalCoreResetAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate) : LevelEntityAbilityBase(Type, TickPhase, TickOrder, NeedTickActivate)
{
	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private long ResetDistanceSquared;

	private readonly Vector MappingLocation = Vector.Create();

	private long MappingResetDistanceSquared;

	private int MappingFoundationPbDataId;

	private bool MappingInited;

	private bool IsResetting;

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		EntityHandle coreFoundationEntityHandle = entity.GetComponent<PlayerElementalCasketComponent>().GetCoreFoundationEntityHandle();
		if (coreFoundationEntityHandle != null && coreFoundationEntityHandle.IsInit)
		{
			WorldEntity? entity2 = coreFoundationEntityHandle.Entity;
			SceneItemElementalCoreFoundationComponent component = ((Entity)entity2).GetComponent<SceneItemElementalCoreFoundationComponent>();
			BaseActorComponent component2 = ((Entity)entity2).GetComponent<BaseActorComponent>();
			StartLocation.DeepCopy(component2.ActorLocationProxy);
			int resetDistance = component.GetResetDistance();
			ResetDistanceSquared = (long)resetDistance * (long)resetDistance;
			MappingFoundationPbDataId = component.GetMappingFoundationPbDataId();
			MappingInited = false;
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		ResetDistanceSquared = 0L;
		StartLocation.Reset();
		MappingLocation.Reset();
		MappingResetDistanceSquared = 0L;
		MappingFoundationPbDataId = 0;
		MappingInited = false;
		IsResetting = false;
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (IsResetting || ResetDistanceSquared <= 0 || TeleportModel.Instance.IsTeleport)
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return;
		}
		Vector tempVector = TempVector;
		FVectorDouble val = ((AActor)baseCharacter).D_K2_GetActorLocation();
		tempVector.FromUeVector(ref val);
		if (!(Vector.DistSquared(TempVector, StartLocation) <= (double)ResetDistanceSquared) && (!TryInitMappingRange() || !(Vector.DistSquared(TempVector, MappingLocation) <= (double)MappingResetDistanceSquared)))
		{
			IsResetting = true;
			ElementalCasketController.Instance.PlayerResetElementalCore((bool _) =>
			{
				IsResetting = false;
			});
		}
	}

	private bool TryInitMappingRange()
	{
		if (MappingInited)
		{
			return true;
		}
		if (MappingFoundationPbDataId <= 0)
		{
			return false;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(MappingFoundationPbDataId);
		if (entityByPbDataId == null || !entityByPbDataId.IsInit)
		{
			return false;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		SceneItemElementalCoreFoundationComponent component = ((Entity)entity).GetComponent<SceneItemElementalCoreFoundationComponent>();
		BaseActorComponent component2 = ((Entity)entity).GetComponent<BaseActorComponent>();
		if (component == null || component2 == null)
		{
			return false;
		}
		MappingLocation.FromUeVector(component2.ActorLocationProxy);
		int resetDistance = component.GetResetDistance();
		MappingResetDistanceSquared = (long)resetDistance * (long)resetDistance;
		MappingInited = true;
		return true;
	}
}
