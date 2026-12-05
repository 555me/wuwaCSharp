using Aki.Protocol;

public class CreatureDensityItem
{
	public EntityHandle? EntityHandle;

	public readonly long CreatureDataId;

	public int DensityLevel;

	public readonly EntityPb EntityData;

	public CreatureDensityItem(long creatureDataId, int densityLevel, EntityPb entityData)
	{
		CreatureDataId = creatureDataId;
		DensityLevel = densityLevel;
		EntityData = entityData;
	}
}
