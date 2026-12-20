using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class FormationNetHandler : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEditFormationRequest_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int currentFormationId;

		private FormationModel _003CformationModel_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Invalid comparison between Unknown and I4
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003CformationModel_003E5__2 = FormationModel.Instance;
					FightFormation[] array = ConvertEditingFormationsToProto(currentFormationId);
					UpdateFormationRequest val = BuildUpdateFormationMessage(array);
					SceneTeamModel.Instance.RefreshLastTransform();
					Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "更新单机编队", new ReadOnlySpan<(string, object)>(("formations", (object)array)));
					val2 = Net.Instance.CallAsync((ERequestMessageId)18936, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CEditFormationRequest_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UpdateFormationResponse val3 = (UpdateFormationResponse)val2.GetResult();
				CheckFormationAllowOnline();
				if ((int)val3 != 0 && (int)val3.ErrorCode == 300008 && (_003CformationModel_003E5__2.IsFormationHasSpecialTrialRole() || _003CformationModel_003E5__2.IsEditingFormationHasSpecialTrialRole()))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Error_Trial_Role_Expired");
				}
				result = (int)val3 != 0 && (int)val3.ErrorCode == 0;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CformationModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CformationModel_003E5__2 = null;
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
	private struct _003CRenameFormationRequest_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int formationId;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Invalid comparison between Unknown and I4
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode errorCode;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RenameFormationRequest val = new RenameFormationRequest
					{
						FormationId = formationId,
						Name = name
					};
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("formationId", formationId);
					buffer[1] = ("name", name);
					instance.Info((ELogModule)45, (ELogAuthor)108, "请求编队改名", (ReadOnlySpan<(string, object)>)buffer);
					val2 = Net.Instance.CallAsync((ERequestMessageId)24337, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRenameFormationRequest_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RenameFormationResponse val3 = (RenameFormationResponse)val2.GetResult();
				if ((int)val3 != 0 && (int)val3.ErrorCode == 0)
				{
					FormationModel.Instance.SetFormationName(formationId, name);
				}
				errorCode = val3.ErrorCode;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(errorCode);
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
	private struct _003CReorderFormationRequest_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int formationId;

		public int targetId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ReorderFormationRequest val = new ReorderFormationRequest
					{
						FormationId = formationId,
						TargetId = targetId
					};
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("formationId", formationId);
					buffer[1] = ("targetId", targetId);
					instance.Info((ELogModule)45, (ELogAuthor)108, "请求编队排序", (ReadOnlySpan<(string, object)>)buffer);
					val2 = Net.Instance.CallAsync((ERequestMessageId)25931, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReorderFormationRequest_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ReorderFormationResponse val3 = (ReorderFormationResponse)val2.GetResult();
				int num2;
				if ((int)val3 == 0)
				{
					num2 = 0;
				}
				else
				{
					num2 = (((int)val3.ErrorCode == 0) ? 1 : 0);
					if (num2 != 0)
					{
						FormationModel.Instance.ReorderFormation(formationId, targetId);
					}
				}
				result = (byte)num2 != 0;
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
	private struct _003CUpdateFightRoleRequest_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Invalid comparison between Unknown and I4
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Expected Obj, but got Unknown
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b3;
				}
				FormationModel instance = FormationModel.Instance;
				HashSet<int> editingRoleIdSet = instance.GetEditingRoleIdSet(-1);
				if (editingRoleIdSet.Count <= 0)
				{
					result = false;
				}
				else
				{
					int currentRolePosition = instance.CurrentFormationData.CurrentRolePosition;
					int num2 = instance.GetEditingRoleId(-1, currentRolePosition);
					if (num2 == 0 || instance.IsRoleDead(num2))
					{
						HashSet<int>.Enumerator enumerator = editingRoleIdSet.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								if (current != num2 && !instance.IsRoleDead(current))
								{
									num2 = current;
									break;
								}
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
					if (num2 != 0)
					{
						List<int> list = new List<int>();
						HashSet<int>.Enumerator enumerator = editingRoleIdSet.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current2 = enumerator.Current;
								list.Add(current2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UpdateFightRoleRequest val2 = new UpdateFightRoleRequest();
						val2.CurRoleId = num2;
						val2.RoleIds.AddRange((IEnumerable<int>)list);
						Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "更新联机编队", new ReadOnlySpan<(string, object)>(("message", (object)val2)));
						SceneTeamModel.Instance.RefreshLastTransform();
						val = Net.Instance.CallAsync((ERequestMessageId)27278, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUpdateFightRoleRequest_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_01b3;
					}
					Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, "更新联机编队,找不到当前角色", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_0007;
				IL_01b3:
				UpdateFightRoleResponse val3 = (UpdateFightRoleResponse)val.GetResult();
				result = (int)val3 != 0 && (int)val3.ErrorCode == 0;
				end_IL_0007:;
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
	private struct _003CUpdateFormationRequest_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int formationId;

		public bool isCurrent;

		public int[] roleIdList;

		public int currentRole;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					FightFormation val = new FightFormation();
					val.FormationId = formationId;
					val.IsCurrent = isCurrent;
					val.RoleIds.AddRange((IEnumerable<int>)roleIdList);
					val.CurRole = currentRole;
					UpdateFormationRequest val2 = BuildUpdateFormationMessage(new FightFormation[1] { val });
					SceneTeamModel.Instance.RefreshLastTransform();
					Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "更新单机编队", new ReadOnlySpan<(string, object)>(("formation", (object)val)));
					val3 = Net.Instance.CallAsync((ERequestMessageId)18936, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUpdateFormationRequest_003Ed__14>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UpdateFormationResponse val4 = (UpdateFormationResponse)val3.GetResult();
				result = (int)val4 != 0 && (int)val4.ErrorCode == 0;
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

	private static UpdateFormationNotify? CacheFormationNotify;

	static FormationNetHandler()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CacheFormationNotify = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CacheFormationNotify = null;
	}

	public static void RegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21190, (Action<IMessage, CallbackStatus>)OnUpdateFormationNotify);
	}

	public static void UnregisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21190);
	}

	public static void FlushCachedNotify(EUiViewName viewName)
	{
		if (IsFormationView(viewName) && CacheFormationNotify != null && !IsFormationViewOpen())
		{
			RepeatedField<PlayerFightFormations> playersFormations = CacheFormationNotify.PlayersFormations;
			FormationModel.Instance.UpdatePlayerFormations((IList<PlayerFightFormations>)playersFormations);
			CacheFormationNotify = null;
		}
	}

	private static void OnUpdateFormationNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		UpdateFormationNotify val = (UpdateFormationNotify)msg;
		RepeatedField<PlayerFightFormations> playersFormations = val.PlayersFormations;
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "更新背包编队", new ReadOnlySpan<(string, object)>(("formations", (object)playersFormations)));
		OnlineModel.Instance.RefreshWorldTeamRoleInfo((IList<PlayerFightFormations>)playersFormations);
		if (GameModeModel.Instance.IsMulti && IsFormationViewOpen())
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "更新背包编队时联机打开界面中,进行缓存", default(ReadOnlySpan<(string, object)>));
			CacheFormationNotify = val;
			return;
		}
		FormationModel.Instance.UpdatePlayerFormations((IList<PlayerFightFormations>)playersFormations);
		EventSystem.Instance.Emit(EEventName.OnRefreshOnlineTeamList);
		CheckFormationAllowOnline();
		TryUpdateSpecialTrialRole();
	}

	private static bool IsFormationView(EUiViewName viewName)
	{
		if (!(viewName == EUiViewName.Formation2DView))
		{
			return viewName == EUiViewName.Formation3DView;
		}
		return true;
	}

	private static bool IsFormationViewOpen()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.Formation2DView);
		UiViewBase viewByName2 = UiManager.Instance.GetViewByName(EUiViewName.Formation3DView);
		if (viewByName == null || viewByName.IsDestroyOrDestroying)
		{
			if (viewByName2 != null)
			{
				return !viewByName2.IsDestroyOrDestroying;
			}
			return false;
		}
		return true;
	}

	private static void CheckFormationAllowOnline()
	{
		bool enable = FormationModel.Instance.IsCurrentFormationHasSpecialTrialRole();
		OnlineModel.Instance.DisableOnline(EDisableOnlineType.TrialRole, enable);
	}

	private static void TryUpdateSpecialTrialRole()
	{
		FormationModel instance = FormationModel.Instance;
		if (instance.IsFormationHasSpecialTrialRole())
		{
			int[] formationAllSpecialTrialRole = instance.GetFormationAllSpecialTrialRole();
			foreach (int roleId in formationAllSpecialTrialRole)
			{
				TrialRoleModel.Instance.SetTrialRoleVisibility(roleId, isVisible: true);
			}
		}
	}

	public static void GetFormationDataRequest()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "请求所有编队数据", default(ReadOnlySpan<(string, object)>));
		GetFormationDataRequest val = new GetFormationDataRequest();
		Net.Instance.Call((ERequestMessageId)24960, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	[AsyncStateMachine(typeof(_003CEditFormationRequest_003Ed__13))]
	public static UniTask<bool> EditFormationRequest(int currentFormationId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEditFormationRequest_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.currentFormationId = currentFormationId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEditFormationRequest_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateFormationRequest_003Ed__14))]
	public static UniTask<bool> UpdateFormationRequest(int formationId, bool isCurrent, int[] roleIdList, int currentRole)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateFormationRequest_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.formationId = formationId;
		obj.isCurrent = isCurrent;
		obj.roleIdList = roleIdList;
		obj.currentRole = currentRole;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateFormationRequest_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateFightRoleRequest_003Ed__15))]
	public static UniTask<bool> UpdateFightRoleRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateFightRoleRequest_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateFightRoleRequest_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRenameFormationRequest_003Ed__16))]
	public static UniTask<ErrorCode> RenameFormationRequest(int formationId, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRenameFormationRequest_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.formationId = formationId;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRenameFormationRequest_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReorderFormationRequest_003Ed__17))]
	public static UniTask<bool> ReorderFormationRequest(int formationId, int targetId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReorderFormationRequest_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.formationId = formationId;
		obj.targetId = targetId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReorderFormationRequest_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static UpdateFormationRequest BuildUpdateFormationMessage(FightFormation[] formations)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		UpdateFormationRequest val = new UpdateFormationRequest();
		val.Formations.AddRange((IEnumerable<FightFormation>)formations);
		return val;
	}

	private static FightFormation[] ConvertEditingFormationsToProto(int currentFormationId)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		FormationModel instance = FormationModel.Instance;
		List<FightFormation> list = new List<FightFormation>();
		foreach (KeyValuePair<int, int[]> item in instance.GetAllEditingFormation())
		{
			int key = item.Key;
			int[] value = item.Value;
			bool flag = key == currentFormationId;
			if (!flag || value.Length != 0)
			{
				if (key == instance.CurrentFormationId && IsFormationDataUnchanged(key, value))
				{
					Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "更新单机编队,新旧编队相同", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				int curRole = (flag ? PickCurrentRoleForFormation(value) : ((value.Length != 0) ? value[0] : 0));
				FightFormation val = new FightFormation();
				val.FormationId = key;
				val.IsCurrent = flag;
				val.RoleIds.AddRange((IEnumerable<int>)value);
				val.CurRole = curRole;
				list.Add(val);
			}
		}
		return list.ToArray();
	}

	private static bool IsFormationDataUnchanged(int formationId, int[] roleList)
	{
		List<int> list = FormationModel.Instance.GetFormationData(formationId)?.RoleIdList;
		if (list == null || list.Count != roleList.Length)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != roleList[i])
			{
				return false;
			}
		}
		return true;
	}

	private static int PickCurrentRoleForFormation(int[] roleList)
	{
		FormationModel instance = FormationModel.Instance;
		int currentRolePosition = instance.CurrentFormationData.CurrentRolePosition;
		int num = ((roleList.Length != 0) ? roleList[0] : 0);
		if (currentRolePosition >= 1 && currentRolePosition <= roleList.Length)
		{
			num = roleList[currentRolePosition - 1];
		}
		if (instance.IsRoleDead(num))
		{
			foreach (int num2 in roleList)
			{
				if (num2 != num && !instance.IsRoleDead(num2))
				{
					num = num2;
					break;
				}
			}
		}
		return num;
	}

	public static bool RequestSwitchSkillBranch(int configId, int skillBranch, Action<int> onMatchRejected)
	{
		InstanceDungeonModel instance = InstanceDungeonModel.Instance;
		if (instance.GetMatchTeamInfo() != null)
		{
			int playerId = CreatureModel.Instance.GetPlayerId();
			if (instance.GetPrewarPlayerReadyState(playerId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_700039_Text");
				int obj = ((RoleModel.Instance.GetRoleBranchIndexById(configId, skillBranch) == 0) ? 1 : 0);
				onMatchRejected(obj);
				return false;
			}
		}
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(configId, skillBranch);
		if (RoleModel.Instance.IsInGamePlayRoleEdit)
		{
			RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(configId, roleBranchIdByIndex);
		}
		else
		{
			RoleController.Instance.RequestRoleSkillBranchModify(configId, roleBranchIdByIndex);
		}
		return true;
	}
}
