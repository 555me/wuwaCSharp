using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionPanel : BattleChildViewPanel
{
	private enum EChildComponent
	{
		MissionItemView,
		QuestUpdateTips,
		MissionItemViewRoot,
		ActMissionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddControllers_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		private UUIItem _003CverticalLayout_003E5__2;

		private Awaiter<BattleQuestUpdateTipsView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleQuestUpdateTipsView> val;
				if (num != 0)
				{
					PendingProcessController pendingProcessController = new PendingProcessController(missionPanel.CheckDeleteSameTreeHandle, missionPanel.MissionItemViewStartTrackHandle, missionPanel.MissionItemViewEndTrackHandle, missionPanel.MissionItemViewRefreshHandle, missionPanel.ShowQuestUpdateTipsHandle, missionPanel.StepConditionIndexChange);
					missionPanel.Controllers[0] = pendingProcessController;
					UUIItem item = missionPanel.GetItem(1);
					_003CverticalLayout_003E5__2 = missionPanel.GetItem(2);
					val = missionPanel.NewDynamicChildViewAsync<BattleQuestUpdateTipsView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleQuestUpdateTipsView>, _003CAddControllers_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleQuestUpdateTipsView result = val.GetResult();
				QuestUpdateTipsController questUpdateTipsController = new QuestUpdateTipsController(new LevelSequencePlayer(missionPanel.RootItem), result, missionPanel.CheckMissionItemViewShowEmptyHandle, _003CverticalLayout_003E5__2);
				missionPanel.Controllers[1] = questUpdateTipsController;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CverticalLayout_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CverticalLayout_003E5__2 = null;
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
	private struct _003CCheckPendingShowViews_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public EMissionItemView viewType;

		public MissionItemViewEndTrackProcess processInfo;

		private List<IMissionItemViewShowData> _003CpendingShowViews_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019a;
				}
				int num2 = missionPanel.FindInPendingViewIndex(viewType, processInfo.Id);
				if (num2 < 0)
				{
					result = true;
				}
				else
				{
					MissionViewItem valueOrDefault = ListExtensions.GetValueOrDefault<MissionViewItem>((IReadOnlyList<MissionViewItem>)missionPanel.MissionItemViews, (int)viewType);
					if (valueOrDefault == null)
					{
						result = true;
					}
					else
					{
						_003CpendingShowViews_003E5__2 = missionPanel.PendingShowViewsMap.GetValueOrDefault(viewType);
						if (_003CpendingShowViews_003E5__2 != null)
						{
							_003CpendingShowViews_003E5__2.RemoveAt(num2);
							val = valueOrDefault.EndShow(processInfo.ProcessId, processInfo.IsSkipAnim).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckPendingShowViews_003Ed__28>(ref val, ref this);
								return;
							}
							goto IL_010a;
						}
						result = true;
					}
				}
				goto end_IL_000e;
				IL_010a:
				val.GetResult();
				if (_003CpendingShowViews_003E5__2.Count != 0)
				{
					val = missionPanel.UpdatePendingShowView(viewType, processInfo.ProcessId, processInfo.IsSkipAnim).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckPendingShowViews_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_019a;
				}
				result = true;
				goto end_IL_000e;
				IL_019a:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpendingShowViews_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpendingShowViews_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CInitMissionItemView_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		private UUIItem _003Citem2_003E5__2;

		private UUIItem _003Citem3_003E5__3;

		private MissionViewItem _003CfirstView_003E5__4;

		private MissionViewItem _003CsecondView_003E5__5;

		private MissionViewItem _003CthirdView_003E5__6;

		private Awaiter<MissionViewItem?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			try
			{
				Awaiter<MissionViewItem> val2;
				Awaiter<bool> val;
				MissionViewItem result;
				switch (num)
				{
				default:
				{
					UUIItem item = missionPanel.GetItem(0);
					_003Citem2_003E5__2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item.GetParentAsUIItem());
					_003Citem3_003E5__3 = LguiUtil.Instance.CopyItem(_003Citem2_003E5__2, (USceneComponent?)(object)_003Citem2_003E5__2.GetParentAsUIItem());
					val2 = missionPanel.NewDynamicChildViewAsync<MissionViewItem>(((UActorComponent)item).GetOwner(), EMissionItemView.FirstRow).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MissionViewItem>, _003CInitMissionItemView_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_00d3;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c4;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0233;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b5;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c4:
					result = val2.GetResult();
					_003CsecondView_003E5__5 = result;
					val = _003CsecondView_003E5__5.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitMissionItemView_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0233;
					IL_00d3:
					result = val2.GetResult();
					_003CfirstView_003E5__4 = result;
					val = _003CfirstView_003E5__4.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitMissionItemView_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0142;
					IL_02b5:
					result = val2.GetResult();
					_003CthirdView_003E5__6 = result;
					val = _003CthirdView_003E5__6.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitMissionItemView_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0142:
					val.GetResult();
					missionPanel.MissionItemViews[0] = _003CfirstView_003E5__4;
					val2 = missionPanel.NewDynamicChildViewAsync<MissionViewItem>(((UActorComponent)_003Citem2_003E5__2).GetOwner(), EMissionItemView.SecondRow).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MissionViewItem>, _003CInitMissionItemView_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_01c4;
					IL_0233:
					val.GetResult();
					missionPanel.MissionItemViews[1] = _003CsecondView_003E5__5;
					val2 = missionPanel.NewDynamicChildViewAsync<MissionViewItem>(((UActorComponent)_003Citem3_003E5__3).GetOwner(), EMissionItemView.ThirdRow).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MissionViewItem>, _003CInitMissionItemView_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_02b5;
				}
				val.GetResult();
				missionPanel.MissionItemViews[2] = _003CthirdView_003E5__6;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem2_003E5__2 = null;
				_003Citem3_003E5__3 = null;
				_003CfirstView_003E5__4 = null;
				_003CsecondView_003E5__5 = null;
				_003CthirdView_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem2_003E5__2 = null;
			_003Citem3_003E5__3 = null;
			_003CfirstView_003E5__4 = null;
			_003CsecondView_003E5__5 = null;
			_003CthirdView_003E5__6 = null;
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
	private struct _003CInitializeAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					missionPanel.RestoreTrackedQuestWhenReady = missionPanel.RestoreWhenInit && BattleUiModel.Instance.NeedRestoreMissionViewOnLogin;
					val2 = missionPanel.AddControllers();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0092;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0102:
					val.GetResult();
					val2 = missionPanel.InitMissionItemView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_0092:
					val.GetResult();
					val2 = UniTask.WhenAll(new UniTask[1] { missionPanel.NewDangoAbyssInfo() });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				val.GetResult();
				if (missionPanel.RestoreWhenInit)
				{
					missionPanel.RestoreMissionViewItemByData();
				}
				missionPanel.RootItem.SetAnchorOffsetX(0f);
				UUIItem? item = missionPanel.GetItem(1);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				missionPanel.GetItem(2).SetUIActive(true);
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
	private struct _003CMissionItemViewEndTrackHandle_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public MissionItemViewEndTrackProcess processInfo;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
					MissionViewItem missionViewItem = missionPanel.MissionItemViews[0];
					long id = processInfo.Id;
					if (id == missionViewItem.ShowDataId || id == missionViewItem.ShowData?.ParentId)
					{
						val = missionViewItem.EndShow(processInfo.ProcessId, processInfo.IsSkipAnim, (ETreeTextExpressReason)processInfo.Reason).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMissionItemViewEndTrackHandle_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_0109;
					}
					val = missionPanel.CheckPendingShowViews(EMissionItemView.SecondRow, processInfo).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMissionItemViewEndTrackHandle_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0178;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0178;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0178:
					if (val.GetResult())
					{
						val = missionPanel.CheckPendingShowViews(EMissionItemView.ThirdRow, processInfo).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMissionItemViewEndTrackHandle_003Ed__27>(ref val, ref this);
							return;
						}
						break;
					}
					result = true;
					goto end_IL_000e;
					IL_0109:
					result = val.GetResult();
					goto end_IL_000e;
				}
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CMissionItemViewRefreshHandle_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public MissionItemViewRefreshProcess process;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b4;
				}
				missionPanel.UpdatePendingShowViews(process.ShowData);
				MissionViewItem[] missionItemViews = missionPanel.MissionItemViews;
				int num2 = 0;
				while (true)
				{
					if (num2 < missionItemViews.Length)
					{
						MissionViewItem missionViewItem = missionItemViews[num2];
						if (missionViewItem.ShowDataId == process.ShowData.Id || (missionViewItem.ShowDataId == process.ShowData.ParentId && process.ShowData.ParentId.HasValue) || (missionViewItem.ShowData?.ParentId == process.ShowData.ParentId && process.ShowData.ParentId.HasValue))
						{
							val = missionViewItem.OnLogicTreeUpdateShow(process.ProcessId, process.ShowData, process.IsSkipAnim).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMissionItemViewRefreshHandle_003Ed__26>(ref val, ref this);
								return;
							}
							goto IL_01b4;
						}
						num2++;
						continue;
					}
					result = true;
					break;
				}
				goto end_IL_000e;
				IL_01b4:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CMissionItemViewStartTrackHandle_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionItemViewStartTrackProcess processInfo;

		public MissionPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0185;
				}
				IMissionItemViewShowData showData = processInfo.ShowData;
				ETreeTextExpressReason reason = processInfo.Reason;
				EMissionItemView? eMissionItemView = BattleUiModel.Instance.CheckMissionViewItem(showData, reason);
				if (!eMissionItemView.HasValue)
				{
					result = true;
				}
				else
				{
					EMissionItemView value = eMissionItemView.Value;
					if (value != EMissionItemView.FirstRow)
					{
						if ((uint)(value - 1) <= 1u)
						{
							val = missionPanel.TryUsePendingViewShow(eMissionItemView.Value, processInfo.ProcessId, showData, processInfo.IsSkipAnim).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMissionItemViewStartTrackHandle_003Ed__25>(ref val, ref this);
								return;
							}
							goto IL_0185;
						}
					}
					else if (missionPanel.CanShowFirstRow())
					{
						val = ListExtensions.GetValueOrDefault<MissionViewItem>((IReadOnlyList<MissionViewItem>)missionPanel.MissionItemViews, (int)eMissionItemView.Value).StartShow(processInfo.ProcessId, showData, processInfo.IsSkipAnim).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMissionItemViewStartTrackHandle_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_0102;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_0102:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0185:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CNewDangoAbyssInfo_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		private Awaiter<DangoAbyssBattlePanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			try
			{
				Awaiter<DangoAbyssBattlePanel> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				int instanceId = CreatureModel.Instance.GetInstanceId();
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
				if (config.HasValue)
				{
					InstanceDungeon valueOrDefault = config.GetValueOrDefault();
					if (valueOrDefault.InstSubType == 33)
					{
						UUIItem item = missionPanel.GetItem(3);
						val = missionPanel.NewDynamicChildViewByResourceId<DangoAbyssBattlePanel>(item, "UiItem_AnniversaryCelebrationMission").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DangoAbyssBattlePanel>, _003CNewDangoAbyssInfo_003Ed__39>(ref val, ref this);
							return;
						}
						goto IL_00bf;
					}
				}
				goto end_IL_000e;
				IL_00bf:
				DangoAbyssBattlePanel result = val.GetResult();
				missionPanel.DangoAbyssBattlePanel = result;
				missionPanel.DangoAbyssBattlePanel.SetVisible(0, bVisible: true);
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
	private struct _003CShowQuestUpdateTipsHandle_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public ShowQuestUpdateTipsProcess process;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = ((QuestUpdateTipsController)missionPanel.Controllers[1]).ShowQuestUpdateTipsHandle(process).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowQuestUpdateTipsHandle_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CStepConditionIndexChange_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public StepConditionIndexChangeProcess process;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = missionPanel.MissionItemViews[(int)process.ViewId].ChildStepConditionIndexChange(process.StepId, process.CurConditionTextIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStepConditionIndexChange_003Ed__34>(ref val2, ref this);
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
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CTryUsePendingViewShow_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public EMissionItemView viewType;

		public IMissionItemViewShowData showData;

		public int processId;

		public bool bSkipAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				if (!missionPanel.PendingShowViewsMap.TryGetValue(viewType, out List<IMissionItemViewShowData> value))
				{
					value = (missionPanel.PendingShowViewsMap[viewType] = new List<IMissionItemViewShowData>());
				}
				int num2 = missionPanel.FindInPendingViewIndex(viewType, showData.Id);
				if (num2 < 0)
				{
					value.Add(showData);
					goto IL_00b1;
				}
				value[num2] = showData;
				if (missionPanel.MissionItemViews[1].ShowDataId == showData.Id)
				{
					goto IL_00b1;
				}
				result = true;
				goto end_IL_000e;
				IL_011b:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00b1:
				val = missionPanel.UpdatePendingShowView(viewType, processId, bSkipAnim).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryUsePendingViewShow_003Ed__31>(ref val, ref this);
					return;
				}
				goto IL_011b;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CUpdatePendingShowView_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionPanel _003C_003E4__this;

		public EMissionItemView viewType;

		public int processId;

		public bool bSkipAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionPanel missionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				MissionViewItem valueOrDefault = ListExtensions.GetValueOrDefault<MissionViewItem>((IReadOnlyList<MissionViewItem>)missionPanel.MissionItemViews, (int)viewType);
				if (valueOrDefault == null)
				{
					result = true;
				}
				else
				{
					List<IMissionItemViewShowData> valueOrDefault2 = missionPanel.PendingShowViewsMap.GetValueOrDefault(viewType);
					if (valueOrDefault2 != null)
					{
						BattleUiModel.Instance.SortMissionViewItem(valueOrDefault2);
						IMissionItemViewShowData showData = valueOrDefault2[valueOrDefault2.Count - 1];
						val = valueOrDefault.StartShow(processId, showData, bSkipAnim).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdatePendingShowView_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_00d1;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_00d1:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]MissionPanelTick", "", "");

	private bool RestoreWhenInit = true;

	private bool RestoreTrackedQuestWhenReady;

	private readonly MissionPanelControllerBase[] Controllers = new MissionPanelControllerBase[2];

	private readonly MissionViewItem[] MissionItemViews = new MissionViewItem[3];

	private readonly Dictionary<EMissionItemView, List<IMissionItemViewShowData>> PendingShowViewsMap = new Dictionary<EMissionItemView, List<IMissionItemViewShowData>>();

	private DangoAbyssBattlePanel? DangoAbyssBattlePanel;

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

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

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__10))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMissionItemView_003Ed__11))]
	private UniTask InitMissionItemView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMissionItemView_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMissionItemView_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RestoreMissionViewItemByData()
	{
		Dictionary<EMissionItemView, IMissionItemViewShowData> allMissionViewData = BattleUiModel.Instance.GetAllMissionViewData();
		PendingProcessController pendingProcessController = Controllers[0] as PendingProcessController;
		if (allMissionViewData == null)
		{
			return;
		}
		foreach (IMissionItemViewShowData value in allMissionViewData.Values)
		{
			switch (value.DataSource)
			{
			case EMissionItemViewDataSource.BehaviorTree:
				pendingProcessController.BehaviorTreeStartShow((BehaviorTreeViewShowData)value, ETreeTextExpressReason.None, bSkipAnim: true);
				break;
			case EMissionItemViewDataSource.FishingEntrust:
				pendingProcessController.FishingEntrustStartShow((FishingEntrustViewShowData)value, ETreeTextExpressReason.None);
				break;
			}
		}
	}

	public void SetRestoreWhenInit(bool restoreWhenInit)
	{
		RestoreWhenInit = restoreWhenInit;
	}

	private bool TryRestoreTrackedQuestOnLogin()
	{
		if (!RestoreTrackedQuestWhenReady)
		{
			return true;
		}
		if (!GeneralLogicTreeModel.Instance.IsWakeUp)
		{
			return false;
		}
		Quest? curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		BaseBehaviorTree baseBehaviorTree = curTrackedQuest?.Tree;
		if (curTrackedQuest != null && (baseBehaviorTree == null || baseBehaviorTree.GetBlackBoard().IsSleeping))
		{
			return false;
		}
		RestoreTrackedQuestWhenReady = false;
		BattleUiModel.Instance.NeedRestoreMissionViewOnLogin = false;
		if (baseBehaviorTree != null)
		{
			((PendingProcessController)Controllers[0]).RestoreTrackedQuestOnLogin(baseBehaviorTree.GetBlackBoard().CreateShowData(), baseBehaviorTree.TreeIncId);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CAddControllers_003Ed__15))]
	private UniTask AddControllers()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddControllers_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddControllers_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckDeleteSameTreeHandle()
	{
		return !GetActive();
	}

	public override void Reset()
	{
		PendingShowViewsMap.Clear();
		MissionViewItem[] missionItemViews = MissionItemViews;
		for (int i = 0; i < missionItemViews.Length; i++)
		{
			missionItemViews[i].Destroy();
		}
		Array.Clear(MissionItemViews);
		MissionPanelControllerBase[] controllers = Controllers;
		for (int i = 0; i < controllers.Length; i++)
		{
			controllers[i].OnDestroy();
		}
		base.Reset();
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		MissionViewItem[] missionItemViews = MissionItemViews;
		for (int i = 0; i < missionItemViews.Length; i++)
		{
			missionItemViews[i].OnPanelShow();
		}
		((QuestUpdateTipsController)Controllers[1]).OnPanelShow();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		MissionViewItem[] missionItemViews = MissionItemViews;
		for (int i = 0; i < missionItemViews.Length; i++)
		{
			missionItemViews[i].OnPanelHide();
		}
		((QuestUpdateTipsController)Controllers[1]).OnPanelHide();
	}

	protected override void AddEvents()
	{
		MissionPanelControllerBase[] controllers = Controllers;
		for (int i = 0; i < controllers.Length; i++)
		{
			controllers[i].AddEvents();
		}
		EventSystem.Instance.Add(EEventName.QuestUpdateTipsEndSequenceStart, (Action)OnQuestUpdateTipsEndSequenceStart);
		EventSystem.Instance.Add(EEventName.MissionTrackRuleChange, (Action)OnMissionTrackRuleChange);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void RemoveEvents()
	{
		MissionPanelControllerBase[] controllers = Controllers;
		for (int i = 0; i < controllers.Length; i++)
		{
			controllers[i].RemoveEvents();
		}
		EventSystem.Instance.Remove(EEventName.QuestUpdateTipsEndSequenceStart, (Action)OnQuestUpdateTipsEndSequenceStart);
		EventSystem.Instance.Remove(EEventName.MissionTrackRuleChange, (Action)OnMissionTrackRuleChange);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.WorldDoneAndLoadingClosed && TryRestoreTrackedQuestOnLogin())
		{
			UniTaskExtensions.Forget(((PendingProcessController)Controllers[0]).ProcessCacheList());
			TreeViewTick(delta);
		}
	}

	private void TreeViewTick(float delta)
	{
		if (MissionItemViews[0] != null)
		{
			TPendingProcess currentProcess = ((PendingProcessController)Controllers[0]).GetCurrentProcess();
			MissionViewItem[] missionItemViews = MissionItemViews;
			for (int i = 0; i < missionItemViews.Length; i++)
			{
				missionItemViews[i].OnRefresh(delta, currentProcess?.ProcessId ?? 0);
			}
		}
	}

	private bool CanShowFirstRow()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			if (RecallQuestModel.Instance.CanMissionShowFirstRow())
			{
				return true;
			}
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CMissionItemViewStartTrackHandle_003Ed__25))]
	private UniTask<bool> MissionItemViewStartTrackHandle(MissionItemViewStartTrackProcess processInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMissionItemViewStartTrackHandle_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.processInfo = processInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMissionItemViewStartTrackHandle_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMissionItemViewRefreshHandle_003Ed__26))]
	private UniTask<bool> MissionItemViewRefreshHandle(MissionItemViewRefreshProcess process)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMissionItemViewRefreshHandle_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.process = process;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMissionItemViewRefreshHandle_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMissionItemViewEndTrackHandle_003Ed__27))]
	private UniTask<bool> MissionItemViewEndTrackHandle(MissionItemViewEndTrackProcess processInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMissionItemViewEndTrackHandle_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.processInfo = processInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMissionItemViewEndTrackHandle_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckPendingShowViews_003Ed__28))]
	private UniTask<bool> CheckPendingShowViews(EMissionItemView viewType, MissionItemViewEndTrackProcess processInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPendingShowViews_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj.processInfo = processInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPendingShowViews_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdatePendingShowViews(IMissionItemViewShowData showData)
	{
		foreach (var (viewType, list2) in PendingShowViewsMap)
		{
			int num = FindInPendingViewIndex(viewType, showData.Id);
			if (num >= 0)
			{
				list2[num] = showData;
			}
		}
	}

	private int FindInPendingViewIndex(EMissionItemView viewType, long id)
	{
		if (PendingShowViewsMap.TryGetValue(viewType, out List<IMissionItemViewShowData> value))
		{
			return value.FindIndex((IMissionItemViewShowData missionItemViewShowData) => missionItemViewShowData.Id == id);
		}
		return -1;
	}

	[AsyncStateMachine(typeof(_003CTryUsePendingViewShow_003Ed__31))]
	private UniTask<bool> TryUsePendingViewShow(EMissionItemView viewType, int processId, IMissionItemViewShowData showData, bool bSkipAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CTryUsePendingViewShow_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj.processId = processId;
		obj.showData = showData;
		obj.bSkipAnim = bSkipAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryUsePendingViewShow_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdatePendingShowView_003Ed__32))]
	private UniTask<bool> UpdatePendingShowView(EMissionItemView viewType, int processId, bool bSkipAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdatePendingShowView_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj.processId = processId;
		obj.bSkipAnim = bSkipAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdatePendingShowView_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowQuestUpdateTipsHandle_003Ed__33))]
	private UniTask<bool> ShowQuestUpdateTipsHandle(ShowQuestUpdateTipsProcess process)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowQuestUpdateTipsHandle_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.process = process;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowQuestUpdateTipsHandle_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStepConditionIndexChange_003Ed__34))]
	private UniTask<bool> StepConditionIndexChange(StepConditionIndexChangeProcess process)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStepConditionIndexChange_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.process = process;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStepConditionIndexChange_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckMissionItemViewShowEmptyHandle()
	{
		for (int i = 0; i < MissionItemViews.Length; i++)
		{
			MissionViewItem missionViewItem = MissionItemViews[i];
			if (BattleUiModel.Instance.IsShowingMissionViewItems?.GetValueOrDefault((EMissionItemView)i) == true && missionViewItem.CheckVisible())
			{
				return false;
			}
		}
		return true;
	}

	private void OnQuestUpdateTipsEndSequenceStart()
	{
		TPendingProcess currentProcess = ((PendingProcessController)Controllers[0]).GetCurrentProcess();
		if (currentProcess == null)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "MissionPanel:任务更新提示结束动画开始时找不到当前正在处理的操作", default(ReadOnlySpan<(string, object)>));
		}
		else if (!(currentProcess is ShowQuestUpdateTipsProcess showQuestUpdateTipsProcess))
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "MissionPanel:任务更新提示结束动画开始时当前正在处理的操作类型异常", new ReadOnlySpan<(string, object)>(("processType", (object)currentProcess.ProcessType)));
		}
		else
		{
			UpdatePendingShowViews(showQuestUpdateTipsProcess.Info.MissionViewShowData);
		}
	}

	private void OnMissionTrackRuleChange()
	{
		RestoreMissionViewItemByData();
	}

	private void OnWorldDoneAndCloseLoading()
	{
		BattleUiModel.Instance.CheckAndUpdateRule();
	}

	[AsyncStateMachine(typeof(_003CNewDangoAbyssInfo_003Ed__39))]
	private UniTask NewDangoAbyssInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDangoAbyssInfo_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDangoAbyssInfo_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnCheckBattleChildViewPanelShowCondition()
	{
		return BattleUiModel.Instance.IsMissionPanelVisible;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		return DangoAbyssBattlePanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
