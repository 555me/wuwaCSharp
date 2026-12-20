using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;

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
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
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
			component.StopSoundEffects();
		}
		Components.Clear();
		MechaAudioModel.Instance.ClearWorld();
		ElapsedTime = 0f;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (oldEntity != null)
		{
			WorldEntity? entity = oldEntity.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<MechaAudioComponent>()?.StopSoundEffects();
			}
		}
		WorldEntity? entity2 = newEntity.Entity;
		if (entity2 != null)
		{
			((Entity)entity2).GetComponent<MechaAudioComponent>()?.RefreshSoundEffects();
		}
	}

	private void OnTeleportStart(bool isTeleport)
	{
		foreach (MechaAudioComponent component in Components)
		{
			component.StopSoundEffects();
		}
	}

	private void OnTeleportComplete(TeleportContext? context)
	{
		if (Global.BaseCharacter != null)
		{
			EntitySystem.Instance.GetComponent<MechaAudioComponent>(Global.BaseCharacter.EntityId)?.RefreshSoundEffects();
		}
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
