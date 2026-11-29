using System;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.SwordControl;

public class SwordControlGroundController : IStaticVariableResetter
{
	private enum ESwordControlGroundOwner
	{
		None,
		Temporary,
		Gameplay
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__21_0;

		internal void _003CStartTemporaryTimer_003Eb__21_0(float _)
		{
			OnTemporaryTimerFinished();
		}
	}

	private const float DEFAULT_TEMPORARY_DURATION = 3000f;

	[StaticVariableRuleIgnore]
	private static readonly IDisableModulePlayerOperation restrictOperationOption;

	[StaticVariableRuleIgnore]
	private static readonly IEnableAllPlayerOperation enableOperationOption;

	private static ESwordControlGroundOwner Owner;

	private static int? ViewId;

	private static TimerHandle? TemporaryTimer;

	private static bool IsOpening;

	private static bool IsClosing;

	private static bool InputRestricted;

	private static bool CloseAfterOpen;

	private static bool PendingGameplayOpenAfterClose;

	private static float PendingTemporaryDuration;

	private static bool CloseEventListening;

	static SwordControlGroundController()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		restrictOperationOption = new IDisableModulePlayerOperation
		{
			Type = (EPlayerOperationType)2,
			SkillOption = (ISkillOperationType)new IDisableSectionalSkillOperation
			{
				Type = (ESkillOperationType)2,
				DisplayMode = (EDisplayModeInSkillOp)2,
				DisableSkillWheel = true,
				DisableBattleSkill = new IDisableBattleSkillOptions
				{
					IsDisablePhantomSkill = true,
					IsDisableCharacterSectionalSkill = new IDisableCharacterSectionalSkillOption
					{
						DisableJump = true,
						DisableShowClimb = true,
						DisableDodge = true,
						DisableSkill1 = true,
						DisableUltimateSkill = true,
						DisableExploreInput = true,
						DisableSwitchRole1 = true,
						DisableSwitchRole2 = true,
						DisableSwitchRole3 = true,
						DisableLock = true,
						DisableAim = true
					}
				},
				DisableSwitchRole = true
			}
		};
		enableOperationOption = new IEnableAllPlayerOperation
		{
			Type = (EPlayerOperationType)0
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Owner = ESwordControlGroundOwner.None;
		ViewId = null;
		TemporaryTimer = null;
		IsOpening = false;
		IsClosing = false;
		InputRestricted = false;
		CloseAfterOpen = false;
		PendingGameplayOpenAfterClose = false;
		PendingTemporaryDuration = 3000f;
		CloseEventListening = false;
	}

	public static void ResetStaticDefaultValue()
	{
		Owner = ESwordControlGroundOwner.None;
		ViewId = null;
		TemporaryTimer = null;
		IsOpening = false;
		IsClosing = false;
		InputRestricted = false;
		CloseAfterOpen = false;
		PendingGameplayOpenAfterClose = false;
		PendingTemporaryDuration = 3000f;
		CloseEventListening = false;
	}

	public static void OpenTemporary(float duration = 3000f)
	{
		if (Owner == ESwordControlGroundOwner.Gameplay)
		{
			LogReturn("OpenTemporary", "GameplayOwner");
			return;
		}
		if (IsClosing)
		{
			LogReturn("OpenTemporary", "Closing");
			return;
		}
		float num = NormalizeDuration(duration);
		if (Owner == ESwordControlGroundOwner.Temporary)
		{
			PendingTemporaryDuration = num;
			if (!IsOpening)
			{
				StartTemporaryTimer(num);
			}
		}
		else if (IsOpening)
		{
			LogReturn("OpenTemporary", "OpeningWithoutTemporaryOwner");
		}
		else if (UiManager.Instance.IsViewOpen(EUiViewName.SwordControlGroundView))
		{
			LogReturn("OpenTemporary", "ViewAlreadyOpenWithoutOwner");
		}
		else
		{
			Owner = ESwordControlGroundOwner.Temporary;
			IsOpening = true;
			CloseAfterOpen = false;
			PendingTemporaryDuration = num;
			UiManager.Instance.OpenView(EUiViewName.SwordControlGroundView, null, OnOpenViewFinished);
		}
	}

	public static void OpenByGameplay()
	{
		RemoveTemporaryTimer();
		if (IsClosing)
		{
			LogReturn("OpenByGameplay", "ClosingAndPendingOpen");
			PendingGameplayOpenAfterClose = true;
		}
		else if (IsOpening)
		{
			Owner = ESwordControlGroundOwner.Gameplay;
			CloseAfterOpen = false;
			LogReturn("OpenByGameplay", "OpeningAndPendingOpen");
		}
		else if (Owner == ESwordControlGroundOwner.Gameplay)
		{
			LogReturn("OpenByGameplay", "GameplayOwner");
		}
		else if (Owner == ESwordControlGroundOwner.Temporary)
		{
			Owner = ESwordControlGroundOwner.Gameplay;
			CloseAfterOpen = false;
			LogReturn("OpenByGameplay", "TemporaryOwner");
		}
		else
		{
			Owner = ESwordControlGroundOwner.Gameplay;
			IsOpening = true;
			CloseAfterOpen = false;
			UiManager.Instance.OpenView(EUiViewName.SwordControlGroundView, null, OnOpenViewFinished);
		}
	}

	public static void CloseByGameplay()
	{
		if (Owner != ESwordControlGroundOwner.Gameplay)
		{
			LogReturn("CloseByGameplay", "NotGameplayOwner");
			return;
		}
		RemoveTemporaryTimer();
		if (IsOpening && !ViewId.HasValue)
		{
			LogReturn("CloseByGameplay", "OpeningWithoutViewId");
			Owner = ESwordControlGroundOwner.None;
			CloseAfterOpen = true;
		}
		else
		{
			Owner = ESwordControlGroundOwner.None;
			CloseCurrentView();
		}
	}

	private static void OnOpenViewFinished(bool success, int viewId)
	{
		IsOpening = false;
		if (!success)
		{
			LogReturn("OnOpenViewFinished", "OpenFailed", viewId);
			ResetState();
			return;
		}
		ViewId = viewId;
		AddCloseEventListener();
		SetInputRestricted(restricted: true);
		if (CloseAfterOpen || Owner == ESwordControlGroundOwner.None)
		{
			LogReturn("OnOpenViewFinished", "CloseAfterOpen", viewId);
			CloseAfterOpen = false;
			CloseCurrentView();
		}
		else if (Owner == ESwordControlGroundOwner.Temporary)
		{
			StartTemporaryTimer(PendingTemporaryDuration);
		}
	}

	private static void StartTemporaryTimer(float duration)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		RemoveTemporaryTimer();
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__21_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				OnTemporaryTimerFinished();
			};
			_003C_003Ec._003C_003E9__21_0 = val2;
			val = val2;
		}
		TemporaryTimer = gameplayTimeInstance.Delay(val, duration, (Stat)null, "SwordControlGroundController.OpenTemporary", true, 1f);
	}

	private static void OnTemporaryTimerFinished()
	{
		TemporaryTimer = null;
		if (Owner != ESwordControlGroundOwner.Temporary)
		{
			LogReturn("OnTemporaryTimerFinished", "NotTemporaryOwner");
			return;
		}
		Owner = ESwordControlGroundOwner.None;
		CloseCurrentView();
	}

	private static void CloseCurrentView()
	{
		if (!ViewId.HasValue)
		{
			LogReturn("CloseCurrentView", "ViewIdUndefined");
			ResetState();
			return;
		}
		int viewId = ViewId.Value;
		IsClosing = true;
		UiManager.Instance.CloseViewById(viewId, (bool _) =>
		{
			if (ViewId == viewId)
			{
				ResetState();
			}
		});
	}

	private static void AddCloseEventListener()
	{
		if (!CloseEventListening)
		{
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
			CloseEventListening = true;
		}
	}

	private static void RemoveCloseEventListener()
	{
		if (CloseEventListening)
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
			CloseEventListening = false;
		}
	}

	private static void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.SwordControlGroundView) && viewId == ViewId)
		{
			bool pendingGameplayOpenAfterClose = PendingGameplayOpenAfterClose;
			ResetState();
			if (pendingGameplayOpenAfterClose)
			{
				OpenByGameplay();
			}
		}
	}

	private static void ResetState()
	{
		RemoveTemporaryTimer();
		RemoveCloseEventListener();
		Owner = ESwordControlGroundOwner.None;
		ViewId = null;
		IsOpening = false;
		IsClosing = false;
		CloseAfterOpen = false;
		PendingGameplayOpenAfterClose = false;
		PendingTemporaryDuration = 3000f;
		SetInputRestricted(restricted: false);
	}

	private static void RemoveTemporaryTimer()
	{
		TimerHandle? temporaryTimer = TemporaryTimer;
		if (temporaryTimer != null)
		{
			temporaryTimer.Remove();
		}
		TemporaryTimer = null;
	}

	private static float NormalizeDuration(float duration)
	{
		if (!(duration > 0f))
		{
			return 3000f;
		}
		return duration;
	}

	private static void SetInputRestricted(bool restricted)
	{
		if (InputRestricted != restricted)
		{
			InputRestricted = restricted;
			OperationRestrictUtils.Instance.SetOperationRestrictByOption((SetPlayerOperationRestriction)(restricted ? ((object)restrictOperationOption) : ((object)enableOperationOption)));
		}
	}

	private static void LogReturn(string method, string reason, int viewId = 0)
	{
		if (viewId == 0)
		{
			viewId = ViewId.GetValueOrDefault();
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("method", method);
		buffer[1] = ("reason", reason);
		buffer[2] = ("owner", GetOwnerName());
		buffer[3] = ("viewId", viewId);
		buffer[4] = ("isOpening", IsOpening);
		buffer[5] = ("isClosing", IsClosing);
		buffer[6] = ("closeAfterOpen", CloseAfterOpen);
		buffer[7] = ("pendingGameplayOpenAfterClose", PendingGameplayOpenAfterClose);
		instance.Info((ELogModule)33, (ELogAuthor)105, "[SwordControlGroundController]接口调用提前返回", (ReadOnlySpan<(string, object)>)buffer);
	}

	private static string GetOwnerName()
	{
		return Owner switch
		{
			ESwordControlGroundOwner.Temporary => "Temporary", 
			ESwordControlGroundOwner.Gameplay => "Gameplay", 
			_ => "None", 
		};
	}
}
