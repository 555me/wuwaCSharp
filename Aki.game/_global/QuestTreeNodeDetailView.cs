using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeNodeDetailView : UiViewBase, IPopViewWithCustomUiBlurItem
{
	private class EComponentDefine
	{
		public const int SpriteTypeIcon = 0;

		public const int TextName = 1;

		public const int TextRegion = 2;

		public const int ItemMultiPics = 3;

		public const int ItemPic = 4;

		public const int ItemInUse = 5;

		public const int ItemTargetParent = 6;

		public const int ItemTargetTitleParent = 7;

		public const int TextTargetTitle = 8;

		public const int LayoutTargets = 9;

		public const int ItemTarget = 10;

		public const int TextDesc = 11;

		public const int ItemRewardParent = 12;

		public const int ItemRewardContent = 13;

		public const int ItemReward = 14;

		public const int ItemBtnParent = 15;

		public const int ItemBtnCancelTrack = 16;

		public const int ItemBtnGotoHalf = 17;

		public const int ItemBtnGoto = 18;

		public const int ItemFinished = 19;

		public const int ItemLock = 20;

		public const int ItemInUseBottom = 21;

		public const int ScrollRewards = 22;

		public const int TextLock = 23;

		public const int ScrollText = 24;

		public const int BottomItem = 25;

		public const int RestartRecallButton = 26;

		public const int RecallButton = 27;

		public const int RecallButtonParentItem = 28;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeDetailView CS_0024_003C_003E8__locals42 = _003C_003E4__this;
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
						goto IL_030a;
					}
					CS_0024_003C_003E8__locals42.Data = CS_0024_003C_003E8__locals42.OpenParam as QuestTreeNodeData;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals42.ImageItem = new QuestTreeDetailImageItem(CS_0024_003C_003E8__locals42.Data);
					list.Add(CS_0024_003C_003E8__locals42.ImageItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals42.LayoutTargets = new GenericLayout<QuestTreeNodeTargetItem, IQuestTreeNodeTarget>((UUILayoutBase)(object)CS_0024_003C_003E8__locals42.GetVerticalLayout(9), () => new QuestTreeNodeTargetItem());
					CS_0024_003C_003E8__locals42.ScrollRewards = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(CS_0024_003C_003E8__locals42.GetScrollViewWithScrollbar(22), () => new CommonItemSmallItemGrid
					{
						ShowReceivedCallBack = (TItem data) => CS_0024_003C_003E8__locals42.Data.State == EQuestTreeNodeState.Finished
					});
					CS_0024_003C_003E8__locals42.BtnCancel = new ButtonItem();
					CS_0024_003C_003E8__locals42.BtnGoto = new ButtonItem();
					CS_0024_003C_003E8__locals42.BtnGotoHalf = new ButtonItem();
					CS_0024_003C_003E8__locals42.BtnRecall = new ButtonItem();
					CS_0024_003C_003E8__locals42.RestartRecallButton = new ButtonItem();
					CS_0024_003C_003E8__locals42.BtnCancel.SetFunction(CS_0024_003C_003E8__locals42.OnBtnCancelClick);
					CS_0024_003C_003E8__locals42.BtnGoto.SetFunction(CS_0024_003C_003E8__locals42.OnBtnGotoClick);
					CS_0024_003C_003E8__locals42.BtnGotoHalf.SetFunction(CS_0024_003C_003E8__locals42.OnBtnGotoClick);
					CS_0024_003C_003E8__locals42.BtnRecall.SetFunction(CS_0024_003C_003E8__locals42.OnBtnRecall);
					CS_0024_003C_003E8__locals42.RestartRecallButton.SetFunction(CS_0024_003C_003E8__locals42.OnRestartRecallBtnClick);
					CS_0024_003C_003E8__locals42.TipsItem = new QuestTreeNodeDetailTipsItem(CS_0024_003C_003E8__locals42.Data);
					list.AddRange(new _003C_003Ez__ReadOnlyArray<UniTask>(new UniTask[6]
					{
						CS_0024_003C_003E8__locals42.BtnCancel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(16)).GetOwner()),
						CS_0024_003C_003E8__locals42.BtnGoto.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(18)).GetOwner()),
						CS_0024_003C_003E8__locals42.BtnGotoHalf.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(17)).GetOwner()),
						CS_0024_003C_003E8__locals42.TipsItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(21)).GetOwner()),
						CS_0024_003C_003E8__locals42.BtnRecall.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(27)).GetOwner()),
						CS_0024_003C_003E8__locals42.RestartRecallButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals42.GetItem(26)).GetOwner())
					}));
					CS_0024_003C_003E8__locals42.SetUiBlurOverrideItem();
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals42.RefreshInfos();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_030a;
				IL_030a:
				val.GetResult();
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
	private struct _003COnDataUpdateImp_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeDetailView questTreeNodeDetailView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (questTreeNodeDetailView.IsRefreshedFromSuspended)
					{
						questTreeNodeDetailView.IsRefreshedFromSuspended = false;
						val2 = questTreeNodeDetailView.PlaySequenceAsync("Close");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDataUpdateImp_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_009e;
					}
					val2 = questTreeNodeDetailView.RefreshInfos();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDataUpdateImp_003Ed__34>(ref val, ref this);
						return;
					}
					break;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016c;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fd:
					val.GetResult();
					val2 = questTreeNodeDetailView.PlaySequenceAsync("Start");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDataUpdateImp_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_016c;
					IL_016c:
					val.GetResult();
					goto end_IL_000e;
					IL_009e:
					val.GetResult();
					val2 = questTreeNodeDetailView.RefreshInfos();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDataUpdateImp_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00fd;
				}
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
	private struct _003CRefreshInfos_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeDetailView _003C_003E4__this;

		private Quest _003Cquest_003E5__2;

		private List<UniTask> _003Cpromises_003E5__3;

		private bool _003CisSuspendByOnline_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_043a: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeDetailView questTreeNodeDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				QuestTreeNode config;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0456;
					}
					_003Cquest_003E5__2 = QuestNewModel.Instance.GetQuest(questTreeNodeDetailView.Data.QuestId);
					_003Cpromises_003E5__3 = new List<UniTask>();
					_003Cpromises_003E5__3.Add(questTreeNodeDetailView.SetSpriteAsync(questTreeNodeDetailView.Data.TypeIconPath, questTreeNodeDetailView.GetSprite(0), setSize: false));
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = questTreeNodeDetailView.GetText(1);
					config = questTreeNodeDetailView.Data.Config;
					instance.SetLocalTextNew(text, config.Name);
					QuestTreeChapterData chapterDataById = QuestTreeModel.Instance.GetChapterDataById(questTreeNodeDetailView.Data.ChapterId);
					UUIText text2 = questTreeNodeDetailView.GetText(2);
					config = questTreeNodeDetailView.Data.Config;
					if (config.QuestType == 1)
					{
						((UUIItem)text2).SetUIActive(true);
						LguiUtil instance2 = LguiUtil.Instance;
						config = questTreeNodeDetailView.Data.Config;
						instance2.SetLocalTextNew(text2, config.QuestChapterName ?? "");
					}
					else
					{
						((UUIItem)text2).SetUIActive(false);
						LguiUtil instance3 = LguiUtil.Instance;
						ref Nullable config2 = ref chapterDataById.Config;
						object textStringId;
						if (!config2.HasValue)
						{
							textStringId = null;
						}
						else
						{
							QuestTreeChapter valueOrDefault = config2.GetValueOrDefault();
							textStringId = valueOrDefault.RegionName;
						}
						instance3.SetLocalTextNew(text2, (string?)textStringId);
					}
					QuestTreeDetailImageItem imageItem = questTreeNodeDetailView.ImageItem;
					int uiActive;
					if (questTreeNodeDetailView.Data.DisplayState >= EQuestTreeNodeState.Available)
					{
						config = questTreeNodeDetailView.Data.Config;
						uiActive = ((config.NodeType == 1) ? 1 : 0);
					}
					else
					{
						uiActive = 0;
					}
					imageItem.SetUiActive((byte)uiActive != 0);
					val2 = questTreeNodeDetailView.ImageItem.RefreshInfoAsync(questTreeNodeDetailView.Data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshInfos_003Ed__23>(ref val, ref this);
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
				questTreeNodeDetailView.GetItem(7).SetUIActive(questTreeNodeDetailView.Data.DisplayState <= EQuestTreeNodeState.Available);
				questTreeNodeDetailView.LayoutTargets.RefreshByData(questTreeNodeDetailView.Data.GetTargetDataList());
				if (questTreeNodeDetailView.Data.DisplayState == EQuestTreeNodeState.Available)
				{
					LguiUtil.Instance.SetLocalTextNew(questTreeNodeDetailView.GetText(8), "QuestTree_AcceptCondition");
				}
				else if (questTreeNodeDetailView.Data.DisplayState == EQuestTreeNodeState.Locked)
				{
					LguiUtil.Instance.SetLocalTextNew(questTreeNodeDetailView.GetText(8), "QuestTree_UnlockCondition");
				}
				((UUIScrollViewComponent)questTreeNodeDetailView.GetScrollViewWithScrollbar(24)).SetScrollProgress(0f);
				((UUIItem)questTreeNodeDetailView.GetText(11)).SetUIActive(questTreeNodeDetailView.Data.State >= EQuestTreeNodeState.InProgress);
				LguiUtil.Instance.SetLocalTextNew(questTreeNodeDetailView.GetText(11), questTreeNodeDetailView.Data.Desc);
				List<TItem> rewardList = questTreeNodeDetailView.Data.RewardList;
				UUIItem? item = questTreeNodeDetailView.GetItem(12);
				config = questTreeNodeDetailView.Data.Config;
				item.SetUIActive(config.ShowQuestReward && rewardList.Count > 0);
				questTreeNodeDetailView.ScrollRewards.RefreshByData(rewardList);
				Quest quest = _003Cquest_003E5__2;
				_003CisSuspendByOnline_003E5__4 = quest != null && quest.IsSuspend() && _003Cquest_003E5__2.GetSuspendType() == EBehaviorTreeSuspendType.Online;
				questTreeNodeDetailView.GetItem(19).SetUIActive(questTreeNodeDetailView.Data.State == EQuestTreeNodeState.Finished && questTreeNodeDetailView.Data.RecallId == 0);
				questTreeNodeDetailView.GetItem(20).SetUIActive(questTreeNodeDetailView.Data.DisplayState == EQuestTreeNodeState.Locked && !_003CisSuspendByOnline_003E5__4 && !questTreeNodeDetailView.ShouldShowGotoBtn());
				questTreeNodeDetailView.RefreshLockText();
				questTreeNodeDetailView.GetItem(15).SetUIActive(questTreeNodeDetailView.Data.IsTracking && !_003CisSuspendByOnline_003E5__4);
				questTreeNodeDetailView.BtnGoto.SetActive(questTreeNodeDetailView.ShouldShowGotoBtn());
				questTreeNodeDetailView.GetItem(5).SetUIActive(false);
				questTreeNodeDetailView.TipsItem.SetActive(_003Cquest_003E5__2?.IsSuspend() ?? false);
				questTreeNodeDetailView.TipsItem.UpdateData(questTreeNodeDetailView.Data);
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshInfos_003Ed__23>(ref val, ref this);
					return;
				}
				goto IL_0456;
				IL_0456:
				val.GetResult();
				questTreeNodeDetailView.BtnCancel.SetLocalTextNew("QuestTree_Status_Ongoing_CancelTrack");
				questTreeNodeDetailView.RefreshGotoBtnText();
				questTreeNodeDetailView.BtnGotoHalf.SetLocalTextNew("QuestTree_Status_Ongoing_Track");
				if (questTreeNodeDetailView.Data.DisplayState == EQuestTreeNodeState.Locked)
				{
					questTreeNodeDetailView.TipsItem.SetLocalText("QuestTree_Status_Locked");
				}
				else if (questTreeNodeDetailView.Data.State == EQuestTreeNodeState.Finished)
				{
					questTreeNodeDetailView.TipsItem.SetLocalText("QuestTree_Status_Complete");
				}
				if (_003CisSuspendByOnline_003E5__4)
				{
					questTreeNodeDetailView.TipsItem.SetLocalText("QuestTree_OnlineRestriction");
				}
				else
				{
					questTreeNodeDetailView.TipsItem.SetLocalText("QuestTree_Status_Occupied");
				}
				questTreeNodeDetailView.TipsItem.SetBtnActive(!_003CisSuspendByOnline_003E5__4);
				questTreeNodeDetailView.BtnRecall.SetActive(questTreeNodeDetailView.Data.RecallId > 0 && questTreeNodeDetailView.Data.State == EQuestTreeNodeState.Finished);
				questTreeNodeDetailView.RestartRecallButton.SetActive(questTreeNodeDetailView.Data.RecallId > 0 && RecallQuestModel.Instance.IsRecallHasData(questTreeNodeDetailView.Data.RecallId));
				questTreeNodeDetailView.GetItem(28).SetUIActive(questTreeNodeDetailView.Data.RecallId > 0 && questTreeNodeDetailView.Data.State == EQuestTreeNodeState.Finished);
				questTreeNodeDetailView.BtnRecall.SetLocalTextNew(RecallQuestModel.Instance.IsRecallHasData(questTreeNodeDetailView.Data.RecallId) ? "ContinueRecall" : "StartRecall");
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cquest_003E5__2 = null;
				_003Cpromises_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cquest_003E5__2 = null;
			_003Cpromises_003E5__3 = null;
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

	private QuestTreeNodeData Data;

	private ButtonItem BtnRecall;

	private ButtonItem RestartRecallButton;

	private QuestTreeDetailImageItem ImageItem;

	private GenericLayout<QuestTreeNodeTargetItem, IQuestTreeNodeTarget> LayoutTargets;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> ScrollRewards;

	private ButtonItem BtnCancel;

	private ButtonItem BtnGoto;

	private ButtonItem BtnGotoHalf;

	private QuestTreeNodeDetailTipsItem TipsItem;

	private bool IsRefreshedFromSuspended;

	public QuestTreeNodeDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 29;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetRootItem().SetStretchTop(0f);
		GetRootItem().SetStretchBottom(0f);
		GetRootItem().SetStretchLeft(0f);
		GetRootItem().SetStretchRight(0f);
	}

	protected override void OnBeforeShow()
	{
		QuestTreeModel.Instance.ViewModelChapter.SelectData(Data);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
	}

	protected override void OnBeforeDestroy()
	{
		QuestTreeModel.Instance.ViewModelChapter.SelectData(null);
	}

	public void ChangeData(QuestTreeNodeData data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RefreshInfos();
	}

	public UUIItem GetOverrideRootItem()
	{
		return GetRootItem();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1 || configParams[0] != "RecallButton")
		{
			return null;
		}
		UUIItem item = GetItem(27);
		if (item == null)
		{
			return null;
		}
		if (Info.Instance.IsInGamepad())
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(item);
		}
		return new UUIItem[2] { item, item };
	}

	[AsyncStateMachine(typeof(_003CRefreshInfos_003Ed__23))]
	private UniTask RefreshInfos()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshInfos_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshInfos_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TsUiBlur? GetUiBlurComponent()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = GetRootItem();
		if (rootItem == null)
		{
			return null;
		}
		return ((UActorComponent)rootItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) as TsUiBlur;
	}

	private void SetUiBlurOverrideItem()
	{
		TsUiBlur uiBlurComponent = GetUiBlurComponent();
		if (uiBlurComponent != null)
		{
			UUIItem val = QuestTreeModel.Instance.ViewModelChapter.View?.GetOverrideBlurItem();
			if (val != null && ((UnrealObject)val).IsValid())
			{
				uiBlurComponent.OverrideItem = ((UActorComponent)val).GetOwner();
			}
		}
	}

	private bool ShouldShowGotoBtn()
	{
		if (Data.IsTracking)
		{
			return false;
		}
		if (Data.DisplayState == EQuestTreeNodeState.Available)
		{
			return true;
		}
		Quest quest = QuestNewModel.Instance.GetQuest(Data.QuestId);
		if (quest == null)
		{
			return false;
		}
		if (quest.IsSuspend() && quest.GetSuspendType() == EBehaviorTreeSuspendType.Online)
		{
			return false;
		}
		EQuestSpecialState questSpecialState = QuestNewModel.Instance.GetQuestSpecialState(quest);
		if (((uint)(questSpecialState - 2) <= 1u || questSpecialState == EQuestSpecialState.NotInFocusModeButLock) ? true : false)
		{
			IsRefreshedFromSuspended = true;
			return true;
		}
		return Data.State == EQuestTreeNodeState.InProgress;
	}

	private void RefreshGotoBtnText()
	{
		if (Data.DisplayState == EQuestTreeNodeState.Available)
		{
			BtnGoto.SetLocalTextNew("QuestTree_Status_Acceptable_Go");
			return;
		}
		Quest quest = QuestNewModel.Instance.GetQuest(Data.QuestId);
		if (quest != null)
		{
			switch (QuestNewModel.Instance.GetQuestSpecialState(quest))
			{
			case EQuestSpecialState.LockByLackResource:
				BtnGoto.SetLocalTextNew("GoToDownload");
				break;
			case EQuestSpecialState.ResourceReadyButLock:
				BtnGoto.SetLocalTextNew("GoOnTask");
				break;
			case EQuestSpecialState.NotInFocusModeButLock:
				BtnGoto.SetLocalTextNew("Task_Focus_Tips02");
				break;
			default:
				BtnGoto.SetLocalTextNew("QuestTree_Status_Ongoing_Go");
				break;
			}
		}
	}

	private void RefreshLockText()
	{
		Quest quest = QuestNewModel.Instance.GetQuest(Data.QuestId);
		if (quest != null)
		{
			if (QuestNewModel.Instance.GetQuestSpecialState(quest) == EQuestSpecialState.LockByFocusMode)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(23), "QuestTree_FocusModeTips");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(23), "QuestTree_Status_Locked");
			}
		}
	}

	private void OnBtnCancelClick(int _)
	{
		QuestTreeController.Instance.ReportJump(Data, EQuestTreeLogReportJumpMotion.UnTrack);
		QuestTreeController.Instance.CancelTrackNode(Data);
	}

	private void OnBtnGotoClick(int _)
	{
		Quest quest = QuestNewModel.Instance.GetQuest(Data.QuestId);
		EQuestSpecialState eQuestSpecialState = ((quest != null) ? QuestNewModel.Instance.GetQuestSpecialState(quest) : EQuestSpecialState.None);
		if (Data.DisplayState == EQuestTreeNodeState.Available && eQuestSpecialState != EQuestSpecialState.LockByLackResource)
		{
			Func<bool> onAcceptGoto = Data.GetOnAcceptGoto();
			if (onAcceptGoto != null && onAcceptGoto())
			{
				CloseMe();
			}
			QuestTreeController.Instance.ReportJump(Data, EQuestTreeLogReportJumpMotion.Acceptable);
		}
		else
		{
			QuestTreeController.Instance.ReportJump(Data, EQuestTreeLogReportJumpMotion.Goto);
			QuestTreeController.Instance.TrackOrGotoNode(Data);
		}
	}

	private void OnBtnRecall(int _)
	{
		int recallId = Data.RecallId;
		if (recallId != 0)
		{
			if (!SubPackageDownLoadModel.Instance.CheckAndDownLoadRecallResource(recallId))
			{
				RecallQuestController.Instance.LogReportRecallClick(recallId, 0);
				return;
			}
			RecallQuestController.Instance.LogReportRecallClick(recallId, 1);
			bool bContinue = RecallQuestModel.Instance.IsRecallHasData(recallId);
			RecallQuestController.Instance.RequestStartRecall(recallId, bContinue);
		}
	}

	private void OnRestartRecallBtnClick(int _)
	{
		int recallId = Data.RecallId;
		if (recallId == 0)
		{
			return;
		}
		if (!SubPackageDownLoadModel.Instance.CheckAndDownLoadRecallResource(recallId))
		{
			RecallQuestController.Instance.LogReportRecallClick(recallId, 0);
			return;
		}
		RecallQuestController.Instance.LogReportRecallClick(recallId, 1);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RestartRecall);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RecallQuestController.Instance.RequestStartRecall(recallId, bContinue: false);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnDataUpdate(QuestTreeNodeData data)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (data == Data)
		{
			OnDataUpdateImp();
		}
	}

	[AsyncStateMachine(typeof(_003COnDataUpdateImp_003Ed__34))]
	private UniTask OnDataUpdateImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDataUpdateImp_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDataUpdateImp_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
