using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public abstract class SpecialSkillBase
{
	protected readonly CharacterSpecialSkillComponent SpecialSkillComponent;

	private readonly Dictionary<string, CodeFunctionBase> CodeFunctions = new Dictionary<string, CodeFunctionBase>();

	private readonly Dictionary<int, CodeSkillBase> CodeSkills = new Dictionary<int, CodeSkillBase>();

	private readonly Dictionary<string, CodeAnimNotifyBase> CodeAnimNotifies = new Dictionary<string, CodeAnimNotifyBase>();

	private readonly Dictionary<int, CodeSkillBase> ActiveCodeSkills = new Dictionary<int, CodeSkillBase>();

	private BaseSkillComponent? SkillCompCache;

	protected SpecialSkillBase(CharacterSpecialSkillComponent specialSkillComponent)
	{
		SpecialSkillComponent = specialSkillComponent;
	}

	public static T Spawn<T>(CharacterSpecialSkillComponent specialSkillComponent) where T : SpecialSkillBase
	{
		return (T)Activator.CreateInstance(typeof(T), specialSkillComponent);
	}

	public virtual void OnStart()
	{
	}

	public virtual void OnActivate()
	{
	}

	public virtual void OnEnd()
	{
	}

	public void Tick(float delta)
	{
		TickCodeSkill(delta);
		OnTick(delta);
	}

	protected void TickCodeSkill(float delta)
	{
		if (ActiveCodeSkills.Count == 0)
		{
			return;
		}
		KeyValuePair<int, CodeSkillBase>[] array = new KeyValuePair<int, CodeSkillBase>[ActiveCodeSkills.Count];
		((ICollection<KeyValuePair<int, CodeSkillBase>>)ActiveCodeSkills).CopyTo(array, 0);
		KeyValuePair<int, CodeSkillBase>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			var (skillId, codeSkillBase2) = array2[i];
			Skill skill = GetSkillComp().GetSkill(skillId);
			if (skill != null)
			{
				codeSkillBase2.OnTick(delta, skill);
			}
		}
	}

	public virtual void OnTick(float delta)
	{
	}

	public virtual void OnEnable()
	{
	}

	public virtual void OnDisable()
	{
	}

	protected void RegisterCodeFunction(string functionName, CodeFunctionBase codeFunction)
	{
		if (string.IsNullOrEmpty(functionName))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, GetOwnerEntity(), "CodeFunction注册名为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (CodeFunctions.ContainsKey(functionName))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, GetOwnerEntity(), "CodeFunction重复注册", ("functionName", (object)functionName));
		}
		else
		{
			CodeFunctions[functionName] = codeFunction;
		}
	}

	public FKuroCodeFunctionResult ExecuteCodeFunction(string functionName, FKuroCodeFunctionPayload payload)
	{
		if (string.IsNullOrEmpty(functionName))
		{
			return CodeFunctionBase.CreateCodeFunctionFailureResult("FunctionName不能为空");
		}
		if (!CodeFunctions.TryGetValue(functionName, out CodeFunctionBase value))
		{
			return CodeFunctionBase.CreateCodeFunctionFailureResult("未注册CodeFunction：" + functionName);
		}
		try
		{
			return value.Execute(payload);
		}
		catch (Exception ex)
		{
			CombatLog instance = CombatLog.Instance;
			Entity ownerEntity = GetOwnerEntity();
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionName", functionName);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack(CombatLog.EDebugModule.Skill, ownerEntity, "CodeFunction执行异常", ex, buffer);
			return CodeFunctionBase.CreateCodeFunctionFailureResult("CodeFunction执行异常：" + functionName + "，" + ex.Message);
		}
	}

	protected void RegisterCodeAnimNotify(string eventName, CodeAnimNotifyBase codeAnimNotify)
	{
		if (string.IsNullOrEmpty(eventName))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, GetOwnerEntity(), "CodeAnimNotify注册名为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (CodeAnimNotifies.ContainsKey(eventName))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, GetOwnerEntity(), "CodeAnimNotify重复注册", ("eventName", (object)eventName));
		}
		else
		{
			CodeAnimNotifies[eventName] = codeAnimNotify;
		}
	}

	public void DispatchCodeAnimNotify(string eventName, FKuroCodeFunctionPayload payload)
	{
		InvokeCodeAnimNotify(eventName, "OnNotify", (CodeAnimNotifyBase codeAnimNotify) =>
		{
			codeAnimNotify.OnNotify(payload);
		});
	}

	public void DispatchCodeAnimNotifyBegin(string eventName, float totalDuration, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		InvokeCodeAnimNotify(eventName, "OnNotifyBegin", (CodeAnimNotifyBase codeAnimNotify) =>
		{
			codeAnimNotify.OnNotifyBegin(totalDuration, payload, animation);
		});
	}

	public void DispatchCodeAnimNotifyTick(string eventName, float delta, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		InvokeCodeAnimNotify(eventName, "OnNotifyTick", (CodeAnimNotifyBase codeAnimNotify) =>
		{
			codeAnimNotify.OnNotifyTick(delta, payload, animation);
		});
	}

	public void DispatchCodeAnimNotifyEnd(string eventName, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		InvokeCodeAnimNotify(eventName, "OnNotifyEnd", (CodeAnimNotifyBase codeAnimNotify) =>
		{
			codeAnimNotify.OnNotifyEnd(payload, animation);
		});
	}

	private void InvokeCodeAnimNotify(string eventName, string phase, Action<CodeAnimNotifyBase> invoke)
	{
		if (string.IsNullOrEmpty(eventName))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, GetOwnerEntity(), "CodeAnimNotify事件名为空", ("phase", (object)phase));
			return;
		}
		if (!CodeAnimNotifies.TryGetValue(eventName, out CodeAnimNotifyBase value))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, GetOwnerEntity(), "未注册CodeAnimNotify", ("eventName", (object)eventName));
			return;
		}
		try
		{
			invoke(value);
		}
		catch (Exception ex)
		{
			CombatLog instance = CombatLog.Instance;
			Entity ownerEntity = GetOwnerEntity();
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("eventName", eventName);
			buffer[1] = ("phase", phase);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack(CombatLog.EDebugModule.Skill, ownerEntity, "CodeAnimNotify执行异常", ex, buffer);
		}
	}

	public Entity GetOwnerEntity()
	{
		return ((EntityComponent)SpecialSkillComponent).Entity;
	}

	public BaseSkillComponent GetSkillComp()
	{
		if (SkillCompCache == null)
		{
			SkillCompCache = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseSkillComponent>();
		}
		return SkillCompCache;
	}

	protected void RegisterCodeSkill(int skillId, CodeSkillBase codeSkill)
	{
		CodeSkills[skillId] = codeSkill;
	}

	public void RegisterCodeSkillsFromSkillTable()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseSkillComponent>();
		if (component == null)
		{
			return;
		}
		foreach (int item in component.GetAllSkillId())
		{
			SSkillInfo skillInfo = component.GetSkillInfo(item);
			if ((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null || skillInfo.SkillMode != TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.Code))
			{
				continue;
			}
			FName codeId = skillInfo.CodeId;
			if (!codeId.IsNone())
			{
				Func<SpecialSkillBase, CodeSkillBase> codeSkillConstructor = CodeSkillDefine.GetCodeSkillConstructor(codeId);
				if (codeSkillConstructor != null)
				{
					RegisterCodeSkill(item, codeSkillConstructor(this));
				}
			}
		}
	}

	public bool OnCodeSkillBegin(Skill skill)
	{
		if (!CodeSkills.TryGetValue(skill.SkillId, out CodeSkillBase value))
		{
			return false;
		}
		ActiveCodeSkills[skill.SkillId] = value;
		value.OnBegin(skill);
		return true;
	}

	public void OnCodeSkillEnd(Skill skill)
	{
		if (ActiveCodeSkills.Remove(skill.SkillId, out CodeSkillBase value))
		{
			value.OnEnd(skill);
		}
	}

	public void OnCodeSkillInterrupt(Skill skill)
	{
		if (ActiveCodeSkills.TryGetValue(skill.SkillId, out CodeSkillBase value))
		{
			value.OnInterrupt(skill);
		}
	}

	public virtual void EndAddMoveByInputDirect()
	{
	}
}
