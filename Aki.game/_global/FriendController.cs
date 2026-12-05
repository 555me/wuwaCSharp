using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extensions;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class FriendController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnRequestAllFriendResponse_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public FriendInfo friendInfo;

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

			private FriendData _003Cfriend_003E5__2;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0179: Unknown result type (might be due to invalid IL or missing references)
				//IL_0135: Unknown result type (might be due to invalid IL or missing references)
				//IL_013a: Unknown result type (might be due to invalid IL or missing references)
				//IL_013d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0142: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0156: Unknown result type (might be due to invalid IL or missing references)
				//IL_0157: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass23_0 obj = _003C_003E4__this;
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
					if (num != 1)
					{
						UniTask val2;
						if (!FriendModel.Instance.HasFriend(friendInfo.Info.PlayerId))
						{
							_003Cfriend_003E5__2 = new FriendData();
							val2 = _003Cfriend_003E5__2.SetFriendDataAttribute(friendInfo);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRequestAllFriendResponse_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_00a4;
						}
						val2 = FriendModel.Instance.GetFriendById(friendInfo.Info.PlayerId).SetFriendDataAttribute(friendInfo);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRequestAllFriendResponse_003Eb__0_003Ed>(ref val, ref this);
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
					goto end_IL_000e;
					IL_00a4:
					val.GetResult();
					FriendModel.Instance.AddFriend(_003Cfriend_003E5__2);
					if (obj.selectedId.HasValue && obj.selectedId == _003Cfriend_003E5__2.PlayerId)
					{
						FriendModel.Instance.SelectedPlayerId = _003Cfriend_003E5__2.PlayerId;
					}
					_003Cfriend_003E5__2 = null;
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

		public int? selectedId;

		[AsyncStateMachine(typeof(_003C_003COnRequestAllFriendResponse_003Eb__0_003Ed))]
		internal UniTask _003COnRequestAllFriendResponse_003Eb__0(FriendInfo friendInfo)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnRequestAllFriendResponse_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.friendInfo = friendInfo;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnRequestAllFriendResponse_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBlackListResponse_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlockListResponse message;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(EnumerableAsyncExtensions.Select<PlayerDetails>((IEnumerable<PlayerDetails>)message.BlockList, (Func<PlayerDetails, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003COnBlackListResponse_003Eb__38_0_003Ed))] (PlayerDetails blackListItem) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003COnBlackListResponse_003Eb__38_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj.blackListItem = blackListItem;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003COnBlackListResponse_003Eb__38_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBlackListResponse_003Ed__38>(ref val2, ref this);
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
				EventSystem.Instance.Emit(EEventName.UpdateBlackListShow);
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
	private struct _003COnBlockPlayerResponse_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int playerId;

		public BlockPlayerResponse response;

		private FriendBlackListData _003CplayerData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (FriendModel.Instance.IsMyFriend(playerId))
					{
						FriendModel.Instance.DeleteFriend(playerId);
						EventSystem.Instance.Emit(EEventName.CsRequestFriendDelete, playerId);
					}
					if (FriendModel.Instance.HasFriendApplication(playerId))
					{
						FriendModel.Instance.DeleteFriendApplication(playerId);
						EventSystem.Instance.Emit(EEventName.CsRequestFriendApplicationDelete, playerId);
					}
					_003CplayerData_003E5__2 = new FriendBlackListData();
					UniTask val = _003CplayerData_003E5__2.InitializeFriendBlackListData(response.Info);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBlockPlayerResponse_003Ed__40>(ref val2, ref this);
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
				FriendModel.Instance.AddToBlackList(_003CplayerData_003E5__2);
				GenericPromptController.Instance.ShowPromptByCode("BlockedPlayerSucceed", _003CplayerData_003E5__2.GetBlockedPlayerData.PlayerName);
				EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerData_003E5__2 = null;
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
	private struct _003COnFriendAddedNotify_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendAddedNotify message;

		private FriendData _003Cfriend_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (!FriendModel.Instance.HasFriend(message.Info.Info.PlayerId))
						{
							_003Cfriend_003E5__2 = new FriendData();
							val = _003Cfriend_003E5__2.SetFriendDataAttribute(message.Info);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnFriendAddedNotify_003Ed__25>(ref val2, ref this);
								return;
							}
							goto IL_00aa;
						}
						val = FriendModel.Instance.GetFriendById(message.Info.Info.PlayerId).SetFriendDataAttribute(message.Info);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnFriendAddedNotify_003Ed__25>(ref val2, ref this);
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
					goto IL_0151;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00aa;
				IL_00aa:
				val2.GetResult();
				FriendModel.Instance.AddFriend(_003Cfriend_003E5__2);
				_003Cfriend_003E5__2 = null;
				goto IL_0151;
				IL_0151:
				EventSystem.Instance.Emit(EEventName.FriendAdded);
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
	private struct _003COnFriendApplyReceivedNotify_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendApplyReceivedNotify message;

		private FriendApplyData _003CfriendApply_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (!FriendModel.Instance.HasFriendApplication(message.FriendApply.Info.PlayerId))
						{
							_003CfriendApply_003E5__2 = new FriendApplyData();
							val = _003CfriendApply_003E5__2.InitializeFriendApply(message.FriendApply);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnFriendApplyReceivedNotify_003Ed__28>(ref val2, ref this);
								return;
							}
							goto IL_00aa;
						}
						val = FriendModel.Instance.GetFriendDataInApplicationById(message.FriendApply.Info.PlayerId).SetPlayerBasicInfo(message.FriendApply.Info);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnFriendApplyReceivedNotify_003Ed__28>(ref val2, ref this);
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
					goto IL_0156;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00aa;
				IL_00aa:
				val2.GetResult();
				FriendModel.Instance.AddFriendApplication(_003CfriendApply_003E5__2);
				_003CfriendApply_003E5__2 = null;
				goto IL_0156;
				IL_0156:
				EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
				EventSystem.Instance.Emit(EEventName.FriendApplyReceived);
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
	private struct _003COnRequestAllFriendResponse_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendAllResponse message;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, bool>> val2;
				Awaiter val;
				UniTask val3;
				Dictionary<string, bool> result;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass23_0();
					if (message != null)
					{
						val2 = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnRequestAllFriendResponse_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_00c4;
					}
					Log.Instance.Warn((ELogModule)147, (ELogAuthor)28, "RequestAllFriend Null", new ReadOnlySpan<(string, object)>(("当前登录状态", (object)LoginModel.Instance.GetLoginStatus())));
					goto end_IL_0007;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017e;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017e:
					val.GetResult();
					val3 = UniTask.WhenAll(EnumerableAsyncExtensions.Select<FriendApply>((IEnumerable<FriendApply>)message.FriendApplyList, (Func<FriendApply, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003COnRequestAllFriendResponse_003Eb__23_1_003Ed))] (FriendApply friendApplyInfo) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003COnRequestAllFriendResponse_003Eb__23_1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj.friendApplyInfo = friendApplyInfo;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003COnRequestAllFriendResponse_003Eb__23_1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRequestAllFriendResponse_003Ed__23>(ref val, ref this);
						return;
					}
					break;
					IL_00c4:
					result = val2.GetResult();
					if (result != null)
					{
						KuroSdkModel.Instance.OnGetSdkBlockUserMap(result);
					}
					_003C_003E8__1.selectedId = FriendModel.Instance.SelectedPlayerId;
					FriendModel.Instance.SelectedPlayerId = null;
					val3 = UniTask.WhenAll(EnumerableAsyncExtensions.Select<FriendInfo>((IEnumerable<FriendInfo>)message.FriendInfoList, (Func<FriendInfo, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003COnRequestAllFriendResponse_003Eb__0_003Ed))] (FriendInfo friendInfo) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass23_0._003C_003COnRequestAllFriendResponse_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.friendInfo = friendInfo;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass23_0._003C_003COnRequestAllFriendResponse_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRequestAllFriendResponse_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_017e;
				}
				val.GetResult();
				FriendModel.Instance.LoadLocalFriendApplication();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003COnSearchPlayerBasicInfoResponse_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayerDetails info;

		private FriendData _003Cplayer_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e4;
					}
					_003Cplayer_003E5__2 = new FriendData();
					UniTask val2 = _003Cplayer_003E5__2.SetPlayerBasicInfo(info);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnSearchPlayerBasicInfoResponse_003Ed__45>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnSearchPlayerBasicInfoResponse_003Ed__45>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
				Dictionary<string, bool> result = val.GetResult();
				if (result == null || !result.TryGetValue(_003Cplayer_003E5__2.GetAvoidId(), out var value) || !value)
				{
					FriendModel.Instance.AddFriendSearchResults(_003Cplayer_003E5__2);
					EventSystem.Instance.Emit(EEventName.SearchPlayerInfo, _003Cplayer_003E5__2.PlayerId);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cplayer_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cplayer_003E5__2 = null;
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
	private struct _003CRequestFriendRemarkChange_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int? id;

		public string remark;

		private FriendRemarkRequest _003Cmessage_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Expected Obj, but got Unknown
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Invalid comparison between Unknown and I4
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Invalid comparison between Unknown and I4
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (id.HasValue)
				{
					_003Cmessage_003E5__2 = FriendRemarkRequest.Create();
					_003Cmessage_003E5__2.Id = id.Value;
					_003Cmessage_003E5__2.Remark = remark;
					val = Net.Instance.CallAsync((ERequestMessageId)19201, (IMessage)(object)_003Cmessage_003E5__2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestFriendRemarkChange_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				Log.Instance.Error((ELogModule)147, (ELogAuthor)28, "RequestFriendRemarkChange id is null", default(ReadOnlySpan<(string, object)>));
				result = (ErrorCode)400048;
				goto end_IL_0007;
				IL_00e1:
				FriendRemarkResponse val2 = (FriendRemarkResponse)val.GetResult();
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15562);
					if ((int)val2.ErrorCode == 400054)
					{
						EventSystem.Instance.Emit(EEventName.FriendRemarkLengthLimit);
					}
					else if ((int)val2.ErrorCode == 14)
					{
						EventSystem.Instance.Emit(EEventName.FriendRemarkContainsDirtyWord);
					}
					result = val2.ErrorCode;
				}
				else
				{
					if (FriendModel.Instance.IsMyFriend(_003Cmessage_003E5__2.Id))
					{
						FriendModel.Instance.GetFriendById(_003Cmessage_003E5__2.Id).FriendRemark = _003Cmessage_003E5__2.Remark;
						EventSystem.Instance.Emit(EEventName.CsRequestChangeFriendRemark, _003Cmessage_003E5__2.Id, _003Cmessage_003E5__2.Remark);
					}
					EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
					result = val2.ErrorCode;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmessage_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmessage_003E5__2 = null;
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

	private const int CHECKGAP = 30000;

	private const int APPLYFRIENDCD = 1000;

	private const int SERVERREQUESTCD = 2500;

	private TimerHandle? CheckFriendTimer;

	private bool FirstCheckFriendState;

	private bool PastWorldMutiState;

	private double LastApplyAddFriendRequestTime;

	private double TargetRequestTimeStamp;

	private double LastSendTime;

	private static FriendController? _Instance;

	public static FriendController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		CancelTimer();
		FirstCheckFriendState = false;
		PastWorldMutiState = false;
		return true;
	}

	private void InitTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelTimer();
		CheckFriendTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRequestFriendDataTimer, 30000f, 1f, (Stat)null, (string)null, true);
	}

	private void OnRequestFriendDataTimer(float delta)
	{
		RequestAllFriend();
	}

	private void CancelTimer()
	{
		if (CheckFriendTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckFriendTimer);
			CheckFriendTimer = null;
		}
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Add(EEventName.RedDotStart, (Action)ValidateRedDot);
		EventSystem.Instance.Add(EEventName.ScenePlayerChanged, (Action)OnRefreshOnlineTeamList);
		EventSystem.Instance.Add<int>(EEventName.LoadTestFriendsByGm, CallBackLoadTestFriendsByGm);
		EventSystem.Instance.Add<FArrayBuffer>(EEventName.TsOnRequestFriendInfoResponse, TsOnRequestFriendInfoResponse);
		EventSystem.Instance.Add<int, string>(EEventName.TsSyncChangePlayerRemark, OnTsSyncChangePlayerRemark);
		EventSystem.Instance.Add<FArrayBuffer>(EEventName.TsSyncResponseSearchBasicData, OnTsSyncResponseSearchBasicData);
		EventSystem.Instance.Add<FArrayBuffer>(EEventName.TsSyncResponseSearchSdkData, OnTsSyncResponseSearchSdkData);
		EventSystem.Instance.Add<FArrayBuffer>(EEventName.TsResponseBlockData, OnTsResponseBlockData);
		EventSystem.Instance.Add<FArrayBuffer>(EEventName.TsResponseFriendRecentlyTeam, TsResponseFriendRecentlyTeam);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Remove(EEventName.RedDotStart, (Action)ValidateRedDot);
		EventSystem.Instance.Remove(EEventName.ScenePlayerChanged, (Action)OnRefreshOnlineTeamList);
		EventSystem.Instance.Remove(EEventName.LoadTestFriendsByGm, (Delegate)new Action<int>(CallBackLoadTestFriendsByGm));
		EventSystem.Instance.Remove(EEventName.TsOnRequestFriendInfoResponse, (Delegate)new Action<FArrayBuffer>(TsOnRequestFriendInfoResponse));
		EventSystem.Instance.Remove(EEventName.TsSyncChangePlayerRemark, (Delegate)new Action<int, string>(OnTsSyncChangePlayerRemark));
		EventSystem.Instance.Remove(EEventName.TsSyncResponseSearchBasicData, (Delegate)new Action<FArrayBuffer>(OnTsSyncResponseSearchBasicData));
		EventSystem.Instance.Remove(EEventName.TsSyncResponseSearchSdkData, (Delegate)new Action<FArrayBuffer>(OnTsSyncResponseSearchSdkData));
		EventSystem.Instance.Remove(EEventName.TsResponseBlockData, (Delegate)new Action<FArrayBuffer>(OnTsResponseBlockData));
		EventSystem.Instance.Remove(EEventName.TsResponseFriendRecentlyTeam, (Delegate)new Action<FArrayBuffer>(TsResponseFriendRecentlyTeam));
	}

	private void OnRefreshOnlineTeamList()
	{
		RequestAllFriend(force: true);
	}

	private void OnWorldDone()
	{
		if (!FirstCheckFriendState)
		{
			FirstCheckFriendState = true;
			return;
		}
		if (PastWorldMutiState != GameModeModel.Instance.IsMulti)
		{
			RequestAllFriend(force: true, callback);
		}
		PastWorldMutiState = GameModeModel.Instance.IsMulti;
		static void callback()
		{
			EventSystem.Instance.Emit(EEventName.OnGetFriendInitData);
		}
	}

	private void OnDataDone()
	{
		RequestAllFriend(force: true, callback);
		InitTimer();
		static void callback()
		{
			EventSystem.Instance.Emit(EEventName.OnGetFriendInitData);
		}
	}

	private void ValidateRedDot()
	{
		EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23136, (Action<IMessage, CallbackStatus>)FriendAddedNotify);
		Net.Instance.Register((ENotifyMessageId)15578, (Action<IMessage, CallbackStatus>)FriendDeletedNotify);
		Net.Instance.Register((ENotifyMessageId)17101, (Action<IMessage, CallbackStatus>)FriendApplyReceivedNotify);
		Net.Instance.Register((ENotifyMessageId)18666, (Action<IMessage, CallbackStatus>)FriendApplyDeletedNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23136);
		Net.Instance.UnRegister((ENotifyMessageId)15578);
		Net.Instance.UnRegister((ENotifyMessageId)17101);
		Net.Instance.UnRegister((ENotifyMessageId)18666);
	}

	public void RequestAllFriend(bool force = false, Action? call = null)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		if ((TimeUtil.Instance.GetServerTime() <= TargetRequestTimeStamp || !LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.EnterGameRet)) && !force)
		{
			return;
		}
		float num = 2.5f;
		if (force && TimeUtil.Instance.GetServerTime() - LastSendTime < (double)num)
		{
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float delta) =>
			{
				RequestAllFriend(force, call);
			}), 2500f, (Stat)null, (string)null, true, 1f);
			return;
		}
		FriendAllRequest val = FriendAllRequest.Create();
		TargetRequestTimeStamp = TimeUtil.Instance.GetServerTime() + 300.0;
		LastSendTime = TimeUtil.Instance.GetServerTime();
		if (Net.Instance.IsServerConnected())
		{
			Net.Instance.Call((ERequestMessageId)29479, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				FriendAllResponse message = (FriendAllResponse)msg;
				call?.Invoke();
				OnRequestAllFriendResponse(message);
			}), 0);
		}
	}

	[AsyncStateMachine(typeof(_003COnRequestAllFriendResponse_003Ed__23))]
	private UniTask OnRequestAllFriendResponse(FriendAllResponse? message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnRequestAllFriendResponse_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRequestAllFriendResponse_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FriendAddedNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FriendAddedNotify message = (FriendAddedNotify)msg;
		OnFriendAddedNotify(message);
	}

	[AsyncStateMachine(typeof(_003COnFriendAddedNotify_003Ed__25))]
	private UniTask OnFriendAddedNotify(FriendAddedNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnFriendAddedNotify_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnFriendAddedNotify_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FriendDeletedNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int id = ((FriendDeletedNotify)msg).Id;
		ChatController.Instance.TryActiveDeleteFriendTips(id);
		FriendModel.Instance.DeleteFriend(id);
	}

	private void FriendApplyReceivedNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FriendApplyReceivedNotify message = (FriendApplyReceivedNotify)msg;
		OnFriendApplyReceivedNotify(message);
	}

	[AsyncStateMachine(typeof(_003COnFriendApplyReceivedNotify_003Ed__28))]
	private UniTask OnFriendApplyReceivedNotify(FriendApplyReceivedNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnFriendApplyReceivedNotify_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnFriendApplyReceivedNotify_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FriendApplyDeletedNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FriendApplyDeletedNotify val = (FriendApplyDeletedNotify)msg;
		FriendModel.Instance.DeleteFriendApplication(val.Id);
	}

	public void RequestFriendApplyAddSend(int id, FriendApplyWay fromWhere)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (LastApplyAddFriendRequestTime != 0.0 && Time.Instance.Now - LastApplyAddFriendRequestTime <= 1000.0)
		{
			return;
		}
		LastApplyAddFriendRequestTime = Time.Instance.Now;
		FriendApplySendRequest message = FriendApplySendRequest.Create();
		message.Id = id;
		message.Way = fromWhere;
		Net.Instance.Call((ERequestMessageId)19323, (IMessage)(object)message, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Invalid comparison between Unknown and I4
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Invalid comparison between Unknown and I4
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Invalid comparison between Unknown and I4
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Invalid comparison between Unknown and I4
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Invalid comparison between Unknown and I4
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Invalid comparison between Unknown and I4
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			FriendApplySendResponse val = (FriendApplySendResponse)msg;
			if ((int)val.ErrorCode != 0)
			{
				if ((int)val.ErrorCode == 400051)
				{
					GenericPromptController.Instance.ShowPromptByCode("RecipientFriendListFull");
					return;
				}
				if ((int)val.ErrorCode == 400053)
				{
					FriendModel.Instance.AddPlayerToApplyFriendList(message.Id);
					GenericPromptController.Instance.ShowPromptByCode("FriendApplicationSent");
					EventSystem.Instance.Emit(EEventName.ApplicationSent, message.Id);
					return;
				}
				if ((int)val.ErrorCode == 400047)
				{
					GenericPromptController.Instance.ShowPromptByCode("FriendApplicationSent");
					return;
				}
				if ((int)val.ErrorCode == 400041)
				{
					GenericPromptController.Instance.ShowPromptByCode("IsBlockedPlayer");
					return;
				}
				if ((int)val.ErrorCode == 400044)
				{
					GenericPromptController.Instance.ShowPromptByCode("YouAreBlocked");
					return;
				}
				if ((int)val.ErrorCode == 400055)
				{
					GenericPromptController.Instance.ShowPromptByCode("ApplicationTimesLimit");
					return;
				}
				if ((int)val.ErrorCode == 400045)
				{
					GenericPromptController.Instance.ShowPromptByCode("AlreadyOnFriendList");
					return;
				}
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 15562);
			}
			FriendModel.Instance.AddPlayerToApplyFriendList(message.Id);
			GenericPromptController.Instance.ShowPromptByCode("FriendApplicationSent");
			EventSystem.Instance.Emit(EEventName.ApplicationSent, message.Id);
		}), 0);
	}

	public void RequestFriendApplyHandle(List<int> ids, FriendApplyOperator operation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		FriendApplyHandleRequest message = FriendApplyHandleRequest.Create();
		if (ids.Count == 0)
		{
			EventSystem.Instance.Emit(EEventName.FriendApplicationListUpdate);
			EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
			return;
		}
		message.Ids.AddRange((IEnumerable<int>)ids);
		message.Operator = operation;
		Net.Instance.Call((ERequestMessageId)24610, (IMessage)(object)message, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected I4, but got Unknown
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected I4, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Invalid comparison between Unknown and I4
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Invalid comparison between Unknown and I4
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Invalid comparison between Unknown and I4
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			FriendApplyHandleResponse val = (FriendApplyHandleResponse)msg;
			string errorCodeShowString = GetErrorCodeShowString(val.ErrorCode);
			bool flag = message.Ids.Count > 1;
			int num = 0;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, ErrorCode> item in val.HandledMap)
			{
				dictionary.Add(item.Key, (int)item.Value);
			}
			EventSystem.Instance.Emit(EEventName.CsRequestFriendHandle, (int)message.Operator, (IReadOnlyDictionary<int, int>)dictionary);
			if ((int)message.Operator == 0)
			{
				foreach (KeyValuePair<int, ErrorCode> item2 in val.HandledMap)
				{
					ErrorCode value = item2.Value;
					if ((int)value == 0)
					{
						FriendData friendDataInApplicationById = FriendModel.Instance.GetFriendDataInApplicationById(item2.Key);
						if (friendDataInApplicationById != null)
						{
							FriendModel.Instance.AddFriend(friendDataInApplicationById);
						}
					}
					else
					{
						if ((int)value == 200647)
						{
							FriendModel.Instance.DeleteFriendApplication(item2.Key);
						}
						if (errorCodeShowString == "")
						{
							errorCodeShowString = GetErrorCodeShowString(value);
						}
					}
				}
			}
			foreach (KeyValuePair<int, ErrorCode> item3 in val.HandledMap)
			{
				ErrorCode value2 = item3.Value;
				if ((int)value2 == 0)
				{
					num++;
					FriendModel.Instance.DeleteFriendApplication(item3.Key);
					if ((int)message.Operator == 0)
					{
						FriendModel.Instance.AddPlayerToApproveFriendList(item3.Key);
					}
					else if ((int)message.Operator == 1)
					{
						FriendModel.Instance.AddPlayerToRefuseFriendList(item3.Key);
					}
				}
				else if (errorCodeShowString == "")
				{
					errorCodeShowString = GetErrorCodeShowString(value2);
				}
			}
			if (errorCodeShowString != "")
			{
				if (!flag)
				{
					GenericPromptController.Instance.ShowPromptByCode(errorCodeShowString);
				}
				else if (flag && num == 0)
				{
					GenericPromptController.Instance.ShowPromptByCode(errorCodeShowString);
				}
			}
			EventSystem.Instance.Emit(EEventName.FriendApplicationListUpdate);
			EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
			if ((int)operation == 1)
			{
				EventSystem.Instance.Emit(EEventName.ApplicationHandled, EFriendItemOperation.Refuse, (IReadOnlyList<int>)ids);
			}
			else if ((int)operation == 0)
			{
				EventSystem.Instance.Emit(EEventName.ApplicationHandled, EFriendItemOperation.Approve, (IReadOnlyList<int>)ids);
			}
		}), 0);
	}

	private string GetErrorCodeShowString(ErrorCode errorCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if ((int)errorCode != 0)
		{
			if ((int)errorCode == 400050)
			{
				return "ApplicantFriendListFull";
			}
			if ((int)errorCode == 400049)
			{
				return "FriendListFull";
			}
			if ((int)errorCode == 200647)
			{
				return "PlayerDeleteSelf";
			}
			return "FriendApplicationInvalid";
		}
		return "";
	}

	public void LocalRemoveApplicationFriend(int friend)
	{
		FriendModel.Instance.DeleteFriendApplication(friend);
		EventSystem.Instance.Emit(EEventName.FriendApplicationListUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
	}

	[AsyncStateMachine(typeof(_003CRequestFriendRemarkChange_003Ed__34))]
	public UniTask<ErrorCode> RequestFriendRemarkChange(int? id, string remark)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFriendRemarkChange_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.id = id;
		obj.remark = remark;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFriendRemarkChange_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestFriendDelete(int id)
	{
		FriendDeleteRequest val = FriendDeleteRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)27693, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FriendDeleteResponse response = (FriendDeleteResponse)msg;
			OnRequestFriendDeleteResponse(response, id);
		}), 0);
	}

	private void OnRequestFriendDeleteResponse(FriendDeleteResponse response, int id)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if ((int)response.ErrorCode != 0)
		{
			if ((int)response.ErrorCode == 400046)
			{
				GenericPromptController.Instance.ShowPromptByCode("NotOnFriendList");
				EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 17425);
			}
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("FriendDeleteSuccess");
			FriendModel.Instance.DeleteFriend(id);
			EventSystem.Instance.Emit(EEventName.CsRequestFriendDelete, id);
			EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
		}
	}

	public void RequestBlackList()
	{
		BlockListRequest val = BlockListRequest.Create();
		Net.Instance.Call((ERequestMessageId)22469, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			BlockListResponse val2 = (BlockListResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23512);
			}
			else
			{
				OnBlackListResponse(val2);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COnBlackListResponse_003Ed__38))]
	private UniTask OnBlackListResponse(BlockListResponse message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBlackListResponse_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBlackListResponse_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestBlockPlayer(int playerId)
	{
		BlockPlayerRequest val = BlockPlayerRequest.Create();
		val.Id = playerId;
		Net.Instance.Call((ERequestMessageId)26186, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Invalid comparison between Unknown and I4
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			BlockPlayerResponse val2 = (BlockPlayerResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				if ((int)val2.ErrorCode == 400041)
				{
					GenericPromptController.Instance.ShowPromptByCode("IsBlockedPlayer");
					EventSystem.Instance.Emit(EEventName.UpdateBlackListShow);
				}
				else if ((int)val2.ErrorCode == 400043)
				{
					GenericPromptController.Instance.ShowPromptByCode("BlackListFull");
					EventSystem.Instance.Emit(EEventName.UpdateBlackListShow);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25057);
				}
			}
			else
			{
				OnBlockPlayerResponse(playerId, val2);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COnBlockPlayerResponse_003Ed__40))]
	private UniTask OnBlockPlayerResponse(int playerId, BlockPlayerResponse response)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBlockPlayerResponse_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.playerId = playerId;
		obj.response = response;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBlockPlayerResponse_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestUnBlockPlayer(int playerId)
	{
		UnblockPlayerRequest val = UnblockPlayerRequest.Create();
		val.Id = playerId;
		Net.Instance.Call((ERequestMessageId)25581, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			UnblockPlayerResponse val2 = (UnblockPlayerResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				if ((int)val2.ErrorCode == 400042)
				{
					GenericPromptController.Instance.ShowPromptByCode("IsNotBlockedPlayer");
					EventSystem.Instance.Emit(EEventName.UpdateBlackListShow);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26572);
				}
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("RemoveFromBlackListSucceeded", FriendModel.Instance.GetBlockedPlayerById(playerId).GetBlockedPlayerData.PlayerName);
				FriendModel.Instance.DeleteBlockedPlayer(playerId);
				EventSystem.Instance.Emit(EEventName.UpdateBlackListShow);
			}
		}), 0);
	}

	public void RequestSearchPlayerBasicInfoBySdkId(string thirdPartyId)
	{
		if (Info.Instance.IsPs5Platform())
		{
			PlayerPsnInfoGetRequest val = PlayerPsnInfoGetRequest.Create();
			val.PsnOnlineId = thirdPartyId;
			Net.Instance.Call((ERequestMessageId)29956, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Invalid comparison between Unknown and I4
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Invalid comparison between Unknown and I4
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				PlayerPsnInfoGetResponse val3 = (PlayerPsnInfoGetResponse)msg;
				if ((int)val3.ErrorCode != 0)
				{
					if ((int)val3.ErrorCode == 6)
					{
						GenericPromptController.Instance.ShowPromptByCode("InvalidUserId");
					}
					else if ((int)val3.ErrorCode == 400003)
					{
						GenericPromptController.Instance.ShowPromptByCode("CanNotSearchSelf");
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 21086);
					}
				}
				else
				{
					OnSearchPlayerBasicInfoResponse(val3.Info);
				}
			}), 0);
		}
		else
		{
			if (!Info.Instance.IsXboxPlatform())
			{
				return;
			}
			PlayerXboxInfoGetRequest val2 = PlayerXboxInfoGetRequest.Create();
			val2.XboxOnlineId = thirdPartyId;
			Net.Instance.Call((ERequestMessageId)17106, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Invalid comparison between Unknown and I4
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Invalid comparison between Unknown and I4
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				PlayerXboxInfoGetResponse val3 = (PlayerXboxInfoGetResponse)msg;
				if ((int)val3.ErrorCode != 0)
				{
					if ((int)val3.ErrorCode == 6)
					{
						GenericPromptController.Instance.ShowPromptByCode("InvalidUserId");
					}
					else if ((int)val3.ErrorCode == 400003)
					{
						GenericPromptController.Instance.ShowPromptByCode("CanNotSearchSelf");
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29123);
					}
				}
				else
				{
					OnSearchPlayerBasicInfoResponse(val3.Info);
				}
			}), 0);
		}
	}

	public void RequestPlayerCurrentDeactivationState(int playerId, Action<bool> callback)
	{
		PlayerBasicInfoGetRequest val = PlayerBasicInfoGetRequest.Create();
		val.Id = playerId;
		Net.Instance.Call((ERequestMessageId)23383, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			if ((int)((PlayerBasicInfoGetResponse)msg).ErrorCode == 200647)
			{
				callback(obj: true);
			}
			else
			{
				callback(obj: false);
			}
		}), 0);
	}

	public void RequestSearchPlayerBasicInfo(int playerId, bool silenceQuery = false)
	{
		PlayerBasicInfoGetRequest val = PlayerBasicInfoGetRequest.Create();
		val.Id = playerId;
		Net.Instance.Call((ERequestMessageId)23383, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Invalid comparison between Unknown and I4
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Invalid comparison between Unknown and I4
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Invalid comparison between Unknown and I4
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			PlayerBasicInfoGetResponse val2 = (PlayerBasicInfoGetResponse)msg;
			if ((int)val2.ErrorCode != 0 && !silenceQuery)
			{
				if ((int)val2.ErrorCode == 6)
				{
					GenericPromptController.Instance.ShowPromptByCode("InvalidUserId");
				}
				else if ((int)val2.ErrorCode == 400003)
				{
					GenericPromptController.Instance.ShowPromptByCode("CanNotSearchSelf");
				}
				else if ((int)val2.ErrorCode == 200647)
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew("PlayerDeleteSelf", (string)null);
					GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19022);
				}
			}
			else if (!(((int)val2.ErrorCode > 0) & silenceQuery))
			{
				OnSearchPlayerBasicInfoResponse(val2.Info);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COnSearchPlayerBasicInfoResponse_003Ed__45))]
	private UniTask OnSearchPlayerBasicInfoResponse(PlayerDetails? info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnSearchPlayerBasicInfoResponse_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnSearchPlayerBasicInfoResponse_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public (string, EFriendOfflineSection) GetOfflineSection(long offlineTimeStamp)
	{
		int num = TimeUtil.Instance.CalculateDayTimeStampGapBetweenNow(offlineTimeStamp, isFuture: false);
		EFriendOfflineSection item = EFriendOfflineSection.Today;
		string item2 = "FriendOfflineToday";
		if (num <= 1)
		{
			item = EFriendOfflineSection.Today;
			item2 = "FriendOfflineToday";
		}
		else if (num > 1 && num <= 7)
		{
			item = EFriendOfflineSection.InWeek;
			item2 = "FriendOfflineInWeek";
		}
		else if (num > 1 && num <= 30)
		{
			item = EFriendOfflineSection.InMonth;
			item2 = "FriendOfflineInMonth";
		}
		else if (num > 30)
		{
			item = EFriendOfflineSection.OverMonth;
			item2 = "FriendOfflineOverMonth";
		}
		return (item2, item);
	}

	public bool CheckRemarkIsValid(string remark)
	{
		return !string.IsNullOrEmpty(remark);
	}

	public List<FriendItemSt> CreateFriendItemSt(IReadOnlyList<int> ids, EFriendItemOperation operationType)
	{
		List<FriendItemSt> list = new List<FriendItemSt>();
		foreach (int id in ids)
		{
			FriendItemSt friendItemSt = new FriendItemSt();
			friendItemSt.Id = id;
			friendItemSt.OperationType = operationType;
			list.Add(friendItemSt);
		}
		return list;
	}

	public bool CheckHasAnyApplied(int[] playerIdList)
	{
		FriendModel instance = FriendModel.Instance;
		foreach (int id in playerIdList)
		{
			if (instance.HasFriendApplication(id))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetSortedFriendListByRules(List<int> originalList, Func<int, int, int> callback)
	{
		List<int> list = new List<int>();
		for (int num = originalList.Count - 1; num >= 0; num--)
		{
			list.Add(originalList[num]);
		}
		list.Sort((int a, int b) => callback(a, b));
		return list;
	}

	public List<int> GetSortedBlackOrApplyList(List<int> originalList)
	{
		List<int> list = new List<int>();
		for (int num = originalList.Count - 1; num >= 0; num--)
		{
			list.Add(originalList[num]);
		}
		return list;
	}

	public int FriendListSortHook(int a, int b)
	{
		FriendData friendById = FriendModel.Instance.GetFriendById(a);
		FriendData friendById2 = FriendModel.Instance.GetFriendById(b);
		return FriendSortCondition(friendById, friendById2);
	}

	private int FriendSortCondition(FriendData aData, FriendData bData)
	{
		if (aData == null || bData == null)
		{
			return 1;
		}
		if (aData.PlayerIsOnline != bData.PlayerIsOnline)
		{
			if (aData.PlayerIsOnline || !bData.PlayerIsOnline)
			{
				return -1;
			}
			return 1;
		}
		if (aData.PlayerIsOnline && bData.PlayerIsOnline)
		{
			if (aData.PlayerLevel == bData.PlayerLevel)
			{
				return aData.PlayerId - bData.PlayerId;
			}
			return -(aData.PlayerLevel - bData.PlayerLevel);
		}
		if (GetOfflineSection(aData.PlayerLastOfflineTime).Item2 == GetOfflineSection(bData.PlayerLastOfflineTime).Item2)
		{
			if (aData.PlayerLevel == bData.PlayerLevel)
			{
				return aData.PlayerId - bData.PlayerId;
			}
			return -(aData.PlayerLevel - bData.PlayerLevel);
		}
		return -(GetOfflineSection(aData.PlayerLastOfflineTime).Item2 - GetOfflineSection(bData.PlayerLastOfflineTime).Item2);
	}

	private void CallBackLoadTestFriendsByGm(int count)
	{
		FriendModel.Instance.ClearTestFriendData();
		for (int i = 0; i < count; i++)
		{
			FriendData friendData = new FriendData();
			friendData.PlayerId = i + 1;
			friendData.PlayerName = $"测试员{i + 1}";
			friendData.FriendRemark = $"仅供展示使用{i + 1}";
			friendData.PlayerLevel = 1;
			friendData.PlayerIsOnline = true;
			friendData.PlayerLastOfflineTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
			friendData.Debug = true;
			FriendApplyData friendApplyData = new FriendApplyData();
			FriendBlackListData friendBlackListData = new FriendBlackListData();
			friendApplyData.ApplyPlayerData = friendData;
			friendApplyData.ApplyCreatedTime = friendData.PlayerLastOfflineTime + i;
			friendApplyData.Fresh = false;
			friendBlackListData.GetBlockedPlayerData = friendData;
			FriendModel.Instance.AddFriend(friendData);
			FriendModel.Instance.AddFriendApplication(friendApplyData);
			FriendModel.Instance.AddToBlackList(friendBlackListData);
			FriendModel.Instance.AddFriendSearchResults(friendData);
		}
		EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
		EventSystem.Instance.Emit(EEventName.UpdateBlackListShow);
		EventSystem.Instance.Emit(EEventName.SearchPlayerInfo, count);
		FriendModel.Instance.TestDataLoaded = true;
	}

	public void RequestFriendRecentlyTeam()
	{
		FriendRecentlyTeamRequest val = FriendRecentlyTeamRequest.Create();
		Net.Instance.Call((ERequestMessageId)22709, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)response, 0);
		static void response(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			FriendRecentlyTeamResponse val2 = (FriendRecentlyTeamResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					RecentlyTeamInfo[] array = new RecentlyTeamInfo[val2.Infos.Count];
					val2.Infos.CopyTo(array, 0);
					FriendModel.Instance.InitRecentlyTeamDataByResponse(array);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26286);
				}
			}
		}
	}

	public string GetOfflineTimeString(int day)
	{
		if (day <= 1)
		{
			return "FriendOfflineToday";
		}
		if (day > 1 && day <= 30)
		{
			return "FriendOfflineSomeDay";
		}
		if (day > 30)
		{
			return "FriendOfflineOverMonth";
		}
		return "FriendOfflineToday";
	}

	private void TsOnRequestFriendInfoResponse(FArrayBuffer buffer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		FriendAllResponse val = new FriendAllResponse();
		MessageExtensions.MergeFrom((IMessage)(object)val, ArrayBufferExtension.ToByteArray(buffer));
		if (val != null)
		{
			OnRequestAllFriendResponse(val);
		}
	}

	private void OnTsSyncChangePlayerRemark(int uid, string remark)
	{
		if (FriendModel.Instance.IsMyFriend(uid))
		{
			FriendModel.Instance.GetFriendById(uid).FriendRemark = remark;
			EventSystem.Instance.Emit(EEventName.CsRequestChangeFriendRemark, uid, remark);
		}
		EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
	}

	private void OnTsSyncResponseSearchBasicData(FArrayBuffer buffer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PlayerBasicInfoGetResponse val = new PlayerBasicInfoGetResponse();
		MessageExtensions.MergeFrom((IMessage)(object)val, ArrayBufferExtension.ToByteArray(buffer));
		if (val != null)
		{
			OnSearchPlayerBasicInfoResponse(val.Info);
		}
	}

	private void OnTsSyncResponseSearchSdkData(FArrayBuffer buffer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PlayerPsnInfoGetResponse val = new PlayerPsnInfoGetResponse();
		MessageExtensions.MergeFrom((IMessage)(object)val, ArrayBufferExtension.ToByteArray(buffer));
		if (val != null)
		{
			OnSearchPlayerBasicInfoResponse(val.Info);
		}
	}

	private void OnTsResponseBlockData(FArrayBuffer buffer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BlockListResponse val = new BlockListResponse();
		MessageExtensions.MergeFrom((IMessage)(object)val, ArrayBufferExtension.ToByteArray(buffer));
		if (val != null)
		{
			OnBlackListResponse(val);
		}
	}

	private void TsResponseFriendRecentlyTeam(FArrayBuffer buffer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		FriendRecentlyTeamResponse val = new FriendRecentlyTeamResponse();
		MessageExtensions.MergeFrom((IMessage)(object)val, ArrayBufferExtension.ToByteArray(buffer));
		if (val != null && (int)val.ErrorCode == 0)
		{
			RecentlyTeamInfo[] array = new RecentlyTeamInfo[val.Infos.Count];
			val.Infos.CopyTo(array, 0);
			FriendModel.Instance.InitRecentlyTeamDataByResponse(array);
		}
	}

	public static FriendController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FriendController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FriendController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
