using System;
using CSharpScript.Game.Common.Event;

public class ReplaceAbnormalCueEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private string SpecialTag = "";

	private long TargetCueId;

	private long NewTargetCueId;

	private bool ReplaceCueEnabled;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			SpecialTag = extraEffectParameters_[0];
		}
		if (extraEffectParameters_ != null && extraEffectParameters_.Length > 1)
		{
			TargetCueId = long.Parse(extraEffectParameters_[1]);
		}
		if (extraEffectParameters_ != null && extraEffectParameters_.Length > 2)
		{
			NewTargetCueId = long.Parse(extraEffectParameters_[2]);
		}
	}

	public override void OnCreated()
	{
		CheckTeamRolesForSpecialTag();
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnRoleJoinTeam);
	}

	public override void OnRemoved(bool bPremature)
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnRoleJoinTeam);
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length == 0 || !(parameters[0] is long))
		{
			return null;
		}
		long num = (long)parameters[0];
		if (!ReplaceCueEnabled)
		{
			return num;
		}
		if (num == TargetCueId)
		{
			return NewTargetCueId;
		}
		return num;
	}

	public static long ApplyEffects(Entity? ownerEntity, long cueId)
	{
		if (ownerEntity == null)
		{
			return cueId;
		}
		BaseBuffComponent component = ownerEntity.GetComponent<BaseBuffComponent>();
		if (component == null)
		{
			return cueId;
		}
		ExtraEffectManager buffEffectManager = component.BuffEffectManager;
		if (buffEffectManager == null)
		{
			return cueId;
		}
		foreach (ReplaceAbnormalCueEffect item in buffEffectManager.FilterById<ReplaceAbnormalCueEffect>(EExtraEffectId.ReplaceAbnormalCue))
		{
			if (item.Execute(cueId) is long num && num != cueId)
			{
				return num;
			}
		}
		return cueId;
	}

	private void CheckTeamRolesForSpecialTag()
	{
		if (string.IsNullOrEmpty(SpecialTag))
		{
			ReplaceCueEnabled = false;
			return;
		}
		bool replaceCueEnabled = SceneTeamModel.Instance.GetTeamEntities().Exists((EntityHandle entityHandle) =>
		{
			WorldEntity? entity = entityHandle.Entity;
			BaseTagComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			int tagIdByName = GameplayTagUtils.GetTagIdByName(SpecialTag);
			return obj?.HasTag(tagIdByName) ?? false;
		});
		ReplaceCueEnabled = replaceCueEnabled;
	}

	private void OnRoleJoinTeam()
	{
		CheckTeamRolesForSpecialTag();
	}

	public override string GetDebugEffectString()
	{
		return $"当队伍中有Tag[{SpecialTag}]的角色时，CueId[{TargetCueId}]替换为CueId[{NewTargetCueId}]，当前状态:{(ReplaceCueEnabled ? "生效" : "未生效")}";
	}
}
