using System;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class GameplayAbilityVisionSummon : GameplayAbilityVisionBase
{
	private EntityHandle? VisionEntity;

	private SVisionData? VisionData;

	private int SummonBulletId;

	private CharacterActorComponent? VisionActorComponent;

	private CharacterSkillComponent? VisionSkillComponent;

	private BaseTagComponent? VisionGameplayTagComponent;

	private CharacterBuffComponent? VisionBuffComponent;

	private CharacterGameplayCueComponent? VisionCueComponent;

	private ITagTask? WaitSummonTagRemoveTask;

	private int CueHandle;

	private bool IsActivating;

	public GameplayAbilityVisionSummon(CharacterVisionComponent visionComponent)
		: base(visionComponent)
	{
	}

	protected override void OnCreate()
	{
		EventSystem.Instance.AddWithTarget((object)Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
		EventSystem.Instance.Add(EEventName.CharStopAllSkills, (Delegate)new Action<int, string>(OnStopSkills));
		EventSystem.Instance.Add(EEventName.CharStopGroup1Skill, (Delegate)new Action<int, string>(OnStopSkills));
	}

	protected override void OnDestroy()
	{
		EventSystem.Instance.RemoveWithTarget((object)Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
		EventSystem.Instance.Remove(EEventName.CharStopAllSkills, (Delegate)new Action<int, string>(OnStopSkills));
		EventSystem.Instance.Remove(EEventName.CharStopGroup1Skill, (Delegate)new Action<int, string>(OnStopSkills));
		EndAllTask();
	}

	protected override bool OnActivateAbility()
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (!PreSummon())
		{
			return false;
		}
		if (!IsAirSkill())
		{
			BuffComponent.AddBuff(1900000014L, new AddBuffParam
			{
				InstigatorId = BuffComponent.CreatureDataId,
				Reason = "幻象召唤时触发子弹、镜头和特效"
			});
		}
		long? contextId = null;
		CharacterSkillComponent component = Entity.GetComponent<CharacterSkillComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			foreach (Skill item in component.GetAllActivatedSkill())
			{
				bool flag = false;
				foreach (ESkillGenre skillGenre in item.SkillGenres)
				{
					if (skillGenre == ESkillGenre.战斗幻象技9)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					contextId = item.CombatMessageId;
					break;
				}
			}
		}
		for (int i = 0; i < VisionData.葫芦轨迹子弹列表.Num(); i++)
		{
			string bulletRowName = VisionData.葫芦轨迹子弹列表.Get(i).ToString();
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(Entity, bulletRowName, ActorComponent.ActorTransform, new BulletController.BulletCreateParams(), contextId);
			if (bulletEntity != null)
			{
				SummonBulletId = ((ObjectBase)bulletEntity).Id;
				break;
			}
		}
		return true;
	}

	private bool PreSummon()
	{
		VisionEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)VisionComponent).Entity, (ESummonType)1);
		EntityHandle? visionEntity = VisionEntity;
		if (visionEntity == null || !visionEntity.Valid || !VisionEntity.IsInit || VisionEntity.Entity == null)
		{
			return false;
		}
		if (((Entity)VisionEntity.Entity).Active)
		{
			return false;
		}
		VisionData = PhantomUtil.GetVisionData(VisionComponent.GetVisionId());
		if ((UnrealScriptStructProxy)(object)VisionData == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		VisionActorComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterActorComponent>();
		VisionSkillComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterSkillComponent>();
		VisionGameplayTagComponent = ((Entity)VisionEntity.Entity).GetComponent<BaseTagComponent>();
		VisionBuffComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterBuffComponent>();
		VisionCueComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterGameplayCueComponent>();
		return true;
	}

	private bool IsAirSkill()
	{
		if (VisionData.空中能否释放)
		{
			return GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]);
		}
		return false;
	}

	private void OnBulletDestroy(BulletInfo bulletInfo)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (bulletInfo.BulletEntityId == SummonBulletId)
		{
			SummonBegin(bulletInfo.MoveInfo.LastFramePosition.ToUeVector(false));
		}
	}

	private void SummonBegin(FVectorDouble location)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		MoveComponent.GravityUp.Multiply((double)VisionActorComponent.ScaledHalfHeight, commonTempVector);
		CharacterActorComponent? visionActorComponent = VisionActorComponent;
		FVectorDouble val = commonTempVector.ToUeVector(false);
		visionActorComponent.SetActorLocationAndRotation((ref location) + (ref val), ActorComponent.ActorRotation, "召唤幻象生成位置");
		IsActivating = true;
		SetVisionEnable(enable: true);
		GameplayTagComponent.AddTag(GameplayAbilityVisionMisc.summonTag);
		if (WaitSummonTagRemoveTask == null)
		{
			WaitSummonTagRemoveTask = GameplayTagComponent.ListenForTagAddOrRemove(GameplayAbilityVisionMisc.summonTag, (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "召唤幻象正常结束", default(ReadOnlySpan<(string, object)>));
					SummonEnd();
				}
			});
		}
		VisionGameplayTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["幻象.Common.现身中"]);
		VisionBuffComponent.AddBuff(1900000015L, new AddBuffParam
		{
			InstigatorId = VisionBuffComponent.CreatureDataId,
			Reason = "召唤系幻象的出生特效"
		});
		VisionSkillComponent.SetSkillAcceptInput(isCanBeInterrupt: true);
		int 技能ID = VisionData.技能ID;
		if (技能ID > 0)
		{
			VisionSkillComponent.BeginSkill(技能ID, new SkillParam
			{
				Target = (Entity?)(object)SkillComponent.SkillTarget?.Entity,
				SocketName = SkillComponent.SkillTargetSocket,
				Reason = "GameplayAbilityVisionSummon.BeginSkill"
			});
		}
		RoleAudioController.Instance.PlayRoleAudio(Entity, ERoleAudioType.VisionSummon);
	}

	private void SummonEnd()
	{
		EndAllTask();
		PlayEndEffect();
	}

	private void EndAllTask()
	{
		if (WaitSummonTagRemoveTask != null)
		{
			WaitSummonTagRemoveTask.EndTask();
			WaitSummonTagRemoveTask = null;
		}
	}

	private void PlayEndEffect()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		TimerHandle capturedVisionHiddenTimer = null;
		VisionCueComponent?.AddCue(19000000162L, new GameplayCueParam
		{
			Sync = true,
			Instant = true
		});
		CueHandle = VisionCueComponent.AddCue(19000000181L, new GameplayCueParam
		{
			EndCallback = () =>
			{
				if (capturedVisionHiddenTimer != null && TimerSystem.Instance.Has(capturedVisionHiddenTimer))
				{
					TimerSystem.Instance.Remove(capturedVisionHiddenTimer);
					capturedVisionHiddenTimer = null;
					VisionDisable();
				}
			},
			Sync = true
		});
		capturedVisionHiddenTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)29, "幻象消失材质没有正常结束，被保底", default(ReadOnlySpan<(string, object)>));
			capturedVisionHiddenTimer = null;
			VisionDisable();
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void VisionDisable()
	{
		EntityHandle? visionEntity = VisionEntity;
		if (visionEntity != null && visionEntity.Valid)
		{
			BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)VisionEntity.Entity, "210000004", null);
			IsActivating = false;
			SetVisionEnable(enable: false);
			VisionCueComponent?.RemoveCueByHandle(CueHandle);
		}
		EventSystem.Instance.Emit(EEventName.EndVisionSkill, VisionComponent.GetVisionId());
	}

	private void OnStopSkills(int entityId, string reason)
	{
		if (IsActivating)
		{
			EntityHandle? visionEntity = VisionEntity;
			if (visionEntity != null && visionEntity.Valid && entityId == VisionEntity.Id)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "技能被全部打断，结束召唤幻象技能", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
				SummonEnd();
			}
		}
	}

	protected void SetVisionEnable(bool enable)
	{
		CreatureController.Instance.SetEntityEnable((Entity?)(object)VisionEntity.Entity, enable, "GameplayAbilityVisionSummon.SetVisionEnable", sync: true);
		EventSystem.Instance.Emit(EEventName.OnPhantomEnableStateChange, enable);
	}
}
