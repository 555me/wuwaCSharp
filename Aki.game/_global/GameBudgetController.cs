using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Net;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

public class GameBudgetController : ControllerBase
{
	private readonly Dictionary<EGameBudgetMode, GameBudgetMode> GameBudgetModes = new Dictionary<EGameBudgetMode, GameBudgetMode>();

	private readonly List<GameBudgetMode> ModeStack = new List<GameBudgetMode>();

	private long NextTokenId;

	private GameBudgetModeToken PlotModeToken;

	private static GameBudgetController? _Instance;

	private GameBudgetMode? CurrentMode
	{
		get
		{
			if (ModeStack.Count <= 0)
			{
				return null;
			}
			return ModeStack[ModeStack.Count - 1];
		}
	}

	public bool IsHighSpeedModeActive => CurrentMode is GameBudgetHighSpeedMode;

	public static GameBudgetController Instance => _Instance;

	protected override bool OnInit()
	{
		GameBudgetInterfaceController instance = GameBudgetInterfaceController.Instance;
		bool useOnceBuckets = instance.UseOnceBuckets;
		CreatureController instance2 = CreatureController.Instance;
		instance.StartOnceEntityPolicy((Func<NetOnceBudgetClass>)AoiController.Instance.QueryNextBudgetClass, (Func<int>)instance2.GetClientEntityStreamingRemovalCount, (Action)instance2.ConsumeClientEntityStreamingRemoval);
		GameBudgetModes.Add((EGameBudgetMode)1, new GameBudgetNormalMode());
		GameBudgetModes.Add((EGameBudgetMode)2, new GameBudgetPlotMode());
		GameBudgetModes.Add((EGameBudgetMode)3, new GameBudgetStreamingSourceMode());
		GameBudgetModes.Add((EGameBudgetMode)4, new GameBudgetMotorcycleHighSpeedMode(useOnceBuckets));
		GameBudgetModes.Add((EGameBudgetMode)5, new GameBudgetMechaHighSpeedMode(useOnceBuckets));
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleRefreshGameBudgetCenterRole);
		EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnCameraModelChange);
		return ((ControllerBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		GameBudgetInterfaceController.Instance.StopOnceEntityPolicy();
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRoleRefreshGameBudgetCenterRole));
		EventSystem.Instance.Remove<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnCameraModelChange);
		ClearStack();
		GameBudgetModes.Clear();
		return ((ControllerBase)this).OnClear();
	}

	protected override bool OnLeaveLevel()
	{
		ClearStack();
		return ((ControllerBase)this).OnLeaveLevel();
	}

	private void ClearStack()
	{
		for (int num = ModeStack.Count - 1; num >= 0; num--)
		{
			ModeStack[num].TerminateMode();
			ModeStack[num].LatestTokenId = 0L;
		}
		ModeStack.Clear();
		PlotModeToken = default;
	}

	private void OnChangeRoleRefreshGameBudgetCenterRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		SetCenterRole((AActor)(object)Global.BaseCharacter);
	}

	private void OnCameraModelChange(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		if (!(cameraName != "MainCamera"))
		{
			if (newMode == ECustomCameraMode.Sequence && PlotModel.Instance.IsInPlot)
			{
				PlotModeToken = EnterMode((EGameBudgetMode)2);
				return;
			}
			ExitMode(PlotModeToken);
			PlotModeToken = default;
			EnsureBaseMode();
		}
	}

	private void EnsureBaseMode()
	{
		if (ModeStack.Count == 0)
		{
			EnterMode((EGameBudgetMode)1);
		}
	}

	private GameBudgetMode? GetMode(EGameBudgetMode modelEnum)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!GameBudgetModes.TryGetValue(modelEnum, out GameBudgetMode value))
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)62, "[GameBudget]未初始化模式对象", new ReadOnlySpan<(string, object)>(("ModelEnum", (object)modelEnum)));
			return null;
		}
		return value;
	}

	public GameBudgetModeToken EnterMode(EGameBudgetMode modelEnum)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		GameBudgetMode mode = GetMode(modelEnum);
		if (mode == null)
		{
			return default;
		}
		PushOrPromote(mode);
		mode.LatestTokenId = ++NextTokenId;
		return new GameBudgetModeToken(modelEnum, mode.LatestTokenId);
	}

	private void PushOrPromote(GameBudgetMode mode)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		int num = ModeStack.IndexOf(mode);
		if (num == ModeStack.Count - 1 && num >= 0)
		{
			return;
		}
		if (num >= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Mode", ((GameBudgetModeBase)mode).GameBudgetModeName);
			buffer[1] = ("Index", num);
			buffer[2] = ("Depth", ModeStack.Count);
			instance.Info((ELogModule)23, (ELogAuthor)62, "[GameBudget]模式重入，抽到栈顶", (ReadOnlySpan<(string, object)>)buffer);
			CurrentMode.SuspendMode();
			ModeStack.RemoveAt(num);
			ModeStack.Add(mode);
			mode.ResumeMode();
			GameBudgetInterfaceController.Instance.OnBudgetModelChange((GameBudgetModeBase)(object)mode);
			return;
		}
		if ((int)((GameBudgetModeBase)mode).Mode != 1)
		{
			EnsureBaseMode();
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("Mode", ((GameBudgetModeBase)mode).GameBudgetModeName);
		buffer2[1] = ("Depth", ModeStack.Count);
		instance2.Info((ELogModule)23, (ELogAuthor)62, "[GameBudget]压入模式", (ReadOnlySpan<(string, object)>)buffer2);
		CurrentMode?.SuspendMode();
		ModeStack.Add(mode);
		mode.EnterMode();
		GameBudgetInterfaceController.Instance.OnBudgetModelChange((GameBudgetModeBase)(object)mode);
	}

	public void ExitMode(GameBudgetModeToken token)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		if (!token.IsValid)
		{
			return;
		}
		GameBudgetMode mode = GetMode(token.Mode);
		if (mode == null)
		{
			return;
		}
		if (mode.LatestTokenId != token.Id)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Mode", ((GameBudgetModeBase)mode).GameBudgetModeName);
			buffer[1] = ("TokenId", token.Id);
			buffer[2] = ("LatestTokenId", mode.LatestTokenId);
			instance.Info((ELogModule)23, (ELogAuthor)62, "[GameBudget]忽略过期token的退出", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		int num = ModeStack.IndexOf(mode);
		if (num < 0)
		{
			mode.LatestTokenId = 0L;
		}
		else
		{
			if ((int)((GameBudgetModeBase)mode).Mode == 1 && ModeStack.Count == 1)
			{
				return;
			}
			bool flag = num == ModeStack.Count - 1;
			Log instance2 = Log.Instance;
			string text = (flag ? "[GameBudget]弹出栈顶模式" : "[GameBudget]从栈中间移除模式");
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Mode", ((GameBudgetModeBase)mode).GameBudgetModeName);
			buffer2[1] = ("Index", num);
			instance2.Info((ELogModule)23, (ELogAuthor)62, text, (ReadOnlySpan<(string, object)>)buffer2);
			mode.TerminateMode();
			mode.LatestTokenId = 0L;
			ModeStack.RemoveAt(num);
			if (flag)
			{
				GameBudgetMode currentMode = CurrentMode;
				if (currentMode == null)
				{
					EnsureBaseMode();
					return;
				}
				currentMode.ResumeMode();
				GameBudgetInterfaceController.Instance.OnBudgetModelChange((GameBudgetModeBase)(object)currentMode);
			}
		}
	}

	private bool CheckAllowExternalCenter(string api)
	{
		GameBudgetMode currentMode = CurrentMode;
		if (currentMode == null || currentMode.AllowExternalCenter)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Api", api);
		buffer[1] = ("Mode", ((GameBudgetModeBase)currentMode).GameBudgetModeName);
		instance.Info((ELogModule)23, (ELogAuthor)62, "[GameBudget]栈顶模式不允许外部设置中心，已忽略", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public void SetCenterRole(AActor centerActor)
	{
		if (CheckAllowExternalCenter("SetCenterRole"))
		{
			ApplyCenterRole(centerActor);
		}
	}

	public void SetCenterOffset(FVectorDouble offset)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (CheckAllowExternalCenter("SetCenterOffset"))
		{
			GameBudgetInterfaceController.Instance.OnChangeCenterRole((AActor)null, (Nullable)offset);
		}
	}

	internal void ApplyCenterRole(AActor? centerActor)
	{
		if (centerActor == null)
		{
			return;
		}
		Nullable val = null;
		if (centerActor is TsBaseCharacter)
		{
			WorldEntity worldEntity = CreatureModel.Instance?.GetEntityById(((TsBaseCharacter)(object)centerActor).EntityId)?.Entity;
			if (worldEntity != null)
			{
				val = ((Entity)worldEntity).GetComponent<CharacterMorphComponent>()?.GetCenterActorLocationOffset();
			}
		}
		GameBudgetInterfaceController.Instance.OnChangeCenterRole(centerActor, val);
	}

	public void ExitMode(EGameBudgetMode modeEnum)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GameBudgetMode mode = GetMode(modeEnum);
		if (mode != null)
		{
			ExitMode(new GameBudgetModeToken(modeEnum, mode.LatestTokenId));
		}
	}

	public static GameBudgetController GetOrCreateInstance()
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
		_Instance = new GameBudgetController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameBudgetController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
