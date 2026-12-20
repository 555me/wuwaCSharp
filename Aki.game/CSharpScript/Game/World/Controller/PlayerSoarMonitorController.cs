using System;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

[Controller(-1)]
[TickController(0)]
public class PlayerSoarMonitorController : ControllerBase
{
	public const int SLOW_STREAMING_HEIGHT_THRESHOULD = 1500;

	private const string SLOW_STREAMING_HEIGHT_THRESHOULD_CVAR = "wp.Runtime.SoraGridBlackListHeight";

	public const bool ENABLE_SLOW_STREAMING_ENTITY_FILTER = true;

	private bool IsPlayerSoarInternal;

	private bool EnableSlowStreamingInternal;

	private EntityToLoadFilter PlayerSoarMonitorFilter;

	public float HeightThreshould;

	private static PlayerSoarMonitorController? _Instance;

	public bool IsPlayerSoar
	{
		get
		{
			return IsPlayerSoarInternal;
		}
		set
		{
			if (IsPlayerSoarInternal != value)
			{
				IsPlayerSoarInternal = value;
				EventSystem.Instance.Emit(EEventName.PlayerSoarChanged, value);
			}
		}
	}

	public bool EnableSlowStreaming => EnableSlowStreamingInternal;

	public static PlayerSoarMonitorController Instance => _Instance;

	protected override bool OnInit()
	{
		PlayerSoarMonitorFilter = EntityToLoadFilter.Create<PlayerSoarMonitorFilter>();
		((ControllerBase)this).InitTickOptimize(60, -1);
		InitConsoleVariables();
		return ((ControllerBase)this).OnInit();
	}

	private void InitConsoleVariables()
	{
		HeightThreshould = UKismetSystemLibrary.GetConsoleVariableIntValue("wp.Runtime.SoraGridBlackListHeight");
		if (HeightThreshould <= 0f)
		{
			HeightThreshould = 1500f;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		CheckPlayerMoveState();
		CheckEnableSlowStreaming();
	}

	protected override bool OnClear()
	{
		PlayerSoarMonitorFilter.Cleanup();
		return ((ControllerBase)this).OnClear();
	}

	private void CheckPlayerMoveState()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			IsPlayerSoar = false;
			return;
		}
		CharacterUnifiedStateComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterUnifiedStateComponent>();
		if (component == null)
		{
			IsPlayerSoar = false;
		}
		else
		{
			IsPlayerSoar = component.MoveState == ECharMoveState.Soar;
		}
	}

	private void CheckEnableSlowStreaming()
	{
		bool flag = IsPlayerSoar && CheckHeight();
		if (EnableSlowStreamingInternal != flag)
		{
			EnableSlowStreamingInternal = flag;
			EventSystem.Instance.Emit(EEventName.SlowStreamingBySoar, EnableSlowStreamingInternal);
		}
	}

	private bool CheckHeight()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return false;
		}
		CharacterMoveComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterMoveComponent>();
		if (component != null)
		{
			return component.GetHeightAboveGround(HeightThreshould + 1f) > HeightThreshould;
		}
		return false;
	}

	public static PlayerSoarMonitorController GetOrCreateInstance()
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
		_Instance = new PlayerSoarMonitorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlayerSoarMonitorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
