using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestInfoItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnQuest = 0;

		public const int ContentLayout = 1;

		public const int ContentItem = 2;

		public const int PnlTips = 3;

		public const int TxtTips = 4;

		public const int ScrollList = 5;

		public const int PnlEmpty = 6;

		public const int TxtEmpty = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestInfoItem _003C_003E4__this;

		private IReadOnlyList<int> _003CcurrentIds_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestInfoItem solarSchoolQuestInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolQuestInfoItem.SequencePlayer = new LevelSequencePlayer(solarSchoolQuestInfoItem.RootItem);
					solarSchoolQuestInfoItem.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)solarSchoolQuestInfoItem.OnSequencePlayEvent);
					UUIVerticalLayout? verticalLayout = solarSchoolQuestInfoItem.GetVerticalLayout(1);
					Func<SolarSchoolQuestInfoEntryItem> gridProxyCreateFunction = solarSchoolQuestInfoItem.CreateContentItem;
					AActor owner = ((UActorComponent)solarSchoolQuestInfoItem.GetItem(2)).GetOwner();
					solarSchoolQuestInfoItem.ContentLayout = new GenericLayout<SolarSchoolQuestInfoEntryItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
					IReadOnlyList<int> infoQuestIds = questData.GetInfoQuestIds();
					IReadOnlyList<int> lastPresentedInfoQuestIds = questData.LastPresentedInfoQuestIds;
					bool flag = lastPresentedInfoQuestIds != null && !solarSchoolQuestInfoItem.IsSameIdList(lastPresentedInfoQuestIds, infoQuestIds);
					_003CcurrentIds_003E5__2 = (flag ? lastPresentedInfoQuestIds : infoQuestIds);
					UniTask val = solarSchoolQuestInfoItem.RefreshContentAsync(_003CcurrentIds_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				solarSchoolQuestInfoItem.RefreshContentState(_003CcurrentIds_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurrentIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurrentIds_003E5__2 = null;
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
	private struct _003CPlayPendingSuccessAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestInfoItem solarSchoolQuestInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<SolarSchoolQuestInfoEntryItem>.Enumerator enumerator = solarSchoolQuestInfoItem.ContentLayout.GetLayoutItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SolarSchoolQuestInfoEntryItem current = enumerator.Current;
							list.Add(current.PlayPendingSuccessAsync());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPendingSuccessAsync_003Ed__24>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySwitchAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestInfoItem _003C_003E4__this;

		public IReadOnlyList<int> questIds;

		private CustomPromise<bool> _003CstopPromise_003E5__2;

		private Awaiter<(int winArgumentIndex, bool result1, bool result2)> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestInfoItem solarSchoolQuestInfoItem = _003C_003E4__this;
			try
			{
				Awaiter<(int, bool, bool)> val3;
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val4;
				switch (num)
				{
				default:
					solarSchoolQuestInfoItem.SwitchPromise = new CustomPromise<bool>();
					_003CstopPromise_003E5__2 = new CustomPromise<bool>();
					solarSchoolQuestInfoItem.SequencePlayer.PlaySequencePurely("Switch", blockClick: false, playReverse: false, _003CstopPromise_003E5__2);
					val3 = UniTask.WhenAny<bool, bool>(solarSchoolQuestInfoItem.SwitchPromise.Promise, _003CstopPromise_003E5__2.Promise).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool, bool)>, _003CPlaySwitchAsync_003Ed__18>(ref val3, ref this);
						return;
					}
					goto IL_00c8;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019d;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_019d:
					val2.GetResult();
					val = _003CstopPromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaySwitchAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_00c8:
					val3.GetResult();
					if (solarSchoolQuestInfoItem.SwitchPromise.IsPending)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("eventName", "Sequence_Switch");
						buffer[1] = ("questIds", questIds);
						instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务入口 Switch 未触发内容切换事件", (ReadOnlySpan<(string, object)>)buffer);
					}
					val4 = solarSchoolQuestInfoItem.RefreshContentAsync(questIds);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwitchAsync_003Ed__18>(ref val2, ref this);
						return;
					}
					goto IL_019d;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstopPromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstopPromise_003E5__2 = null;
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
	private struct _003CRefreshAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestInfoItem _003C_003E4__this;

		private SolarSchoolQuestData _003CquestData_003E5__2;

		private IReadOnlyList<int> _003CquestIds_003E5__3;

		private bool _003CidsChanged_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestInfoItem solarSchoolQuestInfoItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					bool flag = SolarSchoolGamePlayModel.Instance.IsFunctionUnlocked(ESolarSchoolFunction.Quest);
					solarSchoolQuestInfoItem.SetUiActive(flag);
					if (flag)
					{
						_003CquestData_003E5__2 = SolarSchoolGamePlayModel.Instance.QuestData;
						_003CquestIds_003E5__3 = _003CquestData_003E5__2.GetInfoQuestIds();
						IReadOnlyList<int> lastPresentedInfoQuestIds = _003CquestData_003E5__2.LastPresentedInfoQuestIds;
						_003CidsChanged_003E5__4 = lastPresentedInfoQuestIds != null && !solarSchoolQuestInfoItem.IsSameIdList(lastPresentedInfoQuestIds, _003CquestIds_003E5__3);
						IReadOnlyList<int> questIds = (_003CidsChanged_003E5__4 ? lastPresentedInfoQuestIds : _003CquestIds_003E5__3);
						solarSchoolQuestInfoItem.RefreshContentState(questIds);
						val2 = solarSchoolQuestInfoItem.RefreshContentAsync(questIds);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0100;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d5;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0240;
					}
					IL_0240:
					val.GetResult();
					break;
					IL_0100:
					val.GetResult();
					val2 = solarSchoolQuestInfoItem.PlayPendingSuccessAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0162;
					IL_01d5:
					val.GetResult();
					solarSchoolQuestInfoItem.RefreshContentState(_003CquestIds_003E5__3);
					val2 = solarSchoolQuestInfoItem.PlayPendingSuccessAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0240;
					IL_0162:
					val.GetResult();
					if (!_003CidsChanged_003E5__4)
					{
						break;
					}
					val2 = solarSchoolQuestInfoItem.PlaySwitchAsync(_003CquestIds_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01d5;
				}
				_003CquestData_003E5__2.CachePresentedInfoQuestIds(_003CquestIds_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CquestData_003E5__2 = null;
				_003CquestIds_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CquestData_003E5__2 = null;
			_003CquestIds_003E5__3 = null;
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
	private struct _003CRefreshContentAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestInfoItem _003C_003E4__this;

		public IReadOnlyList<int> questIds;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestInfoItem solarSchoolQuestInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolQuestInfoItem.ContentLayout.RefreshByDataAsync(questIds);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshContentAsync_003Ed__19>(ref val2, ref this);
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

	private GenericLayout<SolarSchoolQuestInfoEntryItem, int>? ContentLayout;

	private LevelSequencePlayer? SequencePlayer;

	private CustomPromise<bool>? SwitchPromise;

	private bool? IsTipShown;

	private const string SwitchEvent = "Sequence_Switch";

	private const string TipStartSequence = "Tip_Start";

	private const string TipCloseSequence = "Tip_Close";

	private const string RefreshTaskName = "SolarSchoolQuestInfoItem.Refresh";

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnQuestClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestUnlocked, OnQuestChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestProgressChanged, OnQuestChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestRewardClaimed, OnQuestChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestUnlockRedDotChanged, OnQuestChanged);
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)Refresh);
	}

	protected override void OnAfterShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestUnlocked, OnQuestChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestProgressChanged, OnQuestChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestRewardClaimed, OnQuestChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestUnlockRedDotChanged, OnQuestChanged);
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)Refresh);
	}

	public void Refresh()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		TaskManager?.CancelPendingByName("SolarSchoolQuestInfoItem.Refresh");
		UniTaskExtensions.Forget(RunAsyncTask(new UiAsyncTask("SolarSchoolQuestInfoItem.Refresh", RefreshAsync)));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__15))]
	private UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsSameIdList(IReadOnlyList<int> a, IReadOnlyList<int> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!(eventName != "Sequence_Switch"))
		{
			SwitchPromise?.SetResult(true);
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySwitchAsync_003Ed__18))]
	private UniTask PlaySwitchAsync(IReadOnlyList<int> questIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwitchAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.questIds = questIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwitchAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshContentAsync_003Ed__19))]
	private UniTask RefreshContentAsync(IReadOnlyList<int> questIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshContentAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.questIds = questIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshContentAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshContentState(IReadOnlyList<int> questIds)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentDisplayRow = GetCurrentDisplayRow();
		int num = FindImportantQuestId(questIds);
		bool flag = questIds.Count > 0 && num == 0;
		SetScrollListVisible(flag);
		GetItem(6).SetUIActive(!flag);
		if (num != 0)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			Nullable quest = SolarSchoolConfig.Instance.GetQuest(num);
			object textStringId;
			if (!quest.HasValue)
			{
				textStringId = null;
			}
			else
			{
				SolarSchoolQuest valueOrDefault = quest.GetValueOrDefault();
				textStringId = valueOrDefault.MainDesc;
			}
			instance.TrySetLocalTextNew(text, (string?)textStringId);
		}
		else if (!flag)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(7);
			object textStringId2;
			if (!currentDisplayRow.HasValue)
			{
				textStringId2 = null;
			}
			else
			{
				SolarSchoolQuestDisplay valueOrDefault2 = currentDisplayRow.GetValueOrDefault();
				textStringId2 = valueOrDefault2.NoQuestTips;
			}
			instance2.TrySetLocalTextNew(text2, (string?)textStringId2);
		}
		RefreshCountdown(currentDisplayRow);
		RefreshTip(flag && HasRedDotQuest(questIds));
	}

	private void RefreshTip(bool showTip)
	{
		if (IsTipShown != showTip)
		{
			IsTipShown = showTip;
			if (showTip)
			{
				SequencePlayer.PlayOrReplaySequenceByName("Tip_Start");
			}
			else
			{
				SequencePlayer.PlaySequencePurely("Tip_Close", blockClick: false, playReverse: false, null, null, bJumpToLastFrame: true);
			}
		}
	}

	private bool HasRedDotQuest(IReadOnlyList<int> questIds)
	{
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		foreach (int questId in questIds)
		{
			SolarSchoolSingleQuestData questData2 = questData.GetQuestData(questId);
			if (questData2 != null && questData2.ShouldShowQuestUnlockRedDot)
			{
				return true;
			}
		}
		return false;
	}

	private int FindImportantQuestId(IReadOnlyList<int> questIds)
	{
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		foreach (int questId in questIds)
		{
			SolarSchoolSingleQuestData? questData2 = questData.GetQuestData(questId);
			if (questData2 != null && questData2.QuestType == ESolarSchoolQuestShowType.Important)
			{
				return questId;
			}
		}
		return 0;
	}

	[AsyncStateMachine(typeof(_003CPlayPendingSuccessAsync_003Ed__24))]
	private UniTask PlayPendingSuccessAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPendingSuccessAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPendingSuccessAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCountdown(Nullable displayRow)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (displayRow.HasValue)
		{
			int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
			SolarSchoolQuestDisplay value = displayRow.Value;
			if (dayIndex == value.EndDayIndex)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(4), "SolarSchool_QuestPanel_Time_TheDay");
				return;
			}
			value = displayRow.Value;
			int num = value.EndDayIndex - dayIndex;
			int paramInt = SolarSchoolConfig.Instance.GetParamInt(SolarSchoolGamePlayModel.Instance.ActivityId, "QuestDeadlineCountDownTime");
			string textStringId = ((num < paramInt) ? "SolarSchool_QuestPanel_Time_Deadline" : "SolarSchool_QuestPanel_Time");
			value = displayRow.Value;
			string text = ConfigMultiTextLang.GetLocalTextNew(value.TxtEndDayParam, (string)null) ?? string.Empty;
			LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				text,
				num.ToString()
			}));
		}
	}

	private Nullable GetCurrentDisplayRow()
	{
		return SolarSchoolConfig.Instance.GetQuestDisplayByDayIndex(SolarSchoolGamePlayModel.Instance.ActivityId, SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
	}

	private void SetScrollListVisible(bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
	}

	public UUIItem? GetGuideEntryItem(int displayOrder)
	{
		return ContentLayout?.GetLayoutItemByIndex(displayOrder - 1)?.GetGuideEntryItem();
	}

	private SolarSchoolQuestInfoEntryItem CreateContentItem()
	{
		return new SolarSchoolQuestInfoEntryItem();
	}

	private void OnQuestChanged(int questId)
	{
		Refresh();
	}

	private void OnBtnQuestClick()
	{
		SolarSchoolGamePlayModel.Instance.OpenQuestView();
	}
}
