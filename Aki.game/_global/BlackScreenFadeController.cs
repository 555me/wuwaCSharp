using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Controller(0)]
public class BlackScreenFadeController : UiControllerBase
{
	private BlackScreenFadeView? BlackScreen;

	public bool NeedInputDis;

	private readonly HashSet<EUiViewName> NotEnableViews = new HashSet<EUiViewName>
	{
		EUiViewName.GuideTutorialView,
		EUiViewName.GuideTutorialPopView
	};

	private bool NeedGuaranteeInternal = true;

	private static BlackScreenFadeController? _Instance;

	public bool NeedGuarantee
	{
		get
		{
			return NeedGuaranteeInternal;
		}
		set
		{
			NeedGuaranteeInternal = value;
		}
	}

	public static BlackScreenFadeController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.UiManagerInit, (Action)PreloadBlackFadeScreen);
		EventSystem.Instance.Add<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.UiManagerInit, (Action)PreloadBlackFadeScreen);
		EventSystem.Instance.Remove(EEventName.OnTeamLivingStateChange, (Delegate)new Action<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(OnTeamLivingStateChange));
	}

	private void PreloadBlackFadeScreen()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (BlackScreen == null)
		{
			BlackScreen = new BlackScreenFadeView();
			BlackScreen.CreateByResourceIdAsync("UiView_BlackFadeScreen_Prefab", UiLayer.Instance.GetFloatUnit(ELayerType.Loading, 0), usePool: true);
		}
	}

	private void OnTeamLivingStateChange(bool isMyTeam, ETeamGroupType groupType, ETeamLivingState state, ETeamLivingState oldState)
	{
		if (isMyTeam && groupType == ETeamGroupType.Battle && state == ETeamLivingState.Dead)
		{
			LevelLoadingController.Instance.CloseAllBlackScreenLoading();
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "OnAllDead关闭黑幕", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool CheckCanOpen(EUiViewName viewName, object? param)
	{
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo == null)
		{
			return false;
		}
		if (uiViewInfo.Type != ELayerType.Normal)
		{
			return true;
		}
		return !NotEnableViews.Contains(viewName);
	}

	public void AddFadeBlackScreen(float num, bool needBackToFight, bool needCheckOpenView, int? treeId, string tag)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		LevelLoadingModel.Instance.CameraFadeShowPromise = new CustomPromise();
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (SceneTeamModel.Instance.GetGroupLivingState(playerId, ETeamGroupType.Battle) == ETeamLivingState.Dead)
		{
			LevelLoadingController.Instance.CloseAllBlackScreenLoading();
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "因复活界面打开,黑幕关闭", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (treeId.HasValue && LevelPlayModel.Instance.GetProcessingLevelPlayInfo(treeId.Value) == null)
		{
			LevelLoadingController.Instance.CloseAllBlackScreenLoading();
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "此玩法已经被销毁，不执行进入黑幕：", new ReadOnlySpan<(string, object)>(("treeId", (object)treeId)));
			return;
		}
		NeedInputDis = true;
		InputDistributeModel.Instance.RefreshInputDistributeTag();
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("BlackScreen");
		if (needBackToFight)
		{
			UiManager.Instance.ResetToBattleView();
		}
		if (needCheckOpenView)
		{
			UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.All, CheckCanOpen, "黑幕期间禁止打开部分界面");
		}
		SetIsFadeIn(value: true);
		SetFadeTime(num);
		BlackScreen.ShowItem();
		Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "开始显示黑幕", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
	}

	public void RemoveFadeBlackScreen(float num, string tag)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (BlackScreen != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "触发结束黑屏", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			BlackScreenController.Instance.ConsumePendingBlackScreen((GetScreenColorType() == (Nullable)0) ? "White" : "Black");
			SetIsFadeIn(value: false);
			SetFadeTime(num);
			BlackScreen.HideItem();
		}
	}

	protected override bool OnClear()
	{
		if (BlackScreen != null)
		{
			BlackScreen.Destroy();
			BlackScreen = null;
		}
		return true;
	}

	public void ChangeColor(EFadeInScreenShowType screenType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (BlackScreen != null)
		{
			BlackScreen.UpdateScreenColor(screenType);
		}
	}

	public void ChangeColorByForce(EFadeInScreenShowType screenType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (BlackScreen != null)
		{
			BlackScreen.UpdateScreenColorAndChangeVisible(screenType);
		}
	}

	public bool ChangeAspect(float aspectRatio, bool? bInstantly = null)
	{
		if (BlackScreen != null)
		{
			return BlackScreen.ChangeAspect(aspectRatio, bInstantly);
		}
		return false;
	}

	private void SetFadeTime(float num)
	{
		if (BlackScreen != null)
		{
			BlackScreen.SetFadeTime(num);
		}
	}

	private void SetIsFadeIn(bool value)
	{
		if (BlackScreen != null)
		{
			BlackScreen.SetIsFadeIn(value);
		}
	}

	public bool GetIsFadeIn()
	{
		return BlackScreen?.GetActive() ?? false;
	}

	public bool CheckIfInCommon()
	{
		List<ELoadingReason> reasonsByPerform = LevelLoadingModel.Instance.GetReasonsByPerform(ELoadingPerform.CameraFade);
		if (reasonsByPerform.Contains(ELoadingReason.Common))
		{
			return reasonsByPerform.Count == 1;
		}
		return false;
	}

	public int GetHierarchyIndex()
	{
		BlackScreenFadeView? blackScreen = BlackScreen;
		int? num;
		if (blackScreen == null)
		{
			num = null;
		}
		else
		{
			UUIItem? rootItem = blackScreen.GetRootItem();
			num = ((rootItem != null) ? new int?(rootItem.GetHierarchyIndex()) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	public Nullable GetScreenColorType()
	{
		return BlackScreen?.GetScreenColorType();
	}

	public void PrepareTransitionImage(string path)
	{
		BlackScreen?.PrepareTransitionImage(path);
	}

	public void ApplyTransitionImage()
	{
		BlackScreen?.ApplyTransitionImage();
	}

	public void CancelPreparedTransitionImage()
	{
		BlackScreen?.CancelPreparedTransitionImage();
	}

	public static BlackScreenFadeController GetOrCreateInstance()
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
		_Instance = new BlackScreenFadeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BlackScreenFadeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
