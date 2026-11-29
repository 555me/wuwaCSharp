using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public class MechaAudioComponent : CharacterAudioComponent
{
	private Nullable Config;

	private BaseAttributeComponent? AttributeComponent;

	private readonly List<ITagTask> VoiceTagTasks = new List<ITagTask>();

	private bool VoiceEventsBound;

	public override Type[] Dependencies
	{
		get
		{
			Type[] dependencies = base.Dependencies;
			int num = 0;
			Type[] array = new Type[2 + dependencies.Length];
			ReadOnlySpan<Type> readOnlySpan = new ReadOnlySpan<Type>(dependencies);
			readOnlySpan.CopyTo(new Span<Type>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array[num] = typeof(BaseTagComponent);
			num++;
			array[num] = typeof(BaseAttributeComponent);
			return array;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		base.OnInit();
		EnableControlledAudioBinding();
		AttributeComponent = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		LoadConfig();
		BindVoiceEvents();
		MechaAudioController.Instance.Register(this);
		return true;
	}

	protected override bool OnEnd()
	{
		BeginAudioEnd();
		UnbindVoiceEvents();
		MechaAudioController.Instance.Unregister(this);
		return base.OnEnd();
	}

	protected override bool OnClear()
	{
		UnbindVoiceEvents();
		MechaAudioController.Instance.Unregister(this);
		Config = null;
		AttributeComponent = null;
		return base.OnClear();
	}

	protected override void OnTick(float delta)
	{
		UpdatePlayerAudioEnvironment();
	}

	public void EndWorldAudio()
	{
		BeginAudioEnd();
		StopAllOwnedVoices();
	}

	private void LoadConfig()
	{
		Config = MechaAudioConfig.Instance.GetAudioConfig();
	}

	private void BindVoiceEvents()
	{
		VoiceEventsBound = true;
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillTarget));
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharDodgeVoice, OnDodgeVoice);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice, OnDeath);
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.AddWithTarget<int>(((EntityComponent)this).Entity, EEventName.CharHoverVerticalDirectionChanged, OnHoverDirectionChanged);
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, OnFirstEnemyAggro);
		EventSystem.Instance.Add<int>(EEventName.OpenTreasureBox, OnOpenTreasureBox);
		ITagTask tagTask = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"], OnWaterTagChanged);
		if (tagTask != null)
		{
			VoiceTagTasks.Add(tagTask);
		}
		BindRegionTag("角色.Common.探索技能.禁止下机甲", EMechaAudioType.MechaOnlyArea);
		BindRegionTag("角色.Common.探索技能.禁用机甲", EMechaAudioType.ForbiddenArea);
		BindRegionTag("角色.Common.探索技能.禁用机甲高速模式", EMechaAudioType.SpeedLimitArea);
		BindRegionTag("关卡.Common.旧战之殇.进入区域", EMechaAudioType.RedNameArea);
	}

	private void UnbindVoiceEvents()
	{
		if (!VoiceEventsBound)
		{
			return;
		}
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillTarget));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharDodgeVoice, OnDodgeVoice);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice, OnDeath);
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)this).Entity, EEventName.CharHoverVerticalDirectionChanged, OnHoverDirectionChanged);
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, OnFirstEnemyAggro);
		EventSystem.Instance.Remove(EEventName.OpenTreasureBox, (Delegate)new Action<int>(OnOpenTreasureBox));
		foreach (ITagTask voiceTagTask in VoiceTagTasks)
		{
			voiceTagTask.EndTask();
		}
		VoiceTagTasks.Clear();
		VoiceEventsBound = false;
	}

	public override string? GetFootstepEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (!config.HasValue)
		{
			return null;
		}
		MechaAudio valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FootstepEvent;
	}

	public override string? GetFoleyEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (!config.HasValue)
		{
			return null;
		}
		MechaAudio valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FoleyEvent;
	}

	protected override EAudioMoveState? ResolveAudioMoveState(EMovementMode movementMode, byte customMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return ((int)movementMode == 3) ? EAudioMoveState.Fall : EAudioMoveState.None;
	}

	private void PlayVoice(EMechaAudioType type, string? eventOverride = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
		string text = eventOverride ?? (Config.HasValue ? MechaAudioConfig.Instance.GetVoiceEvent(Config.Value, type) : null);
		if (!CanPostOwnedVoice(EAudioPlaybackLifetime.WhileLocallyControlled, out string rejectReason))
		{
			LogVoiceRequest(id, type, text, "拦截：" + rejectReason);
			return;
		}
		if (!Config.HasValue)
		{
			LogVoiceRequest(id, type, text, "拦截：缺少机甲音频配置 Id 1");
			return;
		}
		if (CreatureData == null)
		{
			LogVoiceRequest(id, type, text, "拦截：缺少实体数据");
			return;
		}
		if (string.IsNullOrEmpty(text) || text == "None" || text == "none")
		{
			LogVoiceRequest(id, type, text, "拦截：未配置有效 Event");
			return;
		}
		Nullable audioRule = MechaAudioConfig.Instance.GetAudioRule(type);
		if (!audioRule.HasValue)
		{
			LogVoiceRequest(id, type, text, "拦截：缺少对应的机甲语音规则");
			return;
		}
		AudioCoolDownWithTagInfo globalRule = null;
		MechaAudioRules value;
		if ((uint)(type - 2) > 1u)
		{
			Nullable audioRule2 = MechaAudioConfig.Instance.GetAudioRule(EMechaAudioType.Global);
			if (!audioRule2.HasValue)
			{
				LogVoiceRequest(id, type, text, "拦截：缺少机甲公共冷却规则 Id 0");
				return;
			}
			AudioCoolDownWithTagInfo audioCoolDownWithTagInfo = new AudioCoolDownWithTagInfo();
			value = audioRule2.Value;
			audioCoolDownWithTagInfo.DefaultCooldownTime = value.CharacterColdTime;
			value = audioRule2.Value;
			audioCoolDownWithTagInfo.DefaultProbability = (double)value.PostProbability / 100.0;
			globalRule = audioCoolDownWithTagInfo;
		}
		AudioCoolDownWithTagInfo audioCoolDownWithTagInfo2 = new AudioCoolDownWithTagInfo();
		value = audioRule.Value;
		audioCoolDownWithTagInfo2.DefaultCooldownTime = value.CharacterColdTime;
		value = audioRule.Value;
		audioCoolDownWithTagInfo2.DefaultProbability = (double)value.PostProbability / 100.0;
		AudioCoolDownWithTagInfo rule = audioCoolDownWithTagInfo2;
		if (!MechaAudioModel.Instance.TryConsume(CreatureData.GetPlayerId(), CreatureData.GetCreatureDataId(), id, type, rule, globalRule, out rejectReason))
		{
			LogVoiceRequest(id, type, text, "拦截：" + rejectReason);
			return;
		}
		bool flag = ((type == EMechaAudioType.Death || type == EMechaAudioType.ForbiddenArea) ? true : false);
		EAudioPlaybackLifetime lifetime = (flag ? EAudioPlaybackLifetime.UntilOwnerEnds : EAudioPlaybackLifetime.WhileLocallyControlled);
		LogVoiceRequest(id, type, text, "触发播放");
		PostOwnedVoice(text, lifetime);
	}

	private static void LogVoiceRequest(int entityId, EMechaAudioType type, string? eventName, string result)
	{
	}

	private void OnDodgeVoice()
	{
		PlayVoice(EMechaAudioType.Dodge);
	}

	private void OnBeDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (attacker == victim || damageResult.ChangeLife <= 0f || AttributeComponent == null || ((ObjectBase)victim).Id != Global.BaseCharacter?.EntityId)
		{
			return;
		}
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)2);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)3);
		if (ActorComp?.Owner == null || !Config.HasValue || currentValue == 0f)
		{
			return;
		}
		float num = 100f * (currentValue2 / currentValue);
		float num2 = 100f * ((currentValue2 + damageResult.ChangeLife) / currentValue);
		int num3 = 100;
		string text = "";
		int num4 = 0;
		while (true)
		{
			int num5 = num4;
			MechaAudio value = Config.Value;
			if (num5 >= value.LostHealthEventMapLength)
			{
				break;
			}
			value = Config.Value;
			DicIntString value2 = value.LostHealthEventMap(num4).Value;
			int key = value2.Key;
			string value3 = value2.Value;
			if (!(num > (float)key) && !(num2 < (float)key) && num3 > key)
			{
				num3 = key;
				text = value3;
			}
			num4++;
		}
		if (text != "")
		{
			PlayVoice(EMechaAudioType.LowHealth, text);
		}
	}

	private void OnDeath()
	{
		StopAllOwnedVoices();
		PlayVoice(EMechaAudioType.Death);
	}

	private void OnKillTarget(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		if (attacker == ((EntityComponent)this).Entity && victim != ((EntityComponent)this).Entity)
		{
			PlayVoice(EMechaAudioType.KillTarget);
		}
	}

	private void OnFirstEnemyAggro(float distance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			MechaAudio value = Config.Value;
			if (!(distance < (float)value.EnterFightDistance))
			{
				PlayVoice(EMechaAudioType.EnterBattle);
			}
		}
	}

	private void OnWaterTagChanged(int tagId, bool inWater)
	{
		if (((ObjectBase)((EntityComponent)this).Entity).Valid)
		{
			PlayVoice(inWater ? EMechaAudioType.EnterWater : EMechaAudioType.LeaveWater);
		}
	}

	private void OnHoverDirectionChanged(int direction)
	{
		if (direction != 0)
		{
			PlayVoice((direction > 0) ? EMechaAudioType.HoverUp : EMechaAudioType.HoverDown);
		}
	}

	private void OnUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (entityId != ((ObjectBase)((EntityComponent)this).Entity).Id || !Config.HasValue)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MechaAudio value = Config.Value;
			if (num2 < value.StuntSkillIdsLength)
			{
				value = Config.Value;
				if (value.StuntSkillIds(num) == skillId)
				{
					PlayVoice(EMechaAudioType.Stunt);
					break;
				}
				num++;
				continue;
			}
			break;
		}
	}

	private void OnOpenTreasureBox(int treasureBoxEntityId)
	{
		if (((ObjectBase)((EntityComponent)this).Entity).Id == Global.BaseCharacter?.EntityId)
		{
			PlayVoice(EMechaAudioType.OpenTreasureBox);
		}
	}

	private void BindRegionTag(string tagName, EMechaAudioType type)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (!GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("AudioType", type);
			buffer[2] = ("Event", Config.HasValue ? MechaAudioConfig.Instance.GetVoiceEvent(Config.Value, type) : null);
			buffer[3] = ("Tag", tagName);
			instance.Warn((ELogModule)34, (ELogAuthor)43, "[MechaAudio] 区域语音 Tag 未导出，跳过监听", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		ITagTask tagTask = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(value, (int _, bool added) =>
		{
			if (added)
			{
				PlayVoice(type);
			}
		});
		if (tagTask != null)
		{
			VoiceTagTasks.Add(tagTask);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaAudioComponent mechaAudioComponent = (MechaAudioComponent)(object)componentTemplate;
		Config = mechaAudioComponent.Config;
		if (mechaAudioComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (mechaAudioComponent.VoiceTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VoiceTagTasks), "VoiceTagTasks"))
		{
			return false;
		}
		VoiceEventsBound = mechaAudioComponent.VoiceEventsBound;
		return true;
	}
}
