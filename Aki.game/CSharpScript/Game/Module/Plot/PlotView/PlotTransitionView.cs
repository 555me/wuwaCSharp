using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotTransitionView(UiViewInfo info) : UiViewBase(info)
{
	private enum ETextAnimMode
	{
		None,
		TypeWriter,
		Fade,
		MultiLineTypeWriter,
		MultiLineFade
	}

	private class EPlotTransitionView
	{
		public const int Text = 0;

		public const int TexBg = 1;

		public const int TexContent = 2;

		public const int BtnNextPage = 3;

		public const int PnlFull = 4;

		public const int PnlState = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTransitionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTransitionView plotTransitionView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				if (plotTransitionView.ViewInfo?.Name == EUiViewName.FadeLoadingView)
				{
					UniTask val2 = plotTransitionView.PlaySequenceAsync("Close01");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTransitionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTransitionView plotTransitionView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				if (plotTransitionView.ViewInfo?.Name == EUiViewName.FadeLoadingView)
				{
					UniTask val2 = plotTransitionView.PlaySequenceAsync("Start01");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float TYPEWRITERRANGE = 0.01f;

	private const float FADEOUTRANGE = 9999f;

	private const float FADEMAXTIME = 30f;

	private const int PLAY_FLAG = 8;

	private UUIEffectTextAnimation? TextAnimDataComp;

	private ULGUIPlayTweenComponent? TextPlayTweenComp;

	private ULGUIPlayTweenComponent? TexturePlayTweenComp;

	private TimerHandle? TextShowDelayId;

	private TimerHandle? TextAnimDelayId;

	private TimerHandle? FadeDelayId;

	private float? TextTime = 0f;

	private PlotCenterText? CenterText;

	private Action? Callback;

	private readonly PlayResult PlotPlayEventResult = new PlayResult();

	private ETextAnimMode AnimMode;

	private float OneLineTime;

	private float FadeOutTime;

	private int CurLine = 1;

	private int LineCount = 1;

	private float Speed;

	private List<int>? LineNumArray;

	private TimerHandle? WaitingSkipTimerId;

	private FLGUIPlayTweenCompleteDynamicDelegate? TextPlayTweenEndCb;

	private FLGUIDelegateHandleWrapper? TextPlayTweenEndCbWrapper;

	private IPostAkEventType? TalkEndAkEvent;

	private bool HasBindFullClickContinue;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBtnSkipClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		string text = OpenParam as string;
		UActorComponent componentByClass = ((UActorComponent)GetText(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)GetTexture(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TexturePlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		UActorComponent componentByClass3 = ((UActorComponent)GetText(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		TextAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass3 is UUIEffectTextAnimation) ? componentByClass3 : null);
		TextPlayTweenEndCb = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnMultiLineTextPlayTweenEnd));
		TextPlayTweenEndCbWrapper = TextPlayTweenComp.GetPlayTween().RegisterOnComplete(ref TextPlayTweenEndCb);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		if (GameModeModel.Instance.UseShowCenterText)
		{
			GetItem(5).SetUIActive(true);
			SetNextPageButtonActive(isActive: false);
		}
		else if (TeleportModel.Instance.IsTeleport || GameModeModel.Instance.PlayTravelMp4)
		{
			GetItem(5).SetUIActive(true);
			SetNextPageButtonActive(isActive: false);
			((UUIItem)GetText(0)).SetUIActive(false);
		}
		else
		{
			GetItem(5).SetUIActive(false);
		}
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? text;
			UUIText text3 = GetText(0);
			text3.SetText(text2, true);
			((UUIItem)text3).SetAnchorVAlign((UIAnchorVerticalAlign)2);
			((UUIItem)text3).SetPivot(Vector2D.Create(0.5, 0.5).ToUeVector2D(false));
			text3.SetParagraphHorizontalAlignment((UITextParagraphHorizontalAlign)1);
			((UUIItem)text3).SetAnchorOffsetX(0f);
			((UUIItem)text3).SetAnchorOffsetY(0f);
			float centerTextFontSizeMiddle = PlotModel.Instance.PlotGlobalConfig.CenterTextFontSizeMiddle;
			if (centerTextFontSizeMiddle > 0f)
			{
				text3.SetFontSize(centerTextFontSizeMiddle);
			}
			TextAnimDataComp.SetSelectorOffset(0f);
			((UUIItem)text3).SetUIActive(true);
			SetNextPageButtonActive(isActive: false);
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__31))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__32))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ExecuteCallBack()
	{
		if (Callback != null)
		{
			Action? callback = Callback;
			Callback = null;
			callback();
		}
	}

	private void OnTextPlayTweenEnd()
	{
		if (AnimMode != ETextAnimMode.MultiLineFade && AnimMode != ETextAnimMode.MultiLineTypeWriter)
		{
			float textTimer = ((TextTime != 0f && TextTime.HasValue) ? TextTime.Value : PlotModel.Instance.PlotGlobalConfig.EndWaitTimeCenterText);
			SetTextTimer(textTimer);
		}
	}

	private void OnMultiLineTextPlayTweenEnd()
	{
		if (AnimMode == ETextAnimMode.MultiLineFade || AnimMode == ETextAnimMode.MultiLineTypeWriter)
		{
			float endWaitTimeCenterText = PlotModel.Instance.PlotGlobalConfig.EndWaitTimeCenterText;
			SetTextTimer(endWaitTimeCenterText);
		}
	}

	private void SetTextTimer(float delayTime)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		if (TextShowDelayId != null)
		{
			TimerSystem.Instance.Remove(TextShowDelayId);
		}
		TextShowDelayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TextShowDelayId = null;
			ClearAudio();
			((UUIItem)GetText(0)).SetUIActive(false);
			((UUIItem)GetTexture(2)).SetUIActive(false);
			ExecuteCallBack();
		}), (float)TimeUtil.Instance.SetTimeMillisecond(delayTime), (Stat)null, (string)null, true, 1f);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPlotTransitionRemoveCallback, (Action)RemoveCallback);
		EventSystem.Instance.Add(EEventName.UpdatePlotCenterText, (Action)OnUpdatePlotCenterText);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPlotTransitionRemoveCallback, (Action)RemoveCallback);
		EventSystem.Instance.Remove(EEventName.UpdatePlotCenterText, (Action)OnUpdatePlotCenterText);
	}

	protected override void OnBeforeHide()
	{
		SetNextPageButtonActive(isActive: false);
	}

	private void RemoveCallback()
	{
		Callback = null;
	}

	private void OnUpdatePlotCenterText()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		PlotCenterText plotCenterText = (CenterText = PlotModel.Instance.CenterText);
		if (!string.IsNullOrEmpty(plotCenterText.Text))
		{
			string text = PlotModel.Instance.PlotTextReplacer.Replace(plotCenterText.Text);
			UUIText? text2 = GetText(0);
			text2.SetText(text, true);
			((UUIItem)text2).SetUIActive(true);
			SetTextOverflowType();
			SetTextAlign();
			SetTextFontSize();
			SetTextAnimMode(text.Length);
		}
		else
		{
			UUIText? text3 = GetText(0);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
		}
		string text4 = "";
		float num = 0f;
		bool? flag = false;
		if (plotCenterText.Config.HasValue)
		{
			if (plotCenterText.Config.Value.IsT1)
			{
				text4 = plotCenterText.Config.Value.AsT1.BgImageId;
				num = plotCenterText.Config.Value.AsT1.TotalTime.GetValueOrDefault();
				flag = plotCenterText.Config.Value.AsT1.IsManualNext;
			}
			else if (plotCenterText.Config.Value.IsT2)
			{
				text4 = plotCenterText.Config.Value.AsT2.BgImageId;
				num = plotCenterText.Config.Value.AsT2.TotalTime.GetValueOrDefault();
				flag = plotCenterText.Config.Value.AsT2.IsManualNext;
			}
		}
		if (!string.IsNullOrEmpty(text4))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text4);
			ResourceSystem.Instance.LoadAsync<UTexture>(resourcePath, (Action<UTexture, string>)((UTexture? loadObject, string _) =>
			{
				if (loadObject != null && ((UnrealObject)loadObject).IsValid())
				{
					((UUITextureBase)GetTexture(2)).SetTexture(loadObject);
					((UUIItem)GetTexture(2)).SetUIActive(true);
				}
			}), 100, "js_undefined");
		}
		if (GameModeModel.Instance.UseShowCenterText)
		{
			TextTime = 999f;
			PlayAudio();
			((UUIItem)GetTexture(2)).SetUIActive(true);
			Callback = plotCenterText.Callback;
			if (plotCenterText.Config.HasValue && num > 0f)
			{
				TextTime = num;
				OnTextPlayTweenEnd();
			}
			else
			{
				ExecuteCallBack();
			}
			PlotModel.Instance.CenterText.Clear();
			return;
		}
		SetNextPageButtonActive(flag == true);
		ExecuteCallBack();
		Callback = plotCenterText.Callback;
		if (plotCenterText.AutoClose)
		{
			if (!TextTime.HasValue)
			{
				TextTime = num;
			}
			OnTextPlayTweenEnd();
		}
		if (!string.IsNullOrEmpty(CenterText.AudioId))
		{
			PlayAudio();
		}
		else
		{
			PlayTone();
		}
		PlayAkEvent(CenterText.TalkAkEvent);
		TalkEndAkEvent = CenterText.TalkEndAkEvent;
		PlotModel.Instance.CenterText.Clear();
	}

	private void PlayTone()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (CenterText?.UniversalTone == null)
		{
			return;
		}
		int valueOrDefault = CenterText.UniversalTone.TimberId.GetValueOrDefault();
		int universalToneId = CenterText.UniversalTone.UniversalToneId;
		if (valueOrDefault > 0 && universalToneId > 0)
		{
			Nullable config = ConfigInterjectionByTimberIdAndUniversalToneId.GetConfig(valueOrDefault, universalToneId, true);
			if (config.HasValue)
			{
				PlayTalkInterjection(config.Value);
				return;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("timberId", valueOrDefault);
		buffer[1] = ("universalToneId", universalToneId);
		instance.Warn((ELogModule)115, (ELogAuthor)27, "通用语气配置无法获取，策划检查配置", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void PlayTalkInterjection(Interjection config)
	{
		AudioController.Instance.PostEventByUi(config.AkEvent, PlotPlayEventResult, (int?)8, (FOnAkPostEventCallback)null);
	}

	private void PlayAkEvent(IPostAkEventType? config)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		if (config == null)
		{
			return;
		}
		string text = "";
		EPostAkEvent type = config.Type;
		switch ((int)type)
		{
		case 1:
			text = ((IPostAkEventTargeted)config).AkEvent;
			break;
		case 0:
			text = ((IPostAkEventGlobal)config).AkEvent;
			break;
		case 2:
			text = ((IPostAkEventMap)config).AkEvent;
			break;
		case 3:
			text = ((IPostAkEventMusicSubtitle)config).AkEvent;
			break;
		}
		text = AudioSystem.Instance.parseAudioEventPath(text);
		if ((int)config.Type == 0)
		{
			AudioSystem.Instance.PostEvent(text);
		}
		else if ((int)config.Type == 1)
		{
			int entityId = ((IPostAkEventTargeted)((config is IPostAkEventTargeted) ? config : null)).EntityId;
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			AActor val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioSystem.Instance.PostEvent(text, val, (Nullable)null);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		SetNextPageButtonActive(isActive: false);
		TextPlayTweenComp.GetPlayTween().UnregisterOnComplete(ref TextPlayTweenEndCbWrapper);
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnMultiLineTextPlayTweenEnd));
		TextPlayTweenEndCb = null;
		if (TextShowDelayId != null)
		{
			TimerSystem.Instance.Remove(TextShowDelayId);
			TextShowDelayId = null;
		}
		if (TextAnimDelayId != null)
		{
			TimerSystem.Instance.Remove(TextAnimDelayId);
			TextAnimDelayId = null;
		}
		if (WaitingSkipTimerId != null)
		{
			TimerSystem.Instance.Remove(WaitingSkipTimerId);
			WaitingSkipTimerId = null;
		}
		ExecuteCallBack();
		CenterText = null;
		LineNumArray = null;
		TalkEndAkEvent = null;
	}

	private void SetTweenAndPlay(bool isReverse, float time)
	{
		ULGUIPlayTween playTween = TextPlayTweenComp.GetPlayTween();
		ULGUIPlayTween obj = ((playTween is ULGUIPlayTween_Float) ? playTween : null);
		((ULGUIPlayTween_Float)obj).from = (isReverse ? 1f : 0f);
		((ULGUIPlayTween_Float)obj).to = (isReverse ? 0f : 1f);
		obj.duration = time;
		TextPlayTweenComp.Play();
	}

	private void SetTweenPauseOrResume(bool isPause)
	{
		ULGUIPlayTween playTween = TextPlayTweenComp.GetPlayTween();
		ULGUIPlayTween obj = ((playTween is ULGUIPlayTween_Float) ? playTween : null);
		ULTweener val = ((obj != null) ? obj.GetTweener() : null);
		if (val != null)
		{
			if (isPause)
			{
				val.Pause();
				PauseOrResumeAudio(isPause: true);
			}
			else
			{
				val.Resume();
				PauseOrResumeAudio(isPause: false);
			}
		}
	}

	private void Fade(bool isReverse, float fadeTime)
	{
		ULGUIPlayTween playTween = TexturePlayTweenComp.GetPlayTween();
		ULGUIPlayTween obj = ((playTween is ULGUIPlayTween_Float) ? playTween : null);
		((ULGUIPlayTween_Float)obj).from = (isReverse ? ((UUIItem)GetTexture(1)).GetAlpha() : 0f);
		((ULGUIPlayTween_Float)obj).to = (isReverse ? 0f : 1f);
		obj.duration = fadeTime;
		TexturePlayTweenComp.Play();
	}

	private void PlayAudio()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (string.IsNullOrEmpty(CenterText.AudioId) ? ((Nullable)null) : ConfigPlotAudioById.GetConfig(CenterText.AudioId, true));
		if (val.HasValue)
		{
			PlayAudioInner(val.Value);
		}
	}

	private void PlayAudioInner(PlotAudio config)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable config2 = ConfigExternalSourceSettingById.GetConfig(config.ExternalSourceSetting, true);
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config);
		AudioController instance = AudioController.Instance;
		ExternalSourceSetting value = config2.Value;
		string subtitleEvent = value.SubtitleEvent;
		value = config2.Value;
		instance.PostEventByExternalSourcesByUi(subtitleEvent, externalSourcesMediaName, value.SubtitleSrc, PlotPlayEventResult, (Action)null, (int?)8, (FOnAkPostEventCallback)null);
	}

	private void PauseOrResumeAudio(bool isPause)
	{
		if (PlotPlayEventResult == null)
		{
			return;
		}
		if (isPause)
		{
			foreach (int playingId in PlotPlayEventResult.PlayingIds)
			{
				AudioController.Instance.PauseAudioByPlayId(playingId);
			}
			return;
		}
		foreach (int playingId2 in PlotPlayEventResult.PlayingIds)
		{
			AudioController.Instance.ResumeAudioByPlayId(playingId2);
		}
	}

	private void ClearAudio()
	{
		PlayAkEvent(TalkEndAkEvent);
		TalkEndAkEvent = null;
		AudioController.Instance.StopEvent(PlotPlayEventResult, true, (int?)null);
	}

	private void SetTextAlign()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Invalid comparison between Unknown and I4
		PlotCenterText centerText = CenterText;
		UUIText text = GetText(0);
		Nullable val = null;
		Nullable val2 = null;
		ref Nullable config = ref centerText.Config;
		if (config.HasValue && config.GetValueOrDefault().IsT1)
		{
			ITextStyle textStyle = centerText.Config.Value.AsT1.TextStyle;
			val = ((textStyle != null) ? textStyle.TextAlign : ((Nullable)null));
			ITextStyle textStyle2 = centerText.Config.Value.AsT1.TextStyle;
			val2 = ((textStyle2 != null) ? textStyle2.TextHorizontal : ((Nullable)null));
		}
		else
		{
			ref Nullable config2 = ref centerText.Config;
			if (config2.HasValue && config2.GetValueOrDefault().IsT2)
			{
				ITextStyle textStyle3 = centerText.Config.Value.AsT2.TextStyle;
				val = ((textStyle3 != null) ? textStyle3.TextAlign : ((Nullable)null));
				ITextStyle textStyle4 = centerText.Config.Value.AsT2.TextStyle;
				val2 = ((textStyle4 != null) ? textStyle4.TextHorizontal : ((Nullable)null));
			}
		}
		if ((int)val.GetValueOrDefault() == 2)
		{
			((UUIItem)text).SetAnchorVAlign((UIAnchorVerticalAlign)3);
			((UUIItem)text).SetPivot(Vector2D.Create(0.5, -1.0).ToUeVector2D(false));
		}
		else if (val == (Nullable)0)
		{
			((UUIItem)text).SetAnchorVAlign((UIAnchorVerticalAlign)1);
			((UUIItem)text).SetPivot(Vector2D.Create(0.5, 2.0).ToUeVector2D(false));
		}
		else
		{
			((UUIItem)text).SetAnchorVAlign((UIAnchorVerticalAlign)2);
			((UUIItem)text).SetPivot(Vector2D.Create(0.5, 0.5).ToUeVector2D(false));
		}
		if (val2 == (Nullable)0)
		{
			text.SetParagraphHorizontalAlignment((UITextParagraphHorizontalAlign)0);
		}
		else if ((int)val2.GetValueOrDefault() == 2)
		{
			text.SetParagraphHorizontalAlignment((UITextParagraphHorizontalAlign)2);
		}
		else
		{
			text.SetParagraphHorizontalAlignment((UITextParagraphHorizontalAlign)1);
		}
		((UUIItem)text).SetAnchorOffsetX(0f);
		((UUIItem)text).SetAnchorOffsetY(0f);
	}

	private void SetTextFontSize()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		PlotCenterText centerText = CenterText;
		Nullable val = null;
		ref Nullable config = ref centerText.Config;
		if (config.HasValue && config.GetValueOrDefault().IsT1)
		{
			ITextStyle textStyle = centerText.Config.Value.AsT1.TextStyle;
			val = ((textStyle != null) ? textStyle.FontSize : ((Nullable)null));
		}
		else
		{
			ref Nullable config2 = ref centerText.Config;
			if (config2.HasValue && config2.GetValueOrDefault().IsT2)
			{
				ITextStyle textStyle2 = centerText.Config.Value.AsT2.TextStyle;
				val = ((textStyle2 != null) ? textStyle2.FontSize : ((Nullable)null));
			}
		}
		if (val.HasValue)
		{
			UUIText text = GetText(0);
			float num = -1f;
			if ((int)val.GetValueOrDefault() == 2)
			{
				num = PlotModel.Instance.PlotGlobalConfig.CenterTextFontSizeBig;
			}
			else if ((int)val.GetValueOrDefault() == 1)
			{
				num = PlotModel.Instance.PlotGlobalConfig.CenterTextFontSizeMiddle;
			}
			else if (val == (Nullable)0)
			{
				num = PlotModel.Instance.PlotGlobalConfig.CenterTextFontSizeSmall;
			}
			if (num > 0f)
			{
				text.SetFontSize(num);
			}
		}
	}

	private void SetTextAnimMode(int textLength)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I4
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Invalid comparison between Unknown and I4
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Invalid comparison between Unknown and I4
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Invalid comparison between Unknown and I4
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Invalid comparison between Unknown and I4
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected Obj, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		if (TextAnimDelayId != null)
		{
			TimerSystem.Instance.Remove(TextAnimDelayId);
		}
		PlotCenterText centerText = CenterText;
		ICenterTextShowType val = null;
		bool flag = false;
		ref Nullable config = ref centerText.Config;
		if (config.HasValue && config.GetValueOrDefault().IsT1)
		{
			ITextStyle textStyle = centerText.Config.Value.AsT1.TextStyle;
			val = ((textStyle != null) ? textStyle.ShowAnim : null);
			flag = centerText.Config.Value.AsT1.IsMulLine == true;
		}
		else
		{
			ref Nullable config2 = ref centerText.Config;
			if (config2.HasValue && config2.GetValueOrDefault().IsT2)
			{
				ITextStyle textStyle2 = centerText.Config.Value.AsT2.TextStyle;
				val = ((textStyle2 != null) ? textStyle2.ShowAnim : null);
				flag = centerText.Config.Value.AsT2.IsMulLine == true;
			}
		}
		if (val == null)
		{
			TextAnimDataComp.SetSelectorOffset(0f);
			return;
		}
		TextTime = null;
		TextAnimDataComp.SetSelectorOffset(1f);
		UUIEffectTextAnimation_Selector selector = TextAnimDataComp.GetSelector();
		UUIEffectTextAnimation_Selector obj = ((selector is UUIEffectTextAnimation_RangeSelector) ? selector : null);
		((UUIEffectTextAnimation_RangeSelector)obj).lineByLine = flag && (int)val.Type == 1;
		((UUIEffectTextAnimation_RangeSelector)obj).flipDirection = !((UUIEffectTextAnimation_RangeSelector)obj).lineByLine;
		((UUIEffectTextAnimation_RangeSelector)obj).SetRange(((int)val.Type == 1) ? 9999f : 0.01f);
		if (flag && (int)val.Type == 2)
		{
			AnimMode = ETextAnimMode.MultiLineTypeWriter;
			IICenterTextTypeWriter val2 = (IICenterTextTypeWriter)(object)((val is IICenterTextTypeWriter) ? val : null);
			float num = ((val2.TextCountPerSecond > 0) ? ((float)val2.TextCountPerSecond) : PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedSeq);
			float time = (float)textLength / num;
			SetTweenAndPlay(isReverse: true, time);
			int lineNum = GetLineNum();
			Speed = num;
			if (lineNum > 1)
			{
				CurLine = 1;
				OneLineTime = (float)LineNumArray[CurLine - 1] / Speed;
				LineCount = lineNum;
				SetMultiLineTextAnimTimer();
			}
		}
		else if (flag && (int)val.Type == 1)
		{
			TextAnimDataComp.SetSelectorOffset(0f);
			AnimMode = ETextAnimMode.MultiLineFade;
			IICenterTextFadeOut val3 = (IICenterTextFadeOut)(object)((val is IICenterTextFadeOut) ? val : null);
			float fadeInTime = val3.FadeInTime;
			int lineNum2 = GetLineNum();
			SetTweenAndPlay(isReverse: false, fadeInTime * (float)lineNum2);
			if (lineNum2 > 1)
			{
				CurLine = 1;
				OneLineTime = fadeInTime;
				FadeOutTime = val3.FadeOutTime;
				LineCount = lineNum2;
				SetMultiLineTextAnimTimer();
			}
		}
		else if ((int)val.Type == 2)
		{
			AnimMode = ETextAnimMode.TypeWriter;
			IICenterTextTypeWriter val4 = (IICenterTextTypeWriter)(object)((val is IICenterTextTypeWriter) ? val : null);
			float num2 = ((val4.TextCountPerSecond > 0) ? ((float)val4.TextCountPerSecond) : PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedSeq);
			float num3 = (float)textLength / num2;
			SetTweenAndPlay(isReverse: true, num3);
			float num4 = 0f;
			if (centerText != null && centerText.Config?.IsT1 == true)
			{
				num4 = centerText.Config.Value.AsT1.TotalTime.GetValueOrDefault();
			}
			else if (centerText != null && centerText.Config?.IsT2 == true)
			{
				num4 = centerText.Config.Value.AsT2.TotalTime.GetValueOrDefault();
			}
			TextTime = num4 + num3;
		}
		else if ((int)val.Type == 1)
		{
			AnimMode = ETextAnimMode.Fade;
			IICenterTextFadeOut val5 = (IICenterTextFadeOut)(object)((val is IICenterTextFadeOut) ? val : null);
			float fadeInTime2 = val5.FadeInTime;
			float fadeOutTime = val5.FadeOutTime;
			SetTweenAndPlay(isReverse: true, fadeInTime2);
			float num5 = 0f;
			if (centerText?.Config?.IsT1 == true)
			{
				num5 = centerText.Config.Value.AsT1.TotalTime.GetValueOrDefault();
			}
			else if (centerText?.Config?.IsT2 == true)
			{
				num5 = centerText.Config.Value.AsT2.TotalTime.GetValueOrDefault();
			}
			TextAnimDelayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				SetTweenAndPlay(isReverse: false, fadeOutTime);
				TextAnimDelayId = null;
			}), (float)TimeUtil.Instance.SetTimeMillisecond(fadeInTime2 + num5), (Stat)null, (string)null, true, 1f);
			TextTime = fadeInTime2 + num5 + fadeOutTime;
		}
		else
		{
			TextAnimDataComp.SetSelectorOffset(0f);
		}
	}

	private void SetTextOverflowType()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		PlotCenterText centerText = CenterText;
		bool flag = false;
		if (centerText?.Config?.IsT1 == true)
		{
			flag = centerText.Config.Value.AsT1.IsCancelAutoLine == true;
		}
		else if (centerText?.Config?.IsT2 == true)
		{
			flag = centerText.Config.Value.AsT2.IsCancelAutoLine == true;
		}
		UITextOverflowType overflowType = (UITextOverflowType)(!flag);
		UUIText text = GetText(0);
		if (text != null)
		{
			text.SetOverflowType(overflowType);
		}
	}

	private void OnBtnSkipClick()
	{
		if (FadeDelayId != null)
		{
			return;
		}
		if (WaitingSkipTimerId != null)
		{
			WaitingSkipTimerId = null;
			ResumeNextLine();
		}
		if (TextShowDelayId != null && (AnimMode == ETextAnimMode.TypeWriter || AnimMode == ETextAnimMode.Fade))
		{
			if (TextShowDelayId != null)
			{
				TimerSystem.Instance.Remove(TextShowDelayId);
			}
			TextShowDelayId = null;
			ClearAudio();
			((UUIItem)GetText(0)).SetUIActive(false);
			((UUIItem)GetTexture(2)).SetUIActive(false);
			ExecuteCallBack();
		}
	}

	private void SetNextPageButtonActive(bool isActive)
	{
		((ULGUIBehaviour)GetButton(3)).GetRootComponent().SetUIActive(isActive);
		HandleFullClickContinueBinding(isActive);
	}

	private void HandleFullClickContinueBinding(bool bind)
	{
		if (bind)
		{
			if (!HasBindFullClickContinue)
			{
				InputDistributeController.Instance.BindActionIgnoreLimit("全量点击继续", OnInputFullClickContinue);
				HasBindFullClickContinue = true;
			}
		}
		else if (HasBindFullClickContinue)
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit("全量点击继续", OnInputFullClickContinue);
			HasBindFullClickContinue = false;
		}
	}

	private void OnInputFullClickContinue(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		OnBtnSkipClick();
	}

	private void SetMultiLineTextAnimTimer()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		if (CurLine < LineCount)
		{
			TextAnimDelayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				SetTweenPauseOrResume(isPause: true);
				TextAnimDelayId = null;
				SetMultiLineWaitingSkipTimer();
			}), (float)TimeUtil.Instance.SetTimeMillisecond(OneLineTime), (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetMultiLineWaitingSkipTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		WaitingSkipTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			WaitingSkipTimerId = null;
			ResumeNextLine();
		}), (float)TimeUtil.Instance.SetTimeMillisecond(PlotModel.Instance.PlotGlobalConfig.EndWaitTimeCenterText), (Stat)null, (string)null, true, 1f);
	}

	private void ResumeNextLine()
	{
		SetTweenPauseOrResume(isPause: false);
		CurLine++;
		if (AnimMode == ETextAnimMode.MultiLineTypeWriter)
		{
			OneLineTime = (float)LineNumArray[CurLine - 1] / Speed;
		}
		SetMultiLineTextAnimTimer();
	}

	private int GetLineNum()
	{
		if (LineNumArray != null)
		{
			return LineNumArray.Count;
		}
		UUIText? text = GetText(0);
		TArray<int> val = new TArray<int>();
		text.GetTextLineNumArray(ref val);
		LineNumArray = new List<int>();
		for (int i = 0; i < val.Num(); i++)
		{
			int item = val.Get(i);
			LineNumArray.Add(item);
		}
		return LineNumArray.Count;
	}

	public void FadeInScreen(FadeInScreen? inParam, Action callback)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		SetNextPageButtonActive(isActive: false);
		float num;
		if (inParam != null)
		{
			IEaseData ease = inParam.Ease;
			if (ease != null)
			{
				_ = ease.Duration;
				if (true)
				{
					num = MathUtils.Instance.Clamp(inParam.Ease.Duration, 0f, 30f);
					goto IL_0046;
				}
			}
		}
		num = 1f;
		goto IL_0046;
		IL_0046:
		float num2 = num;
		if (((inParam != null) ? inParam.ScreenType : ((Nullable)null)) == (Nullable)0)
		{
			((UUIItem)GetTexture(1)).SetColor(ColorUtils.ColorWhile);
		}
		Fade(isReverse: false, num2);
		ExecuteCallBack();
		Callback = callback;
		if (FadeDelayId != null)
		{
			TimerSystem.Instance.Remove(FadeDelayId);
		}
		FadeDelayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ExecuteCallBack();
			FadeDelayId = null;
		}), (float)TimeUtil.Instance.SetTimeMillisecond(num2), (Stat)null, (string)null, true, 1f);
	}

	public void FadeOutScreen(FadeOutScreen? inParam, Action callback)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		SetNextPageButtonActive(isActive: false);
		float num;
		if (inParam != null)
		{
			IEaseData ease = inParam.Ease;
			if (ease != null)
			{
				_ = ease.Duration;
				if (true)
				{
					num = MathUtils.Instance.Clamp(inParam.Ease.Duration, 0f, 30f);
					goto IL_0046;
				}
			}
		}
		num = 1f;
		goto IL_0046;
		IL_0046:
		float num2 = num;
		Fade(isReverse: true, num2);
		ExecuteCallBack();
		Callback = callback;
		if (FadeDelayId != null)
		{
			TimerSystem.Instance.Remove(FadeDelayId);
		}
		FadeDelayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ExecuteCallBack();
			FadeDelayId = null;
		}), (float)TimeUtil.Instance.SetTimeMillisecond(num2), (Stat)null, (string)null, true, 1f);
	}
}
