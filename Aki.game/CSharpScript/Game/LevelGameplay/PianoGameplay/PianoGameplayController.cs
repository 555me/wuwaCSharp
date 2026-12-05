using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

[Controller(0)]
[TickController(0)]
public class PianoGameplayController : ControllerBase
{
	private readonly PianoSplitScreenLogic SplitScreenLogic = new PianoSplitScreenLogic();

	private readonly PianoQteLogic PianoQteLogic = new PianoQteLogic();

	private readonly PianoSubtitlesLogic PianoSubtitlesLogic = new PianoSubtitlesLogic();

	private EntityHandle? GameplayEntityHandle;

	private int RangeEntityId = -1;

	private RangeCheck? ExitRangeCheck;

	private bool IsSuccess;

	private Action<bool>? OnEndCallback;

	private static PianoGameplayController? _Instance;

	public static PianoGameplayController Instance => _Instance;

	protected override bool OnInit()
	{
		Log.Instance.Info((ELogModule)46, (ELogAuthor)94, "[PianoGameplayController] 初始化", default(ReadOnlySpan<(string, object)>));
		PianoGameplayModel.Instance.LoadPianoGameplaySetting();
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override void OnTick(float delta)
	{
		((ControllerBase)this).OnTick(delta);
		if (!GameplayEntityHandle)
		{
			((ControllerBase)this).PauseTick();
			return;
		}
		if (SplitScreenLogic != null)
		{
			SplitScreenLogic.Tick(delta);
		}
		if (PianoQteLogic != null)
		{
			PianoQteLogic.Tick(delta);
		}
		if (CheckInRange())
		{
			IsSuccess = true;
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "PianoGameplaySuccess", OnPianoGameplaySuccess, 2.0, (object)(EFadeInScreenShowType)1);
			((ControllerBase)this).PauseTick();
		}
	}

	public void StartPianoGameplay(int entityId, IPlayPianoGameplay? config, Action<bool>? onEnd = null)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
		if (!entityByPbDataId || entityByPbDataId.Entity == null)
		{
			Log.Instance.Error((ELogModule)46, (ELogAuthor)94, "[PianoGameplayController] 实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return;
		}
		if (config == null)
		{
			Log.Instance.Error((ELogModule)46, (ELogAuthor)94, "[PianoGameplayController] 配置不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return;
		}
		GameplayEntityHandle = entityByPbDataId;
		IsSuccess = false;
		OnEndCallback = onEnd;
		PianoGameplayModel.Instance.SetSplineComponent(config.SplineEntityId, entityId);
		PianoGameplayModel.Instance.GameplayStage = EPianoGameplayStage.Practice;
		TsInteractionUtils.RegisterOpenViewName(EUiViewName.PianoGameplayView);
		UiManager.Instance.OpenView(EUiViewName.PianoGameplayView, null, StartPianoGameplayInternal);
		if (InitExitRangeCheck(config.RangeEntityId))
		{
			RangeEntityId = config.RangeEntityId;
		}
		else
		{
			Log.Instance.Error((ELogModule)46, (ELogAuthor)94, "[PianoGameplayController] 范围数据初始化失败", new ReadOnlySpan<(string, object)>(("entityId", (object)config.RangeEntityId)));
		}
		((ControllerBase)this).ResumeTick();
	}

	private void StartPianoGameplayInternal(bool _, int __)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!GameplayEntityHandle)
		{
			return;
		}
		SceneItemActorComponent component = ((Entity)GameplayEntityHandle.Entity).GetComponent<SceneItemActorComponent>();
		if (component == null || !(UiManager.Instance.GetViewByName(EUiViewName.PianoGameplayView) is PianoGameplayView pianoGameplayView))
		{
			return;
		}
		AUIContainerActor sceneCaptureViewAttachActor = pianoGameplayView.GetSceneCaptureViewAttachActor();
		if (sceneCaptureViewAttachActor != null)
		{
			SplitScreenLogic.StartSplitScreen(component.ActorTransform, sceneCaptureViewAttachActor);
			pianoGameplayView.RefreshViewportLayout();
			PianoSubtitlesLogic.StartGameplay();
			if (PianoGameplayModel.Instance.PianoGameplaySetting.HelpID != 0)
			{
				HelpController.Instance.OpenHelpById(PianoGameplayModel.Instance.PianoGameplaySetting.HelpID);
				EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseHelpInfoView);
			}
			GameSettingsDeviceRender.Instance.TemporarySetIntCVar("r.AmbientOcclusion.HalfRes", 1);
			GameSettingsDeviceRender.Instance.TemporarySetIntCVar("ShowFlag.DistanceFieldAO", 0);
			GameSettingsDeviceRender.Instance.TemporarySetIntCVar("r.Kuro.SkeletalMesh.LODThrashThreshold", 0);
		}
		static void OnCloseHelpInfoView(EUiViewName viewName, int viewId)
		{
			if (!(viewName != EUiViewName.HelpGuideView))
			{
				EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseHelpInfoView);
			}
		}
	}

	public void RefreshSplitScreenFov(float width, float height)
	{
		SplitScreenLogic.RefreshFov(width, height);
	}

	public void ExitPianoGameplay()
	{
		if (!(!GameplayEntityHandle))
		{
			GameplayEntityHandle = null;
			SplitScreenLogic.StopSplitScreen();
			PianoQteLogic.ExitPianoQte();
			PianoSubtitlesLogic.ExitGameplay();
			((ControllerBase)this).PauseTick();
			if (RangeEntityId != -1)
			{
				ExitRangeCheck.Remove(RangeEntityId);
				RangeEntityId = -1;
			}
			if (OnEndCallback != null)
			{
				OnEndCallback(IsSuccess);
			}
			OnEndCallback = null;
			GameSettingsDeviceRender.Instance.TemporaryResetIntCVar("r.AmbientOcclusion.HalfRes");
			GameSettingsDeviceRender.Instance.TemporaryResetIntCVar("ShowFlag.DistanceFieldAO");
			GameSettingsDeviceRender.Instance.TemporaryResetIntCVar("r.Kuro.SkeletalMesh.LODThrashThreshold");
		}
	}

	public void StartPianoQte()
	{
		if (!(!GameplayEntityHandle) && PianoQteLogic != null)
		{
			PianoQteLogic.EnterPianoQte();
		}
	}

	public void StopPianoQte()
	{
		if (!(!GameplayEntityHandle) && PianoQteLogic != null)
		{
			PianoQteLogic.ExitPianoQte();
		}
	}

	public void ExecutePianoSequenceEvent(string key)
	{
		if (!(!GameplayEntityHandle) && PianoQteLogic != null)
		{
			if (key == EPianoSequenceKeyType.ShowKey.ToEnumString())
			{
				PianoQteLogic.ExecutePianoSequenceEvent(EPianoSequenceKeyType.ShowKey);
			}
			else if (key == EPianoSequenceKeyType.SeqEnd.ToEnumString())
			{
				PianoQteLogic.ExecutePianoSequenceEvent(EPianoSequenceKeyType.SeqEnd);
			}
		}
	}

	public void OnPianoQteInput(string key)
	{
		if (!(!GameplayEntityHandle) && PianoQteLogic != null && !PianoQteLogic.IsAutoPlayEnabled)
		{
			PianoQteLogic.OnKeyInput(key);
		}
	}

	public void SetPianoAutoPlay(bool enable)
	{
		if (!(!GameplayEntityHandle) && PianoQteLogic != null)
		{
			PianoQteLogic.SetAutoPlay(enable);
		}
	}

	public bool IsPianoAutoPlayEnabled()
	{
		if (!GameplayEntityHandle || PianoQteLogic == null)
		{
			return false;
		}
		return PianoQteLogic.IsAutoPlayEnabled;
	}

	private bool InitExitRangeCheck(int entityId)
	{
		if (ExitRangeCheck == null)
		{
			ExitRangeCheck = new RangeCheck();
		}
		return ExitRangeCheck.GetOrAdd(entityId) != null;
	}

	private bool CheckInRange()
	{
		if (ExitRangeCheck == null || RangeEntityId == -1)
		{
			return false;
		}
		return ExitRangeCheck.CheckReached(RangeEntityId);
	}

	private void OnPianoGameplaySuccess()
	{
		UiManager.Instance.CloseView(EUiViewName.PianoGameplayView);
	}

	public static PianoGameplayController GetOrCreateInstance()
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
		_Instance = new PianoGameplayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PianoGameplayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
