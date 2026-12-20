using System;
using System.Collections.Generic;

public class CodeAbilityConfig : Singleton
{
	private readonly Dictionary<string, Func<CharacterSpecialSkillComponent, string, CodeAbilityBase>> codeAbilityConstructors = new Dictionary<string, Func<CharacterSpecialSkillComponent, string, CodeAbilityBase>>
	{
		["TargetSelection"] = (CharacterSpecialSkillComponent specialSkillComponent, string abilityName) => new CodeAbilityTargetSelection(specialSkillComponent, abilityName),
		["RecordPlayerPos"] = (CharacterSpecialSkillComponent specialSkillComponent, string abilityName) => new CodeAbilityRecordPlayerPos(specialSkillComponent, abilityName),
		["MechaScreenShapeTargetSelection"] = (CharacterSpecialSkillComponent specialSkillComponent, string abilityName) => new MechaScreenShapeTargetSelection(specialSkillComponent, abilityName),
		["BattleDynamicUi"] = (CharacterSpecialSkillComponent specialSkillComponent, string abilityName) => new CodeAbilityBattleDynamicUi(specialSkillComponent, abilityName),
		["TrailChainEmerge"] = (CharacterSpecialSkillComponent specialSkillComponent, string abilityName) => new CodeAbilityTrailChainEmerge(specialSkillComponent, abilityName)
	};

	private static CodeAbilityConfig? _instance;

	public static CodeAbilityConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CodeAbilityConfig();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public Func<CharacterSpecialSkillComponent, string, CodeAbilityBase>? GetCodeAbilityConstructor(string abilityName)
	{
		string key = abilityName.Split('.', 2)[0];
		return codeAbilityConstructors.GetValueOrDefault(key);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CodeAbilityConfig? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CodeAbilityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
