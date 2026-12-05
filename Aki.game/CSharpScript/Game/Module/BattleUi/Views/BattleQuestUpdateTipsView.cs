using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleQuestUpdateTipsView : BattleChildView
{
	private enum EChildType
	{
		QuestNameText,
		NodeDescribeText,
		QuestIcon,
		TrackBtn,
		Step1Item,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleQuestUpdateTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleQuestUpdateTipsView battleQuestUpdateTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = battleQuestUpdateTipsView.GetItem(5);
					battleQuestUpdateTipsView.KeyItem = new CombineKeyItem();
					UniTask val2 = battleQuestUpdateTipsView.KeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				val.GetResult();
				battleQuestUpdateTipsView.KeyItem.RefreshAction("任务追踪");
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

	private CombineKeyItem? KeyItem;

	private QuestUpdateTipsShowData? ShowData;

	private bool LockClickTrack;

	private bool IsPlayCloseSequence;

	private bool IsClicked;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((5, typeof(UUIItem)));
		}
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickTrack));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetText(0).OnSelfLanguageChange.Bind((Action)UpdateQuestName);
		GetText(1).OnSelfLanguageChange.Bind((Action)UpdateNodeDescribe);
		GetItem(4).SetUIActive(true);
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__8))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetText(0).OnSelfLanguageChange).Unbind();
		((FScriptDelegate)GetText(1).OnSelfLanguageChange).Unbind();
		InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
	}

	public void OnBeforePlayShowSequence(QuestUpdateTipsShowData info)
	{
		UpdateData(info);
		InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
		InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
	}

	public void OnBeforePlayHideSequence()
	{
		InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
		IsPlayCloseSequence = true;
	}

	public void OnAfterPlayHideSequence()
	{
		InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
		IsPlayCloseSequence = false;
		if (!IsClicked)
		{
			QuestUpdateTipsShowData? showData = ShowData;
			if (showData != null && showData.IsNewQuest)
			{
				QuestNewController.Instance.TryChangeTrackedQuest(QuestNewModel.Instance.CurShowUpdateTipsQuest);
			}
		}
		QuestNewModel.Instance.CurShowUpdateTipsQuest = 0;
		ShowData = null;
	}

	public void UpdateData(QuestUpdateTipsShowData info)
	{
		IsClicked = false;
		RefreshUi(info);
		OpenNewMissionTipsView();
		QuestUpdateTipsShowData? showData = ShowData;
		if (showData != null && showData.IsNewQuest)
		{
			QuestNewModel.Instance.CurShowUpdateTipsQuest = info.QuestId;
		}
	}

	public void RefreshUi(QuestUpdateTipsShowData data)
	{
		ShowData = data;
		Log.Instance.Info((ELogModule)104, (ELogAuthor)19, "BattleQuestUpdateTipsView:界面刷新", new ReadOnlySpan<(string, object)>(("任务Id", (object)ShowData.QuestId)));
		SetIcon();
		UpdateQuestName();
		UpdateNodeDescribe();
	}

	private void SetIcon()
	{
		int markId = ShowData?.MissionViewShowData.TrackIconConfigId ?? 0;
		string questTypeMark = QuestNewConfig.Instance.GetQuestTypeMark(markId);
		UUISprite sprite = GetSprite(2);
		SetSpriteByPath(questTypeMark, sprite, setSize: false);
	}

	private void UpdateQuestName()
	{
		if (ShowData != null)
		{
			Quest quest = QuestNewModel.Instance.GetQuest(ShowData.QuestId);
			if (quest != null)
			{
				Log.Instance.Info((ELogModule)104, (ELogAuthor)19, "BattleQuestUpdateTipsView:UpdateQuestName", new ReadOnlySpan<(string, object)>(("QuestName", (object)quest.Name)));
				GetText(0).SetText(quest.Name, true);
			}
		}
	}

	private void UpdateNodeDescribe()
	{
		if (ShowData != null)
		{
			string text = string.Empty;
			if (ShowData.MissionViewShowData.MainStepInfo != null)
			{
				text = MissionViewStepTextUtil.GetStepTextByConfig(ShowData.MissionViewShowData.Id, ShowData.MissionViewShowData.MainStepInfo);
			}
			else if (ShowData.MissionViewShowData.DataSource == EMissionItemViewDataSource.BehaviorTree)
			{
				text = GeneralLogicTreeController.Instance.GetNodeTrackText(ShowData.MissionViewShowData.Id, ShowData.NodeId);
			}
			Log.Instance.Info((ELogModule)104, (ELogAuthor)19, "BattleQuestUpdateTipsView:UpdateNodeDescribe", new ReadOnlySpan<(string, object)>(("describe", (object)text)));
			GetText(1).SetText(text, true);
		}
	}

	private void OpenNewMissionTipsView()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		if (ShowData == null)
		{
			return;
		}
		EventSystem.Instance.Emit(EEventName.MissionUpdate, ShowData.IsNewQuest);
		if (ShowData.IsNewQuest)
		{
			Nullable val = QuestNewModel.Instance.GetQuest(ShowData.QuestId)?.Type;
			if (val.HasValue && QuestNewConfig.Instance.GetNewTipsShowTime((int)val.Value) > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.NewMissionTips, ShowData.QuestId);
			}
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			OnClickTrack();
		}
	}

	private void OnClickTrack()
	{
		if (!LockClickTrack && ShowData != null && ShowData.QuestId != 0)
		{
			LockClickTrack = true;
			if (!IsClicked)
			{
				EventSystem.Instance.Emit(EEventName.QuestUpdateTipsClickTrack);
				IsClicked = true;
			}
			QuestNewController.Instance.RequestTrackQuest(ShowData.QuestId, bTrack: true, ERequestTrackOperate.Manual, ESetTrackReason.None, () =>
			{
				LockClickTrack = false;
			});
		}
	}

	public bool IsClosing()
	{
		return IsPlayCloseSequence;
	}
}
