using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoSceneUiView : SceneUiView
{
	private enum EComponents
	{
		ItemText,
		AniTexIn,
		AniTexOut,
		AniTexRotPosIn,
		AniTexRotPosOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PianoSceneUiView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PianoSceneUiView pianoSceneUiView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				pianoSceneUiView.RemoveOwnerEventListener();
				if (pianoSceneUiView.WaitToDestroy || pianoSceneUiView.IsWaitingAudioStart)
				{
					pianoSceneUiView.StopSubtitlePlayback();
				}
				else
				{
					pianoSceneUiView.StopTextAndAudio();
					if (pianoSceneUiView.CurrentTalkItem != null)
					{
						CustomPromise<bool> val2 = (pianoSceneUiView.SubtitleHidePromise = new CustomPromise<bool>());
						if (!pianoSceneUiView.IsSubtitleFadeOutPlaying)
						{
							pianoSceneUiView.IsSubtitleFadeOutPlaying = true;
							pianoSceneUiView.SubtitleAnimPlayer.PlayOut(pianoSceneUiView.SubtitleFadeOutEffect, pianoSceneUiView.OnSubtitleFadeOutComplete);
						}
						val = val2.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeHideAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_00d6;
					}
				}
				goto end_IL_000e;
				IL_00d6:
				val.GetResult();
				pianoSceneUiView.SubtitleHidePromise = null;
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

	private ITalkItem? CurrentTalkItem;

	private PlotTextWriterComponent? WriterComp;

	private PlotTextAudioComponent? AudioComp;

	private UUIText? TextComp;

	private Dictionary<string, string>? OpenParamMap;

	private EntityHandle? Owner;

	private ShowTalk? ShowTalk;

	private int CurrentTalkItemIndex;

	private bool IsAudioPlaying;

	private bool IsWaitingAudioStart;

	private bool IsTextWriterPlaying;

	private bool IsSubtitleFadeOutPlaying;

	private TimerHandle? DelayHideTimer;

	private float DialogTextDelayHideDuration;

	private bool AutoHide;

	private int SubtitleFadeInEffect;

	private int SubtitleFadeOutEffect;

	private readonly PianoSubtitleAnimPlayer SubtitleAnimPlayer = new PianoSubtitleAnimPlayer();

	private CustomPromise<bool>? SubtitleHidePromise;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SubtitleAnimPlayer.Init(GetText(0), GetItem(1), GetItem(2), GetItem(3), GetItem(4));
	}

	protected override void OnBeforeShow()
	{
		TextComp = GetText(0);
		if (TextComp == null)
		{
			Log instance = Log.Instance;
			ITalkItem? currentTalkItem = CurrentTalkItem;
			(string, object) reference = ("TalkId", (currentTalkItem != null) ? new int?(currentTalkItem.Id) : ((int?)null));
			instance.Error((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] 文本组件缺失", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		OpenParamMap = GetOpenParamMap();
		double.TryParse(OpenParamMap?.GetValueOrDefault("FadeInEffect") ?? "0", out var result);
		SubtitleFadeInEffect = (int)result;
		double.TryParse(OpenParamMap?.GetValueOrDefault("FadeOutEffect") ?? "0", out var result2);
		SubtitleFadeOutEffect = (int)result2;
		SetTextComponentStyle();
		if (!GetTalkItem())
		{
			Log instance2 = Log.Instance;
			ITalkItem? currentTalkItem2 = CurrentTalkItem;
			(string, object) reference2 = ("TalkId", (currentTalkItem2 != null) ? new int?(currentTalkItem2.Id) : ((int?)null));
			instance2.Error((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] TalkItem获取失败", new ReadOnlySpan<(string, object)>(in reference2));
			return;
		}
		bool flag = false;
		if (OpenParamMap?.GetValueOrDefault("OwnerId") != null && int.TryParse(OpenParamMap.GetValueOrDefault("OwnerId"), out var result3))
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(result3);
			if (entityByPbDataId?.Entity != null)
			{
				Owner = entityByPbDataId;
				flag = true;
				EventSystem.Instance.AddWithTarget(Owner.Entity, EEventName.OnSceneTextVoiceClose, OnSceneTextVoiceClose);
			}
		}
		if (!flag)
		{
			Log instance3 = Log.Instance;
			ITalkItem? currentTalkItem3 = CurrentTalkItem;
			(string, object) reference3 = ("TalkId", (currentTalkItem3 != null) ? new int?(currentTalkItem3.Id) : ((int?)null));
			instance3.Warn((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] 缺少Owner", new ReadOnlySpan<(string, object)>(in reference3));
		}
		InitComponents();
		PlayNextTalk();
	}

	private void RemoveOwnerEventListener()
	{
		if (Owner != null && Owner.Entity != null)
		{
			if (EventSystem.Instance.HasWithTarget(Owner.Entity, EEventName.OnSceneTextVoiceClose, OnSceneTextVoiceClose))
			{
				EventSystem.Instance.RemoveWithTarget(Owner.Entity, EEventName.OnSceneTextVoiceClose, OnSceneTextVoiceClose);
			}
			Owner = null;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__24))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		WriterComp?.Clear();
		WriterComp = null;
		AudioComp = null;
		SubtitleAnimPlayer.Clear();
	}

	private void StopSubtitlePlayback()
	{
		StopTextAndAudio();
		IsSubtitleFadeOutPlaying = false;
		CurrentTalkItem = null;
		SubtitleAnimPlayer.Stop();
		SubtitleHidePromise?.SetResult(false);
		SubtitleHidePromise = null;
	}

	private void StopTextAndAudio()
	{
		IsWaitingAudioStart = false;
		IsTextWriterPlaying = false;
		IsAudioPlaying = false;
		ClearDelayHideTimer();
		WriterComp?.Stop();
		AudioComp?.StopAudio();
	}

	private void ClearDelayHideTimer()
	{
		TimerHandle? delayHideTimer = DelayHideTimer;
		if (delayHideTimer != null && delayHideTimer.Valid())
		{
			TimerSystem.Instance.Remove(DelayHideTimer);
		}
		DelayHideTimer = null;
	}

	private bool GetTalkItem()
	{
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Invalid comparison between Unknown and I4
		string text = OpenParamMap?.GetValueOrDefault("FlowListName");
		string text2 = OpenParamMap?.GetValueOrDefault("FlowId");
		string text3 = OpenParamMap?.GetValueOrDefault("StateId");
		int result = 0;
		int result2 = 0;
		bool flag = text2 == null || (text2.Length > 0 && !int.TryParse(text2, out result));
		bool flag2 = text3 == null || (text3.Length > 0 && !int.TryParse(text3, out result2));
		if (string.IsNullOrEmpty(text) | flag | flag2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", text);
			buffer[1] = ("FlowId", result);
			buffer[2] = ("StateId", result2);
			instance.Error((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] 获取FlowListName、FlowId、StateId失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(text, result, result2);
		if (flowStateActions == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("FlowListName", text);
			buffer2[1] = ("FlowId", result);
			buffer2[2] = ("StateId", result2);
			instance2.Error((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] 获取TalkItem失败", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		ShowTalk val = null;
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name == 86)
			{
				ActionParams val2 = item.Params;
				val = (ShowTalk)(object)((val2 is ShowTalk) ? val2 : null);
			}
		}
		if (val == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("FlowListName", text);
			buffer3[1] = ("FlowId", result);
			buffer3[2] = ("StateId", result2);
			instance3.Error((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] 获取ShowTalk失败", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		ShowTalk = val;
		CurrentTalkItemIndex = -1;
		List<ITalkItem> talkItems = val.TalkItems;
		if (talkItems == null)
		{
			return false;
		}
		return talkItems.Count > 0;
	}

	private void InitComponents()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!SubtitleAnimPlayer.HasFadeIn(SubtitleFadeInEffect) && WriterComp == null)
		{
			UUIText? textComp = TextComp;
			AActor obj = ((textComp != null) ? ((UActorComponent)textComp).GetOwner() : null);
			UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass())) : null);
			UUIEffectTextAnimation val = (UUIEffectTextAnimation)(object)((obj2 is UUIEffectTextAnimation) ? obj2 : null);
			UActorComponent obj3 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
			ULGUIPlayTweenComponent val2 = (ULGUIPlayTweenComponent)(object)((obj3 is ULGUIPlayTweenComponent) ? obj3 : null);
			if (val == null || ((val2 != null) ? val2.GetPlayTween() : null) == null)
			{
				Log instance = Log.Instance;
				ITalkItem? currentTalkItem = CurrentTalkItem;
				(string, object) reference = ("TalkId", (currentTalkItem != null) ? new int?(currentTalkItem.Id) : ((int?)null));
				instance.Warn((ELogModule)46, (ELogAuthor)94, "[PianoSceneUiView] 文本打字机不可用，直接显示字幕", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				WriterComp = new PlotTextWriterComponent();
				WriterComp.Init(new PlotTextWriterComponentContext
				{
					TextComponent = TextComp,
					TextAnimComp = val,
					TweenComp = val2,
					OnAnimCompleteDelegate = OnTextAppearComplete
				});
			}
		}
		if (AudioComp == null)
		{
			AudioComp = new PlotTextAudioComponent();
			AudioComp.Init(new PlotTextAudioComponentContext
			{
				OnAudioStartDelegate = OnAudioStart,
				OnAudioEndDelegate = OnAudioEnd,
				OnAudioLoadTimeoutDelegate = OnAudioEnd
			});
		}
	}

	private void SetTextComponentStyle()
	{
		if (TextComp == null || OpenParamMap == null)
		{
			return;
		}
		if (OpenParamMap.GetValueOrDefault("FontSize") != null)
		{
			string valueOrDefault = OpenParamMap.GetValueOrDefault("FontSize");
			if (!string.IsNullOrEmpty(valueOrDefault) && int.TryParse(valueOrDefault, out var result))
			{
				TextComp.SetFontSize((float)result);
			}
		}
		if (OpenParamMap.GetValueOrDefault("BoxWidth") != null)
		{
			string valueOrDefault2 = OpenParamMap.GetValueOrDefault("BoxWidth");
			if (!string.IsNullOrEmpty(valueOrDefault2) && float.TryParse(valueOrDefault2, out var result2))
			{
				((UUIItem)TextComp).SetWidth(result2);
			}
		}
		if (OpenParamMap.GetValueOrDefault("BoxHeight") != null)
		{
			string valueOrDefault3 = OpenParamMap.GetValueOrDefault("BoxHeight");
			if (!string.IsNullOrEmpty(valueOrDefault3) && float.TryParse(valueOrDefault3, out var result3))
			{
				((UUIItem)TextComp).SetHeight(result3);
			}
		}
		if (OpenParamMap.GetValueOrDefault("Duration") != null)
		{
			string valueOrDefault4 = OpenParamMap.GetValueOrDefault("Duration");
			float result4 = 0f;
			if (string.IsNullOrWhiteSpace(valueOrDefault4) || float.TryParse(valueOrDefault4, out result4))
			{
				DialogTextDelayHideDuration = result4 * 1000f;
			}
		}
		if (OpenParamMap.GetValueOrDefault("AutoHide") != null)
		{
			AutoHide = OpenParamMap.GetValueOrDefault("AutoHide") == "true";
		}
		else
		{
			AutoHide = false;
		}
		TextComp.SetOverflowType((UITextOverflowType)3);
		TextComp.bBestFit = true;
	}

	private void OnSceneTextVoiceClose()
	{
		if (IsAudioPlaying)
		{
			AudioComp?.StopAudio();
			OnAudioEnd();
		}
	}

	private void PlayNextTalk()
	{
		ShowTalk? showTalk = ShowTalk;
		List<ITalkItem> list = ((showTalk != null) ? showTalk.TalkItems : null);
		if (list == null)
		{
			return;
		}
		CurrentTalkItemIndex++;
		if (CurrentTalkItemIndex >= list.Count)
		{
			CurrentTalkItem = null;
			if (AutoHide && RootItem != null)
			{
				RootItem.SetUIActive(false);
			}
			return;
		}
		CurrentTalkItem = list[CurrentTalkItemIndex];
		TextComp.SetText("", true);
		IsWaitingAudioStart = true;
		IsAudioPlaying = true;
		if (!AudioComp.TryPlayTalkAudioByTalkItem(CurrentTalkItem))
		{
			OnAudioEnd();
		}
	}

	private void PlayTextAppear()
	{
		IsWaitingAudioStart = false;
		LguiUtil.Instance.SetLocalTextNew(TextComp, CurrentTalkItem.TidTalk ?? "");
		IsTextWriterPlaying = true;
		if (SubtitleAnimPlayer.HasFadeIn(SubtitleFadeInEffect))
		{
			SubtitleAnimPlayer.PlayIn(SubtitleFadeInEffect, OnTextAppearComplete);
			return;
		}
		if (WriterComp != null)
		{
			WriterComp.Play();
			return;
		}
		SubtitleAnimPlayer.ShowImmediately();
		OnTextAppearComplete();
	}

	private void OnAudioStart()
	{
		if (IsWaitingAudioStart)
		{
			PlayTextAppear();
		}
	}

	private void OnAudioEnd()
	{
		if (IsAudioPlaying)
		{
			IsAudioPlaying = false;
			if (IsWaitingAudioStart)
			{
				PlayTextAppear();
			}
			else
			{
				TryStartDelayHideTimer();
			}
		}
	}

	private void OnTextAppearComplete()
	{
		if (IsTextWriterPlaying)
		{
			IsTextWriterPlaying = false;
			TryStartDelayHideTimer();
		}
	}

	private void TryStartDelayHideTimer()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		if (CurrentTalkItem != null && !IsTextWriterPlaying && !IsAudioPlaying && !IsSubtitleFadeOutPlaying && DelayHideTimer == null && !(DialogTextDelayHideDuration < 0f))
		{
			DelayHideTimer = ((DialogTextDelayHideDuration < 20f) ? TimerSystem.Instance.Next((TTimerAction)FinishCurrentTalk, (Stat)null, (string)null) : TimerSystem.Instance.Delay((TTimerAction)FinishCurrentTalk, DialogTextDelayHideDuration, (Stat)null, (string)null, true, 1f));
		}
	}

	private void FinishCurrentTalk(float _)
	{
		ClearDelayHideTimer();
		if (CurrentTalkItem != null && !IsSubtitleFadeOutPlaying && (AutoHide || CurrentTalkItemIndex != ShowTalk.TalkItems.Count - 1))
		{
			IsSubtitleFadeOutPlaying = true;
			SubtitleAnimPlayer.PlayOut(SubtitleFadeOutEffect, OnSubtitleFadeOutComplete);
		}
	}

	private void OnSubtitleFadeOutComplete()
	{
		if (IsSubtitleFadeOutPlaying)
		{
			IsSubtitleFadeOutPlaying = false;
			if (SubtitleHidePromise != null)
			{
				CurrentTalkItem = null;
				SubtitleHidePromise.SetResult(true);
			}
			else
			{
				PlayNextTalk();
			}
		}
	}
}
