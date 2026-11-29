using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class SundryModel : ModelBase
{
	public enum ELogVerbosity
	{
		NoLogging,
		Fatal,
		Error,
		Warning,
		Display,
		Log,
		Verbose,
		VeryVerbose
	}

	public enum EBlockTpDungeonReason
	{
		GmAutoRun,
		EditorStartConfig,
		ForceBlock
	}

	public int AccountGmId;

	public bool SceneCheckOn;

	public bool RoleMoveDebugLogOn;

	public bool RoleFallingDebugLogOn;

	public string GuideTriggerName = "";

	public bool GmBlueprintGmIsOpen;

	public bool GmBlueprintGmWinDebugIsOpen;

	public bool CurrentGmRunState;

	public string RunningGmName = "";

	public bool CanOpenGmView;

	public bool IsBlockTips;

	private readonly HashSet<EBlockTpDungeonReason> BlockTpDungeonSet = new HashSet<EBlockTpDungeonReason>();

	public Dictionary<string, int> ModuleDebugLevelMap = new Dictionary<string, int>();

	public Dictionary<int, TipsActorData>? TipsActorDataMap;

	public Dictionary<int, TipsSplineActorData>? TipsSplineActorDataMap;

	private static SundryModel? _Instance;

	public static SundryModel Instance => _Instance;

	public void SetBlockTpDungeon(bool bBlock, EBlockTpDungeonReason reason)
	{
		if (bBlock)
		{
			BlockTpDungeonSet.Add(reason);
		}
		else
		{
			BlockTpDungeonSet.Remove(reason);
		}
	}

	public void ForceSetBlockTpDungeon(bool bBlock)
	{
		if (bBlock)
		{
			BlockTpDungeonSet.Add(EBlockTpDungeonReason.ForceBlock);
		}
		else
		{
			BlockTpDungeonSet.Clear();
		}
	}

	public bool IsBlockTpDungeon()
	{
		return BlockTpDungeonSet.Count > 0;
	}

	public bool HasBlockTpDungeonReason(EBlockTpDungeonReason reason)
	{
		return BlockTpDungeonSet.Contains(reason);
	}

	public void ChangeModuleDebugLevel(string key, int level)
	{
		if (level > 0)
		{
			ModuleDebugLevelMap[key] = level;
		}
		else
		{
			ModuleDebugLevelMap.Remove(key);
		}
		EventSystem.Instance.Emit(EEventName.OnChangeModuleDebugLevel, key, level);
	}

	public int GetModuleDebugLevel(string key)
	{
		if (!ModuleDebugLevelMap.TryGetValue(key, out var value))
		{
			return 0;
		}
		return value;
	}

	protected override bool OnInit()
	{
		return true;
	}

	public static SundryModel GetOrCreateInstance()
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
		_Instance = new SundryModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SundryModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
