using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using UnrealEngine;

public class VisionSkillComponent : CharacterSkillComponent
{
	[StaticVariableRuleIgnore]
	private static int _useNextSkillTagId = GameplayTagDefine.EGameplayTagId["幻象.技能.使用下一段技能"];

	private long CreatureDataId;

	private WorldSkillCdData? CurWorldSkillCdData;

	private EntityHandle? SummonerEntity;

	private MultiSkillData? MultiSkillData;

	private int CurMultiSkillId;

	private int TargetMultiSkillId;

	private bool IsMorphVision;

	private bool IsMorph;

	private bool KeepMultiSkillOnMorphEnd;

	private bool KeepMultiSkillOnGoDown;

	private bool EnableAttackInputAction = true;

	private bool EnableInput;

	private ECheckVisionType CheckVisionType;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnStart()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CreatureDataId = component.GetCreatureDataId();
		return base.OnStart();
	}

	public void InitVisionSkill(EntityHandle summonerEntity, bool isMorphVision = false, ECheckVisionType checkVisionType = ECheckVisionType.Vision)
	{
		if (SummonerEntity != summonerEntity)
		{
			TryRemoveEvents(bCharInputPress: true, bChangeRole: true);
			SummonerEntity = summonerEntity;
			CurWorldSkillCdData = SkillCdModel.Instance.GetCurWorldSkillCdData();
			int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
			if (MultiSkillData == null)
			{
				MultiSkillData = CurWorldSkillCdData.InitMultiSkill(id);
				MultiSkillData.Init(SummonerEntity.Id, id);
				MultiSkillData.InitMultiSkillInfo(LoadedSkills);
			}
		}
		IsMorphVision = isMorphVision;
		KeepMultiSkillOnMorphEnd = false;
		KeepMultiSkillOnGoDown = false;
		EnableAttackInputAction = true;
		CheckVisionType = checkVisionType;
	}

	public override bool BeginSkill(int skillId, ISkillParam? skillParam = null)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (skillParam == null)
		{
			skillParam = new SkillParam();
		}
		if (!IsMorphVision)
		{
			return base.BeginSkill(skillId, skillParam);
		}
		int num = skillId;
		if (skillParam.CheckMultiSkill == true && CurMultiSkillId != 0)
		{
			MultiSkillInfo multiSkillInfo = MultiSkillData.GetMultiSkillInfo(CurMultiSkillId);
			if (multiSkillInfo != null && multiSkillInfo.NextSkillId.GetValueOrDefault() != 0 && multiSkillInfo.NextSkillId != multiSkillInfo.FirstSkillId)
			{
				num = multiSkillInfo.NextSkillId.Value;
			}
		}
		SSkillInfo skillInfo = GetSkillInfo(num);
		if ((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "幻象缺少技能", new ReadOnlySpan<(string, object)>(("skillId", (object)num)));
			return false;
		}
		bool flag = MultiSkillData.IsMultiSkill(skillInfo);
		if (flag)
		{
			TargetMultiSkillId = num;
		}
		if (!base.BeginSkill(num, skillParam))
		{
			CombatLog instance = CombatLog.Instance;
			WorldEntity? entity = SummonerEntity?.Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("技能Id", num);
			buffer[1] = ("技能名", skillInfo?.SkillName);
			instance.Warn(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "角色开始幻象变身技能失败", buffer);
			return false;
		}
		Skill skill = GetSkill(num);
		if (flag && TargetMultiSkillId == num)
		{
			TryAddEvents(bCharInputPress: true, bChangeRole: true);
			if (MultiSkillData.StartMultiSkill(skill, bCheck: false))
			{
				CurMultiSkillId = num;
			}
		}
		IsMorph = true;
		return true;
	}

	public void OnMorphEnd()
	{
		if (!KeepMultiSkillOnMorphEnd)
		{
			ClearMultiSkillState();
		}
		IsMorph = false;
	}

	public void ExitMultiSkillState()
	{
		ClearMultiSkillState();
	}

	public void SetKeepMultiSkillState(bool keepOnMorphEnd, bool keepOnGoDown)
	{
		KeepMultiSkillOnMorphEnd = keepOnMorphEnd;
		KeepMultiSkillOnGoDown = keepOnGoDown;
	}

	public void SetEnableAttackInputAction(bool bEnable)
	{
		EnableAttackInputAction = bEnable;
	}

	public bool CanSummonerStartNextMultiSkill()
	{
		if (CurMultiSkillId <= 0)
		{
			return false;
		}
		if (IsMorph)
		{
			return false;
		}
		MultiSkillInfo multiSkillInfo = MultiSkillData.GetMultiSkillInfo(CurMultiSkillId);
		if ((multiSkillInfo?.NextSkillId).GetValueOrDefault() == 0)
		{
			return false;
		}
		int value = multiSkillInfo.NextSkillId.Value;
		Skill skill = GetSkill(value);
		if (skill == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "幻象缺少技能", new ReadOnlySpan<(string, object)>(("skillId", (object)value)));
			return false;
		}
		if (!MultiSkillData.CanStartMultiSkill(skill))
		{
			return false;
		}
		return true;
	}

	public bool IsInMultiSkill()
	{
		if (CurMultiSkillId <= 0)
		{
			return false;
		}
		if ((MultiSkillData.GetMultiSkillInfo(CurMultiSkillId)?.NextSkillId).GetValueOrDefault() == 0)
		{
			return false;
		}
		return true;
	}

	public void OnVisionAbilityDestroy()
	{
		if (CurWorldSkillCdData != null)
		{
			CurWorldSkillCdData.RemoveMultiSkill(((ObjectBase)((EntityComponent)this).Entity).Id);
			MultiSkillData?.ClearAllSkill();
		}
		if (SummonerEntity != null)
		{
			TryRemoveEvents(bCharInputPress: true, bChangeRole: true);
			SummonerEntity = null;
		}
		CurWorldSkillCdData = null;
		MultiSkillData = null;
		CurMultiSkillId = 0;
	}

	protected override bool OnEnd()
	{
		OnVisionAbilityDestroy();
		return base.OnEnd();
	}

	private void ClearMultiSkillState()
	{
		if (CurMultiSkillId != 0)
		{
			MultiSkillData.ResetMultiSkills(CurMultiSkillId, ignoreIsReset: true);
			CurMultiSkillId = 0;
		}
		TargetMultiSkillId = 0;
		TryRemoveEvents(bCharInputPress: true, bChangeRole: false);
	}

	private void TryAddEvents(bool bCharInputPress, bool bChangeRole)
	{
		EntityHandle? summonerEntity = SummonerEntity;
		if (summonerEntity != null && summonerEntity.Valid)
		{
			EnableInput = true;
			WorldEntity entity = SummonerEntity.Entity;
			if (bChangeRole && !EventSystem.Instance.HasWithTarget<double>(entity, EEventName.OnChangeRoleCoolDownChanged, OnSummonerDown))
			{
				EventSystem.Instance.AddWithTarget<double>(entity, EEventName.OnChangeRoleCoolDownChanged, OnSummonerDown);
			}
		}
	}

	private void TryRemoveEvents(bool bCharInputPress, bool bChangeRole)
	{
		EntityHandle? summonerEntity = SummonerEntity;
		if (summonerEntity != null && summonerEntity.Valid)
		{
			EnableInput = false;
			WorldEntity entity = SummonerEntity.Entity;
			if (bChangeRole && EventSystem.Instance.HasWithTarget<double>(entity, EEventName.OnChangeRoleCoolDownChanged, OnSummonerDown))
			{
				EventSystem.Instance.RemoveWithTarget<double>(entity, EEventName.OnChangeRoleCoolDownChanged, OnSummonerDown);
			}
		}
	}

	private bool OnCharInputPress(EInputAction action)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (action != EInputAction.幻象2 && (action != EInputAction.攻击 || !EnableAttackInputAction))
		{
			return false;
		}
		if (!CheckVisionCreature())
		{
			return false;
		}
		if (CurMultiSkillId <= 0)
		{
			return false;
		}
		MultiSkillInfo multiSkillInfo = MultiSkillData.GetMultiSkillInfo(CurMultiSkillId);
		if (multiSkillInfo == null || multiSkillInfo.NextSkillId.GetValueOrDefault() == 0)
		{
			return false;
		}
		int value = multiSkillInfo.NextSkillId.Value;
		Skill skill = GetSkill(value);
		if (skill == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "幻象缺少技能", new ReadOnlySpan<(string, object)>(("skillId", (object)value)));
			return false;
		}
		if (!MultiSkillData.CanStartMultiSkill(skill))
		{
			return false;
		}
		EntityHandle summonerEntity = SummonerEntity;
		if (summonerEntity == null || !summonerEntity.Valid)
		{
			return false;
		}
		if (IsMorph)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "使用幻象技能（输入触发下一段）", ("skillId", (object)multiSkillInfo.NextSkillId));
			AbilityComp.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(_useNextSkillTagId).Value);
			CharacterSkillComponent characterSkillComponent = ((Entity)summonerEntity.Entity).CheckGetComponent<CharacterSkillComponent>();
			if (!base.BeginSkill(value, new SkillParam
			{
				Target = (Entity?)(object)characterSkillComponent.SkillTarget?.Entity,
				SocketName = characterSkillComponent.SkillTargetSocket,
				Reason = "VisionSkill.OnCharInputPress"
			}))
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("技能Id", skill?.SkillId);
				buffer[1] = ("技能名", skill?.SkillName);
				instance.Warn(CombatLog.EDebugModule.Skill, entity, "角色幻象变身中使用下一段技能失败", buffer);
				return false;
			}
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "角色幻象变身中使用下一段技能成功", ("skillId", (object)multiSkillInfo.NextSkillId));
			if (MultiSkillData.StartMultiSkill(skill))
			{
				CurMultiSkillId = value;
				return true;
			}
		}
		return false;
	}

	private void OnSummonerDown(double _)
	{
		if (!KeepMultiSkillOnGoDown)
		{
			ClearMultiSkillState();
		}
	}

	public bool HandlePress(EInputAction action, float time)
	{
		if (!EnableInput)
		{
			return false;
		}
		return OnCharInputPress(action);
	}

	private bool CheckVisionCreature()
	{
		if (CheckVisionType == ECheckVisionType.Vision)
		{
			CharacterVisionComponent component = ((Entity)SummonerEntity.Entity).GetComponent<CharacterVisionComponent>();
			if (CreatureDataId != component?.GetVisionCreatureDataId())
			{
				return false;
			}
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VisionSkillComponent visionSkillComponent = (VisionSkillComponent)(object)componentTemplate;
		CreatureDataId = visionSkillComponent.CreatureDataId;
		if (visionSkillComponent.CurWorldSkillCdData == null)
		{
			CurWorldSkillCdData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurWorldSkillCdData), "CurWorldSkillCdData"))
		{
			return false;
		}
		if (visionSkillComponent.SummonerEntity == null)
		{
			SummonerEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SummonerEntity), "SummonerEntity"))
		{
			return false;
		}
		if (visionSkillComponent.MultiSkillData == null)
		{
			MultiSkillData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MultiSkillData), "MultiSkillData"))
		{
			return false;
		}
		CurMultiSkillId = visionSkillComponent.CurMultiSkillId;
		TargetMultiSkillId = visionSkillComponent.TargetMultiSkillId;
		IsMorphVision = visionSkillComponent.IsMorphVision;
		IsMorph = visionSkillComponent.IsMorph;
		KeepMultiSkillOnMorphEnd = visionSkillComponent.KeepMultiSkillOnMorphEnd;
		KeepMultiSkillOnGoDown = visionSkillComponent.KeepMultiSkillOnGoDown;
		EnableAttackInputAction = visionSkillComponent.EnableAttackInputAction;
		EnableInput = visionSkillComponent.EnableInput;
		CheckVisionType = visionSkillComponent.CheckVisionType;
		return true;
	}
}
