using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;

[Controller(0)]
public class UiModelEffectController : ControllerBase
{
	private readonly HashSet<int> EnabledAdditionTimeScaleModelIdSet = new HashSet<int>();

	private static UiModelEffectController? _Instance;

	public static UiModelEffectController Instance => _Instance;

	public void SetEffectAdditionTimeScaleEnable(bool bEnable, int modelId)
	{
		if (bEnable)
		{
			EnabledAdditionTimeScaleModelIdSet.Add(modelId);
		}
		else
		{
			EnabledAdditionTimeScaleModelIdSet.Remove(modelId);
		}
		bool enable = EnabledAdditionTimeScaleModelIdSet.Count > 0;
		EffectSystem.Instance.SetAdditionTimeScaleEnable(ETimeScaleSourceType.UiModel, enable);
	}

	public static UiModelEffectController GetOrCreateInstance()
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
		_Instance = new UiModelEffectController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiModelEffectController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
