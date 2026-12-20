using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot;

public class PlotConfig
{
	public const string AUDIO_STATE_PLOT_LEVEL_GROUP = "plot_level";

	public const string AUDIO_STATE_NOT_PLOT = "none";

	public const string PLOT_END_AUDIO_EVENT = "plot_controller_end_plot";

	private const bool CAN_SKIP = true;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EPlotLevel, string> AudioStatePlotLevel = new Dictionary<EPlotLevel, string>
	{
		{
			EPlotLevel.LevelA,
			"level_a"
		},
		{
			EPlotLevel.LevelB,
			"level_b"
		},
		{
			EPlotLevel.LevelC,
			"level_c"
		},
		{
			EPlotLevel.LevelD,
			"level_d"
		},
		{
			EPlotLevel.LevelE,
			"level_d"
		},
		{
			EPlotLevel.ControlEntity,
			"level_d"
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EOverrideAudioLevel, string> AudioStateOverrideAudioLevel = new Dictionary<EOverrideAudioLevel, string>
	{
		{
			(EOverrideAudioLevel)0,
			"level_a"
		},
		{
			(EOverrideAudioLevel)1,
			"level_b"
		},
		{
			(EOverrideAudioLevel)2,
			"level_c"
		},
		{
			(EOverrideAudioLevel)3,
			"level_d"
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int> SkinMap = new Dictionary<string, int>
	{
		{ "Default", 1000 },
		{ "Uniform", 2000 }
	};

	public bool DisableInput;

	public bool CanSkip;

	public bool CanSkipDebug;

	public bool CanInteractive;

	public bool CanPause;

	public EPlotCameraMode? CameraMode;

	public bool? UseFlowCamera;

	public EntityControlRuntimeOptions? EntityControlOptions;

	public EAutoPlayState AutoPlayState;

	public EAutoPlayState AutoPlayStateCache;

	public EPlotLevel? PlotLevel;

	public EPlotLevel? SubtitleLevel;

	public EUiViewName? PlotViewName;

	public bool ShouldSwitchMainRole;

	public bool PauseTime;

	public bool SkipTalkWhenFighting;

	public bool SkipHiddenBlackScreenAtEnd;

	public bool IsGmPlayPlotOnce;

	public bool IsPreStreaming;

	public bool IsSkipConfirmBoxShow = true;

	public int? ActivityGamePlayPlotConfig;

	public int PlayerSkinId = -1;

	public Nullable OverrideAudioLevel;

	public IPlotModeUiStyleLevelD? PlotModeUiStyle;

	public IPlotAudioConfig? AudioConfig;

	public IPlotRenderConfig? RenderConfig;

	public void SetMode(SetPlotMode plotMode, bool isInInteraction = false)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected I4, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		SkipHiddenBlackScreenAtEnd = plotMode.DisableAutoFadeOut == true;
		if (IsGmPlayPlotOnce)
		{
			IsGmPlayPlotOnce = false;
			SkipHiddenBlackScreenAtEnd = false;
		}
		if (!string.IsNullOrEmpty(plotMode.Mode))
		{
			EPlotMode val = EPlotModeExtensions.FromString(plotMode.Mode);
			UseFlowCamera = plotMode.UseFlowCamera;
			if ((int)val != 8)
			{
				EntityControlOptions = null;
			}
			switch ((int)val)
			{
			case 0:
				HandleLevelA(plotMode);
				break;
			case 1:
				HandleLevelB(plotMode);
				break;
			case 2:
			case 7:
				HandleLevelC(plotMode, isInInteraction);
				break;
			case 3:
				HandleLevelD(plotMode);
				break;
			case 4:
				HandleLevelE(plotMode);
				break;
			case 8:
				HandleLevelControlEntity(plotMode);
				break;
			}
		}
		SetPlotViewName(plotMode);
		if (plotMode.SubtitleStyle != null)
		{
			if ((int)plotMode.SubtitleStyle.Type == 0)
			{
				SubtitleLevel = EPlotLevel.LevelA;
			}
			else if ((int)plotMode.SubtitleStyle.Type == 1)
			{
				SubtitleLevel = PlotLevel;
			}
		}
		else
		{
			SubtitleLevel = PlotLevel;
		}
		string key = (plotMode.MainCharacterSkin.HasValue ? plotMode.MainCharacterSkin.ToString() : "Default");
		if (SkinMap.TryGetValue(key, out var value))
		{
			PlayerSkinId = value;
		}
		else
		{
			PlayerSkinId = SkinMap["Default"];
		}
		OverrideAudioLevel = plotMode.OverrideAudioLevel;
		PlotModeUiStyle = plotMode.UiStyle;
		AudioConfig = plotMode.AudioConfig;
		RenderConfig = plotMode.RenderConfig;
		if (string.IsNullOrEmpty(plotMode.Mode) && PlotLevel == EPlotLevel.ControlEntity && plotMode.EntityControlConfig != null)
		{
			ApplyEntityControlOptions(plotMode);
		}
	}

	public void ResetForPlotLifecycle()
	{
		DisableInput = false;
		CanSkip = false;
		CanInteractive = false;
		CanPause = false;
		CameraMode = null;
		UseFlowCamera = null;
		EntityControlOptions = null;
		AutoPlayState = EAutoPlayState.Manual;
		PlotLevel = null;
		SubtitleLevel = null;
		PlotViewName = null;
		ShouldSwitchMainRole = false;
		PauseTime = false;
		SkipTalkWhenFighting = false;
		SkipHiddenBlackScreenAtEnd = false;
		IsPreStreaming = false;
		ActivityGamePlayPlotConfig = null;
		PlayerSkinId = -1;
		OverrideAudioLevel = null;
		PlotModeUiStyle = null;
		AudioConfig = null;
		RenderConfig = null;
	}

	private void HandleLevelA(SetPlotMode plotMode)
	{
		CameraMode = EPlotCameraMode.Plot;
		CanInteractive = false;
		bool isTeleportTransitionSeq = PlotModel.Instance.IsTeleportTransitionSeq;
		CanSkip = (plotMode.NoSkip != true && !isTeleportTransitionSeq) || CanSkipDebug;
		DisableInput = true;
		CanPause = false;
		PlotLevel = EPlotLevel.LevelA;
		AutoPlayState = EAutoPlayState.Auto;
		ShouldSwitchMainRole = false;
		PauseTime = true;
		SkipTalkWhenFighting = false;
		PlotController.Instance.TogglePlotProtect(inEnable: true);
		PlotController.Instance.HideAiRole("HandleLevelA");
		PlotController.Instance.EnableViewControl(bEnable: false);
	}

	private void HandleLevelB(SetPlotMode plotMode)
	{
		CameraMode = EPlotCameraMode.Plot;
		CanInteractive = true;
		bool isTeleportTransitionSeq = PlotModel.Instance.IsTeleportTransitionSeq;
		CanSkip = (plotMode.NoSkip != true && !isTeleportTransitionSeq) || CanSkipDebug;
		DisableInput = true;
		CanPause = true;
		AutoPlayState = AutoPlayStateCache;
		PlotLevel = EPlotLevel.LevelB;
		ShouldSwitchMainRole = false;
		PauseTime = true;
		SkipTalkWhenFighting = false;
		PlotController.Instance.TogglePlotProtect(inEnable: true);
		PlotController.Instance.HideAiRole("HandleLevelB");
		PlotController.Instance.EnableViewControl(bEnable: false);
	}

	private void HandleLevelC(SetPlotMode plotMode, bool isInInteraction = false)
	{
		if (!plotMode.UseFlowCamera.HasValue)
		{
			CameraMode = EPlotCameraMode.MainPlot;
		}
		else
		{
			CameraMode = ((!plotMode.UseFlowCamera.Value) ? EPlotCameraMode.Main : EPlotCameraMode.MainPlot);
		}
		CanInteractive = true;
		CanSkip = plotMode.NoSkip != true || CanSkipDebug;
		DisableInput = true;
		CanPause = !isInInteraction;
		AutoPlayState = AutoPlayStateCache;
		PlotLevel = EPlotLevel.LevelC;
		ShouldSwitchMainRole = plotMode.IsSwitchMainRole == true;
		PauseTime = !isInInteraction;
		SkipTalkWhenFighting = false;
		ActivityGamePlayPlotConfig = plotMode.SystemGameDialogConfigId;
		PlotController.Instance.TogglePlotProtect(inEnable: true);
		PlotController.Instance.HideAiRole("HandleLevelC");
		PlotController.Instance.EnableViewControl(FlowController.Instance.CheckViewControlBeginForC());
		PlotController.Instance.HideSummonedEntity();
	}

	private void HandleLevelD(SetPlotMode plotMode)
	{
		CameraMode = EPlotCameraMode.Main;
		CanInteractive = false;
		CanSkip = false;
		DisableInput = false;
		CanPause = false;
		AutoPlayState = EAutoPlayState.Auto;
		ShouldSwitchMainRole = false;
		PlotLevel = EPlotLevel.LevelD;
		PauseTime = false;
		SkipTalkWhenFighting = plotMode.Interruptible ?? false;
		SkipHiddenBlackScreenAtEnd = true;
		PlotController.Instance.RestoreAiRole("HandleLevelD");
		PlotController.Instance.EnableViewControl(bEnable: false);
	}

	private void HandleLevelE(SetPlotMode plotMode)
	{
		CameraMode = EPlotCameraMode.Main;
		CanInteractive = false;
		CanSkip = false;
		DisableInput = false;
		CanPause = false;
		AutoPlayState = AutoPlayStateCache;
		PlotLevel = EPlotLevel.LevelE;
		PauseTime = false;
		SkipTalkWhenFighting = plotMode.Interruptible == true;
		SkipHiddenBlackScreenAtEnd = true;
		PlotController.Instance.RestoreAiRole("HandleLevelE");
		PlotController.Instance.EnableViewControl(bEnable: false);
	}

	private void HandleLevelControlEntity(SetPlotMode plotMode)
	{
		ApplyEntityControlOptions(plotMode);
		CanInteractive = false;
		CanSkip = false;
		CanPause = false;
		AutoPlayState = EAutoPlayState.Auto;
		ShouldSwitchMainRole = false;
		PlotLevel = EPlotLevel.ControlEntity;
		PauseTime = false;
		SkipTalkWhenFighting = false;
		PlotController.Instance.RestoreAiRole("HandleLevelControlEntity");
		PlotController.Instance.EnableViewControl(bEnable: false);
	}

	private void ApplyEntityControlOptions(SetPlotMode plotMode)
	{
		EntityControlRuntimeOptions entityControlRuntimeOptions = new EntityControlRuntimeOptions
		{
			IsEnabled = true
		};
		IEntityControlConfig entityControlConfig = plotMode.EntityControlConfig;
		entityControlRuntimeOptions.CameraMode = ((entityControlConfig != null) ? entityControlConfig.CameraMode : ((Nullable)null));
		IEntityControlConfig entityControlConfig2 = plotMode.EntityControlConfig;
		entityControlRuntimeOptions.HandlePlayer = ((entityControlConfig2 != null) ? entityControlConfig2.IsControlPlayer : ((bool?)null)) == true;
		IEntityControlConfig entityControlConfig3 = plotMode.EntityControlConfig;
		entityControlRuntimeOptions.HideSkipButton = ((entityControlConfig3 != null) ? entityControlConfig3.HideSkipButton : ((bool?)null)) == true;
		EntityControlOptions = entityControlRuntimeOptions;
		CameraMode = ((!EntityControlOptions.UseSequenceCamera) ? EPlotCameraMode.Main : EPlotCameraMode.Plot);
		DisableInput = EntityControlOptions.HandlePlayer;
	}

	public EUiViewName? GetPlotViewNameByMode(SetPlotMode plotMode)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected I4, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		if (plotMode.Mp4Mode == true)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(plotMode.Mode))
		{
			EPlotMode val = EPlotModeExtensions.FromString(plotMode.Mode);
			switch ((int)val)
			{
			case 0:
			case 1:
				return EUiViewName.PlotSubtitleView;
			case 2:
			{
				int? systemGameDialogConfigId = plotMode.SystemGameDialogConfigId;
				if (systemGameDialogConfigId.HasValue && systemGameDialogConfigId.GetValueOrDefault() != 0)
				{
					return EUiViewName.ActivityGamePlayPlotView;
				}
				return EUiViewName.PlotView;
			}
			case 3:
			{
				IPlotModeUiStyleLevelD uiStyle = plotMode.UiStyle;
				if (uiStyle != null && (int)((IPlotModeUiStyleBase)uiStyle).Type == 0)
				{
					IUiStyleBaseOfLevelD uiStyle2 = plotMode.UiStyle.UiStyle;
					if (uiStyle2 != null && (int)uiStyle2.Type == 0)
					{
						return EUiViewName.PlotGiantSubtitleView;
					}
				}
				return EUiViewName.PlotViewHUD;
			}
			case 7:
				return EUiViewName.PinballPlotView;
			case 8:
				return EUiViewName.PlotViewHUD;
			default:
				return null;
			}
		}
		return null;
	}

	private void SetPlotViewName(SetPlotMode plotMode)
	{
		PlotViewName = GetPlotViewNameByMode(plotMode);
	}
}
