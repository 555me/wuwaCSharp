using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Sequence.Seq_BP.BPGobletLiquid;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.ActivityGamePlay.Drinks;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class DrinksController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGmTestScoreCheck_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksController _003C_003E4__this;

		private List<DrinksRequireList> _003CallRequire_003E5__2;

		private IReadOnlyList<DrinksDrinkBase> _003CallDrinks_003E5__3;

		private IReadOnlyList<DrinksBatching> _003CallBatching_003E5__4;

		private IReadOnlyList<DrinksOrnament> _003CallOrnament_003E5__5;

		private int _003Ci_003E5__6;

		private DrinksResultInfo _003CtmpData_003E5__7;

		private int _003Cj_003E5__8;

		private int _003Ck_003E5__9;

		private List<int> _003Cbatching_003E5__10;

		private int _003Cl_003E5__11;

		private IEnumerator<DrinksOrnament> _003C_003E7__wrap11;

		private List<DrinksRequireList>.Enumerator _003C_003E7__wrap12;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksController drinksController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_01e7;
				}
				_003CallRequire_003E5__2 = new List<DrinksRequireList>();
				_003CallRequire_003E5__2.AddRange(DrinksConfig.Instance.GetRequireListByRole(1207));
				_003CallRequire_003E5__2.AddRange(DrinksConfig.Instance.GetRequireListByRole(1409));
				_003CallRequire_003E5__2.AddRange(DrinksConfig.Instance.GetRequireListByRole(1209));
				_003CallDrinks_003E5__3 = DrinksConfig.Instance.GetAllDrinkBase();
				_003CallBatching_003E5__4 = DrinksConfig.Instance.GetAllBatching();
				_003CallOrnament_003E5__5 = DrinksConfig.Instance.GetAllOrnament();
				_003Ci_003E5__6 = 0;
				goto IL_03be;
				IL_0367:
				DrinksBatching val;
				if (_003Ck_003E5__9 < _003CallBatching_003E5__4.Count)
				{
					_003Cbatching_003E5__10 = new List<int>();
					if (_003Ck_003E5__9 != -1)
					{
						List<int> list = _003Cbatching_003E5__10;
						val = _003CallBatching_003E5__4[_003Ck_003E5__9];
						list.Add(val.Id);
					}
					_003Cl_003E5__11 = _003Ck_003E5__9;
					goto IL_0338;
				}
				_003Cj_003E5__8++;
				goto IL_038f;
				IL_03be:
				if (_003Ci_003E5__6 < _003CallDrinks_003E5__3.Count)
				{
					_003CtmpData_003E5__7 = new DrinksResultInfo
					{
						RequireId = 0,
						DrinkBase = new List<int>(),
						Ornament = 0,
						Batching = Array.Empty<int>()
					};
					_003Cj_003E5__8 = _003Ci_003E5__6;
					goto IL_038f;
				}
				goto end_IL_000e;
				IL_0338:
				if (_003Cl_003E5__11 < _003CallBatching_003E5__4.Count)
				{
					List<int> list2 = new List<int>(_003Cbatching_003E5__10);
					if (_003Cl_003E5__11 != _003Ck_003E5__9)
					{
						val = _003CallBatching_003E5__4[_003Cl_003E5__11];
						list2.Add(val.Id);
					}
					_003CtmpData_003E5__7.Batching = list2;
					_003C_003E7__wrap11 = _003CallOrnament_003E5__5.GetEnumerator();
					goto IL_01e7;
				}
				_003Cbatching_003E5__10 = null;
				_003Ck_003E5__9++;
				goto IL_0367;
				IL_038f:
				if (_003Cj_003E5__8 < _003CallDrinks_003E5__3.Count)
				{
					DrinksResultInfo drinksResultInfo = _003CtmpData_003E5__7;
					List<int> list3 = new List<int>(2);
					DrinksDrinkBase val2 = _003CallDrinks_003E5__3[_003Ci_003E5__6];
					list3.Add(val2.Id);
					val2 = _003CallDrinks_003E5__3[_003Cj_003E5__8];
					list3.Add(val2.Id);
					drinksResultInfo.DrinkBase = list3;
					_003Ck_003E5__9 = -1;
					goto IL_0367;
				}
				_003CtmpData_003E5__7 = null;
				_003Ci_003E5__6++;
				goto IL_03be;
				IL_01e7:
				try
				{
					if (num == 0)
					{
						goto IL_0220;
					}
					goto IL_02f5;
					IL_02f5:
					if (_003C_003E7__wrap11.MoveNext())
					{
						DrinksOrnament current = _003C_003E7__wrap11.Current;
						_003CtmpData_003E5__7.Ornament = current.Id;
						_003C_003E7__wrap12 = _003CallRequire_003E5__2.GetEnumerator();
						goto IL_0220;
					}
					goto end_IL_01e7;
					IL_0220:
					try
					{
						if (num != 0)
						{
							goto IL_02c1;
						}
						Awaiter<bool> val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02b9;
						IL_02b9:
						val3.GetResult();
						goto IL_02c1;
						IL_02c1:
						if (_003C_003E7__wrap12.MoveNext())
						{
							DrinksRequireList current2 = _003C_003E7__wrap12.Current;
							_003CtmpData_003E5__7.RequireId = current2.Id;
							DrinksModel.Instance.GmTestCode(_003CtmpData_003E5__7, current2.RoleId);
							val3 = drinksController.RequestMixDrinkSettle().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGmTestScoreCheck_003Ed__6>(ref val3, ref this);
								return;
							}
							goto IL_02b9;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap12/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap12 = default;
					goto IL_02f5;
					end_IL_01e7:;
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap11 != null)
					{
						_003C_003E7__wrap11.Dispose();
					}
				}
				_003C_003E7__wrap11 = null;
				_003Cl_003E5__11++;
				goto IL_0338;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CallRequire_003E5__2 = null;
				_003CallDrinks_003E5__3 = null;
				_003CallBatching_003E5__4 = null;
				_003CallOrnament_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CallRequire_003E5__2 = null;
			_003CallDrinks_003E5__3 = null;
			_003CallBatching_003E5__4 = null;
			_003CallOrnament_003E5__5 = null;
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
	private struct _003CRequestMixDrinkRoleInvite_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roleId;

		public DrinksController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksController drinksController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MixDrinkRoleInviteRequest val = MixDrinkRoleInviteRequest.Create();
					val.RoleId = roleId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20628, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestMixDrinkRoleInvite_003Ed__4>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MixDrinkRoleInviteResponse val3 = (MixDrinkRoleInviteResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18245);
					result = false;
				}
				else
				{
					DrinksModel.Instance.GameplayStamp = TimeUtil.Instance.GetServerTimeStamp();
					drinksController.ReportDrinksGameplayInvite();
					DrinksModel.Instance.SetUnlockConfig(roleId, null, null);
					result = true;
				}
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
	private struct _003CRequestMixDrinkRoleReward_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int configId;

		public int roleId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MixDrinkRoleRewardRequest val = MixDrinkRoleRewardRequest.Create();
					val.RoleInviteId = configId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)21940, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestMixDrinkRoleReward_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MixDrinkRoleRewardResponse val3 = (MixDrinkRoleRewardResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 21453);
					result = false;
				}
				else
				{
					DrinksModel.Instance.SetRewardReceived(roleId);
					EventSystem.Instance.Emit(EEventName.OnDrinksUnlockClickedNotify);
					result = true;
				}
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
	private struct _003CRequestMixDrinkSettle_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DrinksController _003C_003E4__this;

		private DrinksModel _003Cmodel_003E5__2;

		private DrinksResultInfo _003Cinfo_003E5__3;

		private int _003Clikeness_003E5__4;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected Obj, but got Unknown
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksController drinksController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = DrinksModel.Instance;
					_003Cinfo_003E5__3 = _003Cmodel_003E5__2.GetCurrentPlayData();
					MixDrinkSettleRequest val = MixDrinkSettleRequest.Create();
					val.RequireId = _003Cinfo_003E5__3.RequireId;
					val.BaseDrinks.AddRange((IEnumerable<int>)_003Cinfo_003E5__3.DrinkBase);
					val.Orna = _003Cinfo_003E5__3.Ornament;
					(_003Clikeness_003E5__4, _) = _003Cmodel_003E5__2.GetRoleState();
					val.LikePoint = _003Clikeness_003E5__4;
					if (_003Cinfo_003E5__3.Batching != null)
					{
						val.Batching.AddRange((IEnumerable<int>)_003Cinfo_003E5__3.Batching);
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)28130, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestMixDrinkSettle_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MixDrinkSettleResponse val3 = (MixDrinkSettleResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 19105);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("data", _003Cinfo_003E5__3);
					buffer[1] = ("like", _003Clikeness_003E5__4);
					instance.Error((ELogModule)323, (ELogAuthor)78, "Error LikenessScore", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				else
				{
					int roleId = _003Cmodel_003E5__2.GetRoleId();
					int likenessMax = _003Cmodel_003E5__2.GetLikenessMax();
					drinksController.ReportDrinksGameplayResult();
					_003Cmodel_003E5__2.SetUnlockConfig(roleId, _003Clikeness_003E5__4 > 0, likenessMax <= _003Clikeness_003E5__4);
					EventSystem.Instance.Emit(EEventName.OnDrinksUnlockClickedNotify);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003Cinfo_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
			_003Cinfo_003E5__3 = null;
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
	private struct _003CSelectRoleAndPlaySeq_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int? requireId;

		public DrinksController _003C_003E4__this;

		public int roleId;

		public EDrinksGameplayOpenWay openWay;

		private DrinksModel _003Cmodel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksController drinksController = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = DrinksModel.Instance;
					_003Cmodel_003E5__2.GameplayIsMainQuest = requireId.HasValue;
					val = drinksController.RequestMixDrinkRoleInvite(roleId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSelectRoleAndPlaySeq_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (result)
				{
					DrinksSceneController sceneController = DrinksModel.Instance.GetSceneController();
					_003Cmodel_003E5__2.GameplayOpenWay = openWay;
					_003Cmodel_003E5__2.InitGame(roleId, requireId);
					sceneController.UpdateCupActor(null, 0);
				}
				else
				{
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.DrinksSelectRoleView, show: false);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private static DrinksController? _Instance;

	public static DrinksController Instance => _Instance;

	public void OpenMainView(EDrinksGameplayOpenWay openWay)
	{
		UiManager.Instance.OpenView(EUiViewName.DrinksSelectRoleView, openWay);
	}

	[AsyncStateMachine(typeof(_003CSelectRoleAndPlaySeq_003Ed__1))]
	public UniTask<bool> SelectRoleAndPlaySeq(int roleId, EDrinksGameplayOpenWay openWay, int? requireId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectRoleAndPlaySeq_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.openWay = openWay;
		obj.requireId = requireId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectRoleAndPlaySeq_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenPlayView()
	{
		UiManager.Instance.OpenView(EUiViewName.DrinksGameplayView);
	}

	[AsyncStateMachine(typeof(_003CRequestMixDrinkSettle_003Ed__3))]
	public UniTask<bool> RequestMixDrinkSettle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMixDrinkSettle_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMixDrinkSettle_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestMixDrinkRoleInvite_003Ed__4))]
	public UniTask<bool> RequestMixDrinkRoleInvite(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMixDrinkRoleInvite_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMixDrinkRoleInvite_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestMixDrinkRoleReward_003Ed__5))]
	public UniTask<bool> RequestMixDrinkRoleReward(int configId, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMixDrinkRoleReward_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.configId = configId;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMixDrinkRoleReward_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGmTestScoreCheck_003Ed__6))]
	public UniTask GmTestScoreCheck()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGmTestScoreCheck_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGmTestScoreCheck_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void GmTestCupActor(int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("Cups").Value, (ECollectActorType)0) is BP_Prop_GobletLiquid_C actor)
		{
			DrinksModel.Instance.GetSceneController().UpdateWaterById(actor, id, Array.Empty<int>(), 1207, needBatchingFall: false);
		}
	}

	public void ReportDrinksGameplayInvite()
	{
		DrinksGameplayInviteLogEvent drinksGameplayInviteLogEvent = new DrinksGameplayInviteLogEvent();
		DrinksModel instance = DrinksModel.Instance;
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		int roleId = instance.GetRoleId();
		drinksGameplayInviteLogEvent.i_activity_id = activityData.Id;
		drinksGameplayInviteLogEvent.i_role_id = roleId;
		drinksGameplayInviteLogEvent.i_inst_id = (int)instance.GameplayOpenWay;
		if (instance.GameplayIsMainQuest)
		{
			drinksGameplayInviteLogEvent.i_first_pass = 0;
		}
		else
		{
			Dictionary<int, IDrinksMixRoleInfo> drinksProgressMap = activityData.GetDrinksProgressMap();
			if (!drinksProgressMap.ContainsKey(roleId))
			{
				drinksGameplayInviteLogEvent.i_first_pass = 1;
				instance.GameplayFirstInvite = true;
			}
			else
			{
				drinksProgressMap.TryGetValue(roleId, out var value);
				drinksGameplayInviteLogEvent.i_first_pass = (value.FirstPass ? 3 : 2);
				instance.GameplayFirstInvite = false;
			}
		}
		drinksGameplayInviteLogEvent.s_trace_id = instance.GameplayStamp.ToString();
		LogReportController.Instance.LogReport(drinksGameplayInviteLogEvent);
	}

	public void ReportDrinksGameplayResult()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		DrinksGameplayResultLogEvent drinksGameplayResultLogEvent = new DrinksGameplayResultLogEvent();
		DrinksModel instance = DrinksModel.Instance;
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		int roleId = instance.GetRoleId();
		DrinksResultInfo currentPlayData = instance.GetCurrentPlayData();
		drinksGameplayResultLogEvent.i_activity_id = activityData.Id;
		drinksGameplayResultLogEvent.i_role_id = roleId;
		drinksGameplayResultLogEvent.i_inst_id = (int)instance.GameplayOpenWay;
		Dictionary<int, IDrinksMixRoleInfo> drinksProgressMap = activityData.GetDrinksProgressMap();
		(int, List<IDrinksRequireInfo>) roleState = instance.GetRoleState();
		int item = roleState.Item1;
		List<IDrinksRequireInfo> item2 = roleState.Item2;
		int likenessMax = instance.GetLikenessMax();
		if (instance.GameplayIsMainQuest)
		{
			drinksGameplayResultLogEvent.i_first_pass = 0;
		}
		else if (instance.GameplayFirstInvite)
		{
			drinksGameplayResultLogEvent.i_first_pass = 1;
		}
		else
		{
			drinksProgressMap.TryGetValue(roleId, out var value);
			drinksGameplayResultLogEvent.i_first_pass = (value.FirstPass ? 3 : 2);
		}
		if (item <= 0)
		{
			drinksGameplayResultLogEvent.i_result = 1;
		}
		else
		{
			drinksGameplayResultLogEvent.i_result = ((item >= likenessMax) ? 3 : 2);
		}
		Nullable drinkBase = DrinksConfig.Instance.GetDrinkBase(currentPlayData.DrinkBase[0]);
		DrinksDrinkBase value2 = drinkBase.Value;
		drinksGameplayResultLogEvent.i_first_tab = value2.DrinkId;
		value2 = drinkBase.Value;
		drinksGameplayResultLogEvent.i_first_count = value2.QTENum;
		Nullable drinkBase2 = DrinksConfig.Instance.GetDrinkBase(currentPlayData.DrinkBase[1]);
		value2 = drinkBase2.Value;
		drinksGameplayResultLogEvent.i_second_tab = value2.DrinkId;
		value2 = drinkBase2.Value;
		drinksGameplayResultLogEvent.i_second_count = value2.QTENum;
		drinksGameplayResultLogEvent.i_third_tab = ((currentPlayData.Batching != null && currentPlayData.Batching.Count > 0) ? currentPlayData.Batching[0] : (-1));
		drinksGameplayResultLogEvent.i_fourth_tab = ((currentPlayData.Batching != null && currentPlayData.Batching.Count > 1) ? currentPlayData.Batching[1] : (-1));
		drinksGameplayResultLogEvent.i_fifth_tab = ((currentPlayData.Ornament == 0) ? (-1) : currentPlayData.Ornament);
		drinksGameplayResultLogEvent.i_cost_time = (int)((TimeUtil.Instance.GetServerTimeStamp() - instance.GameplayStamp) * TimeUtil.Instance.Millisecond);
		drinksGameplayResultLogEvent.i_require_id = currentPlayData.RequireId;
		drinksGameplayResultLogEvent.o_score_buff = new List<int>();
		foreach (IDrinksRequireInfo item3 in item2)
		{
			drinksGameplayResultLogEvent.o_score_buff.Add(item3.Completed ? 1 : 0);
		}
		drinksGameplayResultLogEvent.s_trace_id = instance.GameplayStamp.ToString();
		LogReportController.Instance.LogReport(drinksGameplayResultLogEvent);
	}

	public static DrinksController GetOrCreateInstance()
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
		_Instance = new DrinksController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DrinksController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
