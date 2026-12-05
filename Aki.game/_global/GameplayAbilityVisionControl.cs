using System;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.Vision;

public class GameplayAbilityVisionControl : GameplayAbilityVisionBase, IStaticVariableResetter
{
	private ITagTask? WaitDisableHideActorTagRemoveTask;

	private ETeamGroupType? LastGroupType;

	public static EntityHandle? VisionControlHandle;

	private int CueHandle;

	private bool IsEnding;

	static GameplayAbilityVisionControl()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public GameplayAbilityVisionControl(CharacterVisionComponent visionComponent)
		: base(visionComponent)
	{
	}

	protected override void OnCreate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)CreatureDataComponent.SummonType == 3)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "GameplayAbilityVisionControl.OnCreate", default(ReadOnlySpan<(string, object)>));
			SetSummonerVisionControlCreatureDataId(CreatureDataComponent.GetCreatureDataId());
			AttributeComponent.AddListener(GameplayAbilityVisionMisc.controlVisionEnergy, OnAttributeChanged);
			int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
			CreatureDataComponent component = ((Entity)EntityHandle.Entity).GetComponent<CreatureDataComponent>();
			int roleId = component.GetRoleId();
			SceneTeamRole sceneTeamRole = new SceneTeamRole
			{
				CreatureDataId = component.GetCreatureDataId(),
				RoleId = roleId
			};
			SceneTeamModel.Instance.UpdateGroupData(valueOrDefault, new UpdateGroupParams
			{
				GroupType = ETeamGroupType.VisionControl,
				GroupRoleList = new SceneTeamRole[1] { sceneTeamRole },
				CurrentRoleId = roleId
			});
		}
	}

	protected override void OnDestroy()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if ((int)CreatureDataComponent.SummonType == 3)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "GameplayAbilityVisionControl.OnDestroy", default(ReadOnlySpan<(string, object)>));
			SetSummonerVisionControlCreatureDataId(null);
			AttributeComponent.RemoveListener(GameplayAbilityVisionMisc.controlVisionEnergy, OnAttributeChanged);
			EndSummonerVisionControl();
			int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
			SceneTeamModel.Instance.UpdateGroupData(valueOrDefault, new UpdateGroupParams
			{
				GroupType = ETeamGroupType.VisionControl,
				GroupRoleList = Array.Empty<SceneTeamRole>(),
				CurrentRoleId = 0
			});
		}
		if (WaitDisableHideActorTagRemoveTask != null)
		{
			WaitDisableHideActorTagRemoveTask.EndTask();
			WaitDisableHideActorTagRemoveTask = null;
		}
	}

	protected override bool OnActivateAbility()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "GameplayAbilityVisionControl.OnActivateAbility", default(ReadOnlySpan<(string, object)>));
		if (VisionControlHandle != null)
		{
			return false;
		}
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(Entity, (ESummonType)3);
		if (summonedEntity == null)
		{
			return false;
		}
		((Entity)summonedEntity.Entity).CheckGetComponent<RoleTeamComponent>()?.SetTeamTag(ETeamState.UnderStage);
		VisionControlHandle = summonedEntity;
		Recover(summonedEntity);
		LastGroupType = SceneTeamModel.Instance.CurrentGroupType;
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		SceneTeamModel.Instance.SwitchGroup(valueOrDefault, ETeamGroupType.VisionControl, useGoBattleSkill: true);
		return true;
	}

	protected override bool OnEndAbility()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "GameplayAbilityVisionControl.OnEndAbility", default(ReadOnlySpan<(string, object)>));
		if (VisionControlHandle == null || IsEnding)
		{
			return false;
		}
		IsEnding = true;
		PlayEndEffect();
		return true;
	}

	private void SetSummonerVisionControlCreatureDataId(long? id)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(CreatureDataComponent.GetSummonerId());
		if (entity != null)
		{
			((Entity)entity.Entity).GetComponent<CreatureDataComponent>().VisionControlCreatureDataId = id;
		}
	}

	private void OnAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (!(newValue < 1.1754944E-38f))
		{
			return;
		}
		TeamComponent?.SetTeamTag(ETeamState.OnStageWithoutControl);
		if (GameplayTagComponent.HasTag(GameplayAbilityVisionMisc.skillTag))
		{
			if (WaitDisableHideActorTagRemoveTask != null)
			{
				return;
			}
			WaitDisableHideActorTagRemoveTask = GameplayTagComponent.ListenForTagAddOrRemove(GameplayAbilityVisionMisc.skillTag, (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					WaitDisableHideActorTagRemoveTask?.EndTask();
					WaitDisableHideActorTagRemoveTask = null;
					EndSummonerVisionControl();
				}
			});
		}
		else
		{
			EndSummonerVisionControl();
		}
	}

	private void EndSummonerVisionControl()
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(CreatureDataComponent.GetSummonerId());
		if (entity != null && entity.Valid)
		{
			((Entity)entity.Entity).GetComponent<CharacterVisionComponent>().EndAbilityVision(EVisionType.操控);
		}
		else
		{
			VisionControlHandle = null;
		}
	}

	private void Recover(EntityHandle handle)
	{
		if (handle.Valid)
		{
			CharacterBuffComponent component = ((Entity)handle.Entity).GetComponent<CharacterBuffComponent>();
			component.AddBuff(9100000020002L, new AddBuffParam
			{
				InstigatorId = component.CreatureDataId,
				Reason = "操控幻象回满能量"
			});
		}
	}

	private void PlayEndEffect()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		TimerHandle capturedVisionHiddenTimer = null;
		capturedVisionHiddenTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)29, "幻象消失材质没有正常结束，被保底", default(ReadOnlySpan<(string, object)>));
			capturedVisionHiddenTimer = null;
			SwitchBackToRole();
		}), 1000f, (Stat)null, (string)null, true, 1f);
		CharacterGameplayCueComponent component = ((Entity)VisionControlHandle.Entity).GetComponent<CharacterGameplayCueComponent>();
		component?.AddCue(19000000182L, new GameplayCueParam
		{
			Sync = true,
			Instant = true
		});
		CueHandle = component.AddCue(19000000181L, new GameplayCueParam
		{
			EndCallback = () =>
			{
				if (capturedVisionHiddenTimer != null && TimerSystem.Instance.Has(capturedVisionHiddenTimer))
				{
					TimerSystem.Instance.Remove(capturedVisionHiddenTimer);
					capturedVisionHiddenTimer = null;
					SwitchBackToRole();
				}
			},
			Sync = true
		});
	}

	private void SwitchBackToRole()
	{
		IsEnding = false;
		CueComponent.AddCue(19000000201L, new GameplayCueParam
		{
			Sync = true,
			Instant = true
		});
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		SceneTeamModel.Instance.SwitchGroup(valueOrDefault, LastGroupType ?? ETeamGroupType.Battle);
		LastGroupType = null;
		EntityHandle? visionControlHandle = VisionControlHandle;
		object obj;
		if (visionControlHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = visionControlHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterGameplayCueComponent>() : null);
		}
		((BaseGameplayCueComponent)obj)?.RemoveCueByHandle((long)CueHandle);
		VisionControlHandle = null;
	}

	public static void CreateStaticDefaultValue()
	{
		VisionControlHandle = null;
	}

	public static void ResetStaticDefaultValue()
	{
		VisionControlHandle = null;
	}
}
