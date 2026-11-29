using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.GenericPrompt.CountDown;

public class CountDownTipService : Singleton
{
	private sealed class ActiveTip
	{
		public bool FinishRequested;

		public bool ForceCloseRequested;

		public bool HasPending;

		public Action? OnClosed;

		public float PendingRemain;

		public ICountDownTipView? View;

		public EUiViewName ViewName;
	}

	private readonly Dictionary<int, ActiveTip> ActiveTips = new Dictionary<int, ActiveTip>();

	private int NextId = 1;

	private static CountDownTipService? _instance;

	public static CountDownTipService Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CountDownTipService();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public CountDownTipHandle Open(in CountDownTipOpenReq req)
	{
		CountDownTipStyleDef countDownTipStyleDef = CountDownTipStyleDefine.Get(req.Style);
		if (countDownTipStyleDef == null)
		{
			return CountDownTipHandle.Invalid;
		}
		CountDownTipHandle handle = new CountDownTipHandle
		{
			Id = NextId++
		};
		ActiveTip value = new ActiveTip
		{
			ViewName = countDownTipStyleDef.ViewName,
			PendingRemain = req.RemainSec,
			HasPending = true,
			FinishRequested = (req.RemainSec <= 0f),
			OnClosed = req.OnClosed
		};
		ActiveTips[handle.Id] = value;
		CountDownFloatTipParam param = new CountDownFloatTipParam
		{
			Style = req.Style,
			TidTip = req.TidTip,
			RemainSec = req.RemainSec,
			Handle = handle
		};
		UiManager.Instance.OpenView(countDownTipStyleDef.ViewName, param, (bool success, int viewId) =>
		{
			OnViewOpened(handle.Id, success, viewId);
		});
		if (!ActiveTips.ContainsKey(handle.Id))
		{
			return CountDownTipHandle.Invalid;
		}
		return handle;
	}

	public void Update(CountDownTipHandle handle, float remainSec)
	{
		if (ActiveTips.TryGetValue(handle.Id, out ActiveTip value) && !value.FinishRequested && !value.ForceCloseRequested)
		{
			value.PendingRemain = remainSec;
			value.HasPending = true;
			if (value.View != null)
			{
				value.View.SetRemainTime(remainSec);
				value.HasPending = false;
			}
			if (remainSec <= 0f)
			{
				CloseAfterFinish(handle);
			}
		}
	}

	public void BindView(CountDownTipHandle handle, ICountDownTipView view)
	{
		if (!ActiveTips.TryGetValue(handle.Id, out ActiveTip value) || value.ForceCloseRequested)
		{
			view.CloseTip(force: true);
			return;
		}
		value.View = view;
		view.SetRemainTime(value.PendingRemain);
		value.HasPending = false;
		if (value.FinishRequested)
		{
			view.CloseTip(force: false);
		}
	}

	public void Close(CountDownTipHandle handle)
	{
		CloseInternal(handle, force: true);
	}

	public void CloseAfterFinish(CountDownTipHandle handle)
	{
		CloseInternal(handle, force: false);
	}

	private void CloseInternal(CountDownTipHandle handle, bool force)
	{
		if (!ActiveTips.TryGetValue(handle.Id, out ActiveTip value) || value.ForceCloseRequested)
		{
			return;
		}
		if (!force)
		{
			if (!value.FinishRequested)
			{
				value.FinishRequested = true;
				value.View?.CloseTip(force: false);
			}
			return;
		}
		value.ForceCloseRequested = true;
		try
		{
			CloseViewImplement(handle, value, force: true);
		}
		finally
		{
			NotifyViewClosed(handle);
		}
	}

	public void NotifyViewClosed(CountDownTipHandle handle)
	{
		if (ActiveTips.Remove(handle.Id, out ActiveTip value))
		{
			value.OnClosed?.Invoke();
		}
	}

	private static void CloseViewImplement(CountDownTipHandle handle, ActiveTip activeTip, bool force)
	{
		if (activeTip.View != null)
		{
			activeTip.View.CloseTip(force);
		}
		else
		{
			if (!UiManager.Instance.GetNameToViewSetMap().TryGetValue(activeTip.ViewName, out HashSet<UiViewBase> value))
			{
				return;
			}
			foreach (UiViewBase item in value)
			{
				if (item.OpenParam is CountDownFloatTipParam { Handle: var handle2 } && handle2.Id == handle.Id && item is ICountDownTipView countDownTipView)
				{
					countDownTipView.CloseTip(force);
					break;
				}
			}
		}
	}

	private void OnViewOpened(int handleId, bool success, int viewId)
	{
		if (!ActiveTips.TryGetValue(handleId, out ActiveTip value))
		{
			if (success && UiManager.Instance.GetView(viewId) is CountDownFloatTipViewBase { OpenParam: CountDownFloatTipParam { Handle: var handle } } countDownFloatTipViewBase && handle.Id == handleId)
			{
				countDownFloatTipViewBase.CloseTip(force: true);
			}
		}
		else if (!success)
		{
			NotifyViewClosed(new CountDownTipHandle
			{
				Id = handleId
			});
		}
		else if (value.View == null)
		{
			if (UiManager.Instance.GetView(viewId) is ICountDownTipView view)
			{
				BindView(new CountDownTipHandle
				{
					Id = handleId
				}, view);
			}
		}
		else if (value.HasPending)
		{
			value.View.SetRemainTime(value.PendingRemain);
			value.HasPending = false;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CountDownTipService? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CountDownTipService()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
