using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.StreamingTrigger;

[Controller(0)]
public class SceneItemStreamingTriggerController : ControllerBase
{
	private const int ARBITRATE_INTERVAL = 100;

	private static SceneItemStreamingTriggerController? _Instance;

	public static SceneItemStreamingTriggerController Instance => _Instance;

	public void Register(SceneItemStreamingTriggerComponent trigger)
	{
		SceneItemStreamingTriggerModel instance;
		SceneItemStreamingTriggerModel sceneItemStreamingTriggerModel = (instance = SceneItemStreamingTriggerModel.Instance);
		if (instance.Triggers == null)
		{
			instance.Triggers = new HashSet<SceneItemStreamingTriggerComponent>();
		}
		if (sceneItemStreamingTriggerModel.Triggers.Add(trigger))
		{
			RefreshTimer();
			OnRefresh();
		}
	}

	public void Unregister(SceneItemStreamingTriggerComponent trigger)
	{
		SceneItemStreamingTriggerModel instance = SceneItemStreamingTriggerModel.Instance;
		if (instance.Triggers != null && instance.Triggers.Remove(trigger))
		{
			OnRefresh();
			RefreshTimer();
		}
	}

	private void RefreshTimer()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		SceneItemStreamingTriggerModel instance = SceneItemStreamingTriggerModel.Instance;
		bool flag = (instance.Triggers?.Count ?? 0) > 1;
		if (flag == (instance.TimerHandle != null))
		{
			return;
		}
		if (flag)
		{
			instance.TimerHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				OnRefresh();
			}), 100f, 1f, (Stat)null, "SceneItemStreamingTriggerArbitrate", true);
		}
		else
		{
			instance.TimerHandle.Remove();
			instance.TimerHandle = null;
		}
	}

	private void OnRefresh()
	{
		HashSet<SceneItemStreamingTriggerComponent> triggers = SceneItemStreamingTriggerModel.Instance.Triggers;
		if (triggers == null || triggers.Count == 0)
		{
			return;
		}
		if (triggers.Count == 1)
		{
			foreach (SceneItemStreamingTriggerComponent item in triggers)
			{
				item.NotifyApplyStreamingSource(isApply: true);
			}
			return;
		}
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		SceneItemStreamingTriggerComponent sceneItemStreamingTriggerComponent = null;
		double num = double.MaxValue;
		foreach (SceneItemStreamingTriggerComponent item2 in triggers)
		{
			Vector worldLocation = item2.GetWorldLocation();
			if (worldLocation != null)
			{
				double num2 = Vector.DistSquared(worldLocation, val);
				if (num2 < num)
				{
					num = num2;
					sceneItemStreamingTriggerComponent = item2;
				}
			}
		}
		foreach (SceneItemStreamingTriggerComponent item3 in triggers)
		{
			if (item3 != sceneItemStreamingTriggerComponent)
			{
				item3.NotifyApplyStreamingSource(isApply: false);
			}
		}
		sceneItemStreamingTriggerComponent?.NotifyApplyStreamingSource(isApply: true);
	}

	public static SceneItemStreamingTriggerController GetOrCreateInstance()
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
		_Instance = new SceneItemStreamingTriggerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemStreamingTriggerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
