using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Dialogue;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool.View.VisualNovel;

public sealed class SolarSchoolVisualNovelReviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponents
	{
		public const int CaptionItem = 0;

		public const int DynamicScrollView = 1;

		public const int ReviewItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelReviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelReviewView CS_0024_003C_003E8__locals25 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015b;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01eb;
				}
				CS_0024_003C_003E8__locals25.Context = CS_0024_003C_003E8__locals25.OpenParam as VisualNovelContext;
				UniTask val2;
				if (CS_0024_003C_003E8__locals25.Context != null)
				{
					CS_0024_003C_003E8__locals25.ResumeOnClose = !CS_0024_003C_003E8__locals25.Context.IsPaused;
					if (CS_0024_003C_003E8__locals25.ResumeOnClose)
					{
						CS_0024_003C_003E8__locals25.Context.Player.Pause();
					}
					CS_0024_003C_003E8__locals25.ReviewItems = CreateReviewItems(CS_0024_003C_003E8__locals25.Context);
					CS_0024_003C_003E8__locals25.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals25.DynamicScrollView = new DynamicScrollView<PlotReviewDynamicScrollItem, PlotReviewDynamicScrollBaseItem, PlotReviewItemData>(CS_0024_003C_003E8__locals25.GetUIDynScrollViewComponent(1), CS_0024_003C_003E8__locals25.GetItem(2), CS_0024_003C_003E8__locals25.DynamicScrollBaseItem, CS_0024_003C_003E8__locals25.CreateReviewItem);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals25.DynamicScrollView.Init(),
						CS_0024_003C_003E8__locals25.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals25.GetItem(0)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_015b;
				}
				Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "SolarSchoolVisualNovelReviewView 缺少 VisualNovelContext", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_015b:
				val.GetResult();
				CS_0024_003C_003E8__locals25.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals25.CloseMe();
				});
				CS_0024_003C_003E8__locals25.DynamicScrollView.RefreshByData(CS_0024_003C_003E8__locals25.ReviewItems.ToArray());
				val2 = CS_0024_003C_003E8__locals25.DynamicScrollView.WaitForInit();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_01eb;
				IL_01eb:
				val.GetResult();
				CS_0024_003C_003E8__locals25.DynamicScrollView.BindLateUpdate(CS_0024_003C_003E8__locals25.ScrollToBottom);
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

	private readonly PlotReviewDynamicScrollBaseItem DynamicScrollBaseItem = new PlotReviewDynamicScrollBaseItem();

	private VisualNovelContext? Context;

	private PopupCaptionItem? CaptionItem;

	private DynamicScrollView<PlotReviewDynamicScrollItem, PlotReviewDynamicScrollBaseItem, PlotReviewItemData>? DynamicScrollView;

	private List<PlotReviewItemData> ReviewItems = new List<PlotReviewItemData>();

	private int CurrentAudioIndex = -1;

	private int AudioHandle;

	private bool ResumeOnClose;

	private bool HasScrolledToBottom;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		StopCurrentAudio();
		if (ResumeOnClose)
		{
			Context?.Player.Resume();
		}
		ResumeOnClose = false;
	}

	protected override void OnBeforeDestroy()
	{
		Context = null;
		CaptionItem = null;
		DynamicScrollView = null;
		ReviewItems = new List<PlotReviewItemData>();
	}

	private static List<PlotReviewItemData> CreateReviewItems(VisualNovelContext context)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		List<PlotReviewItemData> list = new List<PlotReviewItemData>();
		IReadOnlyList<DialogueChoice> choiceHistory = context.Script.GetChoiceHistory();
		IReadOnlyList<DialogueItem> dialogueHistory = context.Script.GetDialogueHistory();
		int num = 0;
		foreach (DialogueItem item2 in dialogueHistory)
		{
			AddTalkItem(list, item2.Config);
			if (num < choiceHistory.Count && choiceHistory[num].Item.Id == item2.Id)
			{
				VisualNovelItem? item = context.GetItem(item2);
				if (item == null || item.OptionInteractionType != (Nullable)0)
				{
					AddOptionItem(list, choiceHistory[num]);
				}
				num++;
			}
		}
		DialogueItem currentItem = context.Script.GetCurrentItem();
		if (currentItem != null)
		{
			if (dialogueHistory.Count != 0)
			{
				if (dialogueHistory[dialogueHistory.Count - 1] == currentItem)
				{
					goto IL_00fb;
				}
			}
			AddTalkItem(list, currentItem.Config);
		}
		goto IL_00fb;
		IL_00fb:
		return list;
	}

	private static void AddTalkItem(List<PlotReviewItemData> items, ITalkItem talkItem)
	{
		if (!(talkItem is ITalkItemVisualNovelNoTextItem) && !string.IsNullOrEmpty(talkItem.TidTalk))
		{
			items.Add(new PlotReviewItemData
			{
				Type = EPlotReviewItemType.Talk,
				Data = new PlotReviewTalkItemData
				{
					TalkItem = talkItem,
					ShowSpeakerName = (talkItem is ITalkItemVisualNovelTalk)
				}
			});
		}
	}

	private static void AddOptionItem(List<PlotReviewItemData> items, DialogueChoice choice)
	{
		items.Add(new PlotReviewItemData
		{
			Type = EPlotReviewItemType.Option,
			Data = new PlotReviewOptionItemData
			{
				TalkItem = choice.Item.Config,
				OptionIndex = choice.Option.Index
			}
		});
	}

	private PlotReviewDynamicScrollItem CreateReviewItem(PlotReviewItemData _, UUIItem __, int ___)
	{
		PlotReviewDynamicScrollItem plotReviewDynamicScrollItem = new PlotReviewDynamicScrollItem();
		plotReviewDynamicScrollItem.SetTalkItemToggleClickCallBack(PlayAudio);
		plotReviewDynamicScrollItem.SetTalkItemCanToggleChangeCallBack(CanPlayAudio);
		return plotReviewDynamicScrollItem;
	}

	private void ScrollToBottom(float _)
	{
		if (!HasScrolledToBottom)
		{
			HasScrolledToBottom = true;
			((UUIScrollViewComponent)GetUIDynScrollViewComponent(1)).SetScrollProgress(1f);
		}
	}

	private bool CanPlayAudio(int index)
	{
		if (index < 0 || index >= ReviewItems.Count || ReviewItems[index].Type != EPlotReviewItemType.Talk)
		{
			return false;
		}
		ITalkItem talkItem = ((PlotReviewTalkItemData)ReviewItems[index].Data).TalkItem;
		if (talkItem.PlayVoice == true && !string.IsNullOrEmpty(talkItem.TidTalk))
		{
			return ConfigPlotAudioById.GetConfig(talkItem.TidTalk, true).HasValue;
		}
		return false;
	}

	private void PlayAudio(int index)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (!CanPlayAudio(index))
		{
			return;
		}
		if (CurrentAudioIndex == index)
		{
			StopCurrentAudio();
			return;
		}
		StopCurrentAudio();
		PlotAudio value = ConfigPlotAudioById.GetConfig(((PlotReviewTalkItemData)ReviewItems[index].Data).TalkItem.TidTalk, true).Value;
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(value);
		CurrentAudioIndex = index;
		SetAudioPlaying(index, playing: true);
		AudioHandle = AudioSystem.Instance.PostEvent("play_vo_plot_review_log", (AActor)null, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "external_plot_review_log_voice",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0 && CurrentAudioIndex == index)
				{
					OnAudioEnded();
				}
			}
		});
	}

	private void StopCurrentAudio()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			OnAudioEnded();
		}
	}

	private void OnAudioEnded()
	{
		if (CurrentAudioIndex >= 0)
		{
			SetAudioPlaying(CurrentAudioIndex, playing: false);
		}
		AudioHandle = 0;
		CurrentAudioIndex = -1;
	}

	private void SetAudioPlaying(int index, bool playing)
	{
		((PlotReviewTalkItemData)ReviewItems[index].Data).IsPlaying = playing;
		(DynamicScrollView?.GetScrollItemFromIndex(index))?.SetTalkItemToggleState((EToggleState)(playing ? 1 : 0));
	}
}
