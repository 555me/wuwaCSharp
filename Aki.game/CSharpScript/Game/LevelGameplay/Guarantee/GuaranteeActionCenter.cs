using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public class GuaranteeActionCenter : Singleton
{
	private readonly Dictionary<EGuaranteeAction, Func<GuaranteeActionBase>> GuaranteeActionMap = new Dictionary<EGuaranteeAction, Func<GuaranteeActionBase>>();

	private readonly Dictionary<EGuaranteeAction, EActionFilterMode> ActionFilterModeMap = new Dictionary<EGuaranteeAction, EActionFilterMode>();

	private readonly Dictionary<EGuaranteeAction, IGuaranteeActionComparer> ActionComparerMap = new Dictionary<EGuaranteeAction, IGuaranteeActionComparer>();

	private static GuaranteeActionCenter? _instance;

	public static GuaranteeActionCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GuaranteeActionCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RegGuaranteeActions()
	{
		_003C_003Ef__AnonymousDelegate0<EGuaranteeAction, Func<GuaranteeActionBase>, EActionFilterMode> obj = SetupGuaranteeAction;
		obj(EGuaranteeAction.RestorePlayerCameraAdjustment, () => new GuaranteeActionRestorePlayerCameraAdjustment(), EActionFilterMode.SameAction);
		obj(EGuaranteeAction.EnablePlayerMoveControl, () => new GuaranteeActionEnablePlayerMoveControl());
		obj(EGuaranteeAction.UnLimitPlayerOperation, () => new GuaranteeActionUnLimitPlayerOperation());
		obj(EGuaranteeAction.ExitOrbitalCamera, () => new GuaranteeActionExitOrbitalCamera());
		obj(EGuaranteeAction.ActionBlackScreenFadeOut, () => new GuaranteeActionBlackScreenFadeOut());
		obj(EGuaranteeAction.DisableSplineMoveModel, () => new GuaranteeActionDisableSplineMoveModel(), EActionFilterMode.SameAction);
		obj(EGuaranteeAction.StopEffect, () => new GuaranteeActionStopEffect(), EActionFilterMode.SameAction);
		obj(EGuaranteeAction.StopLevelPlayRoleMontage, () => new GuaranteeActionStopLevelPlayRoleMontage(), EActionFilterMode.SameAction);
		obj(EGuaranteeAction.Preload, () => new GuaranteeActionPreload());
		obj(EGuaranteeAction.DisableKey4Func, () => new GuaranteeActionDisableKey4Func());
		obj(EGuaranteeAction.ActionExitMovieMode, () => new GuaranteeActionExitMovieMode());
		obj(EGuaranteeAction.StopGamepadShake, () => new GuaranteeActionStopGamepadShake());
	}

	private void SetupGuaranteeAction(EGuaranteeAction guaranteeAction, Func<GuaranteeActionBase> actionClass, EActionFilterMode filterMode = EActionFilterMode.SameName)
	{
		if (filterMode == EActionFilterMode.SameAction && !ActionComparerMap.ContainsKey(guaranteeAction))
		{
			if (!(actionClass() is IGuaranteeActionComparer value))
			{
				throw new InvalidOperationException($"保底行为 {guaranteeAction} 使用 SameAction 时必须实现 IGuaranteeActionComparer");
			}
			ActionComparerMap[guaranteeAction] = value;
		}
		if (!GuaranteeActionMap.ContainsKey(guaranteeAction))
		{
			GuaranteeActionMap[guaranteeAction] = actionClass;
		}
		if (!ActionFilterModeMap.ContainsKey(guaranteeAction))
		{
			ActionFilterModeMap[guaranteeAction] = filterMode;
		}
	}

	public GuaranteeActionBase? GetGuaranteeAction(EGuaranteeAction guaranteeAction)
	{
		if (!GuaranteeActionMap.TryGetValue(guaranteeAction, out Func<GuaranteeActionBase> value))
		{
			return null;
		}
		return value();
	}

	public bool IsSameAction(GuaranteeActionInfo left, GuaranteeActionInfo right)
	{
		if (left.Name != right.Name)
		{
			return false;
		}
		if (!ActionComparerMap.TryGetValue(left.Name, out IGuaranteeActionComparer value))
		{
			throw new InvalidOperationException($"保底行为 {left.Name} 未注册 SameAction 比较器");
		}
		return value.IsSameAction(left.Params, right.Params);
	}

	public EActionFilterMode GetActionFilterMode(EGuaranteeAction guaranteeAction)
	{
		if (ActionFilterModeMap.TryGetValue(guaranteeAction, out var value))
		{
			return value;
		}
		return EActionFilterMode.Never;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GuaranteeActionCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GuaranteeActionCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
