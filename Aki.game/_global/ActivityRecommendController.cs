using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityRecommendController : ControllerBase
{
	private static ActivityRecommendController? _Instance;

	public static ActivityRecommendController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25568, (Action<IMessage, CallbackStatus>)OnReceiveActivityRecommendNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25568);
	}

	public void OpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRecommendView);
	}

	private void OnReceiveActivityRecommendNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ActivityRecommendNotify val = (ActivityRecommendNotify)msg;
		IReadOnlyList<ActivityRecommendOnePb> recommends = (IReadOnlyList<ActivityRecommendOnePb>)val.Recommends;
		IReadOnlyList<ActivityRecommendOnePb> recommendFallback = recommends ?? new List<ActivityRecommendOnePb>();
		ActivityRecommendModel.Instance?.SetRecommendFallback(recommendFallback);
		long redDotStartTimeLatest = val.RedDotStartTimeLatest;
		ActivityRecommendModel.Instance?.SetRedDotStartTimeLatest(redDotStartTimeLatest);
		EventSystem.Instance.Emit(EEventName.RefreshActivityRecommendRedDot);
	}

	public static ActivityRecommendController GetOrCreateInstance()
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
		_Instance = new ActivityRecommendController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRecommendController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
