using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.LevelGamePlay.AlertArea.Logic;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.AlertArea;

[TickController(0)]
public class AlertAreaController : ControllerBase
{
	private const int ALERT_VAL_PROGRESS_INTERVAL = 1000;

	private readonly Dictionary<int, TimerHandle?> AlertValueProgressTimerHandle = new Dictionary<int, TimerHandle>();

	private readonly Dictionary<int, AiAlertValueSyncState> AiAlertValueSyncStateMap = new Dictionary<int, AiAlertValueSyncState>();

	private static AlertAreaController? _Instance;

	public static AlertAreaController Instance => _Instance;

	protected override bool OnInit()
	{
		AlertAreaTypeLogicManager.Initialize();
		return true;
	}

	protected override bool OnClear()
	{
		AlertAreaTypeLogicManager.Clear();
		List<int> list = new List<int>();
		foreach (int key in AlertValueProgressTimerHandle.Keys)
		{
			list.Add(key);
		}
		foreach (int item in list)
		{
			DisableAlertValueProgressTimer(item);
		}
		AlertValueProgressTimerHandle.Clear();
		AiAlertValueSyncStateMap.Clear();
		return true;
	}

	public void UpdateAlertDataByServerNotify(AlertAreaNotify notify)
	{
		AlertAreaModel instance = AlertAreaModel.Instance;
		foreach (int removeAreaId in notify.RemoveAreaIds)
		{
			DisableAlertValueProgressTimer(removeAreaId);
			RemoveAiAlertValueSyncState(removeAreaId);
			instance.DisableAlertArea(removeAreaId);
		}
		foreach (AlertArea alertArea in notify.AlertAreas)
		{
			if (!instance.GetAreaAlertEnabled(alertArea.AreaId))
			{
				instance.EnableAlertArea(alertArea.AreaId, alertArea.AlertValue, alertArea.EnableUi, alertArea.VisibleUi);
				if (alertArea.ChangeSpeed != 0f)
				{
					EnableAlertValueProgressTimer(alertArea.AreaId, alertArea.ChangeSpeed, 1000);
				}
				continue;
			}
			instance.UpdateAreaAlertValue(alertArea.AreaId, alertArea.AlertValue);
			instance.UpdateAreaAlertUiEnabled(alertArea.AreaId, alertArea.EnableUi);
			instance.UpdateAreaAlertUiVisible(alertArea.AreaId, alertArea.VisibleUi);
			if (alertArea.ChangeSpeed != 0f)
			{
				EnableAlertValueProgressTimer(alertArea.AreaId, alertArea.ChangeSpeed, 1000);
			}
			else
			{
				DisableAlertValueProgressTimer(alertArea.AreaId);
			}
		}
	}

	public void EnableAlertValueProgressTimer(int areaId, float deltaVal, int interval)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		DisableAlertValueProgressTimer(areaId);
		TimerHandle value = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (!AlertAreaModel.Instance.GetAreaAlertEnabled(areaId))
			{
				DisableAlertValueProgressTimer(areaId);
			}
			else
			{
				float areaAlertValue = AlertAreaModel.Instance.GetAreaAlertValue(areaId);
				AlertAreaModel.Instance.UpdateAreaAlertValue(areaId, areaAlertValue + deltaVal);
			}
		}), (float)interval, 1f, (Stat)null, (string)null, true);
		AlertValueProgressTimerHandle[areaId] = value;
	}

	public void DisableAlertValueProgressTimer(int areaId)
	{
		if (AlertValueProgressTimerHandle.TryGetValue(areaId, out TimerHandle value) && value != null)
		{
			if (TimerSystem.Instance.Has(value))
			{
				TimerSystem.Instance.Remove(value);
			}
			AlertValueProgressTimerHandle.Remove(areaId);
		}
	}

	public void SetAiAlertValue(int areaId, float value)
	{
		if (!AlertAreaModel.Instance.GetAreaAlertEnabled(areaId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AreaId", areaId);
			buffer[1] = ("IncValue", value);
			instance.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] 忽略未开启区域的AI警戒值", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			MergeAiAlertValue(areaId, value);
		}
	}

	private void MergeAiAlertValue(int areaId, float value)
	{
		if (value == 0f)
		{
			return;
		}
		if (AiAlertValueSyncStateMap.TryGetValue(areaId, out AiAlertValueSyncState value2))
		{
			value2.PendingValue += value;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AreaId", areaId);
			buffer[1] = ("PendingValue", value2.PendingValue);
			instance.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] 创建AI警戒值同步状态，合并增量", (ReadOnlySpan<(string, object)>)buffer);
			if (value2.PendingValue == 0f && !value2.IsRequesting)
			{
				Log.Instance.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] AI警戒值增量抵消", new ReadOnlySpan<(string, object)>(("AreaId", (object)areaId)));
				AiAlertValueSyncStateMap.Remove(areaId);
			}
		}
		else
		{
			AiAlertValueSyncStateMap[areaId] = new AiAlertValueSyncState
			{
				PendingValue = value,
				IsRequesting = false
			};
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("AreaId", areaId);
			buffer2[1] = ("PendingValue", value);
			instance2.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] 创建AI警戒值同步状态", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private void RemoveAiAlertValueSyncState(int areaId)
	{
		if (AiAlertValueSyncStateMap.TryGetValue(areaId, out AiAlertValueSyncState value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("AreaId", areaId);
			buffer[1] = ("PendingValue", value.PendingValue);
			buffer[2] = ("IsRequesting", value.IsRequesting);
			instance.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] 区域关闭，清理AI警戒值同步状态", (ReadOnlySpan<(string, object)>)buffer);
			AiAlertValueSyncStateMap.Remove(areaId);
		}
	}

	private void NotifyServerAiAlertValue(int areaId, float value, AiAlertValueSyncState syncState)
	{
		SetAiAlertValueRequest val = SetAiAlertValueRequest.Create();
		val.AreaId = areaId;
		val.IncValue = value;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AreaId", areaId);
		buffer[1] = ("RequestValue", value);
		instance.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] 发送AI警戒值同步请求", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)23322, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			SetAiAlertValueResponse val2 = (SetAiAlertValueResponse)msg;
			if (!AiAlertValueSyncStateMap.TryGetValue(areaId, out AiAlertValueSyncState value2) || value2 != syncState)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("AreaId", areaId);
				buffer2[1] = ("RequestValue", value);
				instance2.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] 忽略失效的AI警戒值同步回调", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				syncState.IsRequesting = false;
				if (val2 == null)
				{
					if (AlertAreaModel.Instance.GetAreaAlertEnabled(areaId))
					{
						syncState.PendingValue += value;
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("AreaId", areaId);
						buffer3[1] = ("RequestValue", value);
						buffer3[2] = ("PendingValue", syncState.PendingValue);
						instance3.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] AI警戒值同步无响应，重新合并", (ReadOnlySpan<(string, object)>)buffer3);
					}
					else
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("AreaId", areaId);
						buffer4[1] = ("RequestValue", value);
						instance4.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] AI警戒值同步无响应，区域已关闭不再重试", (ReadOnlySpan<(string, object)>)buffer4);
					}
				}
				else if ((int)val2.ErrorCode != 0)
				{
					Log instance5 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
					buffer5[0] = ("AreaId", areaId);
					buffer5[1] = ("RequestValue", value);
					buffer5[2] = ("ErrorCode", val2.ErrorCode);
					buffer5[3] = ("PendingValue", syncState.PendingValue);
					instance5.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] AI警戒值同步失败", (ReadOnlySpan<(string, object)>)buffer5);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28063);
				}
				else
				{
					Log instance6 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer6 = default;
					buffer6[0] = ("AreaId", areaId);
					buffer6[1] = ("RequestValue", value);
					buffer6[2] = ("PendingValue", syncState.PendingValue);
					instance6.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] AI警戒值同步成功", (ReadOnlySpan<(string, object)>)buffer6);
				}
				if (!AlertAreaModel.Instance.GetAreaAlertEnabled(areaId) || syncState.PendingValue == 0f)
				{
					AiAlertValueSyncStateMap.Remove(areaId);
				}
			}
		}), 0);
	}

	protected override void OnTick(float delta)
	{
		foreach (var (num2, aiAlertValueSyncState2) in NoLinq.ToList<KeyValuePair<int, AiAlertValueSyncState>>((IEnumerable<KeyValuePair<int, AiAlertValueSyncState>>)AiAlertValueSyncStateMap))
		{
			if (!AlertAreaModel.Instance.GetAreaAlertEnabled(num2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("AreaId", num2);
				buffer[1] = ("PendingValue", aiAlertValueSyncState2.PendingValue);
				buffer[2] = ("IsRequesting", aiAlertValueSyncState2.IsRequesting);
				instance.Info((ELogModule)110, (ELogAuthor)10, "[区域警戒] Tick发现区域已关闭，丢弃AI警戒值同步状态", (ReadOnlySpan<(string, object)>)buffer);
				AiAlertValueSyncStateMap.Remove(num2);
			}
			else if (!aiAlertValueSyncState2.IsRequesting)
			{
				if (aiAlertValueSyncState2.PendingValue == 0f)
				{
					AiAlertValueSyncStateMap.Remove(num2);
					continue;
				}
				float pendingValue = aiAlertValueSyncState2.PendingValue;
				aiAlertValueSyncState2.PendingValue = 0f;
				aiAlertValueSyncState2.IsRequesting = true;
				NotifyServerAiAlertValue(num2, pendingValue, aiAlertValueSyncState2);
			}
		}
	}

	public static AlertAreaController GetOrCreateInstance()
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
		_Instance = new AlertAreaController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AlertAreaController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
