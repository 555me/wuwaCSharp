using AkiClient.Game.Aki.CreatureTools;
using AkiClient.Game.Aki.Data.Fight.UI;
using UnrealEngine;

public class PanelQteContext
{
	public EPanelQteSource? Source;

	public int QteId;

	public int QteHandleId;

	public USkeletalMeshComponent? SourceMeshComp;

	public long? SourceBuffId;

	public int SourceBuffHandleId;

	public AActor? SourceActor;

	public bool IsInitSourceEntity;

	public EntityHandle? SourceEntityHandle;

	public SPanelQte? Config;

	public long? PreMessageId;

	public bool Success;

	public int BuffIndex = -1;

	public Entity? GetSourceEntity()
	{
		if (IsInitSourceEntity)
		{
			EntityHandle? sourceEntityHandle = SourceEntityHandle;
			if (sourceEntityHandle == null || !sourceEntityHandle.Valid)
			{
				SourceEntityHandle = null;
				return null;
			}
			return (Entity?)(object)SourceEntityHandle.Entity;
		}
		IsInitSourceEntity = true;
		if (SourceActor == null)
		{
			return null;
		}
		if (!(SourceActor is IBPI_CreatureInterface_C))
		{
			return null;
		}
		int? num = (SourceActor as IBPI_CreatureInterface_C)?.GetEntityId();
		if (!num.HasValue)
		{
			return null;
		}
		SourceEntityHandle = CharacterModel.Instance.GetHandle(num.Value);
		return (Entity?)(object)SourceEntityHandle?.Entity;
	}
}
