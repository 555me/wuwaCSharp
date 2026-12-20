using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public abstract class CodeAbilityBase
{
	private const int INVALID_SOURCE_SKILL_ID = -1;

	public readonly string AbilityName;

	private ECodeAbilityState State;

	private bool SkillEndBound;

	private BaseSkillComponent? SkillCompCache;

	protected readonly CharacterSpecialSkillComponent SpecialSkillComponent;

	public int SourceSkillId { get; private set; } = -1;

	protected bool ShouldEndWithSourceSkill => SourceSkillId >= 0;

	protected bool bEndWithSourceSkill => ShouldEndWithSourceSkill;

	public bool IsActive => State == ECodeAbilityState.Active;

	public bool IsEnded
	{
		get
		{
			if (State != ECodeAbilityState.Ending)
			{
				return State == ECodeAbilityState.Ended;
			}
			return true;
		}
	}

	public bool IsDisabled => State == ECodeAbilityState.Disabled;

	public CodeAbilityBase(CharacterSpecialSkillComponent specialSkillComponent, string abilityName)
	{
		SpecialSkillComponent = specialSkillComponent;
		AbilityName = abilityName;
	}

	public void SetSourceSkill(int sourceSkillId)
	{
		if (State != ECodeAbilityState.Created)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AbilityName", AbilityName);
			buffer[1] = ("State", State.ToString());
			instance.Info((ELogModule)35, (ELogAuthor)18, "[CodeAbility]SetSourceSkill 只能在 Created 状态调用", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SourceSkillId = sourceSkillId;
		}
	}

	public bool Init(FKuroCodeFunctionPayload payload)
	{
		if (State != ECodeAbilityState.Created)
		{
			return false;
		}
		if (!OnInit(payload))
		{
			return false;
		}
		State = ECodeAbilityState.Initialized;
		return true;
	}

	public bool Begin()
	{
		if (State != ECodeAbilityState.Initialized)
		{
			return false;
		}
		State = ECodeAbilityState.Starting;
		if (!BindSourceSkillEndIfNeeded())
		{
			End("BindSourceSkillFailed");
			return false;
		}
		if (!OnBegin())
		{
			End("BeginFailed");
			return false;
		}
		if (State != ECodeAbilityState.Starting)
		{
			return false;
		}
		State = ECodeAbilityState.Active;
		return true;
	}

	public void Tick(float delta)
	{
		if (State == ECodeAbilityState.Active)
		{
			if (ShouldEndWithSourceSkill && !CheckSourceSkillAlive())
			{
				End("SourceSkillInactive");
			}
			else
			{
				OnTick(delta);
			}
		}
	}

	public void End(string reason)
	{
		if (State == ECodeAbilityState.Ending || State == ECodeAbilityState.Ended)
		{
			return;
		}
		State = ECodeAbilityState.Ending;
		SpecialSkillComponent.UnregisterCodeAbility(this);
		try
		{
			UnbindSourceSkillEnd();
			OnEnd(reason);
		}
		finally
		{
			State = ECodeAbilityState.Ended;
		}
	}

	public void Enable()
	{
		if (State != ECodeAbilityState.Active && State == ECodeAbilityState.Disabled)
		{
			State = ECodeAbilityState.Active;
			OnEnable();
		}
	}

	public void Disable(string reason)
	{
		if (State != ECodeAbilityState.Disabled && State == ECodeAbilityState.Active)
		{
			State = ECodeAbilityState.Disabled;
			OnDisable(reason);
		}
	}

	protected abstract bool OnInit(FKuroCodeFunctionPayload payload);

	protected abstract bool OnBegin();

	protected virtual void OnTick(float delta)
	{
	}

	protected abstract void OnEnd(string reason);

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable(string reason)
	{
	}

	private bool BindSourceSkillEndIfNeeded()
	{
		if (!ShouldEndWithSourceSkill)
		{
			return true;
		}
		Skill? skill = GetSkillComp()?.GetSkill(SourceSkillId);
		if (skill == null || !skill.Active)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AbilityName", AbilityName);
			buffer[1] = ("SourceSkillId", SourceSkillId);
			instance.Warn((ELogModule)35, (ELogAuthor)18, "[CodeAbility]来源技能不存在或未激活", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		EventSystem.Instance.AddWithTarget<int, int>(GetOwnerEntity(), EEventName.OnSkillEnd, OnSourceSkillEnd);
		SkillEndBound = true;
		return true;
	}

	private bool CheckSourceSkillAlive()
	{
		return (GetSkillComp()?.GetSkill(SourceSkillId))?.Active ?? false;
	}

	private void UnbindSourceSkillEnd()
	{
		if (SkillEndBound)
		{
			if (EventSystem.Instance.HasWithTarget<int, int>(GetOwnerEntity(), EEventName.OnSkillEnd, OnSourceSkillEnd))
			{
				EventSystem.Instance.RemoveWithTarget<int, int>(GetOwnerEntity(), EEventName.OnSkillEnd, OnSourceSkillEnd);
			}
			SkillEndBound = false;
		}
	}

	private void OnSourceSkillEnd(int entityId, int skillId)
	{
		if (entityId == ((ObjectBase)GetOwnerEntity()).Id && skillId == SourceSkillId)
		{
			End("SourceSkillEnd");
		}
	}

	public Entity GetOwnerEntity()
	{
		return ((EntityComponent)SpecialSkillComponent).Entity;
	}

	protected BaseSkillComponent? GetSkillComp()
	{
		if (SkillCompCache == null)
		{
			SkillCompCache = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseSkillComponent>();
		}
		return SkillCompCache;
	}
}
