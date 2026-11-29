using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using CSharpScript.Game.Render;

namespace CSharpScript.Game.Module.WuYinArea;

[Model(0)]
public class WuYinAreaModel : ModelBase
{
	private readonly Dictionary<string, EWuYinSequencePlayState> WuYinLevelSequenceState = new Dictionary<string, EWuYinSequencePlayState>();

	private static WuYinAreaModel? _Instance;

	public static WuYinAreaModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		WuYinLevelSequenceState.Clear();
		return true;
	}

	public EWuYinSequencePlayState? GetWuYinLevelSequenceState(string sequenceName)
	{
		if (!WuYinLevelSequenceState.ContainsKey(sequenceName))
		{
			return null;
		}
		return WuYinLevelSequenceState[sequenceName];
	}

	public void PlayWuYinSequence(string sequenceName, string playState)
	{
		EWuYinQuState state = ((playState == "Play") ? EWuYinQuState.StateFighting1 : EWuYinQuState.StateIdle);
		RenderModuleController.Instance.SetBattleState(sequenceName, state);
	}

	public static WuYinAreaModel GetOrCreateInstance()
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
		_Instance = new WuYinAreaModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WuYinAreaModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
