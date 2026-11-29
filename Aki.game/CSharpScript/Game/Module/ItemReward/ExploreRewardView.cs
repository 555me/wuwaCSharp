using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class ExploreRewardView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int TitleItem = 0;

		public const int TitleText = 1;

		public const int TitleTexture = 2;

		public const int ContentItem = 3;

		public const int ButtonHorizontalItem = 4;

		public const int ButtonItem = 5;

		public const int ToggleItem = 6;

		public const int DoubleTip = 18;

		public const int DoubleTipTxt = 19;

		public const int Content = 20;

		public const int FriendItem = 21;

		public const int FriendGrid = 22;

		public const int ItemTeam = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAccumulatedScoreItem_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private AccumulatedScoreData _003CscoreData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003CscoreData_003E5__2 = exploreRewardView.ExtendRewardInfo.AccumulatedScoreData;
				if (_003CscoreData_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreAccumulatedScoreItem = new RewardExploreAccumulatedScoreItem();
					UniTask val2 = exploreRewardView.RewardExploreAccumulatedScoreItem.CreateThenShowByResourceIdAsync("UiItem_ResultScoreD", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewAccumulatedScoreItem_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreAccumulatedScoreItem.Refresh(_003CscoreData_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CscoreData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CscoreData_003E5__2 = null;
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
	private struct _003CNewBabelTowerSuccessItem_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IBabelTowerSuccessData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003Cdata_003E5__2 = exploreRewardView.ExtendRewardInfo.BabelTowerSuccessData;
				if (_003Cdata_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreBabelSuccessItem = new RewardExploreBabelSuccessItem();
					UniTask val2 = exploreRewardView.RewardExploreBabelSuccessItem.CreateThenShowByResourceIdAsync("UiItem_BabelTowerSuccessItem", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBabelTowerSuccessItem_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreBabelSuccessItem.Refresh(_003Cdata_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CNewBagFullTip_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.BagFullTip = new BagFullTip();
					UniTask val = exploreRewardView.BagFullTip.CreateThenShowByResourceIdAsync("UiItem_BagFullTips", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBagFullTip_003Ed__45>(ref val2, ref this);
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
				exploreRewardView.BagFullTip.SetAdjustPanelVisible(isShow: false);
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
	private struct _003CNewDangoAbyssSuccessItem_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IDangoAbyssSuccessData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003Cdata_003E5__2 = exploreRewardView.ExtendRewardInfo.DangoAbyssSuccessData;
				if (_003Cdata_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreDangoAbyssSuccessItem = new RewardExploreDangoAbyssSuccessItem();
					UniTask val2 = exploreRewardView.RewardExploreDangoAbyssSuccessItem.CreateThenShowByResourceIdAsync("PnlCelebrationResult", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewDangoAbyssSuccessItem_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreDangoAbyssSuccessItem.Refresh(_003Cdata_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CNewExploreBarList_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private List<IRewardExploreBar> _003CexploreBarDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				}
				_003CexploreBarDataList_003E5__2 = exploreRewardView.ExtendRewardInfo.ExploreBarDataList;
				if (_003CexploreBarDataList_003E5__2 != null && _003CexploreBarDataList_003E5__2.Count >= 1)
				{
					UUIItem item = exploreRewardView.GetItem(3);
					exploreRewardView.RewardExploreBarList = new RewardExploreBarList();
					UniTask val2 = exploreRewardView.RewardExploreBarList.CreateThenShowByResourceIdAsync("Uiitem_ResultBar", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewExploreBarList_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_00b4;
				}
				goto end_IL_000e;
				IL_00b4:
				val.GetResult();
				exploreRewardView.RewardExploreBarList.Refresh(exploreRewardView.RewardInfo.ExploreBarTipsTextId, _003CexploreBarDataList_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CexploreBarDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CexploreBarDataList_003E5__2 = null;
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
	private struct _003CNewExploreDescription_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private string _003CdescriptionId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				_003CdescriptionId_003E5__2 = exploreRewardView.RewardInfo.Description;
				if (!StringUtils.IsEmpty(_003CdescriptionId_003E5__2))
				{
					UUIItem item = exploreRewardView.GetItem(3);
					exploreRewardView.RewardExploreDescription = new RewardExploreDescription();
					UniTask val2 = exploreRewardView.RewardExploreDescription.CreateThenShowByResourceIdAsync("Uiitem_ResultDesc", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewExploreDescription_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
				val.GetResult();
				exploreRewardView.RewardExploreDescription.Refresh(_003CdescriptionId_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdescriptionId_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdescriptionId_003E5__2 = null;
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
	private struct _003CNewExploreRecord_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IRewardExploreRecord _003CexploreRecordInfo_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				_003CexploreRecordInfo_003E5__2 = exploreRewardView.ExtendRewardInfo.ExploreRecordInfo;
				if (_003CexploreRecordInfo_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(3);
					exploreRewardView.RewardExploreRecord = new RewardExploreRecord();
					UniTask val2 = exploreRewardView.RewardExploreRecord.CreateThenShowByResourceIdAsync("Uiitem_ResultRecord", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewExploreRecord_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				exploreRewardView.RewardExploreRecord.Refresh(_003CexploreRecordInfo_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CexploreRecordInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CexploreRecordInfo_003E5__2 = null;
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
	private struct _003CNewFriendList_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private UUIVerticalLayout _003ClayoutItem_003E5__2;

		private GenericLayout<RewardExploreFriendItem, IRewardExploreFriendData> _003Ctemp_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<IRewardExploreFriendData> exploreFriendDataList = exploreRewardView.ExtendRewardInfo.ExploreFriendDataList;
					_003ClayoutItem_003E5__2 = exploreRewardView.GetVerticalLayout(21);
					_003Ctemp_003E5__3 = new GenericLayout<RewardExploreFriendItem, IRewardExploreFriendData>((UUILayoutBase)(object)_003ClayoutItem_003E5__2, exploreRewardView.CreateFriendGrid);
					UniTask val = _003Ctemp_003E5__3.RefreshByDataAsync(exploreFriendDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewFriendList_003Ed__54>(ref val2, ref this);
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
				((ULGUIBehaviour)_003ClayoutItem_003E5__2).RootUIComp.Get().SetUIActive(true);
				exploreRewardView.RewardExploreFriendList = _003Ctemp_003E5__3;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClayoutItem_003E5__2 = null;
				_003Ctemp_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClayoutItem_003E5__2 = null;
			_003Ctemp_003E5__3 = null;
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
	private struct _003CNewHonamiTowerSuccessItem_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IHonamiTowerSuccessData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003Cdata_003E5__2 = exploreRewardView.ExtendRewardInfo.HonamiTowerSuccessData;
				if (_003Cdata_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreHonamiTowerSuccessItem = new RewardExploreHonamiTowerSuccessItem();
					UniTask val2 = exploreRewardView.RewardExploreHonamiTowerSuccessItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryTowerResult", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewHonamiTowerSuccessItem_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreHonamiTowerSuccessItem.Refresh(_003Cdata_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CNewOnlineChallengePlayer_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = exploreRewardView.GetItem(23);
					exploreRewardView.RewardExploreOnlineChallengePlayer = new RewardExploreOnlineChallengePlayer();
					UniTask val = exploreRewardView.RewardExploreOnlineChallengePlayer.CreateByResourceIdAsync("UiItem_ChallengeAgain", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewOnlineChallengePlayer_003Ed__50>(ref val2, ref this);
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
	private struct _003CNewRewardItemList_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private List<RewardItemData> _003CitemList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				_003CitemList_003E5__2 = exploreRewardView.RewardData.GetItemList();
				if (_003CitemList_003E5__2 != null && _003CitemList_003E5__2.Count >= 1)
				{
					UUIItem item = exploreRewardView.GetItem(3);
					exploreRewardView.RewardItemList = new RewardItemList();
					string resourceId = ((exploreRewardView.RewardInfo?.IsRewardMultiLine == true) ? "Uiitem_TipsItemNew" : "Uiitem_TipsItem");
					UniTask val2 = exploreRewardView.RewardItemList.CreateThenShowByResourceIdAsync(resourceId, item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewRewardItemList_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				goto end_IL_000e;
				IL_00e6:
				val.GetResult();
				exploreRewardView.RewardItemList.Refresh(_003CitemList_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemList_003E5__2 = null;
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
	private struct _003CNewRoguelikeBossChallengeItem_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IRoguelikeBossChallengeData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003Cdata_003E5__2 = exploreRewardView.ExtendRewardInfo.RoguelikeBossChallengeData;
				if (_003Cdata_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreRoguelikeBossChallengeItem = new RewardExploreRoguelikeBossChallengeItem();
					UniTask val2 = exploreRewardView.RewardExploreRoguelikeBossChallengeItem.CreateThenShowByResourceIdAsync("Uiitem_ResultRogueBattleData", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewRoguelikeBossChallengeItem_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreRoguelikeBossChallengeItem.Refresh(_003Cdata_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CNewScoreReach_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private ReachTargetData _003CscoreData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003CscoreData_003E5__2 = exploreRewardView.ExtendRewardInfo.ScoreReached;
				if (_003CscoreData_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreScore = new RewardExploreScore();
					UniTask val2 = exploreRewardView.RewardExploreScore.CreateThenShowByResourceIdAsync("UiItem_ResultScore", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewScoreReach_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreScore.Refresh(_003CscoreData_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CscoreData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CscoreData_003E5__2 = null;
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
	private struct _003CNewScoreSubTitle_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IRewardExploreScoreBelongHalfArea _003ChalfAreaData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				_003ChalfAreaData_003E5__2 = exploreRewardView.ExtendRewardInfo.ScoreHalfArea;
				if (_003ChalfAreaData_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(20);
					exploreRewardView.RewardExploreScoreSubTitle = new RewardExploreScoreSubTitle();
					UniTask val2 = exploreRewardView.RewardExploreScoreSubTitle.CreateThenShowByResourceIdAsync("UiItem_ResultScoreA", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewScoreSubTitle_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				exploreRewardView.RewardExploreScoreSubTitle.RefreshData(_003ChalfAreaData_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChalfAreaData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChalfAreaData_003E5__2 = null;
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
	private struct _003CNewStateToggle_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private IRewardExploreToggle _003CtoggleData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				_003CtoggleData_003E5__2 = exploreRewardView.ExtendRewardInfo.StateToggle;
				if (_003CtoggleData_003E5__2 != null)
				{
					UUIItem item = exploreRewardView.GetItem(6);
					exploreRewardView.RewardExploreToggle = new RewardExploreToggle();
					UniTask val2 = exploreRewardView.RewardExploreToggle.CreateThenShowByResourceIdAsync("UiItem_SettlementToggle", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewStateToggle_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				exploreRewardView.RewardExploreToggle.Refresh(_003CtoggleData_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoggleData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoggleData_003E5__2 = null;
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
	private struct _003CNewTargetReachedList_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private List<IRewardExploreTargetReached> _003CexploreTargetDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				}
				_003CexploreTargetDataList_003E5__2 = exploreRewardView.ExtendRewardInfo.TargetReached;
				if (_003CexploreTargetDataList_003E5__2 != null && _003CexploreTargetDataList_003E5__2.Count >= 1)
				{
					UUIItem item = exploreRewardView.GetItem(3);
					exploreRewardView.RewardExploreTargetReachedList = new RewardExploreTargetReachedList();
					UniTask val2 = exploreRewardView.RewardExploreTargetReachedList.CreateThenShowByResourceIdAsync("UiItem_Settlement", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewTargetReachedList_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_00b4;
				}
				goto end_IL_000e;
				IL_00b4:
				val.GetResult();
				exploreRewardView.RewardExploreTargetReachedList.SetBarList(_003CexploreTargetDataList_003E5__2.ToArray());
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CexploreTargetDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CexploreTargetDataList_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreRewardView _003C_003E4__this;

		private bool _003CshouldShowRewardItemList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_049f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0513: Unknown result type (might be due to invalid IL or missing references)
			//IL_051b: Unknown result type (might be due to invalid IL or missing references)
			//IL_057e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0583: Unknown result type (might be due to invalid IL or missing references)
			//IL_058b: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_065e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0663: Unknown result type (might be due to invalid IL or missing references)
			//IL_066b: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06db: Unknown result type (might be due to invalid IL or missing references)
			//IL_073e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0743: Unknown result type (might be due to invalid IL or missing references)
			//IL_074b: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_081e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0823: Unknown result type (might be due to invalid IL or missing references)
			//IL_082b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04de: Unknown result type (might be due to invalid IL or missing references)
			//IL_053f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0544: Unknown result type (might be due to invalid IL or missing references)
			//IL_0548: Unknown result type (might be due to invalid IL or missing references)
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_061f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0624: Unknown result type (might be due to invalid IL or missing references)
			//IL_0628: Unknown result type (might be due to invalid IL or missing references)
			//IL_062d: Unknown result type (might be due to invalid IL or missing references)
			//IL_068f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0694: Unknown result type (might be due to invalid IL or missing references)
			//IL_0698: Unknown result type (might be due to invalid IL or missing references)
			//IL_069d: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0704: Unknown result type (might be due to invalid IL or missing references)
			//IL_0708: Unknown result type (might be due to invalid IL or missing references)
			//IL_070d: Unknown result type (might be due to invalid IL or missing references)
			//IL_076f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0774: Unknown result type (might be due to invalid IL or missing references)
			//IL_0778: Unknown result type (might be due to invalid IL or missing references)
			//IL_077d: Unknown result type (might be due to invalid IL or missing references)
			//IL_07df: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0563: Unknown result type (might be due to invalid IL or missing references)
			//IL_0565: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0643: Unknown result type (might be due to invalid IL or missing references)
			//IL_0645: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0723: Unknown result type (might be due to invalid IL or missing references)
			//IL_0725: Unknown result type (might be due to invalid IL or missing references)
			//IL_0793: Unknown result type (might be due to invalid IL or missing references)
			//IL_0795: Unknown result type (might be due to invalid IL or missing references)
			//IL_0803: Unknown result type (might be due to invalid IL or missing references)
			//IL_0805: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreRewardView exploreRewardView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					exploreRewardView.RewardData = exploreRewardView.OpenParam as RewardData<IExploreRewardInfo>;
					exploreRewardView.RewardInfo = exploreRewardView.RewardData.GetRewardInfo();
					exploreRewardView.ExtendRewardInfo = exploreRewardView.RewardData.GetExtendRewardInfo();
					exploreRewardView.GetItem(5).SetUIActive(false);
					List<RewardItemData> itemList = exploreRewardView.ExtendRewardInfo.ItemList;
					bool flag = itemList != null && itemList.Count > 0;
					_003CshouldShowRewardItemList_003E5__2 = exploreRewardView.RewardInfo.IsItemVisible & flag;
					if (exploreRewardView.RewardInfo.IsBagFull == true && !_003CshouldShowRewardItemList_003E5__2)
					{
						val2 = exploreRewardView.NewBagFullTip();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_0142;
					}
					goto IL_0149;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d5;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0256;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02c0;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_034e;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ca;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044c;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04bb;
				case 8:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_052a;
				case 9:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_059a;
				case 10:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_060a;
				case 11:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_067a;
				case 12:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06ea;
				case 13:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_075a;
				case 14:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_07ca;
				case 15:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_083a;
					}
					IL_03ca:
					val.GetResult();
					goto IL_03d1;
					IL_03d1:
					if (exploreRewardView.ExtendRewardInfo.TargetReached != null && exploreRewardView.ExtendRewardInfo.TargetReached.Count > 0)
					{
						val2 = exploreRewardView.NewTargetReachedList();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_044c;
					}
					goto IL_0453;
					IL_083a:
					val.GetResult();
					break;
					IL_060a:
					val.GetResult();
					goto IL_0611;
					IL_0611:
					if (exploreRewardView.ExtendRewardInfo.ExploreFriendDataList != null)
					{
						val2 = exploreRewardView.NewFriendList();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 11);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_067a;
					}
					goto IL_0681;
					IL_07ca:
					val.GetResult();
					goto IL_07d1;
					IL_0142:
					val.GetResult();
					goto IL_0149;
					IL_0149:
					if (exploreRewardView.RewardInfo.IsRecordVisible && exploreRewardView.ExtendRewardInfo.ExploreRecordInfo != null)
					{
						if (exploreRewardView.BagFullTip != null)
						{
							exploreRewardView.BagFullTip.SetAdjustPanelVisible(isShow: true);
						}
						val2 = exploreRewardView.NewExploreRecord();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_01d5;
					}
					goto IL_01dc;
					IL_044c:
					val.GetResult();
					goto IL_0453;
					IL_0453:
					if (exploreRewardView.ExtendRewardInfo.ScoreHalfArea != null)
					{
						val2 = exploreRewardView.NewScoreSubTitle();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_04bb;
					}
					goto IL_04c2;
					IL_067a:
					val.GetResult();
					goto IL_0681;
					IL_075a:
					val.GetResult();
					goto IL_0761;
					IL_04bb:
					val.GetResult();
					goto IL_04c2;
					IL_01d5:
					val.GetResult();
					goto IL_01dc;
					IL_01dc:
					if (exploreRewardView.RewardInfo.IsDescription && !StringUtils.IsEmpty(exploreRewardView.RewardInfo.Description))
					{
						val2 = exploreRewardView.NewExploreDescription();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_0256;
					}
					goto IL_025d;
					IL_04c2:
					if (exploreRewardView.ExtendRewardInfo.StateToggle != null)
					{
						val2 = exploreRewardView.NewStateToggle();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_052a;
					}
					goto IL_0531;
					IL_0681:
					if (exploreRewardView.ExtendRewardInfo.BabelTowerSuccessData != null)
					{
						val2 = exploreRewardView.NewBabelTowerSuccessItem();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 12);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_06ea;
					}
					goto IL_06f1;
					IL_0761:
					if (exploreRewardView.ExtendRewardInfo.HonamiTowerSuccessData != null)
					{
						val2 = exploreRewardView.NewHonamiTowerSuccessItem();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_07ca;
					}
					goto IL_07d1;
					IL_0256:
					val.GetResult();
					goto IL_025d;
					IL_025d:
					if (_003CshouldShowRewardItemList_003E5__2)
					{
						val2 = exploreRewardView.NewRewardItemList();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_02c0;
					}
					goto IL_02c7;
					IL_052a:
					val.GetResult();
					goto IL_0531;
					IL_0531:
					if (exploreRewardView.ExtendRewardInfo.ScoreReached != null)
					{
						val2 = exploreRewardView.NewScoreReach();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_059a;
					}
					goto IL_05a1;
					IL_02c0:
					val.GetResult();
					goto IL_02c7;
					IL_02c7:
					if (exploreRewardView.RewardInfo.IsShowOnlineChallengePlayer.HasValue && exploreRewardView.RewardInfo.IsShowOnlineChallengePlayer.Value)
					{
						val2 = exploreRewardView.NewOnlineChallengePlayer();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_034e;
					}
					goto IL_0355;
					IL_07d1:
					if (exploreRewardView.ExtendRewardInfo.RoguelikeBossChallengeData == null)
					{
						break;
					}
					val2 = exploreRewardView.NewRoguelikeBossChallengeItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 15);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_083a;
					IL_06ea:
					val.GetResult();
					goto IL_06f1;
					IL_059a:
					val.GetResult();
					goto IL_05a1;
					IL_034e:
					val.GetResult();
					goto IL_0355;
					IL_0355:
					if (exploreRewardView.RewardInfo.IsExploreProgressVisible && exploreRewardView.ExtendRewardInfo.ExploreBarDataList != null)
					{
						val2 = exploreRewardView.NewExploreBarList();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_03ca;
					}
					goto IL_03d1;
					IL_05a1:
					if (exploreRewardView.ExtendRewardInfo.AccumulatedScoreData != null)
					{
						val2 = exploreRewardView.NewAccumulatedScoreItem();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_060a;
					}
					goto IL_0611;
					IL_06f1:
					if (exploreRewardView.ExtendRewardInfo.DangoAbyssSuccessData != null)
					{
						val2 = exploreRewardView.NewDangoAbyssSuccessItem();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_075a;
					}
					goto IL_0761;
				}
				List<IRewardExploreConfirmButton> buttonInfoList = exploreRewardView.ExtendRewardInfo.ButtonInfoList;
				if (buttonInfoList != null && buttonInfoList.Count > 0)
				{
					int num2 = 0;
					List<IRewardExploreConfirmButton>.Enumerator enumerator = buttonInfoList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IRewardExploreConfirmButton current = enumerator.Current;
							exploreRewardView.NewButton(current, num2);
							num2++;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				string audioId = exploreRewardView.RewardData.GetRewardInfo().AudioId;
				ItemRewardController.Instance.PlayAudio(audioId);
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

	private RewardData<IExploreRewardInfo>? RewardData;

	private IExploreRewardInfo? RewardInfo;

	private IExtendRewardInfo? ExtendRewardInfo;

	private RewardExploreRecord? RewardExploreRecord;

	private RewardItemList? RewardItemList;

	private RewardExploreBarList? RewardExploreBarList;

	private RewardExploreDescription? RewardExploreDescription;

	private RewardExploreTargetReachedList? RewardExploreTargetReachedList;

	private RewardExploreScoreSubTitle? RewardExploreScoreSubTitle;

	private RewardExploreOnlineChallengePlayer? RewardExploreOnlineChallengePlayer;

	private GenericLayout<RewardExploreFriendItem, IRewardExploreFriendData>? RewardExploreFriendList;

	private BagFullTip? BagFullTip;

	private RewardExploreToggle? RewardExploreToggle;

	private RewardExploreScore? RewardExploreScore;

	private RewardExploreAccumulatedScoreItem? RewardExploreAccumulatedScoreItem;

	private RewardExploreBabelSuccessItem? RewardExploreBabelSuccessItem;

	private RewardExploreDangoAbyssSuccessItem? RewardExploreDangoAbyssSuccessItem;

	private RewardExploreHonamiTowerSuccessItem? RewardExploreHonamiTowerSuccessItem;

	private RewardExploreRoguelikeBossChallengeItem? RewardExploreRoguelikeBossChallengeItem;

	private readonly List<RewardExploreConfirmButton> ButtonList = new List<RewardExploreConfirmButton>();

	private const string SUCCESS_OUTLINE_COLOR = "C48B29FF";

	private const string FAIL_OUTLINE_COLOR = "B33100FF";

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<RewardItemData>>(EEventName.OnRefreshRewardViewItemList, OnRefreshRewardItemList);
		EventSystem.Instance.Add(EEventName.OnRefreshRewardButton, (Action)OnRefreshRewardButton);
		EventSystem.Instance.Add(EEventName.FriendApplyReceived, (Action)OnRefreshFriendApply);
		EventSystem.Instance.Add(EEventName.FriendApplicationListUpdate, (Action)OnRefreshFriendList);
		EventSystem.Instance.Add(EEventName.FriendAdded, (Action)OnRefreshFriendList);
		UiViewSequence.AddSequenceFinishEvent("Success", OnRewardSequenceEnd);
		UiViewSequence.AddSequenceFinishEvent("Fail", OnRewardSequenceEnd);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshRewardViewItemList, (Delegate)new Action<IReadOnlyList<RewardItemData>>(OnRefreshRewardItemList));
		EventSystem.Instance.Remove(EEventName.OnRefreshRewardButton, (Action)OnRefreshRewardButton);
		EventSystem.Instance.Remove(EEventName.FriendApplyReceived, (Action)OnRefreshFriendApply);
		EventSystem.Instance.Remove(EEventName.FriendApplicationListUpdate, (Action)OnRefreshFriendList);
		EventSystem.Instance.Remove(EEventName.FriendAdded, (Action)OnRefreshFriendList);
		UiViewSequence.RemoveSequenceFinishEvent("Success", OnRewardSequenceEnd);
		UiViewSequence.RemoveSequenceFinishEvent("Fail", OnRewardSequenceEnd);
	}

	private void OnRefreshRewardButton()
	{
		List<IRewardExploreConfirmButton> buttonInfoList = ExtendRewardInfo.ButtonInfoList;
		if (buttonInfoList == null || buttonInfoList.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (IRewardExploreConfirmButton item in buttonInfoList)
		{
			ButtonList[num].Refresh(item);
			num++;
		}
	}

	private void OnRefreshFriendList()
	{
		List<IRewardExploreFriendData> exploreFriendDataList = ItemRewardController.Instance.BuildExploreFriendDataList();
		ItemRewardController.Instance.SetExploreFriendDataList(exploreFriendDataList);
		RefreshFriendList();
	}

	private void OnRefreshFriendApply()
	{
		List<int> list = ItemRewardController.Instance.BuildExploreFriendIdList();
		if (FriendController.Instance.CheckHasAnyApplied(list.ToArray()) && !UiManager.Instance.IsViewOpen(EUiViewName.FriendApplyView))
		{
			UiManager.Instance.OpenView(EUiViewName.FriendApplyView, list);
		}
	}

	private void OnRefreshRewardItemList(IReadOnlyList<RewardItemData> itemList)
	{
		if (RewardItemList != null)
		{
			RewardItemList.Refresh(RewardData.GetItemList());
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__31))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshTipText();
		if (RefreshTitleVisible())
		{
			RefreshTitleText();
			RefreshTitleColor();
		}
		if (RefreshTitleTextureVisible())
		{
			RefreshTitleTexture();
		}
	}

	protected override void OnAfterShow()
	{
		if (ExtendRewardInfo.ExploreFriendDataList != null)
		{
			OnRefreshFriendApply();
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (RewardData.GetRewardInfo().IsSuccess)
		{
			UiViewSequence.PlaySequence("Success", blockClick: true);
		}
		else
		{
			UiViewSequence.PlaySequence("Fail", blockClick: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RewardInfo.OnCloseCallback?.Invoke();
		RewardData = null;
		RewardInfo = null;
		RewardExploreRecord?.Destroy();
		RewardExploreRecord = null;
		RewardItemList?.Destroy();
		RewardItemList = null;
		RewardExploreBarList?.Destroy();
		RewardExploreBarList = null;
		RewardExploreTargetReachedList?.Destroy();
		RewardExploreTargetReachedList = null;
		RewardExploreScoreSubTitle?.Destroy();
		RewardExploreScoreSubTitle = null;
		RewardExploreToggle?.Destroy();
		RewardExploreToggle = null;
		RewardExploreDescription?.Destroy();
		RewardExploreDescription = null;
		RewardExploreRoguelikeBossChallengeItem?.Destroy();
		RewardExploreRoguelikeBossChallengeItem = null;
		BagFullTip?.Destroy();
		BagFullTip = null;
		foreach (RewardExploreConfirmButton button in ButtonList)
		{
			button.Destroy();
		}
		ButtonList.Clear();
		ItemRewardModel.Instance.ClearCurrentRewardData();
		if (UiManager.Instance.IsViewOpen(EUiViewName.FriendApplyView))
		{
			UiManager.Instance.CloseView(EUiViewName.FriendApplyView);
		}
	}

	private bool RefreshTitleVisible()
	{
		UUIItem? item = GetItem(0);
		bool flag = !StringUtils.IsEmpty(RewardInfo.Title);
		item.SetUIActive(flag);
		return flag;
	}

	private void RefreshTitleText()
	{
		UUIText text = GetText(1);
		string title = RewardInfo.Title;
		if (!StringUtils.IsEmpty(title))
		{
			LguiUtil.Instance.SetLocalTextNew(text, title);
		}
	}

	private void RefreshTipText()
	{
		GetItem(18).SetUIActive(RewardInfo.Tip != null);
		if (RewardInfo.Tip != null)
		{
			GetText(19).SetText(RewardInfo.Tip, true);
		}
	}

	private void RefreshTitleColor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		UActorComponent componentByClass = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectOutline.StaticClass()));
		UUIEffectOutline val = (UUIEffectOutline)(object)((componentByClass is UUIEffectOutline) ? componentByClass : null);
		string titleHexColor = RewardInfo.TitleHexColor;
		if (!StringUtils.IsEmpty(titleHexColor))
		{
			((UUIItem)text).SetColor(FColor.FromHex(titleHexColor));
		}
		if (RewardInfo.IsSuccess)
		{
			val.SetOutlineColor(FColor.FromHex("C48B29FF"));
		}
		else
		{
			val.SetOutlineColor(FColor.FromHex("B33100FF"));
		}
	}

	private bool RefreshTitleTextureVisible()
	{
		UUITexture? texture = GetTexture(2);
		bool flag = !StringUtils.IsEmpty(RewardInfo.TitleIconPath);
		((UUIItem)texture).SetUIActive(flag);
		return flag;
	}

	private void RefreshTitleTexture()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		UUITexture titleTexture = GetTexture(2);
		string titleIconPath = RewardInfo.TitleIconPath;
		string titleIconHexColor = RewardInfo.TitleIconHexColor;
		if (!StringUtils.IsEmpty(titleIconPath))
		{
			((UUIItem)titleTexture).SetUIActive(false);
			SetTextureByPath(titleIconPath, titleTexture, null, (bool _) =>
			{
				((UUIItem)titleTexture).SetUIActive(true);
			});
		}
		if (!StringUtils.IsEmpty(titleIconHexColor))
		{
			((UUIItem)titleTexture).SetColor(FColor.FromHex(titleIconHexColor));
		}
	}

	private void RefreshFriendList()
	{
		List<IRewardExploreFriendData> exploreFriendDataList = ExtendRewardInfo.ExploreFriendDataList;
		if (exploreFriendDataList != null)
		{
			RewardExploreFriendList?.RefreshByData(exploreFriendDataList);
		}
	}

	[AsyncStateMachine(typeof(_003CNewExploreRecord_003Ed__43))]
	private UniTask NewExploreRecord()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewExploreRecord_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewExploreRecord_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewRewardItemList_003Ed__44))]
	private UniTask NewRewardItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRewardItemList_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRewardItemList_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBagFullTip_003Ed__45))]
	private UniTask NewBagFullTip()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBagFullTip_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBagFullTip_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewExploreBarList_003Ed__46))]
	private UniTask NewExploreBarList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewExploreBarList_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewExploreBarList_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewExploreDescription_003Ed__47))]
	private UniTask NewExploreDescription()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewExploreDescription_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewExploreDescription_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewTargetReachedList_003Ed__48))]
	private UniTask NewTargetReachedList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewTargetReachedList_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewTargetReachedList_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewScoreSubTitle_003Ed__49))]
	private UniTask NewScoreSubTitle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewScoreSubTitle_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewScoreSubTitle_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewOnlineChallengePlayer_003Ed__50))]
	private UniTask NewOnlineChallengePlayer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewOnlineChallengePlayer_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewOnlineChallengePlayer_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewStateToggle_003Ed__51))]
	private UniTask NewStateToggle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewStateToggle_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewStateToggle_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewScoreReach_003Ed__52))]
	private UniTask NewScoreReach()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewScoreReach_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewScoreReach_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAccumulatedScoreItem_003Ed__53))]
	private UniTask NewAccumulatedScoreItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAccumulatedScoreItem_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAccumulatedScoreItem_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewFriendList_003Ed__54))]
	private UniTask NewFriendList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFriendList_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFriendList_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBabelTowerSuccessItem_003Ed__55))]
	private UniTask NewBabelTowerSuccessItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBabelTowerSuccessItem_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBabelTowerSuccessItem_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewDangoAbyssSuccessItem_003Ed__56))]
	private UniTask NewDangoAbyssSuccessItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDangoAbyssSuccessItem_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDangoAbyssSuccessItem_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewHonamiTowerSuccessItem_003Ed__57))]
	private UniTask NewHonamiTowerSuccessItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewHonamiTowerSuccessItem_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewHonamiTowerSuccessItem_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewRoguelikeBossChallengeItem_003Ed__58))]
	private UniTask NewRoguelikeBossChallengeItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRoguelikeBossChallengeItem_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRoguelikeBossChallengeItem_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RewardExploreConfirmButton NewButton(IRewardExploreConfirmButton buttonData, int buttonIndex)
	{
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(4);
		RewardExploreConfirmButton rewardExploreConfirmButton = new RewardExploreConfirmButton(LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2), buttonIndex);
		rewardExploreConfirmButton.Refresh(buttonData);
		rewardExploreConfirmButton.SetActive(visibility: true);
		ButtonList.Add(rewardExploreConfirmButton);
		return rewardExploreConfirmButton;
	}

	private RewardExploreFriendItem CreateFriendGrid()
	{
		return new RewardExploreFriendItem();
	}

	public Nullable GetBottomToggleState()
	{
		return RewardExploreToggle?.GetToggleState();
	}

	private void OnRewardSequenceEnd(string seqName)
	{
		RewardExploreOnlineChallengePlayer?.FullRefresh();
	}
}
