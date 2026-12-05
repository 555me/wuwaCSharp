using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Hourglass;

[Model(0)]
public class QteHourglassModel : ModelBase
{
	private QteHourglassView? BoundView;

	private bool IsActive;

	private int OpenToken;

	private readonly HashSet<int> GameplayQteIds = new HashSet<int>();

	private readonly List<IQteHourglassCompletedQteInfo> CompletedQteInfos = new List<IQteHourglassCompletedQteInfo>();

	private readonly HashSet<int> CompletedQteHandleIds = new HashSet<int>();

	private static QteHourglassModel? _Instance;

	public static QteHourglassModel Instance => _Instance;

	public void OpenGameplay(IQteHourglass config)
	{
		CloseGameplay();
		IsActive = true;
		OpenToken++;
		int openToken = OpenToken;
		RefreshGameplayQteIds(config);
		StartListen();
		HourglassOpenParam param = new HourglassOpenParam
		{
			Config = config,
			AutoStartQte = false
		};
		UiManager.Instance.OpenView(EUiViewName.QteHourglassView, param, (bool success, int viewId) =>
		{
			if (OpenToken != openToken || !IsActive)
			{
				if (success && UiManager.Instance.IsViewOpen(EUiViewName.QteHourglassView))
				{
					UiManager.Instance.CloseView(EUiViewName.QteHourglassView);
				}
			}
			else if (!success)
			{
				Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "[QteHourglassModel] 打开界面失败", default(ReadOnlySpan<(string, object)>));
				StopListen();
				ResetRuntimeState();
			}
			else
			{
				BoundView = UiManager.Instance.GetView(viewId) as QteHourglassView;
				FlushCompletedQteInfos();
			}
		});
	}

	public void CloseGameplay()
	{
		bool flag = UiManager.Instance.IsViewOpen(EUiViewName.QteHourglassView);
		OpenToken++;
		StopListen();
		ResetRuntimeState();
		if (flag)
		{
			UiManager.Instance.CloseView(EUiViewName.QteHourglassView);
		}
	}

	protected override bool OnClear()
	{
		CloseGameplay();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		CloseGameplay();
		return true;
	}

	protected override bool OnChangeMode()
	{
		CloseGameplay();
		return true;
	}

	private void StartListen()
	{
		if (!EventSystem.Instance.Has<int?>(EEventName.CommonQteEnd, OnCommonQteEnd))
		{
			EventSystem.Instance.Add<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		}
		if (!EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseView))
		{
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		}
	}

	private void StopListen()
	{
		if (EventSystem.Instance.Has<int?>(EEventName.CommonQteEnd, OnCommonQteEnd))
		{
			EventSystem.Instance.Remove<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		}
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		}
	}

	private void RefreshGameplayQteIds(IQteHourglass config)
	{
		GameplayQteIds.Clear();
		if (config.QteConfigs == null)
		{
			return;
		}
		foreach (IQteHourglassConfig qteConfig in config.QteConfigs)
		{
			GameplayQteIds.Add(qteConfig.QteId);
		}
	}

	private void OnCommonQteEnd(int? handleId)
	{
		if (IsActive && handleId.HasValue && !CompletedQteHandleIds.Contains(handleId.Value))
		{
			CommonQteContextBase commonQteContextBase = CommonQteModel.Instance?.GetQteContext(handleId.Value);
			if (commonQteContextBase != null && GameplayQteIds.Contains(commonQteContextBase.QteId))
			{
				IQteHourglassCompletedQteInfo qteHourglassCompletedQteInfo = CreateCompletedQteInfo(commonQteContextBase);
				CompletedQteHandleIds.Add(handleId.Value);
				CompletedQteInfos.Add(qteHourglassCompletedQteInfo);
				BoundView?.NotifyCommonQteCompleted(qteHourglassCompletedQteInfo);
			}
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.QteHourglassView) && IsActive)
		{
			OpenToken++;
			StopListen();
			ResetRuntimeState();
		}
	}

	private void FlushCompletedQteInfos()
	{
		foreach (IQteHourglassCompletedQteInfo completedQteInfo in CompletedQteInfos)
		{
			BoundView?.NotifyCommonQteCompleted(completedQteInfo);
		}
	}

	private void ResetRuntimeState()
	{
		BoundView = null;
		IsActive = false;
		GameplayQteIds.Clear();
		CompletedQteInfos.Clear();
		CompletedQteHandleIds.Clear();
	}

	private IQteHourglassCompletedQteInfo CreateCompletedQteInfo(CommonQteContextBase context)
	{
		return new QteHourglassCompletedQteInfo
		{
			HandleId = context.HandleId,
			QteId = context.QteId,
			IsSuccess = context.IsSuccess(),
			IsFail = context.IsFail(),
			StartPos = GetQteStartPos(context)
		};
	}

	private Vector? GetQteStartPos(CommonQteContextBase context)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AActor uiActor = context.UiActor;
		if (uiActor == null)
		{
			return null;
		}
		AActor obj = ((uiActor is AUIBaseActor) ? uiActor : null);
		UUIItem val = ((obj != null) ? ((AUIBaseActor)obj).GetUIItem() : null);
		if (val == null)
		{
			return null;
		}
		return Vector.Create((IVector)(object)val.GetUIWorldPosition());
	}

	public static QteHourglassModel GetOrCreateInstance()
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
		_Instance = new QteHourglassModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QteHourglassModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
