using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.World.Controller;

[Controller(0)]
public class SneakController : ControllerBase
{
	private bool InSneakGameplay;

	private bool SneakState;

	private static SneakController? _Instance;

	public bool IsSneaking => InSneakGameplay;

	public static SneakController Instance => _Instance;

	public void StartSneaking()
	{
		InSneakGameplay = true;
		AddOrRemoveSneakBuff(isAdd: true);
		AddSneakEvent();
		EventSystem.Instance.Emit(EEventName.SneakStart);
	}

	public void EndSneaking()
	{
		InSneakGameplay = false;
		AddOrRemoveSneakBuff(isAdd: false);
		RemoveSneakEvent();
		EventSystem.Instance.Emit(EEventName.SneakEnd);
	}

	private void AddSneakEvent()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
	}

	private void RemoveSneakEvent()
	{
		if (EventSystem.Instance.Has<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged))
		{
			EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		}
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		AddOrRemoveSneakBuff(!isInBattleState);
		if (isInBattleState != SneakState)
		{
			SneakState = isInBattleState;
			EventSystem.Instance.Emit(EEventName.OnSneakFoundChange, SneakState, 0L);
		}
	}

	private void AddOrRemoveSneakBuff(bool isAdd)
	{
		CharacterBuffComponent component = Global.BaseCharacter.GetEntityNoBlueprint().GetComponent<CharacterBuffComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			if (isAdd)
			{
				component.AddBuff(70000049L, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					Reason = "SneakController"
				});
			}
			else
			{
				component.RemoveBuff(70000049L, -1, "SneakController");
			}
		}
	}

	public static SneakController GetOrCreateInstance()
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
		_Instance = new SneakController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SneakController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
