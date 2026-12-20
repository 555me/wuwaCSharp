using System;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

[Controller(-1)]
[TickController(0)]
public class PlayerVelocityController : ControllerBase
{
	private const float MAX_DELTA_TIME = 5f;

	private const int HIGH_SPEED_SQUARED = 640000;

	private const string IMPOSTER_UPDATE_BATCH = "r.imp.UpdateBatch";

	private readonly Vector LastPosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector AbsVelocity = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector AvgVelocity = Vector.Create(0.0, 0.0, 0.0);

	private bool IsHighSpeed;

	private int ImposterUpdateBatch = 128;

	private readonly string[] TempStringArray = new string[2] { "", "0" };

	private readonly Stat CalculateVelocityStat = Stat.Create("PlayerVelocityController.CalculateVelocity", "", "");

	private EntityToLoadFilter PlayerVelocityFilter;

	private static PlayerVelocityController? _Instance;

	public static PlayerVelocityController Instance => _Instance;

	protected override bool OnInit()
	{
		PlayerVelocityFilter = EntityToLoadFilter.Create<PlayerVelocityFilter>();
		((ControllerBase)this).InitTickOptimize(5, 10);
		InitConsoleVariables();
		OnAddEvents();
		WaitEntityToLoadTask.GetPlayerVelocityOverride = GetAvgVelocity;
		return ((ControllerBase)this).OnInit();
	}

	private void InitConsoleVariables()
	{
		ImposterUpdateBatch = UKismetSystemLibrary.GetConsoleVariableIntValue("r.imp.UpdateBatch");
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		IsHighSpeed = false;
		UpdateConsoleVariables();
		WaitEntityToLoadTask.GetPlayerVelocityOverride = null;
		PlayerVelocityFilter.Cleanup();
		return ((ControllerBase)this).OnClear();
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportEnd);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportEnd);
	}

	private void OnWorldDone()
	{
		Start();
	}

	private void OnBeforeLoadMap()
	{
		Stop();
	}

	private void OnTeleportStart(bool loading)
	{
		Stop();
	}

	private void OnTeleportEnd(TeleportContext? teleportContext)
	{
		Start();
	}

	private void Start()
	{
		((ControllerBase)this).ResumeTick();
		Reset();
	}

	private void Stop()
	{
		((ControllerBase)this).PauseTick();
	}

	private void Reset()
	{
		LastPosition.DeepCopy(GetPlayerPosition());
		ResetVelocity();
	}

	private void ResetVelocity()
	{
		AvgVelocity.Set(0.0, 0.0, 0.0);
	}

	protected override void OnTick(float delta)
	{
		CalculateVelocity(delta * 0.001f);
	}

	private Vector GetPlayerPosition()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null)
		{
			return LastPosition;
		}
		return characterActorComponent.ActorLocationProxy;
	}

	private void CalculateVelocity(float delta)
	{
		if (delta <= 0f)
		{
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)61, "计算玩家移动速度时检测到间隔时间异常", new ReadOnlySpan<(string, object)>(("delta", (object)delta)));
			}
			ResetVelocity();
		}
		else if (delta > 5f)
		{
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)61, "计算玩家移动速度时检测到间隔时间过长", new ReadOnlySpan<(string, object)>(("delta", (object)delta)));
			}
			Reset();
		}
		else
		{
			Vector playerPosition = GetPlayerPosition();
			playerPosition.Subtraction(LastPosition, AbsVelocity);
			AbsVelocity.DivisionEqual((double)delta);
			LastPosition.DeepCopy(playerPosition);
			float num = MathCommon.Clamp(delta * 6f, 0f, 1f);
			AvgVelocity.MultiplyEqual((double)(1f - num));
			AbsVelocity.MultiplyEqual((double)num);
			AvgVelocity.AdditionEqual(AbsVelocity);
		}
		UpdateHighSpeedMode();
	}

	private void UpdateHighSpeedMode()
	{
		double num = AvgVelocity.SizeSquared();
		bool flag = num > 640000.0;
		if (flag != IsHighSpeed)
		{
			IsHighSpeed = flag;
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("IsHighSpeed", IsHighSpeed);
				buffer[1] = ("AvgVelocity", num);
				instance.Info((ELogModule)83, (ELogAuthor)61, "高速模式切换", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (!FormationDataController.Instance.GlobalIsInFight)
			{
				UpdateConsoleVariables();
			}
			EventSystem.Instance.Emit(EEventName.OnHighSpeedModeChanged, IsHighSpeed);
		}
	}

	private void UpdateConsoleVariables()
	{
		if (IsHighSpeed)
		{
			UpdateImposterUpdateBatch((int)Math.Floor((float)ImposterUpdateBatch / 2f));
		}
		else
		{
			UpdateImposterUpdateBatch(ImposterUpdateBatch);
		}
	}

	private void UpdateImposterUpdateBatch(int batch)
	{
		TempStringArray[0] = "r.imp.UpdateBatch";
		TempStringArray[1] = batch.ToString();
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, string.Join(" ", TempStringArray), (APlayerController)null);
	}

	public Vector GetAvgVelocity()
	{
		return AvgVelocity;
	}

	public bool IsHighSpeedMode()
	{
		return IsHighSpeed;
	}

	public static PlayerVelocityController GetOrCreateInstance()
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
		_Instance = new PlayerVelocityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlayerVelocityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
