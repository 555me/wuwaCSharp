using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class LevelFuncFlagModel : ModelBase
{
	private readonly Dictionary<ELevelFuncFlagId, bool> FuncFlags = new Dictionary<ELevelFuncFlagId, bool>();

	private static LevelFuncFlagModel? _Instance;

	public static LevelFuncFlagModel Instance => _Instance;

	protected override bool OnInit()
	{
		if (LevelFuncFlagDefine.levelFuncFlagDefaultVal != null)
		{
			foreach (KeyValuePair<ELevelFuncFlagId, bool> item in LevelFuncFlagDefine.levelFuncFlagDefaultVal)
			{
				FuncFlags.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<ELevelFuncFlagId, bool> funcFlag in FuncFlags)
		{
			EventSystem.Instance.Emit(EEventName.OnLevelFuncFlagSet, funcFlag.Key, funcFlag.Value);
		}
		return true;
	}

	protected override bool OnClear()
	{
		FuncFlags.Clear();
		return true;
	}

	public bool GetFuncFlagEnable(ELevelFuncFlagId funcFlagId)
	{
		if (FuncFlags.TryGetValue(funcFlagId, out var value))
		{
			return value;
		}
		return false;
	}

	public bool GetFuncFlagDefault(ELevelFuncFlagId funcFlagId)
	{
		if (LevelFuncFlagDefine.levelFuncFlagDefaultVal != null && LevelFuncFlagDefine.levelFuncFlagDefaultVal.TryGetValue(funcFlagId, out var value))
		{
			return value;
		}
		return false;
	}

	public void SetFuncFlagEnable(ELevelFuncFlagId funcFlagId, bool enable)
	{
		if (!FuncFlags.TryGetValue(funcFlagId, out var value) || value != enable)
		{
			FuncFlags[funcFlagId] = enable;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("funcFlagId", funcFlagId);
			buffer[1] = ("enable", enable);
			instance.Info((ELogModule)48, (ELogAuthor)40, "关卡功能标记更新", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnLevelFuncFlagChanged, funcFlagId, enable);
		}
	}

	public void ResetFuncFlagToDefault(ELevelFuncFlagId funcFlagId)
	{
		bool funcFlagDefault = GetFuncFlagDefault(funcFlagId);
		SetFuncFlagEnable(funcFlagId, funcFlagDefault);
	}

	public static LevelFuncFlagModel GetOrCreateInstance()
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
		_Instance = new LevelFuncFlagModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelFuncFlagModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
