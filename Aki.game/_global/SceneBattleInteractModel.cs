using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Module;

[Model(0)]
public class SceneBattleInteractModel : ModelBase
{
	private int GenId;

	private bool OpenInternal;

	private int DebugInternal;

	public readonly Dictionary<int, SceneBattleInteractEffect> EffectMap = new Dictionary<int, SceneBattleInteractEffect>();

	public BP_SceneBattleInteract_C? DefaultWeaponInteractConfig;

	public readonly Dictionary<int, BP_SceneBattleInteract_C?> WeaponInteractConfigMap = new Dictionary<int, BP_SceneBattleInteract_C>();

	public bool IgnoreCommonWeapon;

	private static SceneBattleInteractModel? _Instance;

	public bool Open
	{
		get
		{
			return OpenInternal;
		}
		set
		{
			if (OpenInternal != value)
			{
				OpenInternal = value;
				if (!OpenInternal)
				{
					ClearAllEffect();
				}
			}
		}
	}

	public int Debug
	{
		get
		{
			return DebugInternal;
		}
		set
		{
			if (DebugInternal == value)
			{
				return;
			}
			DebugInternal = value;
			foreach (SceneBattleInteractEffect value2 in EffectMap.Values)
			{
				value2.SetDebug(DebugInternal);
			}
		}
	}

	public static SceneBattleInteractModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		ClearAllEffect();
		ClearAllConfig();
		SceneBattleInteractPool.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAllEffect();
		ClearAllConfig();
		SceneBattleInteractPool.Clear();
		return true;
	}

	public SceneBattleInteractEffect? CreateSceneBattleInteract(BP_SceneBattleInteract_C dataAsset, float radius = 0f, float halfHeight = 0f)
	{
		if (!Open)
		{
			return null;
		}
		SceneBattleInteractEffect sceneBattleInteractEffect = new SceneBattleInteractEffect();
		GenId++;
		sceneBattleInteractEffect.Id = GenId;
		sceneBattleInteractEffect.Init(dataAsset, radius, halfHeight);
		EffectMap[sceneBattleInteractEffect.Id] = sceneBattleInteractEffect;
		return sceneBattleInteractEffect;
	}

	public void DestroySceneBattleInteract(int handleId)
	{
		if (EffectMap.TryGetValue(handleId, out SceneBattleInteractEffect value))
		{
			value.Destroy();
			EffectMap.Remove(handleId);
		}
	}

	public bool SetSceneBattleInteractEnable(int handleId, bool enable, float limitTime = 0f)
	{
		if (!EffectMap.TryGetValue(handleId, out SceneBattleInteractEffect value))
		{
			return false;
		}
		value.SetEnable(enable, limitTime);
		return true;
	}

	public SceneBattleInteractEffect? GetSceneBattleInteract(int handleId)
	{
		if (EffectMap.TryGetValue(handleId, out SceneBattleInteractEffect value))
		{
			return value;
		}
		return null;
	}

	public BP_SceneBattleInteract_C? GetDefaultWeaponInteractConfig()
	{
		if (!Open)
		{
			return null;
		}
		if (DefaultWeaponInteractConfig == null)
		{
			DefaultWeaponInteractConfig = ResourceSystem.Instance.Load<BP_SceneBattleInteract_C>("/Game/Aki/Data/Fight/DA_WeaponSceneInteract.DA_WeaponSceneInteract", "js_undefined");
		}
		return DefaultWeaponInteractConfig;
	}

	public BP_SceneBattleInteract_C? GetWeaponInteractConfig(int weaponType)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!Open)
		{
			return null;
		}
		if (weaponType <= 0)
		{
			return null;
		}
		if (WeaponInteractConfigMap.TryGetValue(weaponType, out BP_SceneBattleInteract_C value) && value != null)
		{
			return value;
		}
		Nullable config = ConfigWeaponSceneInteractById.GetConfig(weaponType, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			WeaponSceneInteract valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		string text = (string)obj;
		if (text == null)
		{
			return null;
		}
		BP_SceneBattleInteract_C bP_SceneBattleInteract_C = ResourceSystem.Instance.Load<BP_SceneBattleInteract_C>(text, "js_undefined");
		WeaponInteractConfigMap[weaponType] = bP_SceneBattleInteract_C;
		return bP_SceneBattleInteract_C;
	}

	private void ClearAllEffect()
	{
		foreach (SceneBattleInteractEffect value in EffectMap.Values)
		{
			value.Destroy();
		}
		EffectMap.Clear();
	}

	private void ClearAllConfig()
	{
		DefaultWeaponInteractConfig = null;
		WeaponInteractConfigMap.Clear();
	}

	public void RefreshIgnoreCommonWeapon(bool needIgnore)
	{
		if (needIgnore)
		{
			IgnoreCommonWeapon = true;
			return;
		}
		foreach (SceneBattleInteractEffect value in EffectMap.Values)
		{
			if (value.GetIgnoreCommonWeapon())
			{
				IgnoreCommonWeapon = true;
				return;
			}
		}
		IgnoreCommonWeapon = false;
	}

	public static SceneBattleInteractModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SceneBattleInteractModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneBattleInteractModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
