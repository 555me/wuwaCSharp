using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class CaughtBindingInfo
{
	public string CaughtId;

	private SCaughtInfo? CaughtInfo;

	public SCaughtBindingInfo? BindingInfo;

	public int? BulletEntityId;

	public BulletActorComponent? BulletActorComponent;

	public List<Entity> Targets = new List<Entity>();

	public BulletEntity? BulletEntity
	{
		get
		{
			if (BulletEntityId.HasValue)
			{
				return EntitySystem.Instance.Get(BulletEntityId.Value) as BulletEntity;
			}
			return null;
		}
	}

	public CaughtBindingInfo(string id, SCaughtInfo info, CharacterActorComponent entityActorComp, CharacterCaughtNewComponent caughtComp, int skillId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		CaughtId = id;
		CaughtInfo = info;
		BindingInfo = CaughtInfo.BindingInfo;
		if (!string.IsNullOrEmpty(BindingInfo?.BulletId))
		{
			BulletEntityId = BulletUtil.CreateBulletFromAN(entityActorComp.Actor, BindingInfo.BulletId, entityActorComp.ActorTransform, skillId, needSync: false, caughtComp.CaughtBindingAnsMessageId);
		}
		BulletEntity? bulletEntity = BulletEntity;
		BulletActorComponent = ((bulletEntity != null) ? ((Entity)bulletEntity).GetComponent<BulletActorComponent>() : null);
	}

	public void Clear()
	{
		CaughtId = "";
		BindingInfo = null;
		CaughtInfo = null;
		BulletEntityId = null;
		BulletActorComponent = null;
	}
}
