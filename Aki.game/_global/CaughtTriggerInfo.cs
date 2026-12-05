using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;

public class CaughtTriggerInfo
{
	private Entity? Entity;

	public int Index;

	public string CaughtId = "";

	private SCaughtInfo? CaughtInfo;

	public SCaughtTriggerInfo? TriggerInfo;

	public BulletEntity? BulletEntity;

	public BulletActorComponent? BulletActorComponent;

	public Action<HitInformation, HitContext>? Handle;

	private int DebugBulletId;

	public void Init(string caughtId, SCaughtInfo info, CharacterActorComponent entityActorComp, CharacterCaughtNewComponent caughtComp, int skillId)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Entity = ((EntityComponent)entityActorComp).Entity;
		CaughtId = caughtId;
		CaughtInfo = info;
		TriggerInfo = CaughtInfo.TriggerInfo;
		int id = (DebugBulletId = BulletUtil.CreateBulletFromAN(entityActorComp.Actor, TriggerInfo.BulletId, entityActorComp.ActorTransform, skillId, needSync: false, caughtComp.CaughtTriggerAnsMessageId));
		BulletEntity = BulletModel.Instance.GetBulletEntityById(id);
		BulletEntity? bulletEntity = BulletEntity;
		BulletActorComponent = ((bulletEntity != null) ? ((Entity)bulletEntity).GetComponent<BulletActorComponent>() : null);
		if (BulletEntity != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("DebugBulletId", DebugBulletId);
			buffer[1] = ("caught id", CaughtId);
			buffer[2] = ("BulletEntity", BulletEntity);
			instance.Info((ELogModule)35, (ELogAuthor)114, "bug追踪  初始化CaughtTriggerInfo， 创建抓取子弹", (ReadOnlySpan<(string, object)>)buffer);
			BulletEntity.GetBulletInfo().AddTagId(GameplayTagDefine.EGameplayTagId["子弹.通用标识.抓取判定"]);
			Handle = (HitInformation hitData, HitContext _) =>
			{
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Invalid comparison between Unknown and I4
				Entity target = hitData.Target;
				if (BulletEntity != null && target != null && ((ObjectBase)target).Valid && ((ObjectBase)BulletEntity).Id == hitData.BulletEntityId)
				{
					CreatureDataComponent component = target.GetComponent<CreatureDataComponent>();
					if ((int)component.GetEntityType() == 0 || (int)component.GetEntityType() == 2)
					{
						caughtComp.TryCaught(this, target);
					}
				}
			};
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharHitLocal, Handle);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("DebugBulletId", DebugBulletId);
			buffer2[1] = ("caught id", CaughtId);
			instance2.Warn((ELogModule)35, (ELogAuthor)114, "bug追踪 初始化CaughtTriggerInfo时异常，没有抓取子弹Entity", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void Clear()
	{
		if (BulletEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharHitLocal, Handle);
			BulletController.Instance.DestroyBullet(((ObjectBase)BulletEntity).Id, summonChild: false);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DebugBulletId", DebugBulletId);
			buffer[1] = ("caught id", CaughtId);
			instance.Warn((ELogModule)35, (ELogAuthor)114, "bug追踪 清理CaughtTriggerInfo时异常，没有抓取子弹Entity", (ReadOnlySpan<(string, object)>)buffer);
		}
		Index = 0;
		CaughtId = "";
		TriggerInfo = null;
		CaughtInfo = null;
		BulletEntity = null;
		BulletActorComponent = null;
		Handle = null;
		DebugBulletId = 0;
	}
}
