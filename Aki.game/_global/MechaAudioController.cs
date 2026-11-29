using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;

[TickController(0)]
public class MechaAudioController : ControllerBase
{
	private readonly HashSet<MechaAudioComponent> Components = new HashSet<MechaAudioComponent>();

	private float ElapsedTime;

	private static MechaAudioController? _Instance;

	public static MechaAudioController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		OnClearWorld();
		return true;
	}

	protected override void OnTick(float delta)
	{
		ElapsedTime += delta;
		if (ElapsedTime > 20000f)
		{
			ElapsedTime = 0f;
			MechaAudioModel.Instance.CheckTimeOutCooldownRecords();
		}
	}

	public void Register(MechaAudioComponent component)
	{
		Components.Add(component);
	}

	public void Unregister(MechaAudioComponent component)
	{
		Components.Remove(component);
	}

	private void OnClearWorld()
	{
		foreach (MechaAudioComponent component in Components)
		{
			component.EndWorldAudio();
		}
		Components.Clear();
		MechaAudioModel.Instance.ClearWorld();
		ElapsedTime = 0f;
	}

	public static MechaAudioController GetOrCreateInstance()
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
		_Instance = new MechaAudioController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaAudioController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
