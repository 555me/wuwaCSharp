using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotReviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponent
	{
		public const int CaptionItem = 0;

		public const int PlotReviewDynamicScrollView = 1;

		public const int PlotReviewItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotReviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotReviewView plotReviewView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0190;
					}
					plotReviewView.Data = plotReviewView.OpenParam as PlotReviewViewData;
					plotReviewView.CaptionItem = new PopupCaptionItem();
					plotReviewView.PlotReviewDynamicScrollBaseItem = new PlotReviewDynamicScrollBaseItem();
					plotReviewView.PlotReviewDynamicScrollView = new DynamicScrollView<PlotReviewDynamicScrollItem, PlotReviewDynamicScrollBaseItem, PlotReviewItemData>(plotReviewView.GetUIDynScrollViewComponent(1), plotReviewView.GetItem(2), plotReviewView.PlotReviewDynamicScrollBaseItem, plotReviewView.CreatePlotReviewItem);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						plotReviewView.PlotReviewDynamicScrollView.Init(),
						plotReviewView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)plotReviewView.GetItem(0)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				plotReviewView.CaptionItem.SetCloseCallBack(plotReviewView.OnCloseBtnClick);
				plotReviewView.PlotReviewDynamicScrollView.RefreshByData(plotReviewView.Data.PlotReviewItemDataList.ToArray());
				val2 = plotReviewView.PlotReviewDynamicScrollView.WaitForInit();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0190;
				IL_0190:
				val.GetResult();
				plotReviewView.HasScrollToBottom = false;
				plotReviewView.PlotReviewDynamicScrollView.BindLateUpdate(plotReviewView.ScrollToBottom);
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

	private PlotReviewViewData? Data;

	private PopupCaptionItem? CaptionItem;

	private PlotReviewDynamicScrollBaseItem? PlotReviewDynamicScrollBaseItem;

	protected DynamicScrollView<PlotReviewDynamicScrollItem, PlotReviewDynamicScrollBaseItem, PlotReviewItemData>? PlotReviewDynamicScrollView;

	private int CurrentPlayAudioIndex = -1;

	private int PlotPlayEventResult;

	private bool HasScrollToBottom;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ScrollToBottom(float _)
	{
		if (!HasScrollToBottom)
		{
			HasScrollToBottom = true;
			((UUIScrollViewComponent)GetUIDynScrollViewComponent(1)).SetScrollProgress(1f);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private PlotReviewDynamicScrollItem CreatePlotReviewItem(PlotReviewItemData data, UUIItem uiItem, int index)
	{
		PlotReviewDynamicScrollItem plotReviewDynamicScrollItem = new PlotReviewDynamicScrollItem();
		plotReviewDynamicScrollItem.SetTalkItemToggleClickCallBack(OnTalkItemToggleClick);
		plotReviewDynamicScrollItem.SetTalkItemCanToggleChangeCallBack(CanTalkItemToggleChange);
		return plotReviewDynamicScrollItem;
	}

	private void OnTalkItemToggleClick(int index)
	{
		PlayPlotAudioByIndex(index);
	}

	private bool CanTalkItemToggleChange(int index)
	{
		return CheckCanPlayPlotAudio(index);
	}

	private bool CheckCanPlayPlotAudio(int index)
	{
		if (Data == null)
		{
			return false;
		}
		int count = Data.PlotReviewItemDataList.Count;
		if (index < 0 || index >= count)
		{
			return false;
		}
		PlotReviewItemData plotReviewItemData = Data.PlotReviewItemDataList[index];
		if (plotReviewItemData.Type == EPlotReviewItemType.Option)
		{
			return false;
		}
		ITalkItem talkItem = ((PlotReviewTalkItemData)plotReviewItemData.Data).TalkItem;
		string text = ((talkItem.PlayVoice == true) ? talkItem.TidTalk : null);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!ConfigPlotAudioById.GetConfig(text, true).HasValue)
		{
			return false;
		}
		return true;
	}

	private void PlayPlotAudioByIndex(int index)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckCanPlayPlotAudio(index))
		{
			return;
		}
		PlotAudio value = ConfigPlotAudioById.GetConfig(((PlotReviewTalkItemData)Data.PlotReviewItemDataList[index].Data).TalkItem.TidTalk, true).Value;
		if (CurrentPlayAudioIndex == index)
		{
			ClearCurPlayAudio();
			return;
		}
		if (CurrentPlayAudioIndex >= 0)
		{
			ClearCurPlayAudio();
		}
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(value);
		CurrentPlayAudioIndex = index;
		UpdateTalkItemPlayingState(index, isPlaying: true);
		PlotPlayEventResult = AudioSystem.Instance.PostEvent("play_vo_plot_review_log", (AActor)null, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "external_plot_review_log_voice",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0 && index == CurrentPlayAudioIndex)
				{
					OnAudioEnd();
				}
			}
		});
	}

	public void ClearCurPlayAudio()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			OnAudioEnd();
		}
	}

	private void OnAudioEnd()
	{
		if (CurrentPlayAudioIndex >= 0)
		{
			UpdateTalkItemPlayingState(CurrentPlayAudioIndex, isPlaying: false);
		}
		PlotPlayEventResult = 0;
		CurrentPlayAudioIndex = -1;
	}

	public bool IsPlayingAudio()
	{
		return PlotPlayEventResult != 0;
	}

	private void UpdateTalkItemPlayingState(int index, bool isPlaying)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((PlotReviewTalkItemData)Data.PlotReviewItemDataList[index].Data).IsPlaying = isPlaying;
		PlotReviewDynamicScrollItem plotReviewDynamicScrollItem = PlotReviewDynamicScrollView?.GetScrollItemFromIndex(index);
		if (plotReviewDynamicScrollItem != null)
		{
			EToggleState talkItemToggleState = (EToggleState)(isPlaying ? 1 : 0);
			plotReviewDynamicScrollItem.SetTalkItemToggleState(talkItemToggleState);
		}
	}

	protected override void OnBeforeHide()
	{
		ClearCurPlayAudio();
	}
}
