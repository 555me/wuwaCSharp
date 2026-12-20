using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[TickController(0)]
public class OnlineController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public OnlineApplyData newApply;

		public ApplyJoinWorldNotify message;

		public OnlineController _003C_003E4__this;

		internal void _003COnApplyJoinNotify_003Eb__0(float _)
		{
			OnlineApplyData currentApplyListById = OnlineModel.Instance.GetCurrentApplyListById(newApply.PlayerId);
			if (currentApplyListById != null && currentApplyListById.RefuseTimestamp == (double)message.RefuseTimestamp)
			{
				OnlineModel.Instance.DeleteCurrentApplyListById(newApply.PlayerId);
				_003C_003E4__this.AgreeJoinResultRequest(newApply.PlayerId, result: false);
				EventSystem.Instance.Emit(EEventName.OnRefreshApply);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLobbyListRequest_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isFriend;

		public OnlineController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected Obj, but got Unknown
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineController onlineController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0132;
					}
					LobbyListRequest val2 = LobbyListRequest.Create();
					val2.IsFriend = isFriend;
					val3 = Net.Instance.CallAsync((ERequestMessageId)15481, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CLobbyListRequest_003Ed__38>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LobbyListResponse val4 = (LobbyListResponse)val3.GetResult();
				if (val4 == null)
				{
					result = false;
				}
				else
				{
					if ((int)val4.ErrorCode == 0)
					{
						UniTask val5 = onlineController.OnLobbyListRequest(val4, isFriend);
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLobbyListRequest_003Ed__38>(ref val, ref this);
							return;
						}
						goto IL_0132;
					}
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 16465);
					result = false;
				}
				goto end_IL_000e;
				IL_0132:
				val.GetResult();
				result = true;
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
	private struct _003COnAllApplyJoinNotify_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AllApplyJoinNotify message;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Invalid comparison between Unknown and I4
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				Awaiter<ESdkCommunicationRestricted> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0101;
					}
					val2 = KuroSdkController.Instance.GetCommunicationRestrictedAsync(PlayerInfoModel.Instance.GetThirdPartyAccountId()).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003COnAllApplyJoinNotify_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if ((int)val2.GetResult() != 1)
				{
					val = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnAllApplyJoinNotify_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_0101;
				}
				Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信受限，拒绝申请", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_0101:
				Dictionary<string, bool> result = val.GetResult();
				IEnumerator<ApplyJoinWorldNotify> enumerator = message.ApplyList.GetEnumerator();
				try
				{
					string thirdOnlineId;
					ApplyJoinWorldNotify current;
					OnlineApplyData newApply;
					for (; enumerator.MoveNext(); thirdOnlineId = (Info.Instance.IsPs5Platform() ? current.PsnOnlineId : current.XboxOnlineId), newApply = new OnlineApplyData(current.PlayerName, current.PlayerId, current.RefuseTimestamp, current.HeadId, current.Level, thirdOnlineId), OnlineModel.Instance.PushCurrentApplyList(newApply), TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						if (OnlineModel.Instance.GetCurrentApplyListById(newApply.PlayerId) != null)
						{
							OnlineModel.Instance.DeleteCurrentApplyListById(newApply.PlayerId);
							Instance.AgreeJoinResultRequest(newApply.PlayerId, result: false);
							EventSystem.Instance.Emit(EEventName.OnRefreshApply);
						}
					}), (float)newApply.ApplyTimeLeftTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f))
					{
						current = enumerator.Current;
						string key = (Info.Instance.IsPs5Platform() ? current.PsnAccountId : current.XboxAccountId);
						if (!result.TryGetValue(key, out var value) || !value)
						{
							if (!KuroSdkController.Instance.NeedCheckPlayOnly())
							{
								continue;
							}
							bool flag = KuroSdkController.Instance.PlayOnly();
							string text = (Info.Instance.IsPs5Platform() ? current.PsnUserId : current.XboxUserId);
							if (!flag || !(text == ""))
							{
								continue;
							}
						}
						goto end_IL_0007;
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				if (OnlineModel.Instance.GetCurrentApplySize() <= 1)
				{
					UiManager.Instance.OpenView(EUiViewName.OnlineApplyView);
				}
				EventSystem.Instance.Emit(EEventName.OnRefreshApply);
				end_IL_0007:;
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
	private struct _003COnApplyJoinNotify_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ApplyJoinWorldNotify message;

		public OnlineController _003C_003E4__this;

		private _003C_003Ec__DisplayClass44_0 _003C_003E8__1;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Invalid comparison between Unknown and I4
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0363: Expected Obj, but got Unknown
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineController onlineController = _003C_003E4__this;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				}
				Awaiter<Dictionary<string, bool>> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass44_0();
				_003C_003E8__1.message = message;
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
				{
					val = KuroSdkController.Instance.GetCommunicationRestrictedAsync(PlayerInfoModel.Instance.GetThirdPartyAccountId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003COnApplyJoinNotify_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_00eb;
				}
				Instance.WorldEnterPermissionsRequest((WorldEnterPermission)2);
				Log.Instance.Info((ELogModule)105, (ELogAuthor)28, "通信受限，禁止加入联机", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0202:
				Dictionary<string, bool> result = val2.GetResult();
				string key = (Info.Instance.IsPs5Platform() ? _003C_003E8__1.message.PsnAccountId : _003C_003E8__1.message.XboxAccountId);
				if (!result.TryGetValue(key, out var value) || !value)
				{
					string thirdOnlineId = (Info.Instance.IsPs5Platform() ? _003C_003E8__1.message.PsnOnlineId : _003C_003E8__1.message.XboxOnlineId);
					_003C_003E8__1.newApply = new OnlineApplyData(_003C_003E8__1.message.PlayerName, _003C_003E8__1.message.PlayerId, _003C_003E8__1.message.RefuseTimestamp, _003C_003E8__1.message.HeadId, _003C_003E8__1.message.Level, thirdOnlineId);
					OnlineModel.Instance.PushCurrentApplyList(_003C_003E8__1.newApply);
					if (OnlineModel.Instance.GetCurrentApplySize() <= 1)
					{
						UiManager.Instance.OpenView(EUiViewName.OnlineApplyView);
					}
					EventSystem.Instance.Emit(EEventName.OnRefreshApply);
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						OnlineApplyData currentApplyListById = OnlineModel.Instance.GetCurrentApplyListById(_003C_003E8__1.newApply.PlayerId);
						if (currentApplyListById != null && currentApplyListById.RefuseTimestamp == (double)_003C_003E8__1.message.RefuseTimestamp)
						{
							OnlineModel.Instance.DeleteCurrentApplyListById(_003C_003E8__1.newApply.PlayerId);
							_003C_003E8__1._003C_003E4__this.AgreeJoinResultRequest(_003C_003E8__1.newApply.PlayerId, result: false);
							EventSystem.Instance.Emit(EEventName.OnRefreshApply);
						}
					}), (float)_003C_003E8__1.newApply.ApplyTimeLeftTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
				}
				goto end_IL_000e;
				IL_00eb:
				if ((int)val.GetResult() == 1)
				{
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信受限，拒绝申请", default(ReadOnlySpan<(string, object)>));
				}
				else if (!GameModeController.Instance.IsInInstance() && !onlineController.CheckTowerViewIfOpen())
				{
					string text = (Info.Instance.IsPs5Platform() ? _003C_003E8__1.message.PsnUserId : _003C_003E8__1.message.XboxUserId);
					if (!KuroSdkController.Instance.NeedCheckPlayOnly() || !KuroSdkController.Instance.PlayOnly() || !(text == ""))
					{
						List<string> list = new List<string>();
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
						val2 = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnApplyJoinNotify_003Ed__44>(ref val2, ref this);
							return;
						}
						goto IL_0202;
					}
				}
				end_IL_000e:;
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
	private struct _003COnJoinWorldTeamNotify_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public JoinWorldTeamNotify message;

		public OnlineController _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineController onlineController = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val2;
				if (num != 0)
				{
					OnlineModel instance = OnlineModel.Instance;
					instance.ClearWorldTeamPlayerFightInfo();
					instance.ClearOtherScenePlayerDataList();
					int count = message.PlayerInfos.Count;
					for (int i = 0; i < count; i++)
					{
						WorldTeamPlayerInfo val = message.PlayerInfos[i];
						OnlineTeamData data = new OnlineTeamData(val.PlayerName, val.PlayerId, val.Level, val.HeadId, val.Signature, i + 1, val.Item, val.PingState, val.PlayerTitleId, val.PlayerTitleExtraParam, val.Sex, val.WorldLevel);
						OnlineModel.Instance.PushCurrentTeamList(data);
						List<WorldTeamRoleInfo> list = new List<WorldTeamRoleInfo>();
						IEnumerator<WorldTeamRoleInfo> enumerator = val.FightInfo.RoleInfos.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								WorldTeamRoleInfo current = enumerator.Current;
								WorldTeamRoleInfo item = new WorldTeamRoleInfo(current.RoleId, current.RoleSkinId, current.RoleLevel);
								list.Add(item);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						WorldTeamPlayerFightInfo playerInfo = new WorldTeamPlayerFightInfo(OnlineModel.Instance.GetCurrentTeamListById(val.PlayerId).Name, val.PlayerId, val.FightInfo.CurRoleId, val.Item.PsnOnlineId, val.Item.PsnAccountId, val.Item.XboxUserId, val.Item.XboxOnlineId, list);
						instance.PushWorldTeamPlayerFightInfo(playerInfo);
					}
					OnlineModel.Instance.SetTeamOwnerId(message.OwnerId);
					if (OnlineModel.Instance.GetIsMyTeam())
					{
						UiManager.Instance.ResetToBattleView();
					}
					EventSystem.Instance.Emit(EEventName.OnRefreshOnlineTeamList);
					EventSystem.Instance.Emit(EEventName.OnEnterOnlineWorld);
					if (OnlineModel.Instance.GetIsMyTeam())
					{
						string text = onlineController.CreatePlayerSession();
						Log.Instance.Info((ELogModule)44, (ELogAuthor)5, "JoinWorldTeamNotify PS5" + text, default(ReadOnlySpan<(string, object)>));
						if (text != "-1")
						{
							onlineController.PlayerCreatePsnSessionRequest(text);
						}
					}
					val2 = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnJoinWorldTeamNotify_003Ed__53>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val2.GetResult();
				int[] allWorldTeamPlayer = OnlineModel.Instance.GetAllWorldTeamPlayer();
				List<string> list2 = new List<string>();
				int[] array = allWorldTeamPlayer;
				foreach (int playerId in array)
				{
					WorldTeamPlayerFightInfo worldTeamPlayerFightInfo = OnlineModel.Instance.GetWorldTeamPlayerFightInfo(playerId);
					if (worldTeamPlayerFightInfo != null)
					{
						list2.Add(worldTeamPlayerFightInfo.ThirdPartyId);
						if (result != null && result.TryGetValue(worldTeamPlayerFightInfo.ThirdPartyId, out var value) && value)
						{
							worldTeamPlayerFightInfo.Name = "";
						}
					}
				}
				KuroSdkController.Instance.UpdateRecentPlayer(list2.ToArray());
				onlineController.RefreshSingleConfirm();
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
	private struct _003COnLobbyListRequest_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LobbyListResponse response;

		public bool isFriend;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnLobbyListRequest_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				if ((int)response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 16465);
				}
				else
				{
					IEnumerator<PlayerDetails> enumerator = response.ItemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PlayerDetails current = enumerator.Current;
							string key = (Info.Instance.IsPs5Platform() ? current.PsnAccountId : current.XboxAccountId);
							if (!result.TryGetValue(key, out var value) || !value)
							{
								OnlineHallData data = new OnlineHallData(current);
								if (isFriend)
								{
									OnlineModel.Instance.PushFriendWorldList(data);
								}
								else
								{
									OnlineModel.Instance.PushStrangerWorldList(data);
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
				}
				OnlineModel.Instance.SortWorldList(isFriend);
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
	private struct _003COnPlayerEnterWorldTeamNotify_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayerEnterWorldTeamNotify message;

		private WorldTeamPlayerFightInfo _003CworldTeamPlayerInfo_003E5__2;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					WorldTeamPlayerInfo playerInfo = message.PlayerInfo;
					OnlineTeamData onlineTeamData = new OnlineTeamData(playerInfo.PlayerName, playerInfo.PlayerId, playerInfo.Level, playerInfo.HeadId, playerInfo.Signature, OnlineModel.Instance.GetCurrentTeamSize() + 1, playerInfo.Item, playerInfo.PingState, playerInfo.PlayerTitleId, playerInfo.PlayerTitleExtraParam, playerInfo.Sex, playerInfo.WorldLevel);
					List<WorldTeamRoleInfo> list = new List<WorldTeamRoleInfo>();
					IEnumerator<WorldTeamRoleInfo> enumerator = playerInfo.FightInfo.RoleInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WorldTeamRoleInfo current = enumerator.Current;
							WorldTeamRoleInfo item = new WorldTeamRoleInfo(current.RoleId, current.RoleSkinId, current.RoleLevel);
							list.Add(item);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003CworldTeamPlayerInfo_003E5__2 = new WorldTeamPlayerFightInfo(playerInfo.PlayerName, playerInfo.PlayerId, playerInfo.FightInfo.CurRoleId, playerInfo.Item.PsnOnlineId, playerInfo.Item.PsnAccountId, playerInfo.Item.XboxUserId, playerInfo.Item.XboxOnlineId, list);
					OnlineModel.Instance.PushCurrentTeamList(onlineTeamData);
					OnlineModel.Instance.PushWorldTeamPlayerFightInfo(_003CworldTeamPlayerInfo_003E5__2);
					ScrollingTipsController.Instance.ShowTipsById("IsEnteringWorld", onlineTeamData.Name);
					EventSystem.Instance.Emit(EEventName.OnRefreshOnlineTeamList);
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnPlayerEnterWorldTeamNotify_003Ed__56>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				if (result != null && result.TryGetValue(_003CworldTeamPlayerInfo_003E5__2.ThirdPartyId, out var value) && value)
				{
					_003CworldTeamPlayerInfo_003E5__2.Name = "";
				}
				KuroSdkController.Instance.UpdateRecentPlayer(new string[1] { _003CworldTeamPlayerInfo_003E5__2.ThirdPartyId });
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CworldTeamPlayerInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CworldTeamPlayerInfo_003E5__2 = null;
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
	private struct _003COnQueryPlayersResponse_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LobbyQueryPlayersResponse response;

		public int playerId;

		private PlayerDetails _003Citem_003E5__2;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Invalid comparison between Unknown and I4
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Invalid comparison between Unknown and I4
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				}
				if ((int)response.ErrorCode != 0)
				{
					if ((int)response.ErrorCode == 900032)
					{
						GenericPromptController.Instance.ShowPromptByCode("CanNotSearchSelf");
					}
					else if ((int)response.ErrorCode == 900016)
					{
						GenericPromptController.Instance.ShowPromptByCode("OnlineInvalidUserId");
					}
					else if ((int)response.ErrorCode == 200647)
					{
						string localTextNew = ConfigMultiTextLang.GetLocalTextNew("PlayerDeleteSelf", (string)null);
						GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 18620);
					}
				}
				else
				{
					_003Citem_003E5__2 = response.Item;
					if (_003Citem_003E5__2 != null && _003Citem_003E5__2.PlayerId != 0)
					{
						val = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003COnQueryPlayersResponse_003Ed__49>(ref val, ref this);
							return;
						}
						goto IL_0181;
					}
					GenericPromptController.Instance.ShowPromptByCode("OnlineInvalidUserId");
				}
				goto end_IL_0007;
				IL_0181:
				Dictionary<string, bool> result = val.GetResult();
				string key = (Info.Instance.IsPs5Platform() ? _003Citem_003E5__2.PsnAccountId : _003Citem_003E5__2.XboxAccountId);
				if (!result.TryGetValue(key, out var value) || !value)
				{
					OnlineModel.Instance.CleanSearchResultList();
					OnlineHallData data = new OnlineHallData(_003Citem_003E5__2);
					OnlineModel.Instance.PushSearchResultList(data);
					EventSystem.Instance.Emit(EEventName.OnSearchWorld, playerId);
					_003Citem_003E5__2 = null;
				}
				end_IL_0007:;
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
	private struct _003COpenThirdPartyMessageBox_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ESdkPrivilege privilege;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.OpenMessageBox(PlayerInfoModel.Instance.GetThirdPartyUserId(), (ESdkMessageBoxMode)3, (ESdkMessageBoxType)6, privilege).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__20>(ref val, ref this);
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
	private struct _003CRefreshWorldList_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OnlineController _003C_003E4__this;

		private double _003CserverTime_003E5__2;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineController onlineController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				_003CserverTime_003E5__2 = TimeUtil.Instance.GetServerTime();
				if (_003CserverTime_003E5__2 - onlineController.TargetRequestTimeStamp > (double)onlineController.LIST_REQUEST_CD)
				{
					OnlineModel.Instance.CleanFriendWorldList();
					OnlineModel.Instance.CleanStrangerWorldList();
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)new List<UniTask<bool>>
					{
						onlineController.LobbyListRequest(isFriend: false),
						onlineController.LobbyListRequest(isFriend: true)
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CRefreshWorldList_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				result = false;
				goto end_IL_000e;
				IL_00c4:
				val.GetResult();
				onlineController.TargetRequestTimeStamp = _003CserverTime_003E5__2;
				EventSystem.Instance.Emit(EEventName.OnRefreshWorldList);
				result = true;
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
	private struct _003CTryApplyJoinWorldRequest_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineController _003C_003E4__this;

		public string playerSession;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Invalid comparison between Unknown and I4
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineController onlineController = _003C_003E4__this;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.GetCommunicationRestrictedAsync(PlayerInfoModel.Instance.GetThirdPartyAccountId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CTryApplyJoinWorldRequest_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if ((int)val.GetResult() == 1)
				{
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信受限，拒绝申请", default(ReadOnlySpan<(string, object)>));
					UniTaskExtensions.Forget(onlineController.OpenThirdPartyMessageBox(ESdkPrivilege.Communications));
				}
				else if (!KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
				{
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "多人在线权限不足，拒绝申请", default(ReadOnlySpan<(string, object)>));
					UniTaskExtensions.Forget(onlineController.OpenThirdPartyMessageBox(ESdkPrivilege.Multiplayer));
				}
				else
				{
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信检查，可以申请", default(ReadOnlySpan<(string, object)>));
					string playerIdByPlayerSessionId = onlineController.GetPlayerIdByPlayerSessionId(playerSession);
					if (!string.IsNullOrEmpty(playerIdByPlayerSessionId) && !(playerIdByPlayerSessionId == "-1"))
					{
						long num2 = long.Parse(playerIdByPlayerSessionId);
						if (num2 > 0)
						{
							onlineController.ApplyJoinWorldRequest((int)num2, (WorldEnterWay)1);
						}
					}
				}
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

	private int LIST_REQUEST_CD = 5;

	private float NOTIFY_PLAYSTATION_CD = TimeUtil.Instance.InverseMillisecond;

	private float ONLINE_SING_LONG_TIME = 300 * TimeUtil.Instance.InverseMillisecond;

	private float ONLINE_SING_TIPS_TIME = 1200 * TimeUtil.Instance.InverseMillisecond;

	public float ONLINE_SING_TIPS_TIMER_INTERVAL = 60 * TimeUtil.Instance.InverseMillisecond;

	private double TargetRequestTimeStamp;

	private (string, object[])?[] TipsCache;

	private float? PingPushInterval;

	private float? LastPingPush;

	private float? NetGreatDefine;

	private float? NetGoodDefine;

	private float? NetWeaktDefine;

	private TimerHandle? NotifyPlayStationPremiumTimer;

	private Nullable NoMatchType;

	private FJoinSessionCallBack? JoinSessionDelegate;

	public string? HandleTips;

	public bool IsFirstSetMode;

	private TimerHandle? CheckoutDialogTimerHandle;

	private TimerHandle? SingleConfirmTimer;

	private TimerHandle? SingleOnlineTipsTimer;

	private bool SingleOnlineTipsHandle;

	private bool HaveSingleConfirm;

	private double ShowTipsInterval;

	private static OnlineController? _Instance;

	public static OnlineController Instance => _Instance;

	protected override bool OnInit()
	{
		PingPushInterval = ConfigCommonParamById.GetIntConfig("netstate_push_interval") * TimeUtil.Instance.InverseMillisecond;
		NetGreatDefine = ConfigCommonParamById.GetIntConfig("netstate_great");
		NetGoodDefine = ConfigCommonParamById.GetIntConfig("netstate_good");
		NetWeaktDefine = ConfigCommonParamById.GetIntConfig("netstate_weak");
		JoinSessionDelegate = DelegateUtils.ToManualReleaseDelegate<FJoinSessionCallBack>((Delegate)new Action<string, string>(AddJoinSessionDelegate));
		UKuroStaticPS5Library.AddJoinSessionDelegate(ref JoinSessionDelegate);
		return true;
	}

	protected override bool OnClear()
	{
		if (JoinSessionDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string, string>(AddJoinSessionDelegate));
			JoinSessionDelegate = null;
		}
		UKuroStaticPS5Library.ClearJoinSessionDelegate();
		return true;
	}

	private void AddJoinSessionDelegate(string userId, string playerSession)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("userId:", userId);
		buffer[1] = ("playerSession", playerSession);
		instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 ", (ReadOnlySpan<(string, object)>)buffer);
		UKuroStaticPS5Library.ClearJoinSessionHandle();
		if (UiManager.Instance.IsViewShow(EUiViewName.LoginView) || LoadingModel.Instance.IsLoadingView || LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			LoginModel.Instance.ThirdGameAutoLoginId = playerSession;
			EventSystem.Instance.Emit(EEventName.PlayStationJoinSessionEvent);
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 登录或加载界面", default(ReadOnlySpan<(string, object)>));
		}
		else if (GameModeController.Instance.IsInInstance())
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 副本中", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 大世界申请联机", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget(TryApplyJoinWorldRequest(playerSession));
		}
	}

	public static void OnThirdPartyJoinSessionEvent(string userId, string playerSession)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("userId:", userId);
		buffer[1] = ("playerSession", playerSession);
		instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 ", (ReadOnlySpan<(string, object)>)buffer);
		if (UiManager.Instance.IsViewShow(EUiViewName.LoginView) || LoadingModel.Instance.IsLoadingView || LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			LoginModel.Instance.ThirdGameAutoLoginId = playerSession;
			EventSystem.Instance.Emit(EEventName.PlayStationJoinSessionEvent);
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 登录或加载界面", default(ReadOnlySpan<(string, object)>));
		}
		else if (GameModeController.Instance.IsInInstance())
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 副本中", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 点击加入事件触发 大世界申请联机", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget(Instance.TryApplyJoinWorldRequest(playerSession));
		}
	}

	[AsyncStateMachine(typeof(_003CTryApplyJoinWorldRequest_003Ed__19))]
	private UniTask TryApplyJoinWorldRequest(string playerSession)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryApplyJoinWorldRequest_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playerSession = playerSession;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryApplyJoinWorldRequest_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__20))]
	private UniTask OpenThirdPartyMessageBox(ESdkPrivilege privilege)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.privilege = privilege;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ScenePlayerLeaveScene, ScenePlayerLeaveScene);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)WorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.OnCloseLoadingView, (Action)OnCloseLoadingView);
		EventSystem.Instance.Add(EEventName.OnFinishLoadingState, (Action)OnCloseLoading);
		EventSystem.Instance.Add(EEventName.OnSetGameModeDataDone, (Action)OnSetGameModeDataDone);
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		EventSystem.Instance.Add(EEventName.CsRequestJoinWorld, (Delegate)new Action<int, int>(CsRequestJoinWorld));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ScenePlayerLeaveScene, (Delegate)new Action<int>(ScenePlayerLeaveScene));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)WorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnCloseLoadingView, (Action)OnCloseLoadingView);
		EventSystem.Instance.Remove(EEventName.OnFinishLoadingState, (Action)OnCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnSetGameModeDataDone, (Action)OnSetGameModeDataDone);
		EventSystem.Instance.Remove(EEventName.CsRequestJoinWorld, (Delegate)new Action<int, int>(CsRequestJoinWorld));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28857, (Action<IMessage, CallbackStatus>)ApplyJoinWorldNotify);
		Net.Instance.Register((ENotifyMessageId)17007, (Action<IMessage, CallbackStatus>)AgreeJoinResultNotify);
		Net.Instance.Register((ENotifyMessageId)27361, (Action<IMessage, CallbackStatus>)AllApplyJoinNotify);
		Net.Instance.Register((ENotifyMessageId)25978, (Action<IMessage, CallbackStatus>)JoinWorldTeamNotify);
		Net.Instance.Register((ENotifyMessageId)18683, (Action<IMessage, CallbackStatus>)PlayerLeaveWorldTeamNotify);
		Net.Instance.Register((ENotifyMessageId)29367, (Action<IMessage, CallbackStatus>)PlayerEnterWorldTeamNotify);
		Net.Instance.Register((ENotifyMessageId)15385, (Action<IMessage, CallbackStatus>)WorldTeamPlayerInfoChangeNotify);
		Net.Instance.Register((ENotifyMessageId)18093, (Action<IMessage, CallbackStatus>)ReceiveRechallengeNotify);
		Net.Instance.Register((ENotifyMessageId)27033, (Action<IMessage, CallbackStatus>)InviteRechallengeNotify);
		Net.Instance.Register((ENotifyMessageId)23565, (Action<IMessage, CallbackStatus>)ReceiveRechallengePlayerIdsNotify);
		Net.Instance.Register((ENotifyMessageId)16584, (Action<IMessage, CallbackStatus>)PlayerNetStateNotify);
		Net.Instance.Register((ENotifyMessageId)29312, (Action<IMessage, CallbackStatus>)MatchChangePlayerUiStateNotify);
		Net.Instance.Register((ENotifyMessageId)27517, (Action<IMessage, CallbackStatus>)PlayerTeleportStateNotify);
		Net.Instance.Register((ENotifyMessageId)16314, (Action<IMessage, CallbackStatus>)ApplyerEnterSceneNotify);
		Net.Instance.Register((ENotifyMessageId)21411, (Action<IMessage, CallbackStatus>)PlayerPsnSessionNotify);
		Net.Instance.Register((ENotifyMessageId)28028, (Action<IMessage, CallbackStatus>)SyncPlayerLocationNotify);
		Net.Instance.Register((ENotifyMessageId)26538, (Action<IMessage, CallbackStatus>)ClientVersionNoMatchNotify);
		Net.Instance.Register((ENotifyMessageId)29317, (Action<IMessage, CallbackStatus>)PlayerGravityUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19967, (Action<IMessage, CallbackStatus>)OnTeamTeleportStartNotify);
		Net.Instance.Register((ENotifyMessageId)20300, (Action<IMessage, CallbackStatus>)PlayerNetStateS2cNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28857);
		Net.Instance.UnRegister((ENotifyMessageId)17007);
		Net.Instance.UnRegister((ENotifyMessageId)18683);
		Net.Instance.UnRegister((ENotifyMessageId)25978);
		Net.Instance.UnRegister((ENotifyMessageId)27361);
		Net.Instance.UnRegister((ENotifyMessageId)29367);
		Net.Instance.UnRegister((ENotifyMessageId)15385);
		Net.Instance.UnRegister((ENotifyMessageId)18093);
		Net.Instance.UnRegister((ENotifyMessageId)27033);
		Net.Instance.UnRegister((ENotifyMessageId)23565);
		Net.Instance.UnRegister((ENotifyMessageId)16584);
		Net.Instance.UnRegister((ENotifyMessageId)29312);
		Net.Instance.UnRegister((ENotifyMessageId)27517);
		Net.Instance.UnRegister((ENotifyMessageId)16314);
		Net.Instance.UnRegister((ENotifyMessageId)28028);
		Net.Instance.UnRegister((ENotifyMessageId)26538);
		Net.Instance.UnRegister((ENotifyMessageId)29317);
		Net.Instance.UnRegister((ENotifyMessageId)19967);
	}

	private void WorldDone()
	{
		OnlineModel.Instance.SetPermissionsSetting((WorldEnterPermission)FunctionModel.Instance.GetWorldPermission().GetValueOrDefault());
		RefreshWorldPermissionSetting();
		OnlineModel.Instance.ClearOtherScenePlayerDataList();
	}

	private void RefreshWorldPermissionSetting()
	{
		if (!KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
		{
			Instance.WorldEnterPermissionsRequest((WorldEnterPermission)2);
			Log.Instance.Info((ELogModule)105, (ELogAuthor)28, "通信受限，禁止加入联机", default(ReadOnlySpan<(string, object)>));
			return;
		}
		KuroSdkController.Instance.GetCommunicationRestricted(PlayerInfoModel.Instance.GetThirdPartyAccountId(), (ESdkCommunicationRestricted state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				Instance.WorldEnterPermissionsRequest((WorldEnterPermission)2);
				Log.Instance.Info((ELogModule)105, (ELogAuthor)28, "通信受限，禁止加入联机", default(ReadOnlySpan<(string, object)>));
			}
		});
	}

	private void WorldDoneAndCloseLoading()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		string thirdGameAutoLoginId = LoginModel.Instance.ThirdGameAutoLoginId;
		if (thirdGameAutoLoginId != "-1")
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(TryApplyJoinWorldRequest(thirdGameAutoLoginId), (Action)(() =>
			{
				LoginModel.Instance.ThirdGameAutoLoginId = "-1";
			})));
		}
		if (NoMatchType.HasValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(GetConfirmBoxIdByNoMatchType());
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			NoMatchType = null;
		}
		if (SingleOnlineTipsHandle)
		{
			ShowOnlineModeTips();
			SingleOnlineTipsHandle = false;
		}
		RefreshSingleConfirm();
	}

	private EConfirmBoxConfigId GetConfirmBoxIdByNoMatchType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)NoMatchType.GetValueOrDefault() == 1)
		{
			return EConfirmBoxConfigId.ClientVersionNoMatchTeam;
		}
		return EConfirmBoxConfigId.ClientVersionNoMatchOnline;
	}

	private void OnCloseLoadingView()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		if (PlatformSdkManagerNew.Instance.IsSdkOn && GameModeModel.Instance.IsMulti)
		{
			if (NotifyPlayStationPremiumTimer != null)
			{
				NotifyPlayStationPremiumTimer.Remove();
				NotifyPlayStationPremiumTimer = null;
			}
			NotifyPlayStationPremiumTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				NotifyPlayStationPremium();
			}), NOTIFY_PLAYSTATION_CD, 1f, (Stat)null, (string)null, true);
		}
	}

	private void ScenePlayerLeaveScene(int playerId)
	{
		if (GameModeController.Instance.IsInInstance())
		{
			OnlineModel.Instance.SetContinuingChallengeConfirmState(playerId, EContinuingChallenge.Leave);
			OnlineModel.Instance.SetAllowInitiate(allow: false);
			EventSystem.Instance.Emit(EEventName.PlayerChallengeStateChange, playerId, EContinuingChallenge.Leave);
			EventSystem.Instance.Emit(EEventName.OnRefreshOnlineChallengePlayer);
			if (InstanceDungeonModel.Instance.InstanceFinishSuccess != EInstanceFinishState.Success)
			{
				HandleTips = "OnlineSomeOneLeaveInstance";
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("OnlineSomeOneLeaveInstance");
			}
		}
	}

	private void OnCloseLoading()
	{
		if (TipsCache != null)
		{
			ScrollingTipsController.Instance.ShowTipsById(TipsCache[0].Value.Item1, TipsCache[0].Value.Item2);
			TipsCache = null;
		}
	}

	private void OnSetGameModeDataDone()
	{
		if (IsFirstSetMode)
		{
			IsFirstSetMode = false;
			if (GameModeModel.Instance.IsMulti)
			{
				Instance.CheckPlatformCanopen();
			}
		}
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		LoginModel.Instance.ThirdGameAutoLoginId = "-1";
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	[AsyncStateMachine(typeof(_003CRefreshWorldList_003Ed__36))]
	public UniTask<bool> RefreshWorldList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWorldList_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWorldList_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		if (GameModeModel.Instance.WorldDone && GameModeModel.Instance.IsMulti)
		{
			if (LastPingPush > PingPushInterval)
			{
				LastPingPush -= PingPushInterval.Value;
				PlayerNetStateCheck();
			}
			LastPingPush += delta;
		}
	}

	[AsyncStateMachine(typeof(_003CLobbyListRequest_003Ed__38))]
	public UniTask<bool> LobbyListRequest(bool isFriend)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLobbyListRequest_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isFriend = isFriend;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLobbyListRequest_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnLobbyListRequest_003Ed__39))]
	private UniTask OnLobbyListRequest(LobbyListResponse response, bool isFriend)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnLobbyListRequest_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.response = response;
		obj.isFriend = isFriend;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLobbyListRequest_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void WorldEnterPermissionsRequest(WorldEnterPermission type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		WorldEnterPermissionsRequest val = WorldEnterPermissionsRequest.Create();
		val.Type = type;
		Net.Instance.Call((ERequestMessageId)28161, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			WorldEnterPermissionsResponse val2 = (WorldEnterPermissionsResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26186);
			}
			else
			{
				OnlineModel.Instance.SetPermissionsSetting(val2.Type);
				EventSystem.Instance.Emit(EEventName.OnRefreshPermissionsSetting);
			}
		}), 0);
	}

	public void ApplyJoinWorldRequest(int worldId, WorldEnterWay entryWay)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if ((!GameModeModel.Instance.IsMulti && !Instance.CheckPlatformCanopen()) || !SubPackageDownLoadModel.Instance.CheckOnlineHaveSubPackage())
		{
			return;
		}
		ApplyJoinWorldRequest val = ApplyJoinWorldRequest.Create();
		val.PlayerId = worldId;
		val.Ways = entryWay;
		Net.Instance.Call((ERequestMessageId)25856, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ApplyJoinWorldResponse val2 = (ApplyJoinWorldResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15311, (IReadOnlyList<string>?)val2.ErrorParams);
			}
		}), 0);
	}

	private bool CheckTowerViewIfOpen()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.CycleTowerView) || UiManager.Instance.IsViewOpen(EUiViewName.CycleTowerChallengeView) || UiManager.Instance.IsViewOpen(EUiViewName.CycleTowerTeamView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.SingleTimeTowerView) || UiManager.Instance.IsViewOpen(EUiViewName.SingleTimeTowerChallengeView) || UiManager.Instance.IsViewOpen(EUiViewName.SingleTimeTowerTeamView))
		{
			return true;
		}
		return false;
	}

	public void ApplyJoinWorldNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ApplyJoinWorldNotify message = (ApplyJoinWorldNotify)msg;
		UniTaskExtensions.Forget(OnApplyJoinNotify(message));
	}

	[AsyncStateMachine(typeof(_003COnApplyJoinNotify_003Ed__44))]
	private UniTask OnApplyJoinNotify(ApplyJoinWorldNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnApplyJoinNotify_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnApplyJoinNotify_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AgreeJoinResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AgreeJoinResultNotify val = (AgreeJoinResultNotify)msg;
		if ((int)val.ErrorCode != 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("ApplyRefused", val.PlayerName);
		}
		else
		{
			TipsCache = new (string, object[])?[1];
			TipsCache[0] = ("EnteringOtherWorld", new object[1] { val.PlayerName });
		}
	}

	public void AllApplyJoinNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AllApplyJoinNotify message = (AllApplyJoinNotify)msg;
		UniTaskExtensions.Forget(OnAllApplyJoinNotify(message));
	}

	[AsyncStateMachine(typeof(_003COnAllApplyJoinNotify_003Ed__47))]
	public UniTask OnAllApplyJoinNotify(AllApplyJoinNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnAllApplyJoinNotify_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAllApplyJoinNotify_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LobbyQueryPlayersRequest(int playerId)
	{
		LobbyQueryPlayersRequest val = LobbyQueryPlayersRequest.Create();
		val.PlayerId = playerId;
		Net.Instance.Call((ERequestMessageId)19387, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			LobbyQueryPlayersResponse response = (LobbyQueryPlayersResponse)msg;
			UniTaskExtensions.Forget(OnQueryPlayersResponse(response, playerId));
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COnQueryPlayersResponse_003Ed__49))]
	private UniTask OnQueryPlayersResponse(LobbyQueryPlayersResponse response, int playerId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnQueryPlayersResponse_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.response = response;
		obj.playerId = playerId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnQueryPlayersResponse_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AgreeJoinResultRequest(int applyPlayerId, bool result)
	{
		if ((result && !GameModeModel.Instance.IsMulti && !Instance.CheckPlatformCanopen()) || !SubPackageDownLoadModel.Instance.CheckOnlineHaveSubPackage())
		{
			return;
		}
		AgreeJoinResultRequest val = AgreeJoinResultRequest.Create();
		val.PlayerId = applyPlayerId;
		val.Result = result;
		Net.Instance.Call((ERequestMessageId)23200, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AgreeJoinResultResponse val2 = (AgreeJoinResultResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17635);
			}
			else
			{
				OnlineModel.Instance.DeleteCurrentApplyListById(applyPlayerId);
				EventSystem.Instance.Emit(EEventName.OnRefreshApply);
			}
		}), 0);
	}

	public void MatchChangePlayerUiStateRequest(EMatchPlayerUiState matchUiState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		MatchChangePlayerUiStateRequest val = MatchChangePlayerUiStateRequest.Create();
		val.MatchUiState = matchUiState;
		Net.Instance.Call((ERequestMessageId)20367, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MatchChangePlayerUiStateResponse val2 = (MatchChangePlayerUiStateResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17635);
			}
			else
			{
				int value = PlayerInfoModel.Instance.GetId().Value;
				InstanceDungeonModel.Instance.SetPlayerUiState(value, matchUiState);
			}
		}), 0);
	}

	public void JoinWorldTeamNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		JoinWorldTeamNotify message = (JoinWorldTeamNotify)msg;
		UniTaskExtensions.Forget(OnJoinWorldTeamNotify(message));
	}

	[AsyncStateMachine(typeof(_003COnJoinWorldTeamNotify_003Ed__53))]
	private UniTask OnJoinWorldTeamNotify(JoinWorldTeamNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnJoinWorldTeamNotify_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnJoinWorldTeamNotify_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayerLeaveWorldTeamNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		PlayerLeaveWorldTeamNotify val = (PlayerLeaveWorldTeamNotify)msg;
		int playerId = val.PlayerId;
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
		if (currentTeamListById.IsSelf)
		{
			if (!GameModeModel.Instance.WorldDone)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)5, "离开队伍时世界未加载完成", default(ReadOnlySpan<(string, object)>));
				ShowBackLoginConfirmBox();
				return;
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineWorldHallView))
			{
				UiManager.Instance.CloseView(EUiViewName.OnlineWorldHallView);
			}
			if (playerId != OnlineModel.Instance.OwnerId)
			{
				if ((int)val.Reason == 2)
				{
					TipsCache = new (string, object[])?[1];
					TipsCache[0] = ("LeaderExitOnlineTeam", new object[1] { currentTeamListById.Name });
				}
				else
				{
					TipsCache = new (string, object[])?[1];
					TipsCache[0] = ("OnlineSimulationPassiveExit", new object[0]);
				}
			}
			OnlineModel.Instance.SetTeamOwnerId(-1);
			OnlineModel.Instance.ClearOnlineTeamMap();
			OnlineModel.Instance.ClearPlayerTeleportState();
			OnlineModel.Instance.ClearWorldTeamPlayerFightInfo();
			OnlineModel.Instance.ClearOtherScenePlayerDataList();
			HaveSingleConfirm = false;
			ClearOnlineTipsTimer();
			ClearOnlineConfirmTimer();
			LeavePlayerSession();
			EventSystem.Instance.Emit(EEventName.OnLeaveOnlineWorld);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsById("ExitOnlineTeam", currentTeamListById.Name);
			OnlineModel.Instance.ResetTeamDataPlayer(currentTeamListById.PlayerNumber);
			OnlineModel.Instance.DeleteCurrentTeamListById(playerId);
			OnlineModel.Instance.DeleteWorldTeamPlayerFightInfo(playerId);
			OnlineModel.Instance.DeleteOtherScenePlayerDataList(playerId);
			OnlineModel.Instance.DeletePlayerTeleportState(playerId);
		}
		RefreshSingleConfirm();
		EventSystem.Instance.Emit(EEventName.OnRefreshOnlineTeamList);
	}

	public void PlayerEnterWorldTeamNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		PlayerEnterWorldTeamNotify message = (PlayerEnterWorldTeamNotify)msg;
		UniTaskExtensions.Forget(OnPlayerEnterWorldTeamNotify(message));
	}

	[AsyncStateMachine(typeof(_003COnPlayerEnterWorldTeamNotify_003Ed__56))]
	private UniTask OnPlayerEnterWorldTeamNotify(PlayerEnterWorldTeamNotify message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayerEnterWorldTeamNotify_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.message = message;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayerEnterWorldTeamNotify_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void WorldTeamPlayerInfoChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		WorldTeamPlayerInfoChangeNotify val = (WorldTeamPlayerInfoChangeNotify)msg;
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(val.PlayerId);
		if (currentTeamListById != null)
		{
			WorldTeamPlayerChangeType changeType = val.ChangeType;
			switch ((int)changeType)
			{
			case 1:
				currentTeamListById.HeadId = val.IntValue;
				break;
			case 2:
				currentTeamListById.Level = val.IntValue;
				break;
			case 0:
				currentTeamListById.Name = val.StringValue;
				break;
			case 3:
				currentTeamListById.Signature = val.StringValue;
				break;
			case 4:
				currentTeamListById.SetPlayerTitleInfo(val.StringValue);
				break;
			case 5:
				currentTeamListById.Sex = val.IntValue;
				break;
			}
			EventSystem.Instance.Emit(EEventName.OnRefreshOnlineTeamList);
			EventSystem.Instance.Emit<WorldTeamPlayerInfoChangeNotify>(EEventName.OnWorldTeamPlayerInfoChanged, val);
		}
	}

	public void ReceiveRechallengeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ReceiveRechallengeNotify val = (ReceiveRechallengeNotify)msg;
		int playerId = val.PlayerId;
		if ((int)val.Result != 0)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineChallengeStateView))
			{
				UiManager.Instance.CloseView(EUiViewName.OnlineChallengeStateView);
			}
			if (playerId != PlayerInfoModel.Instance?.GetId())
			{
				string name = OnlineModel.Instance.GetCurrentTeamListById(playerId).Name;
				ScrollingTipsController.Instance.ShowTipsById("RefuseInviteMatch", name);
			}
		}
		else
		{
			OnlineModel.Instance.SetContinuingChallengeConfirmState(playerId, EContinuingChallenge.Accept);
			EventSystem.Instance.Emit(EEventName.OnRefreshOnlineChallengePlayer);
			int? id = PlayerInfoModel.Instance.GetId();
			if (playerId == OnlineModel.Instance.OwnerId && OnlineModel.Instance.GetContinuingChallengeConfirmState(id.Value) == EContinuingChallenge.Accept)
			{
				UiManager.Instance.OpenView(EUiViewName.OnlineChallengeStateView);
			}
			EventSystem.Instance.Emit(EEventName.PlayerChallengeStateChange, playerId, EContinuingChallenge.Accept);
		}
	}

	public void InviteRechallengeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InviteRechallengeNotify val = (InviteRechallengeNotify)msg;
		EContinuingChallenge? continuingChallengeConfirmState = OnlineModel.Instance.GetContinuingChallengeConfirmState(PlayerInfoModel.Instance.GetId().Value);
		EventSystem.Instance.Emit(EEventName.OnRefreshOnlineChallengePlayer);
		if (continuingChallengeConfirmState == EContinuingChallenge.Accept && OnlineModel.Instance.GetIsMyTeam())
		{
			return;
		}
		OnlineModel.Instance.SetChallengeApplyPlayerId(val.InviterPlayerId);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.OnlineChallengeStateView))
		{
			if (!UiManager.Instance.IsViewOpen(EUiViewName.OnlineChallengeApplyView))
			{
				UiManager.Instance.OpenView(EUiViewName.OnlineChallengeApplyView);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnRefreshSuggestChallengePlayerInfo);
			}
		}
	}

	public void ReceiveRechallengePlayerIdsNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ReceiveRechallengePlayerIdsNotify val = (ReceiveRechallengePlayerIdsNotify)msg;
		OnlineModel.Instance.ResetContinuingChallengeConfirmState();
		foreach (int playerId in val.PlayerIds)
		{
			OnlineModel.Instance.SetContinuingChallengeConfirmState(playerId, EContinuingChallenge.Accept);
			EventSystem.Instance.Emit(EEventName.OnRefreshOnlineChallengePlayer);
		}
	}

	public void PlayerNetStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		PlayerNetStateNotify val = (PlayerNetStateNotify)msg;
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(val.PlayerId);
		if (currentTeamListById != null)
		{
			currentTeamListById.PingState = val.PingState;
			EventSystem.Instance.Emit<int, ENetPingState>(EEventName.OnRefreshPlayerPing, val.PlayerId, currentTeamListById.PingState);
		}
	}

	public bool CheckPlayerNetHealthy(int playerId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerInfoModel.Instance.GetId() == playerId)
		{
			ENetPingState netPingState = GetNetPingState(Net.Instance.RttMs);
			return IsNetStateGood(netPingState);
		}
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
		if (currentTeamListById == null)
		{
			return false;
		}
		return IsNetStateGood(currentTeamListById.PingState);
	}

	public bool IsNetStateGood(ENetPingState pingState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)pingState != 1)
		{
			return (int)pingState == 2;
		}
		return true;
	}

	public void MatchChangePlayerUiStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		MatchChangePlayerUiStateNotify val = (MatchChangePlayerUiStateNotify)msg;
		InstanceDungeonModel.Instance.SetPlayerUiState(val.PlayerId, val.MatchUiState);
	}

	public void PlayerTeleportStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		PlayerTeleportStateNotify val = (PlayerTeleportStateNotify)msg;
		int playerId = val.PlayerId;
		OnlineModel.Instance.SetPlayerTeleportState(playerId, val.TeleportState);
		EventSystem.Instance.Emit(EEventName.OnRefreshPlayerUiState, playerId);
		if (playerId == PlayerInfoModel.Instance.GetId())
		{
			return;
		}
		bool flag = (int)val.TeleportState == 0;
		OnlineModel.Instance.SetRoleActivated(playerId, flag);
		if (!flag)
		{
			return;
		}
		if (val.CurRolePosInfo == null)
		{
			Log.Instance.Error((ELogModule)44, (ELogAuthor)14, "队友传送完成通知缺失位置信息", new ReadOnlySpan<(string, object)>(("playerId", (object)playerId)));
			return;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToBigInt(val.CurRolePosInfo.EntityId));
		if (entity == null || entity.Entity == null)
		{
			return;
		}
		if (entity.IsInit)
		{
			CharacterActorComponent component = ((Entity)entity.Entity).GetComponent<CharacterActorComponent>();
			Vector val2 = Vector.Create((double)val.CurRolePosInfo.Location.X, (double)val.CurRolePosInfo.Location.Y, (double)val.CurRolePosInfo.Location.Z);
			if (!component.FixBornLocation("队友传送完成", showLog: true, val2, bUseTeleportTo: true))
			{
				component.TeleportTo(val2.ToUeVector(false), component.ActorRotationProxy.ToUeRotator(), "队友传送完成(地面修正失败)");
			}
		}
		((Entity)entity.Entity).GetComponent<CharacterMovementSyncComponent>()?.ClearReplaySamples();
	}

	public void ApplyerEnterSceneNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ApplyerEnterSceneNotify val = (ApplyerEnterSceneNotify)msg;
		string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(val.ErrorCode);
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new string[1] { textByErrorId });
	}

	public void PlayerPsnSessionNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PlayerPsnSessionNotify val = (PlayerPsnSessionNotify)msg;
		if (GameModeModel.Instance.IsMulti && !OnlineModel.Instance.GetIsMyTeam())
		{
			JoinPlayerSession(val.PsnSessionId);
		}
	}

	public void SyncPlayerLocationNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (PlayerLocation location in ((SyncPlayerLocationNotify)msg).LocationList)
		{
			OtherScenePlayerData otherScenePlayerData = OnlineModel.Instance.GetOtherScenePlayerDataByPlayerId(location.PlayerId);
			if (otherScenePlayerData == null)
			{
				otherScenePlayerData = new OtherScenePlayerData(location.PlayerId, location.MapId, location.Location, location.AreaId);
				OnlineModel.Instance.PushOtherScenePlayerDataList(otherScenePlayerData);
			}
			Vector val = Vector.Create((IVector)(object)location.Location);
			otherScenePlayerData.SetLocation(val);
			otherScenePlayerData.MapId = location.MapId;
			otherScenePlayerData.Area = location.AreaId;
			EventSystem.Instance.Emit<int, Vector>(EEventName.ScenePlayerLocationChanged, location.PlayerId, val);
		}
	}

	public void ClientVersionNoMatchNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ClientVersionNoMatchNotify val = (ClientVersionNoMatchNotify)msg;
		if (NoMatchType != (Nullable)0)
		{
			NoMatchType = val.TeamType;
		}
		Log.Instance.Info((ELogModule)44, (ELogAuthor)70, "客户端版本不匹配", new ReadOnlySpan<(string, object)>(("Proto_ClientVersionNoMatchNotify", (object)val)));
	}

	public void PlayerGravityUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PlayerGravityUpdateNotify val = (PlayerGravityUpdateNotify)msg;
		Log.Instance.Info((ELogModule)44, (ELogAuthor)5, "PlayerGravityUpdateNotify", new ReadOnlySpan<(string, object)>(("message.Proto_CurGravityDirection", (object)val.CurGravityDirection)));
		OnlineModel.Instance.SetPlayerGravityIsNormal((IVector?)(object)val.CurGravityDirection);
	}

	private void OnTeamTeleportStartNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TeamTeleportStartNotify val = (TeamTeleportStartNotify)msg;
		if (PlayerInfoModel.Instance?.GetId() != val.PlayerId)
		{
			GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.TeamTeleportCountDown, null, null, null, null, null, null, null, val.TimeoutSec);
		}
	}

	private void PlayerNetStateS2cNotify(IMessage? msg, CallbackStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PlayerNetStateS2cNotify val = (PlayerNetStateS2cNotify)msg;
		PlayerNetStateBackServerPush val2 = PlayerNetStateBackServerPush.Create();
		val2.Uid = val.Uid;
		Net.Instance.Send((EPushMessageId)24320, (IMessage)(object)val2);
	}

	public void ApplyRechallengeRequest(ApplyRechallengeReason reson)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		OnlineModel.Instance.RefreshInitiateTime();
		ApplyRechallengeRequest val = ApplyRechallengeRequest.Create();
		val.Reason = reson;
		EventSystem.Instance.Emit(EEventName.OnRefreshOnlineChallengePlayer);
		Net.Instance.Call((ERequestMessageId)19508, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ApplyRechallengeResponse val2 = (ApplyRechallengeResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28858);
			}
			if (!OnlineModel.Instance.GetIsMyTeam())
			{
				ScrollingTipsController.Instance.ShowTipsById("HaveSuggest");
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("HaveInvite");
			}
		}), 0);
	}

	public void ReceiveRechallengeRequest(bool isAccept, bool isClickCancel)
	{
		ReceiveRechallengeRequest val = ReceiveRechallengeRequest.Create();
		if (isAccept)
		{
			val.Result = (ERechallengeResultResult)0;
		}
		else if (isClickCancel)
		{
			val.Result = (ERechallengeResultResult)1;
		}
		else
		{
			val.Result = (ERechallengeResultResult)2;
		}
		Net.Instance.Call((ERequestMessageId)21086, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ReceiveRechallengeResponse val2 = (ReceiveRechallengeResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19576);
			}
		}), 0);
	}

	public void InviteRechallengeRequest()
	{
		OnlineModel.Instance.RefreshInitiateTime();
		InviteRechallengeRequest val = InviteRechallengeRequest.Create();
		Net.Instance.Call((ERequestMessageId)23065, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			InviteRechallengeResponse val2 = (InviteRechallengeResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27514);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.OnlineChallengeStateView);
				if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineChallengeApplyView))
				{
					UiManager.Instance.CloseView(EUiViewName.OnlineChallengeApplyView);
				}
			}
		}), 0);
	}

	public void LeaveWorldTeamRequest(int playerId, Nullable reason = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		LeaveWorldTeamRequest val = LeaveWorldTeamRequest.Create();
		val.PlayerId = playerId;
		val.Reason = reason.GetValueOrDefault();
		Net.Instance.Call((ERequestMessageId)28340, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			LeaveWorldTeamResponse val2 = (LeaveWorldTeamResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27438);
			}
			else
			{
				OnlineModel.Instance.ClearOnlineTeamMap();
			}
		}), 0);
	}

	public void KickWorldTeamRequest(int playerId)
	{
		KickWorldTeamRequest val = KickWorldTeamRequest.Create();
		val.PlayerId = playerId;
		Net.Instance.Call((ERequestMessageId)20603, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			KickWorldTeamResponse val2 = (KickWorldTeamResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19534);
			}
		}), 0);
	}

	public void PlayerCreatePsnSessionRequest(string playerSessionId)
	{
		PlayerCreatePsnSessionRequest val = PlayerCreatePsnSessionRequest.Create();
		val.PsnSessionId = playerSessionId;
		Net.Instance.Call((ERequestMessageId)29667, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	public void PlayerNetStateCheck()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		float rttMs = Net.Instance.RttMs;
		int value = PlayerInfoModel.Instance.GetId().Value;
		ENetPingState netPingState = GetNetPingState(rttMs);
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(value);
		if (currentTeamListById != null && currentTeamListById.PingState != netPingState)
		{
			currentTeamListById.PingState = netPingState;
			EventSystem.Instance.Emit<int, ENetPingState>(EEventName.OnRefreshPlayerPing, value, netPingState);
		}
	}

	public ENetPingState GetNetPingState(float rttMs)
	{
		if (!(rttMs < 0f))
		{
			if (!(rttMs <= NetGreatDefine))
			{
				if (!(rttMs <= NetGoodDefine))
				{
					if (!(rttMs <= NetWeaktDefine))
					{
						return (ENetPingState)0;
					}
					return (ENetPingState)3;
				}
				return (ENetPingState)2;
			}
			return (ENetPingState)1;
		}
		return (ENetPingState)0;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.OnlineWorldHallView, CanOpenView, "OnlineController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.OnlineWorldHallView, CanOpenView);
	}

	private bool CanOpenView(EUiViewName viewName, object param)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
		{
			Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "多人在线权限不足，拒绝申请", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget(OpenThirdPartyMessageBox(ESdkPrivilege.Multiplayer));
			return false;
		}
		if (!KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Communications))
		{
			Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信受限，拒绝申请", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget(OpenThirdPartyMessageBox(ESdkPrivilege.Communications));
			return false;
		}
		if (SceneTeamModel.Instance.IsPhantomTeam || SceneTeamModel.Instance.HasPhantomRole())
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterOnlineTip");
			return false;
		}
		if (!GameModeModel.Instance.IsMulti && !FunctionModel.Instance.IsOpen(10021))
		{
			return false;
		}
		if (!GameModeModel.Instance.IsMulti && GameModeController.Instance.IsInInstance())
		{
			ScrollingTipsController.Instance.ShowTipsById("OnlineDisabledByInstance");
			return false;
		}
		if (!ShowTipsWhenOnlineDisabled())
		{
			return false;
		}
		return true;
	}

	public bool CheckPlatformCanopen()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
		{
			Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "多人在线权限不足，拒绝申请", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget(OpenThirdPartyMessageBox(ESdkPrivilege.Multiplayer));
			return false;
		}
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		int? num = ((platformSdk != null) ? new int?(platformSdk.CheckUserPremium()) : ((int?)null));
		if (num == -1)
		{
			CheckoutCommerceDialogPremiumMode();
		}
		return num >= 0;
	}

	public bool ShowTipsWhenOnlineDisabled(EDisableOnlineType[] ignoreCheckList = null)
	{
		if (!OnlineModel.Instance.IsOnlineDisabled())
		{
			return true;
		}
		IReadOnlyDictionary<DisableOnlineSource, EDisableOnlineType> onlineDisabledSource = OnlineModel.Instance.GetOnlineDisabledSource();
		if (onlineDisabledSource == null)
		{
			return true;
		}
		Dictionary<DisableOnlineSource, EDisableOnlineType> dictionary = new Dictionary<DisableOnlineSource, EDisableOnlineType>();
		foreach (KeyValuePair<DisableOnlineSource, EDisableOnlineType> kvp in onlineDisabledSource)
		{
			if (ignoreCheckList == null || !Array.Exists(ignoreCheckList, (EDisableOnlineType x) => x == kvp.Value))
			{
				dictionary.Add(kvp.Key, kvp.Value);
			}
		}
		if (dictionary.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<DisableOnlineSource, EDisableOnlineType> item in onlineDisabledSource)
		{
			switch (item.Value)
			{
			case EDisableOnlineType.NonOnlineQuest:
			{
				string name2 = QuestNewModel.Instance.GetQuest(item.Key.TreeId).Name;
				if (CheckStringEmptyOrDnt(name2))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Text_OnlineDisabledByNonOnlineQuest_Fallback_Text");
					break;
				}
				ScrollingTipsController.Instance.ShowTipsById(OnlineDefine.onlineDisabledSourceTipsId[(int)item.Value], name2);
				break;
			}
			case EDisableOnlineType.NonOnlinePlay:
			{
				string name = LevelPlayModel.Instance.GetProcessingLevelPlayInfo(item.Key.TreeId).Name;
				if (CheckStringEmptyOrDnt(name))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Text_OnlineDisabledByNonOnlinePlay_Fallback_Text");
					break;
				}
				ScrollingTipsController.Instance.ShowTipsById(OnlineDefine.onlineDisabledSourceTipsId[(int)item.Value], name);
				break;
			}
			default:
				ScrollingTipsController.Instance.ShowTipsById(OnlineDefine.onlineDisabledSourceTipsId[(int)item.Value]);
				break;
			}
		}
		return false;
	}

	private static bool CheckStringEmptyOrDnt(string stringContent)
	{
		if (StringUtils.IsEmpty(stringContent))
		{
			return true;
		}
		if (stringContent.StartsWith("dnt/"))
		{
			return true;
		}
		return false;
	}

	private void ShowBackLoginConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = null;
		confirmBoxDataNew = ((!Info.Instance.IsXboxPlatform()) ? new ConfirmBoxDataNew(EConfirmBoxConfigId.LeaveMultiOnLoading) : new ConfirmBoxDataNew(EConfirmBoxConfigId.XboxExitGame));
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROSDKEXIT);
		};
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
	}

	public string CreatePlayerSession()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		return KuroSdkController.Instance.CreatePlayerSession(id);
	}

	public void LeavePlayerSession()
	{
		KuroSdkController.Instance.LeavePlayerSession();
		if (NotifyPlayStationPremiumTimer != null)
		{
			NotifyPlayStationPremiumTimer.Remove();
			NotifyPlayStationPremiumTimer = null;
		}
	}

	public void JoinPlayerSession(string playerSession)
	{
		KuroSdkController.Instance.JoinPlayerSession(playerSession);
	}

	public void CheckJoinSession()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		string thirdGameAutoLoginId = ((platformSdk != null) ? platformSdk.CheckJoinSession() : null);
		LoginModel.Instance.ThirdGameAutoLoginId = thirdGameAutoLoginId;
	}

	public void NotifyPlayStationPremium()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.NotifyPlayStationPremium(KuroSdkModel.Instance.PlayStationPlayOnlyState);
		}
	}

	public string GetPlayerIdByPlayerSessionId(string playerSessionId)
	{
		return KuroSdkController.Instance.GetPlayerIdByPlayerSessionId(playerSessionId);
	}

	public void CheckoutCommerceDialogPremiumMode()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CheckoutDialogTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			ESdkDialogResult val = PlatformSdkManagerNew.Instance.GetPlatformSdk().PollCheckoutDialogResult();
			if ((int)val != 1)
			{
				if ((int)val == 2)
				{
					TimerSystem.GameplayTimeInstance.Remove(CheckoutDialogTimerHandle);
					CheckoutDialogTimerHandle = null;
				}
				else
				{
					TimerSystem.GameplayTimeInstance.Remove(CheckoutDialogTimerHandle);
					CheckoutDialogTimerHandle = null;
				}
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshSingleConfirm()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (HaveSingleConfirm)
		{
			return;
		}
		if (OnlineModel.Instance.GetCurrentTeamSize() != 1)
		{
			ClearOnlineConfirmTimer();
		}
		else
		{
			if (SingleConfirmTimer != null)
			{
				return;
			}
			SingleConfirmTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				if (GameModeController.Instance.IsInInstance())
				{
					StartShowOnlineModeTips();
				}
				else if (OnlineModel.Instance.GetCurrentTeamSize() != 1)
				{
					ClearOnlineConfirmTimer();
				}
				else
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.OnlineSingleConfirm)
					{
						FunctionMap = 
						{
							{
								0,
								(Action)stayWorldCallBack
							},
							{
								1,
								(Action)(() =>
								{
									int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
									LeaveWorldTeamRequest(valueOrDefault);
								})
							},
							{
								2,
								(Action)stayWorldCallBack
							}
						},
						IsEscViewTriggerCallBack = false
					};
					if (UiManager.Instance.IsViewShow(EUiViewName.BattleView))
					{
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					}
					else
					{
						StartShowOnlineModeTips();
					}
					ClearOnlineConfirmTimer();
					HaveSingleConfirm = true;
				}
			}), ONLINE_SING_LONG_TIME, (Stat)null, "OnlineSingleConfirm", true, 1f);
		}
		void stayWorldCallBack()
		{
			StartShowOnlineModeTips();
		}
	}

	private void StartShowOnlineModeTips()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		ClearOnlineTipsTimer();
		SingleOnlineTipsTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			ShowOnlineModeTips();
		}), ONLINE_SING_TIPS_TIMER_INTERVAL, 1f, (Stat)null, (string)null, true);
	}

	private void ShowOnlineModeTips()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			ClearOnlineTipsTimer();
			return;
		}
		if (OnlineModel.Instance.GetCurrentTeamSize() != 1)
		{
			ShowTipsInterval = 0.0;
			return;
		}
		ShowTipsInterval += ONLINE_SING_TIPS_TIMER_INTERVAL;
		if (!(ShowTipsInterval < (double)ONLINE_SING_TIPS_TIME))
		{
			if (GameModeController.Instance.IsInInstance())
			{
				SingleOnlineTipsHandle = true;
				return;
			}
			ScrollingTipsController.Instance.ShowTipsByTextId("OnlineSingleTips");
			ShowTipsInterval = 0.0;
		}
	}

	private void ClearOnlineTipsTimer()
	{
		if (SingleOnlineTipsTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SingleOnlineTipsTimer);
		}
		SingleOnlineTipsTimer = null;
	}

	private void ClearOnlineConfirmTimer()
	{
		if (SingleConfirmTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SingleConfirmTimer);
		}
		SingleConfirmTimer = null;
	}

	private void CsRequestJoinWorld(int worldId, int worldEnterWay)
	{
		ApplyJoinWorldRequest(worldId, (WorldEnterWay)worldEnterWay);
	}

	public static OnlineController GetOrCreateInstance()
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
		_Instance = new OnlineController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static OnlineController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
