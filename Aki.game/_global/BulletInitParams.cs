using System;
using Aki.Protocol;

public class BulletInitParams
{
	public readonly Entity Owner;

	public readonly string BulletRowName;

	public readonly Nullable InitialTransform;

	public readonly Nullable InitTargetLocation;

	public readonly int SkillId;

	public readonly int ParentId;

	public readonly int TargetId;

	public readonly int BaseTransformId;

	public readonly int BaseVelocityId;

	public readonly Vector? Size;

	public readonly bool FromRemote;

	public readonly EBulletSyncType SyncType;

	public readonly long? ContextId;

	public readonly long? SkillContextId;

	public readonly EBulletCreateSource Source;

	public readonly Nullable LocationOffset;

	public readonly Nullable BeginRotatorOffset;

	public readonly ISkillBattleContext? BattleContext;

	public readonly EBulletCreateSource CreateSource;

	public readonly Nullable TrackTargetSocketName;

	public BulletInitParams(Entity owner, string bulletRowName, Nullable initialTransform, Nullable initTargetLocation, int skillId = 0, int parentId = 0, int targetId = 0, int baseTransformId = 0, int baseVelocityId = 0, Vector? size = null, bool fromRemote = false, EBulletSyncType syncType = EBulletSyncType.Local, long? contextId = null, long? skillContextId = null, EBulletCreateSource source = (EBulletCreateSource)0, Nullable locationOffset = null, Nullable beginRotatorOffset = null, ISkillBattleContext? battleContext = null, EBulletCreateSource createSource = EBulletCreateSource.Others, Nullable trackTargetSocketName = null)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		BulletRowName = bulletRowName;
		InitialTransform = initialTransform;
		InitTargetLocation = initTargetLocation;
		SkillId = skillId;
		ParentId = parentId;
		TargetId = targetId;
		BaseTransformId = baseTransformId;
		BaseVelocityId = baseVelocityId;
		Size = size;
		FromRemote = fromRemote;
		SyncType = syncType;
		ContextId = contextId;
		SkillContextId = skillContextId;
		Source = source;
		LocationOffset = locationOffset;
		BeginRotatorOffset = beginRotatorOffset;
		BattleContext = battleContext;
		CreateSource = createSource;
		TrackTargetSocketName = trackTargetSocketName;
	}
}
