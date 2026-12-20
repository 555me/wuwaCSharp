using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainAnalysisCluePanel : UiTabViewBase
{
	private static class EDefine
	{
		public const int TogSkyEyeClue1 = 0;

		public const int TogSkyEyeClue2 = 1;

		public const int TogSkyEyeClue3 = 2;

		public const int DialogItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffMainAnalysisCluePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMainAnalysisCluePanel sheriffMainAnalysisCluePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					sheriffMainAnalysisCluePanel.Proxy = sheriffMainAnalysisCluePanel.ExtraParams as SheriffMainProxy;
					SheriffMainAnalysisClueItem sheriffMainAnalysisClueItem = new SheriffMainAnalysisClueItem();
					SheriffMainAnalysisClueItem sheriffMainAnalysisClueItem2 = new SheriffMainAnalysisClueItem();
					SheriffMainAnalysisClueItem sheriffMainAnalysisClueItem3 = new SheriffMainAnalysisClueItem();
					sheriffMainAnalysisCluePanel.ClueItemList.Add(sheriffMainAnalysisClueItem);
					sheriffMainAnalysisCluePanel.ClueItemList.Add(sheriffMainAnalysisClueItem2);
					sheriffMainAnalysisCluePanel.ClueItemList.Add(sheriffMainAnalysisClueItem3);
					sheriffMainAnalysisCluePanel.DialogPanel = new SheriffMainAnalysisClueDialogPanel(sheriffMainAnalysisCluePanel.Proxy);
					sheriffMainAnalysisCluePanel.DialogPanel.RefreshDialogCallback = sheriffMainAnalysisCluePanel.RefreshDialog;
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						sheriffMainAnalysisClueItem.CreateThenShowByActorAsync(((UActorComponent)sheriffMainAnalysisCluePanel.GetItem(0)).GetOwner()),
						sheriffMainAnalysisClueItem2.CreateThenShowByActorAsync(((UActorComponent)sheriffMainAnalysisCluePanel.GetItem(1)).GetOwner()),
						sheriffMainAnalysisClueItem3.CreateThenShowByActorAsync(((UActorComponent)sheriffMainAnalysisCluePanel.GetItem(2)).GetOwner()),
						sheriffMainAnalysisCluePanel.DialogPanel.CreateThenShowByActorAsync(((UActorComponent)sheriffMainAnalysisCluePanel.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	protected EClueState ClueState;

	protected SheriffMainProxy? Proxy;

	protected List<SheriffMainAnalysisClueItem> ClueItemList = new List<SheriffMainAnalysisClueItem>();

	protected ISheriffQuestionResultJsonConfig? QuestionAnalysisConfig;

	protected SheriffMainAnalysisClueDialogPanel? DialogPanel;

	protected List<string> TalkList = new List<string>();

	protected int CurTalkIndex;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		List<int> clueRecords = Proxy.GetClueRecords(curQuestionIndex);
		for (int i = 0; i < clueRecords.Count; i++)
		{
			ClueItemList[i].Refresh(clueRecords[i]);
		}
		for (int j = clueRecords.Count; j < 3; j++)
		{
			ClueItemList[j].Refresh(null);
		}
		RefreshClueState();
		RefreshDialogPanel();
		RefreshDialog();
		LogReport();
	}

	protected void LogReport()
	{
		SheriffReasoningCompleteEvent sheriffReasoningCompleteEvent = new SheriffReasoningCompleteEvent();
		sheriffReasoningCompleteEvent.i_quest_id = Proxy.GetAnomalyInfo().AnomalyId;
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		sheriffReasoningCompleteEvent.i_question_id = Proxy.GetQuestionIdByIndex(curQuestionIndex);
		sheriffReasoningCompleteEvent.i_result_id = ((ClueState != EClueState.Success) ? 1 : 0);
		List<int> clueRecords = Proxy.GetClueRecords(curQuestionIndex);
		sheriffReasoningCompleteEvent.o_clue_id = clueRecords;
		LogReportController.Instance.LogReport(sheriffReasoningCompleteEvent);
	}

	protected void RefreshClueState()
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		QuestionAnalysisConfig = null;
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		int questionIdByIndex = Proxy.GetQuestionIdByIndex(curQuestionIndex);
		ISheriffQuestionJsonConfig questionConfig = Proxy.GetQuestionConfig(questionIdByIndex);
		List<int> clueRecords = Proxy.GetClueRecords(curQuestionIndex);
		foreach (ISheriffQuestionResultJsonConfig resultConfig in questionConfig.ResultConfigs)
		{
			bool flag = true;
			foreach (int item in resultConfig.ClueCombination)
			{
				if (!clueRecords.Contains(item))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				QuestionAnalysisConfig = resultConfig;
				break;
			}
		}
		if (QuestionAnalysisConfig != null)
		{
			ClueState = EClueState.Success;
			GetTalkList(QuestionAnalysisConfig.ReasoningStateId);
			if (QuestionAnalysisConfig.NextQuestionId.HasValue)
			{
				DialogPanel.SetNextQuestionIdOrEnding(QuestionAnalysisConfig);
			}
			else if (QuestionAnalysisConfig.EndingId.HasValue)
			{
				DialogPanel.SetNextQuestionIdOrEnding(QuestionAnalysisConfig);
			}
		}
		else
		{
			ClueState = EClueState.Fail;
			Proxy.SetFailureCount();
			SheriffQuestionCsv value = SheriffConfig.Instance.GetQuestionById(questionIdByIndex).Value;
			GetTalkList(value.FailResultDesc());
		}
	}

	private void GetTalkList(IReadOnlyList<string> stateIds)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		CurTalkIndex = 0;
		TalkList.Clear();
		foreach (ActionInfo flowStateAction in FlowConfig.Instance.GetFlowStateActions(stateIds[0], int.Parse(stateIds[1]), int.Parse(stateIds[2])))
		{
			if ((int)flowStateAction.Name != 87)
			{
				continue;
			}
			ActionParams val = flowStateAction.Params;
			foreach (ITalkItem talkItem in ((ShowTalk)((val is ShowTalk) ? val : null)).TalkItems)
			{
				TalkList.Add(talkItem.TidTalk ?? "");
			}
		}
	}

	protected void RefreshDialogPanel()
	{
		if (ClueState != EClueState.Success)
		{
			int curQuestionIndex = Proxy.GetCurQuestionIndex();
			int questionIdByIndex = Proxy.GetQuestionIdByIndex(curQuestionIndex);
			DialogPanel.RefreshTitleText($"ReasoningQuestion_{questionIdByIndex}_QuestionDesc");
		}
		DialogPanel.RefreshDialogPanel(ClueState);
	}

	private void RefreshDialog()
	{
		if (CurTalkIndex < TalkList.Count)
		{
			DialogPanel.RefreshDialogText(TalkList[CurTalkIndex]);
			CurTalkIndex++;
		}
		else if (ClueState == EClueState.Success)
		{
			ClueState = EClueState.Conclusion;
			GetTalkList(QuestionAnalysisConfig.ResultDesc);
			CurTalkIndex = 0;
			DialogPanel.RefreshNextBtnText(QuestionAnalysisConfig?.EndingId.HasValue ?? false);
			DialogPanel.RefreshDialogPanel(EClueState.Conclusion);
			int curQuestionIndex = Proxy.GetCurQuestionIndex();
			int questionIdByIndex = Proxy.GetQuestionIdByIndex(curQuestionIndex);
			string text = $"ReasoningQuestion_{questionIdByIndex}_QuestionDesc";
			DialogPanel.RefreshTitleText(text);
			Proxy.SetConclusionKey(TalkList[CurTalkIndex]);
			DialogPanel.RefreshDialogText(TalkList[CurTalkIndex]);
		}
		else
		{
			_ = ClueState;
		}
	}
}
