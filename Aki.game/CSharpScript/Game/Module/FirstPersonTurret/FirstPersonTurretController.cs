using System;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.FirstPersonTurret.View;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.FirstPersonTurret;

[Controller(0)]
public class FirstPersonTurretController : ControllerBase
{
	private bool IsInGameplay;

	private GeneralLogicTreeContext? Context;

	private static FirstPersonTurretController? _Instance;

	public static FirstPersonTurretController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnTick(float delta)
	{
	}

	public void Start(GeneralLogicTreeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IsInGameplay = true;
		Context?.Release();
		Context = GeneralLogicTreeContext.Create(context.BtType, context.TreeIncId, context.TreeConfigId, context.NodeId);
		BindInputActions();
		OpenUi();
	}

	public void End()
	{
		IsInGameplay = false;
		UnBindInputActions();
		Context?.Release();
		Context = null;
		CloseUi();
	}

	protected override bool OnClear()
	{
		End();
		return true;
	}

	private void OpenUi()
	{
		BattleUiModel.Instance?.ChildViewData?.HideBattleView(EBattleUiVisibleReason.Custom, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[6]
		{
			EBattleUiChild.Mission,
			EBattleUiChild.Formation,
			EBattleUiChild.GamepadFormation,
			EBattleUiChild.BattleHud,
			EBattleUiChild.ScreenEffect,
			EBattleUiChild.DamageView
		}));
		if (!UiManager.Instance.IsViewOpen(EUiViewName.FirstPersonTurretView))
		{
			UiManager.Instance.OpenView(EUiViewName.FirstPersonTurretView, null, OnOpenFightUiFinished);
		}
		else
		{
			RefreshUi();
		}
	}

	private void OnOpenFightUiFinished(bool success, int viewId)
	{
		if (!success || !IsInGameplay)
		{
			CloseUi();
		}
		else
		{
			RefreshUi();
		}
	}

	private void CloseUi()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.FirstPersonTurretView))
		{
			UiManager.Instance.CloseView(EUiViewName.FirstPersonTurretView);
		}
		BattleUiModel.Instance?.ChildViewData?.ShowBattleView(EBattleUiVisibleReason.Custom);
	}

	private void RefreshUi()
	{
		FirstPersonTurretView view = GetView();
		if (view != null)
		{
			view.OnExitClicked = OnExitClicked;
		}
	}

	private FirstPersonTurretView? GetView()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.FirstPersonTurretView) as FirstPersonTurretView;
	}

	private void BindInputActions()
	{
		InputDistributeController.Instance.BindAction("玩法放弃", OnInputAction);
	}

	private void UnBindInputActions()
	{
		InputDistributeController.Instance.UnBindAction("玩法放弃", OnInputAction);
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (IsInGameplay && actionType == InputDistributeDefine.EActionType.Press && actionName == "玩法放弃")
		{
			OnExitClicked();
		}
	}

	private void OnExitClicked()
	{
		InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
	}

	public static FirstPersonTurretController GetOrCreateInstance()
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
		_Instance = new FirstPersonTurretController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FirstPersonTurretController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
