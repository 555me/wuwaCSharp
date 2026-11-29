using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Plot;

[Controller(0)]
public class AnimatedScreenTextController : ControllerBase
{
	private AnimatedScreenTextParams? PendingParams;

	private bool IsClosing;

	private bool UiTextDebugEnableInternal;

	private float? UiTextDebugFixedDurationInternal;

	private bool UiTextDebugShowWidthHeightRatioInternal;

	private static AnimatedScreenTextController? _Instance;

	public bool UiTextDebugEnable => UiTextDebugEnableInternal;

	public float? UiTextDebugFixedDuration => UiTextDebugFixedDurationInternal;

	public bool UiTextDebugShowWidthHeightRatio => UiTextDebugShowWidthHeightRatioInternal;

	public static AnimatedScreenTextController Instance => _Instance;

	protected override bool OnInit()
	{
		PendingParams = null;
		IsClosing = false;
		UiTextDebugEnableInternal = false;
		UiTextDebugFixedDurationInternal = null;
		UiTextDebugShowWidthHeightRatioInternal = false;
		return true;
	}

	public (SetPlotMode PlotMode, ShowTalk ShowTalk)? ParseFlow(PlayFlow flow)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flow.FlowListName, flow.FlowId, flow.StateId);
		if (flowStateActions == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", flow.FlowListName);
			buffer[1] = ("FlowId", flow.FlowId);
			buffer[2] = ("StateId", flow.StateId);
			instance.Error((ELogModule)115, (ELogAuthor)117, "[AnimatedScreenTextController] 获取TalkItem失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		SetPlotMode val = null;
		ShowTalk val2 = null;
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name == 80)
			{
				ActionParams val3 = item.Params;
				val = (SetPlotMode)(object)((val3 is SetPlotMode) ? val3 : null);
			}
			if ((int)item.Name == 86)
			{
				ActionParams val4 = item.Params;
				val2 = (ShowTalk)(object)((val4 is ShowTalk) ? val4 : null);
			}
		}
		if (val == null || val2 == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("FlowListName", flow.FlowListName);
			buffer2[1] = ("FlowId", flow.FlowId);
			buffer2[2] = ("StateId", flow.StateId);
			instance2.Error((ELogModule)115, (ELogAuthor)117, "[AnimatedScreenTextController] 字幕流程缺少SetPlotMode或ShowTalk", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		return (val, val2);
	}

	public void PlayByFlow(PlayFlow flow)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		(SetPlotMode, ShowTalk)? tuple = ParseFlow(flow);
		if (tuple.HasValue)
		{
			IPlotModeUiStyleLevelD uiStyle = tuple.Value.Item1.UiStyle;
			IUiStyleBaseOfLevelD val = ((uiStyle != null) ? uiStyle.UiStyle : null);
			if (val == null || (int)val.Type != 1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("FlowListName", flow.FlowListName);
				buffer[1] = ("FlowId", flow.FlowId);
				buffer[2] = ("StateId", flow.StateId);
				instance.Error((ELogModule)115, (ELogAuthor)117, "[AnimatedScreenTextController] 字幕流程缺少钢琴玩法UI样式", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				IUiStylePlayPianoOfLevelD uiStyle2 = (IUiStylePlayPianoOfLevelD)val;
				Play(new AnimatedScreenTextParams(tuple.Value.Item2.TalkItems, uiStyle2));
			}
		}
	}

	public void Play(AnimatedScreenTextParams @params)
	{
		AnimatedScreenTextView animatedScreenTextView = UiManager.Instance.GetViewByName(EUiViewName.AnimatedScreenTextView) as AnimatedScreenTextView;
		if (animatedScreenTextView != null && animatedScreenTextView.TryEnqueue(@params))
		{
			return;
		}
		PendingParams = @params;
		if (!IsClosing)
		{
			if (animatedScreenTextView != null)
			{
				CloseView(animatedScreenTextView);
			}
			else
			{
				OpenPendingView();
			}
		}
	}

	public void Stop()
	{
		PendingParams = null;
		if (!IsClosing)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.AnimatedScreenTextView);
			if (viewByName != null)
			{
				CloseView(viewByName);
			}
		}
	}

	private void CloseView(UiViewBase view)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IsClosing = true;
		if (view.ClosePromise != null)
		{
			UniTaskExtensions.ContinueWith(view.ClosePromise.Promise, (Action)OnViewClosed);
			return;
		}
		UiManager.Instance.CloseViewById(view.GetViewId(), (bool _) =>
		{
			OnViewClosed();
		});
	}

	private void OnViewClosed()
	{
		IsClosing = false;
		OpenPendingView();
	}

	private void OpenPendingView()
	{
		AnimatedScreenTextParams pendingParams = PendingParams;
		PendingParams = null;
		if (pendingParams != null)
		{
			UiManager.Instance.OpenView(EUiViewName.AnimatedScreenTextView, pendingParams);
		}
	}

	protected override bool OnLeaveLevel()
	{
		IsClosing = false;
		PendingParams = null;
		return true;
	}

	protected override bool OnClear()
	{
		IsClosing = false;
		PendingParams = null;
		UiTextDebugEnableInternal = false;
		UiTextDebugFixedDurationInternal = null;
		UiTextDebugShowWidthHeightRatioInternal = false;
		return true;
	}

	public void SetUiTextDebugEnable(bool enable, float duration)
	{
		UiTextDebugEnableInternal = enable;
		UiTextDebugFixedDurationInternal = duration * 1000f;
		EventSystem.Instance.EmitWithTarget(this, EEventName.OnUiTextEnableUseDebugFixedDuration, enable, UiTextDebugFixedDurationInternal.Value);
	}

	public void SetUiTextDebugShowWidthHeightRatio(bool enable)
	{
		UiTextDebugShowWidthHeightRatioInternal = enable;
	}

	public static AnimatedScreenTextController GetOrCreateInstance()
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
		_Instance = new AnimatedScreenTextController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnimatedScreenTextController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
