using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.StreamingTrigger;

[Model(0)]
public class SceneItemStreamingTriggerModel : ModelBase
{
	public HashSet<SceneItemStreamingTriggerComponent>? Triggers;

	public TimerHandle? TimerHandle;

	private static SceneItemStreamingTriggerModel? _Instance;

	public static SceneItemStreamingTriggerModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		TimerHandle = null;
		Triggers?.Clear();
		Triggers = null;
		return true;
	}

	public static SceneItemStreamingTriggerModel GetOrCreateInstance()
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
		_Instance = new SceneItemStreamingTriggerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemStreamingTriggerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
