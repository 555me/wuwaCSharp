using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;

namespace CSharpScript.Game.Render;

public class EffectManagerBusinessProxy : Singleton
{
	private Stat? DestroyOnBurstStat;

	private HashSet<int>? EffectsDestroyOnBurstSkill;

	private Entity? CurrentCharacter;

	private int CurrentCharacterEntityId;

	private static EffectManagerBusinessProxy? _instance;

	public static EffectManagerBusinessProxy Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EffectManagerBusinessProxy();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void EffectReadyCallBack(int handle, string reason)
	{
		if (EffectSystem.Instance.GetHideOnBurstSkill(handle))
		{
			EffectsDestroyOnBurstSkill.Add(handle);
		}
	}

	private void EffectFinishCallBack(int handle, string reason, bool immediately)
	{
		EffectsDestroyOnBurstSkill.Remove(handle);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		CurrentCharacter = Global.BaseCharacter?.GetEntityNoBlueprint();
		CurrentCharacterEntityId = Global.BaseCharacter?.GetEntityIdNoBlueprint() ?? 0;
	}

	private void OnCharUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		if (CurrentCharacter == null || charId != CurrentCharacterEntityId)
		{
			return;
		}
		CharacterSkillComponent component = CurrentCharacter.GetComponent<CharacterSkillComponent>();
		if (component == null || !component.HasSkillGenre(skillId, ESkillGenre.大招3))
		{
			return;
		}
		foreach (int item in EffectsDestroyOnBurstSkill)
		{
			if (EffectSystem.Instance.IsValid(item))
			{
				Log.Instance.Info((ELogModule)77, (ELogAuthor)26, "Effect Recycled By Burst", new ReadOnlySpan<(string, object)>(("path", (object)EffectSystem.Instance.GetPath(item))));
				EffectSystem.Instance.StopEffectById(item, "[EffectManagerBusinessProxy.OnCharUseSkill]", immediately: true);
			}
		}
	}

	protected override bool OnInit()
	{
		DestroyOnBurstStat = Stat.Create("EffectManagerBusinessProxy_DestroyOnBurst", "", "");
		EffectsDestroyOnBurstSkill = new HashSet<int>();
		EventSystem.Instance.Add<int, string>(EEventName.BeforePlayEffect, EffectReadyCallBack);
		EventSystem.Instance.Add<int, string, bool>(EEventName.FinishEffect, EffectFinishCallBack);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EffectManagerBusinessProxy? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EffectManagerBusinessProxy()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
