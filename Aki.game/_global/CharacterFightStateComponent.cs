using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CharacterFightStateComponent : EntityComponent
{
	private int IncId;

	private CharacterUnifiedStateComponent? UnifiedComp;

	public ECharacterFightState CurrentState;

	public int SubStatePriority;

	public bool IsLocal;

	public bool WaitConfirm;

	public int CurrentHandle;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		UnifiedComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		return true;
	}

	public bool PreSwitchRemoteFightState(int fightState)
	{
		int state = fightState >> 8;
		int num = fightState & 0xFF;
		bool flag = CheckSwitchState((ECharacterFightState)state, num);
		if (!flag)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, "预切换状态失败，" + TargetStateToString(state, num) + "，" + CurrentStateToString(), default(ReadOnlySpan<(string, object)>));
		}
		return flag;
	}

	public int TrySwitchHitState(EHitAnim hitAnim, bool isLocal = false)
	{
		switch (hitAnim)
		{
		case EHitAnim.被破弱:
			return TrySwitchState(ECharacterFightState.BeBrokeWeakness, 0, isLocal);
		case EHitAnim.被弹反:
			return TrySwitchState(ECharacterFightState.CounterattackBeHit, 0, isLocal);
		default:
			if (isLocal && UnifiedComp.PositionState == ECharPositionState.Air)
			{
				return TrySwitchState(ECharacterFightState.BeHit, 2, isLocal);
			}
			switch (hitAnim)
			{
			case EHitAnim.击飞:
			case EHitAnim.击倒:
				return TrySwitchState(ECharacterFightState.BeHit, 2, isLocal);
			case EHitAnim.压制:
				return TrySwitchState(ECharacterFightState.BeHit, 1, isLocal);
			default:
				return TrySwitchState(ECharacterFightState.BeHit, 0, isLocal);
			}
		}
	}

	public int TrySwitchSkillState(int interruptLevel, SSkillInfo skillInfo, bool isLocal = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		int num = interruptLevel;
		if (num > 255)
		{
			num = 255;
		}
		if (skillInfo.OverrideType == TEnumAsByte<ESkillOverrideType>.op_Implicit(ESkillOverrideType.覆盖受击))
		{
			return TrySwitchState(ECharacterFightState.OverrideBeHitSkill, num, isLocal);
		}
		if (skillInfo.OverrideType == TEnumAsByte<ESkillOverrideType>.op_Implicit(ESkillOverrideType.覆盖弹反))
		{
			return TrySwitchState(ECharacterFightState.OverrideCounterattackSkill, num, isLocal);
		}
		if (skillInfo.OverrideType == TEnumAsByte<ESkillOverrideType>.op_Implicit(ESkillOverrideType.覆盖破弱))
		{
			return TrySwitchState(ECharacterFightState.OverrideBeBrokeWeaknessSkill, num, isLocal);
		}
		if (skillInfo.OverrideType == TEnumAsByte<ESkillOverrideType>.op_Implicit(ESkillOverrideType.顶级))
		{
			return TrySwitchState(ECharacterFightState.SuperSkill, num, isLocal);
		}
		return TrySwitchState(ECharacterFightState.NormalSkill, num, isLocal);
	}

	public bool CheckSwitchHitState(EHitAnim hitAnim, bool isLocal = false)
	{
		switch (hitAnim)
		{
		case EHitAnim.被破弱:
			return CheckSwitchState(ECharacterFightState.BeBrokeWeakness, 0, isLocal);
		case EHitAnim.被弹反:
			return CheckSwitchState(ECharacterFightState.CounterattackBeHit, 0, isLocal);
		default:
			if (isLocal && UnifiedComp.PositionState == ECharPositionState.Air)
			{
				return CheckSwitchState(ECharacterFightState.BeHit, 2, isLocal);
			}
			switch (hitAnim)
			{
			case EHitAnim.击飞:
			case EHitAnim.击倒:
				return CheckSwitchState(ECharacterFightState.BeHit, 2, isLocal);
			case EHitAnim.压制:
				return CheckSwitchState(ECharacterFightState.BeHit, 1, isLocal);
			default:
				return CheckSwitchState(ECharacterFightState.BeHit, 0, isLocal);
			}
		}
	}

	public int SwitchHitState(EHitAnim hitAnim, bool isLocal = false)
	{
		switch (hitAnim)
		{
		case EHitAnim.被破弱:
			return SwitchState(ECharacterFightState.BeBrokeWeakness, 0, isLocal);
		case EHitAnim.被弹反:
			return SwitchState(ECharacterFightState.CounterattackBeHit, 0, isLocal);
		default:
			if (isLocal && UnifiedComp.PositionState == ECharPositionState.Air)
			{
				return SwitchState(ECharacterFightState.BeHit, 2, isLocal);
			}
			switch (hitAnim)
			{
			case EHitAnim.击飞:
			case EHitAnim.击倒:
				return SwitchState(ECharacterFightState.BeHit, 2, isLocal);
			case EHitAnim.压制:
				return SwitchState(ECharacterFightState.BeHit, 1, isLocal);
			default:
				return SwitchState(ECharacterFightState.BeHit, 0, isLocal);
			}
		}
	}

	public bool CheckSwitchState(ECharacterFightState state, int subStatePriority, bool isLocal = false)
	{
		if (isLocal)
		{
			return CheckSwitchStateInternal(CurrentState, SubStatePriority, state, subStatePriority);
		}
		if (WaitConfirm)
		{
			return !CheckSwitchStateInternal(state, subStatePriority, CurrentState, SubStatePriority);
		}
		return true;
	}

	private bool CheckSwitchStateInternal(ECharacterFightState curState, int curSubState, ECharacterFightState newState, int newSubState)
	{
		if (newState == curState)
		{
			if (newSubState == curSubState && ((uint)(newState - 1) <= 1u || newState == ECharacterFightState.BeBrokeWeakness || newState == ECharacterFightState.SuperSkill))
			{
				return true;
			}
			if (newSubState > curSubState)
			{
				return true;
			}
			return false;
		}
		if (newState > curState)
		{
			return true;
		}
		return false;
	}

	public int TrySwitchState(ECharacterFightState state, int subStatePriority, bool isLocal = false)
	{
		if (CheckSwitchState(state, subStatePriority, isLocal))
		{
			SwitchState(state, subStatePriority, isLocal);
			return CurrentHandle;
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, $"切换{(isLocal ? "本地" : "远端")}主状态失败，{TargetStateToString((int)state, subStatePriority)}，{CurrentStateToString()}", default(ReadOnlySpan<(string, object)>));
		return 0;
	}

	private int SwitchState(ECharacterFightState state, int subStatePriority, bool isLocal = false)
	{
		CurrentState = state;
		SubStatePriority = subStatePriority;
		IsLocal = isLocal;
		WaitConfirm = isLocal;
		CurrentHandle = ++IncId;
		CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, "切换" + (isLocal ? "本地" : "远端") + "主状态成功，" + CurrentStateToString(), default(ReadOnlySpan<(string, object)>));
		return CurrentHandle;
	}

	public void ConfirmState(int handle)
	{
		if (CurrentHandle == handle)
		{
			WaitConfirm = false;
			return;
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, $"确认状态失败[handle:{handle}]，当前[handle:{CurrentHandle}]", default(ReadOnlySpan<(string, object)>));
	}

	public void ResetState()
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, $"重置主状态[handle:{CurrentHandle}]", default(ReadOnlySpan<(string, object)>));
		CurrentState = ECharacterFightState.Default;
		SubStatePriority = 0;
		IsLocal = false;
		WaitConfirm = false;
		CurrentHandle = 0;
	}

	public void ExitState(int handle)
	{
		if (CurrentHandle == handle)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, "退出主状态，" + CurrentStateToString(), default(ReadOnlySpan<(string, object)>));
			CurrentState = ECharacterFightState.Default;
			SubStatePriority = 0;
			IsLocal = false;
			WaitConfirm = false;
			CurrentHandle = 0;
		}
		else
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.FightState, ((EntityComponent)this).Entity, $"退出主状态失败，[handle:{handle}]，{CurrentStateToString()}", default(ReadOnlySpan<(string, object)>));
		}
	}

	public int GetFightState()
	{
		if (CurrentHandle == 0)
		{
			return 0;
		}
		return ((int)CurrentState << 8) | SubStatePriority;
	}

	private string CurrentStateToString()
	{
		return $"[当前状态({CurrentHandle}):{FightStateToString((int)CurrentState, SubStatePriority)}]";
	}

	private string TargetStateToString(int state, int subState)
	{
		return "[目标状态：" + FightStateToString(state, subState) + "]";
	}

	private string FightStateToString(int state, int subState)
	{
		string result = "";
		switch (state)
		{
		case 1:
			result = $"普通技能({state}|{subState})";
			break;
		case 2:
			result = $"普通受击({state}|{subState})";
			break;
		case 3:
			result = $"覆盖受击技能({state}|{subState})";
			break;
		case 4:
			result = $"被弹反受击({state}|{subState})";
			break;
		case 5:
			result = $"覆盖被弹反技能({state}|{subState})";
			break;
		case 6:
			result = $"被破弱({state}|{subState})";
			break;
		case 7:
			result = $"覆盖被破弱技能({state}|{subState})";
			break;
		case 8:
			result = $"抓取({state}|{subState})";
			break;
		case 9:
			result = $"特殊技能({state}|{subState})";
			break;
		case 10:
			result = $"状态机主状态({state}|{subState})";
			break;
		}
		return result;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterFightStateComponent characterFightStateComponent = (CharacterFightStateComponent)(object)componentTemplate;
		IncId = characterFightStateComponent.IncId;
		if (characterFightStateComponent.UnifiedComp == null)
		{
			UnifiedComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedComp), "UnifiedComp"))
		{
			return false;
		}
		CurrentState = characterFightStateComponent.CurrentState;
		SubStatePriority = characterFightStateComponent.SubStatePriority;
		IsLocal = characterFightStateComponent.IsLocal;
		WaitConfirm = characterFightStateComponent.WaitConfirm;
		CurrentHandle = characterFightStateComponent.CurrentHandle;
		return true;
	}
}
