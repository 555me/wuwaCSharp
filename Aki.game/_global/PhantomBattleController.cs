using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class PhantomBattleController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetProgressCurveValue_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<double> _003C_003Et__builder;

		public float progress;

		public double startPosition;

		public double targetPosition;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			double result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = PhantomBattleModel.Instance.GetDragCurve().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CGetProgressCurveValue_003Ed__45>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				float floatValue = val.GetResult().GetFloatValue(progress);
				result = startPosition * (double)(1f - floatValue) + targetPosition * (double)floatValue;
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
	private struct _003COpenPhantomBattleFetterView_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int selectedGroupId;

		public int roleId;

		public bool showFastFilter;

		public List<int> recommendGroupIds;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = HandBookController.Instance.SendIllustratedInfoRequestAsync(new List<EHandBookTabType> { EHandBookTabType.Phantom });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenPhantomBattleFetterView_003Ed__25>(ref val2, ref this);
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
				UiManager.Instance.OpenView(EUiViewName.PhantomBattleFettersView, new object[4] { selectedGroupId, roleId, showFastFilter, recommendGroupIds });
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
	private struct _003CRequestPhBaPlanFindPlan_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PhBaPlanFindPlanResponse> _003C_003Et__builder;

		public string code;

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
			PhBaPlanFindPlanResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhBaPlanFindPlanRequest val = PhBaPlanFindPlanRequest.Create();
					val.TargetCode = code;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29810, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhBaPlanFindPlan_003Ed__49>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhBaPlanFindPlanResponse val3 = (PhBaPlanFindPlanResponse)val2.GetResult();
				if (val3 == null)
				{
					result = null;
				}
				else if ((int)val3.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 26108, null, showToScreen: true, isShowErrorCode: false);
					result = null;
				}
				else
				{
					result = ((val3.Plan == null) ? null : val3);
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
	private struct _003CRequestPhBaPlanSaveUsePlan_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isReset;

		public HashSet<int> openIdSet;

		public PhantomBattleController _003C_003E4__this;

		private PhantomManagerConfigData _003CconfigData_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<IMessage> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Expected Obj, but got Unknown
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBattleController phantomBattleController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ca;
				}
				bool flag;
				Awaiter<IMessage> val6;
				if (num != 1)
				{
					PhBaPlanSaveUsePlanRequest val2 = PhBaPlanSaveUsePlanRequest.Create();
					_003CconfigData_003E5__2 = PhantomBattleModel.Instance.GetPhantomConfigData();
					PhBaOneAllSuitPlan val3 = (PhBaOneAllSuitPlan)(isReset ? ((object)PhBaOneAllSuitPlan.Create()) : ((object)_003CconfigData_003E5__2.GetCacheStateProto()));
					if (val3 == null)
					{
						flag = true;
						if (openIdSet.Count > 0)
						{
							val = phantomBattleController.RequestPhBaPlanSetPlanStatus(openIdSet, isOpen: true).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestPhBaPlanSaveUsePlan_003Ed__48>(ref val, ref this);
								return;
							}
							goto IL_00ca;
						}
						goto IL_011a;
					}
					HashSet<int> hashSet = new HashSet<int>();
					IEnumerator<PhBaOneSuitPlan> enumerator = val3.SuitPlanList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhBaOneSuitPlan current = enumerator.Current;
							hashSet.Add(current.SuitId);
							current.IsOpen = openIdSet.Contains(current.SuitId) || _003CconfigData_003E5__2.GetFetterConfigIsOpen(current.SuitId);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (!isReset)
					{
						Dictionary<int, bool>.Enumerator enumerator2 = _003CconfigData_003E5__2.IsUsingMap.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								KeyValuePair<int, bool> current2 = enumerator2.Current;
								if (!hashSet.Contains(current2.Key))
								{
									hashSet.Add(current2.Key);
									PhBaOneSuitPlan val4 = PhBaOneSuitPlan.Create();
									val4.SuitId = current2.Key;
									val4.IsOpen = openIdSet.Contains(current2.Key) || current2.Value;
									val3.SuitPlanList.Add(val4);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						HashSet<int>.Enumerator enumerator3 = openIdSet.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								int current3 = enumerator3.Current;
								if (!hashSet.Contains(current3))
								{
									PhBaOneSuitPlan val5 = PhBaOneSuitPlan.Create();
									val5.SuitId = current3;
									val5.IsOpen = true;
									val3.SuitPlanList.Add(val5);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					val2.UsePlan = val3;
					val6 = Net.Instance.CallAsync((ERequestMessageId)15491, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val6.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val6;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhBaPlanSaveUsePlan_003Ed__48>(ref val6, ref this);
						return;
					}
				}
				else
				{
					val6 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
				}
				PhBaPlanSaveUsePlanResponse val7 = (PhBaPlanSaveUsePlanResponse)val6.GetResult();
				if (val7 == null)
				{
					result = false;
				}
				else if ((int)val7.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val7.Code, 26457);
					result = false;
				}
				else
				{
					PhantomBattleModel.Instance.SetSelfPhantomConfigCode(val7.SelfPlanCode);
					_003CconfigData_003E5__2.PhantomSelfConfigNeedUpdate = !val7.TowPlanSame;
					if (isReset)
					{
						_003CconfigData_003E5__2.UpdateFetterMap(new List<PhBaOneSuitPlan>());
						_003CconfigData_003E5__2.IsUsingMap.Clear();
					}
					else
					{
						_003CconfigData_003E5__2.DoCacheDataUpdate(apply: true);
					}
					HashSet<int>.Enumerator enumerator3 = openIdSet.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							int current4 = enumerator3.Current;
							_003CconfigData_003E5__2.UpdateFetterUsing(current4, isOpen: true);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					result = true;
				}
				goto end_IL_000e;
				IL_00ca:
				flag = val.GetResult();
				if (flag)
				{
					HashSet<int>.Enumerator enumerator3 = openIdSet.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							int current5 = enumerator3.Current;
							_003CconfigData_003E5__2.UpdateFetterUsing(current5, isOpen: true);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				goto IL_011a;
				IL_011a:
				result = flag;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CconfigData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CconfigData_003E5__2 = null;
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
	private struct _003CRequestPhBaPlanSetFiveStarSwitch_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private PhBaPlanSetFiveStarSwitchRequest _003Crequest_003E5__2;

		private PhantomManagerConfigData _003CconfigData_003E5__3;

		private bool _003CcurState_003E5__4;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Expected Obj, but got Unknown
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_020b;
					}
					_003Crequest_003E5__2 = PhBaPlanSetFiveStarSwitchRequest.Create();
					_003CconfigData_003E5__3 = PhantomBattleModel.Instance.GetPhantomConfigData();
					_003CcurState_003E5__4 = _003CconfigData_003E5__3.DownFiveStarSwitch;
					_003Crequest_003E5__2.Open = !_003CcurState_003E5__4;
					val2 = Net.Instance.CallAsync((ERequestMessageId)17981, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhBaPlanSetFiveStarSwitch_003Ed__51>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhBaPlanSetFiveStarSwitchResponse val3 = (PhBaPlanSetFiveStarSwitchResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 24842);
					result = false;
				}
				else
				{
					_003CconfigData_003E5__3.DownFiveStarSwitch = !_003CcurState_003E5__4;
					if (_003Crequest_003E5__2.Open)
					{
						List<int> list = new List<int>();
						List<PhantomItemData>.Enumerator enumerator = InventoryModel.Instance.GetPhantomItemDataList().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								PhantomItemData current = enumerator.Current;
								PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(current.GetUniqueId());
								if (phantomBattleData != null && phantomBattleData.GetVisionNoCultivated() && phantomBattleData.GetQuality() != 5)
								{
									list.Add(current.GetUniqueId());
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
						if (list.Count > 0)
						{
							PhantomBatchOper operate = (PhantomBatchOper)1;
							val = InventoryController.Instance.PhantomFuncValueBatchRequest(list.ToArray(), operate).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestPhBaPlanSetFiveStarSwitch_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_020b;
						}
						goto IL_0218;
					}
					result = true;
				}
				goto end_IL_0007;
				IL_0218:
				result = true;
				goto end_IL_0007;
				IL_020b:
				if (val.GetResult())
				{
					goto IL_0218;
				}
				result = false;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003CconfigData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
			_003CconfigData_003E5__3 = null;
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
	private struct _003CRequestPhBaPlanSetPlanStatus_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IEnumerable<int> fetterIdList;

		public bool isOpen;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Expected Obj, but got Unknown
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					PhBaPlanSetPlanStatusRequest val = PhBaPlanSetPlanStatusRequest.Create();
					IEnumerator<int> enumerator = fetterIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							PhBaPlanSetStatusInfo val2 = PhBaPlanSetStatusInfo.Create();
							val2.Open = isOpen;
							val2.Suit = current;
							val.SetInfo.Add(val2);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val3 = Net.Instance.CallAsync((ERequestMessageId)24251, (IMessage)(object)val, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhBaPlanSetPlanStatus_003Ed__52>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhBaPlanSetPlanStatusResponse val4 = (PhBaPlanSetPlanStatusResponse)val3.GetResult();
				if (val4 == null)
				{
					result = false;
				}
				else if ((int)val4.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.Code, 26043);
					result = false;
				}
				else
				{
					PhantomManagerConfigData phantomConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
					phantomConfigData.PhantomSelfConfigNeedUpdate = !val4.TowPlanSame;
					IEnumerator<int> enumerator = fetterIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							phantomConfigData.UpdateFetterUsing(current2, isOpen);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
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
	private struct _003CRequestPhBaPlanUpdatePlan_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhBaPlanUpdatePlanRequest val = PhBaPlanUpdatePlanRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23537, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhBaPlanUpdatePlan_003Ed__50>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhBaPlanUpdatePlanResponse val3 = (PhBaPlanUpdatePlanResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 20521);
					result = false;
				}
				else
				{
					PhantomBattleModel.Instance.GetPhantomConfigData().PhantomSelfConfigNeedUpdate = false;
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
	private struct _003CRequestPhBaPlanUsePlan_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PhBaPlanUsePlanRequest val = PhBaPlanUsePlanRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)27699, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhBaPlanUsePlan_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PhBaPlanUsePlanResponse val3 = (PhBaPlanUsePlanResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 17771);
					result = false;
				}
				else
				{
					PhantomBattleModel.Instance.SetSelfPhantomConfigCode(val3.SelfPlanCode);
					PhantomManagerConfigData phantomConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
					phantomConfigData.PhantomSelfConfigNeedUpdate = !val3.TowPlanSame;
					phantomConfigData.DownFiveStarSwitch = val3.FiveStarSwitch;
					PhantomBattleModel.Instance.UpdatePhantomConfigData(val3.UsePlan ?? PhBaOneAllSuitPlan.Create());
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
	private struct _003CRequestPhantomIdentify_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int uniqueId;

		public int count;

		public PhantomBattleController _003C_003E4__this;

		private List<PhantomPropInfo> _003CpastVisionSlotData_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Expected Obj, but got Unknown
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBattleController phantomBattleController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				if (!RoleController.Instance.CheckCharacterInBattleTagAndShowTips())
				{
					PhantomIdentifyRequest val2 = PhantomIdentifyRequest.Create();
					val2.IncrId = uniqueId;
					val2.Count = count;
					PhantomBattleData phantomItemDataByUniqueId = phantomBattleController.GetPhantomItemDataByUniqueId(uniqueId);
					_003CpastVisionSlotData_003E5__2 = phantomItemDataByUniqueId.GetPhantomSubProp();
					val = Net.Instance.CallAsync((ERequestMessageId)26204, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPhantomIdentify_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				EventSystem.Instance.Emit(EEventName.PhantomEquipError);
				goto end_IL_000e;
				IL_00d3:
				PhantomIdentifyResponse val3 = (PhantomIdentifyResponse)val.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 19102);
				}
				else
				{
					phantomBattleController.GetPhantomItemDataByUniqueId(val3.UpdateInfo.IncrId)?.SetData(val3.UpdateInfo);
					EventSystem.Instance.Emit(EEventName.OnVisionIdentify);
					EventSystem.Instance.Emit(EEventName.OnVisionIdentifyWithId, uniqueId);
					EventSystem.Instance.Emit(EEventName.OnVisionIdentifyDoAnimation, uniqueId, (IReadOnlyList<PhantomPropInfo>)_003CpastVisionSlotData_003E5__2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpastVisionSlotData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpastVisionSlotData_003E5__2 = null;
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

	private static PhantomBattleController? _Instance;

	public static PhantomBattleController Instance => _Instance;

	public static void InitData()
	{
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<PhantomItem>(EEventName.OnAddPhantomItem, OnAddPhantomItem);
		EventSystem.Instance.Add<PhantomItem>(EEventName.OnResponsePhantomItem, OnResponsePhantomItem);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemovePhantomItem, OnRemovePhantomItem);
		EventSystem.Instance.Add<PhantomItemResponse>(EEventName.OnEquipPhantomItem, OnEquipPhantomItem);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAddPhantomItem, (Delegate)new Action<PhantomItem>(OnAddPhantomItem));
		EventSystem.Instance.Remove(EEventName.OnResponsePhantomItem, (Delegate)new Action<PhantomItem>(OnResponsePhantomItem));
		EventSystem.Instance.Remove(EEventName.OnRemovePhantomItem, (Delegate)new Action<IReadOnlyList<int>>(OnRemovePhantomItem));
		EventSystem.Instance.Remove(EEventName.OnEquipPhantomItem, (Delegate)new Action<PhantomItemResponse>(OnEquipPhantomItem));
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
	}

	private void OnResponsePhantomItem(PhantomItem phantomItem)
	{
		PhantomBattleModel.Instance.NewPhantomBattleData(phantomItem);
	}

	private void OnAddPhantomItem(PhantomItem phantomItem)
	{
		PhantomBattleModel.Instance.NewPhantomBattleData(phantomItem);
	}

	private void OnRemovePhantomItem(IReadOnlyList<int> uniqueIdList)
	{
		foreach (int uniqueId in uniqueIdList)
		{
			PhantomBattleModel.Instance.RemovePhantomBattleData(uniqueId);
		}
	}

	private void OnEquipPhantomItem(PhantomItemResponse equipInfoList)
	{
		foreach (RolePhantomEquipInfo item in equipInfoList.EquipInfo)
		{
			PhantomBattleModel.Instance.UpdateRoleEquipmentData(item);
		}
		foreach (RolePhantomPropInfo item2 in equipInfoList.PropInfo)
		{
			PhantomBattleModel.Instance.UpdateRoleEquipmentPropData(item2);
		}
		EventSystem.Instance.Emit(EEventName.PhantomEquip);
	}

	public PhantomBattleData? GetPhantomItemDataByUniqueId(int uniqueId)
	{
		return PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
	}

	public void ChangeRoleEvent(int roleId)
	{
		PhantomBattleModel.Instance.UpdateFetterList(roleId);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29430, (Action<IMessage, CallbackStatus>)OnPhantomEquipInfoNotify);
		Net.Instance.Register((ENotifyMessageId)16679, (Action<IMessage, CallbackStatus>)OnPhantomItemUpdate);
		Net.Instance.Register((ENotifyMessageId)23146, (Action<IMessage, CallbackStatus>)OnRolePhantomPropUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17025, (Action<IMessage, CallbackStatus>)OnPhantomUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20095, (Action<IMessage, CallbackStatus>)PhantomSkinAddNotify);
		Net.Instance.Register((ENotifyMessageId)27009, (Action<IMessage, CallbackStatus>)PhantomUnlockNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29430);
		Net.Instance.UnRegister((ENotifyMessageId)16679);
		Net.Instance.UnRegister((ENotifyMessageId)23146);
		Net.Instance.UnRegister((ENotifyMessageId)17025);
		Net.Instance.UnRegister((ENotifyMessageId)20095);
		Net.Instance.UnRegister((ENotifyMessageId)27009);
	}

	public void SendPhantomLevelUpRequest(int incId, List<PhantomConsumeItem> consumeItem, int identifyCount)
	{
		PhantomLevelUpRequest val = PhantomLevelUpRequest.Create();
		val.IncId = incId;
		val.ConsumeList.AddRange((IEnumerable<PhantomConsumeItem>)consumeItem);
		val.IdentifyCount = identifyCount;
		LevelUpPastVisionData data = PhantomBattleModel.Instance.CreatePhantomLevelCacheData(incId);
		Net.Instance.Call((ERequestMessageId)25666, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			PhantomLevelUpResponse val2 = (PhantomLevelUpResponse)msg;
			PhantomBattleModel instance = PhantomBattleModel.Instance;
			if ((int)val2.ErrorCode != 0)
			{
				if ((int)val2.ErrorCode == 200712)
				{
					ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val2.ErrorCode, Array.Empty<string>());
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29647);
				}
			}
			else
			{
				if (val2.StackSplitInfo != null)
				{
					InventoryController.Instance.ApplyPhantomStackSplitAndMerge(new PhantomStackSplitInfo[1] { val2.StackSplitInfo }, null, "LevelUp");
				}
				instance.ResetLevelUpItemData();
				PhantomBattleData phantomItemDataByUniqueId = GetPhantomItemDataByUniqueId(val2.UpdateInfo.IncrId);
				if (phantomItemDataByUniqueId == null)
				{
					Log.Instance.Error((ELogModule)59, (ELogAuthor)28, "幻象升级返回，获取phantomBattleData异常", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					phantomItemDataByUniqueId.SetData(val2.UpdateInfo);
					instance.PhantomLevelUpReceiveItem(new Dictionary<int, int>((IDictionary<int, int>)val2.ItemMap));
					instance.CachePhantomLevelUpData(data);
					EventSystem.Instance.Emit(EEventName.PhantomLevelUp);
					EventSystem.Instance.Emit(EEventName.PhantomLevelUpWithId, incId);
				}
			}
		}), 0);
	}

	public void TryShowReceiveItem()
	{
		TItem[] tempSaveItemList = PhantomBattleModel.Instance.GetTempSaveItemList();
		if (tempSaveItemList.Length != 0)
		{
			List<RewardItemData> list = new List<RewardItemData>();
			TItem[] array = tempSaveItemList;
			for (int i = 0; i < array.Length; i++)
			{
				TItem tItem = array[i];
				InventoryDefine.IGetItemData itemData = tItem.ItemData;
				int count = tItem.Count;
				RewardItemData item = new RewardItemData(itemData.ItemId, count, itemData.IncId);
				list.Add(item);
			}
			ItemRewardController.Instance.OpenCommonRewardView(1008, list);
			PhantomBattleModel.Instance.ClearTempSaveItemList();
		}
	}

	public void SendPhantomPutOnRequest(int incId, int roleId, int pos, int sourcePos = -1, bool fromDrag = false)
	{
		if (((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["幻象.Common.技能中"]))
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			EventSystem.Instance.Emit(EEventName.PhantomEquipError);
			return;
		}
		if (PhantomUtil.IsInVisionSkill())
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			EventSystem.Instance.Emit(EEventName.PhantomEquipError);
			return;
		}
		int getConfigId = SceneTeamModel.Instance.GetCurrentTeamItem.GetConfigId;
		int? phantomEquipOnRoleId = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(incId);
		bool flag = PhantomBattleModel.Instance.CheckPhantomIsMain(incId);
		int roleIndexPhantomId = PhantomBattleModel.Instance.GetRoleIndexPhantomId(roleId, pos);
		int? phantomEquipOnRoleId2 = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(roleIndexPhantomId);
		bool flag2 = PhantomBattleModel.Instance.CheckPhantomIsMain(roleIndexPhantomId);
		if (((getConfigId == phantomEquipOnRoleId && phantomEquipOnRoleId > 0) & flag) || ((getConfigId == phantomEquipOnRoleId2 && phantomEquipOnRoleId2 > 0) & flag2))
		{
			bool flag3 = false;
			int id = SceneTeamModel.Instance.GetCurrentEntity.Id;
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(EntitySystem.Instance.Get(id), (ESummonType)1);
			if (summonedEntity != null && ((Entity)summonedEntity.Entity).Active)
			{
				flag3 = true;
			}
			if (flag3)
			{
				GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
				EventSystem.Instance.Emit(EEventName.PhantomEquipError);
				return;
			}
		}
		if (RoleController.Instance.CheckCharacterInBattleTagAndShowTips(useIgnoreList: true))
		{
			EventSystem.Instance.Emit(EEventName.PhantomEquipError);
			return;
		}
		PhantomPutOnRequest val = PhantomPutOnRequest.Create();
		val.IncId = incId;
		val.RoleId = roleId;
		val.Pos = pos;
		Net.Instance.Call((ERequestMessageId)25608, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			PhantomPutOnResponse val2 = (PhantomPutOnResponse)msg;
			if ((int)val2.ErrorCode == 0)
			{
				RepeatedField<RolePhantomEquipInfo> equipInfoList = val2.EquipInfoList;
				if (equipInfoList == null)
				{
					Log.Instance.Error((ELogModule)59, (ELogAuthor)28, "角色幻象装备数据异常", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					InventoryController.Instance.ApplyPhantomStackSplitAndMerge((IReadOnlyList<PhantomStackSplitInfo>?)val2.StackSplitInfos, (IReadOnlyList<PhantomStackMergeInfo>?)val2.StackMergeInfos, "Equip");
					foreach (RolePhantomEquipInfo item in equipInfoList)
					{
						PhantomBattleModel.Instance.UpdateRoleEquipmentData(item);
						PhantomBattleModel.Instance.UpdateFetterList(item.RoleId);
					}
					EventSystem.Instance.Emit(EEventName.PhantomEquip);
					EventSystem.Instance.Emit(EEventName.PhantomEquipWithSourceAndTargetPos, sourcePos, pos, fromDrag);
				}
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21144);
				EventSystem.Instance.Emit(EEventName.PhantomEquipError);
			}
		}), 0);
	}

	public void SendPhantomAutoPutRequest(int roleId, IEnumerable<int> uniqueIdList, Action? successCallBack = null)
	{
		if (((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["幻象.Common.技能中"]))
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			return;
		}
		if (PhantomUtil.IsInVisionSkill())
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			return;
		}
		bool flag = false;
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(EntitySystem.Instance.Get(SceneTeamModel.Instance.GetCurrentEntity.Id), (ESummonType)1);
		if (summonedEntity != null && ((Entity)summonedEntity.Entity).Active)
		{
			flag = true;
		}
		if (flag)
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
		}
		else
		{
			if (RoleController.Instance.CheckCharacterInBattleTagAndShowTips(useIgnoreList: true))
			{
				return;
			}
			PhantomAutoPutRequest val = PhantomAutoPutRequest.Create();
			val.RoleId = roleId;
			val.PhantomItemIncrId.AddRange(uniqueIdList);
			Net.Instance.Call((ERequestMessageId)25130, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
				PhantomAutoPutResponse val2 = (PhantomAutoPutResponse)msg;
				if ((int)val2.ErrorCode == 0)
				{
					RepeatedField<RolePhantomEquipInfo> equipInfoList = val2.EquipInfoList;
					if (equipInfoList == null)
					{
						Log.Instance.Error((ELogModule)59, (ELogAuthor)28, "角色幻象装备数据异常!!!!", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						InventoryController.Instance.ApplyPhantomStackSplitAndMerge((IReadOnlyList<PhantomStackSplitInfo>?)val2.StackSplitInfos, (IReadOnlyList<PhantomStackMergeInfo>?)val2.StackMergeInfos, "EquipAll");
						foreach (RolePhantomEquipInfo item in equipInfoList)
						{
							PhantomBattleModel.Instance.UpdateRoleEquipmentData(item);
							PhantomBattleModel.Instance.UpdateFetterList(item.RoleId);
						}
						successCallBack?.Invoke();
						EventSystem.Instance.Emit(EEventName.PhantomEquip);
						EventSystem.Instance.Emit(EEventName.PhantomEquipWithSourceAndTargetPos, 0, 0, p3: false);
					}
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21508);
				}
			}), 0);
		}
	}

	public void ApplyRecommendEquip(int roleId, List<int> uniqueIdList, Action onSuccess)
	{
		if (!PhantomBattleModel.Instance.GetRoleIfEquipVision(roleId))
		{
			SendPhantomAutoPutRequest(roleId, uniqueIdList, onSuccess);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomSupplementTips);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			SendPhantomAutoPutRequest(roleId, uniqueIdList, onSuccess);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnRolePhantomPropUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (RolePhantomPropInfo item in ((RolePhantomPropUpdateNotify)msg).PropInfo)
		{
			PhantomBattleModel.Instance.GetBattleDataById(item.RoleId).Phrase(item);
		}
		EventSystem.Instance.Emit(EEventName.OnRolePropUpdate);
	}

	private void OnPhantomUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomUpdateNotify val = (PhantomUpdateNotify)msg;
		PhantomBattleModel.Instance.SetMaxCost(val.TotalCost);
	}

	private void PhantomUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		PhantomUnlockNotify val = (PhantomUnlockNotify)msg;
		if (val.UnlockQualityItemList.Count > 0)
		{
			PhantomBattleModel.Instance.CacheNewQualityData(val);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				DoShowUnlockQualityView();
			}), (float)CalabashConfig.Instance.DelayTime, (Stat)null, (string)null, true, 1f);
			return;
		}
		foreach (int unlockMonsterItem in val.UnlockMonsterItemList)
		{
			PhantomItem value = PhantomBattleConfig.Instance.GetPhantomItemById(unlockMonsterItem).Value;
			int qualityId = value.QualityId;
			CalabashModel.Instance.AddCalabashUnlockTipsList(unlockMonsterItem, qualityId);
		}
		DoShowNewItemView();
	}

	private void PhantomSkinAddNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		RepeatedField<int> skinIds = ((PhantomSkinAddNotify)msg).SkinIds;
		PhantomBattleModel.Instance.ConcatUnlockSkinList((IEnumerable<int>)skinIds);
		foreach (int item in skinIds)
		{
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.VisionSkin, item);
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.VisionSkin);
			PhantomBattleModel.Instance.CacheNewSkinData(item);
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			DoShowUnlockQualityView();
		}), (float)CalabashConfig.Instance.DelayTime, (Stat)null, (string)null, true, 1f);
	}

	private void OnPhantomEquipInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<RolePhantomEquipInfo> equipInfo = ((PhantomEquipInfoNotify)msg).EquipInfo;
		if (equipInfo == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)28, "没有角色装备过幻象!!!!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (RolePhantomEquipInfo item in equipInfo)
		{
			PhantomBattleModel.Instance.UpdateRoleEquipmentData(item);
		}
		EventSystem.Instance.Emit(EEventName.PhantomEquip);
	}

	private void OnPhantomItemUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomItemUpdateNotify val = (PhantomItemUpdateNotify)msg;
		List<string> list = new List<string>();
		foreach (PhantomItem item in val.UpdateInfo)
		{
			list.Add($"{item.IncrId}:{item.StackCount}");
		}
		foreach (PhantomItem item2 in val.UpdateInfo)
		{
			GetPhantomItemDataByUniqueId(item2.IncrId)?.UpdateData(item2);
			InventoryModel.Instance.UpdatePhantomItemData(item2, "ItemUpdateNotify");
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomItemUpdate);
	}

	[AsyncStateMachine(typeof(_003CRequestPhantomIdentify_003Ed__22))]
	public UniTask RequestPhantomIdentify(int uniqueId, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhantomIdentify_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uniqueId = uniqueId;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhantomIdentify_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PhantomSkinChangeRequest(int uniqueId, int skinId, bool changeDefault)
	{
		if (((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["幻象.Common.技能中"]))
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			EventSystem.Instance.Emit(EEventName.PhantomEquipError);
			return;
		}
		if (PhantomUtil.IsInVisionSkill())
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
			EventSystem.Instance.Emit(EEventName.PhantomEquipError);
			return;
		}
		bool flag = false;
		int id = SceneTeamModel.Instance.GetCurrentEntity.Id;
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(EntitySystem.Instance.Get(id), (ESummonType)1);
		if (summonedEntity != null && ((Entity)summonedEntity.Entity).Active)
		{
			flag = true;
		}
		if (flag)
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionSkilling");
		}
		else
		{
			if (RoleController.Instance.CheckCharacterInBattleTagAndShowTips())
			{
				return;
			}
			PhantomSkinChangeRequest val = PhantomSkinChangeRequest.Create();
			val.IncrId = uniqueId;
			val.SkinId = skinId;
			val.ChangeDefault = changeDefault;
			Net.Instance.Call((ERequestMessageId)22400, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				PhantomSkinChangeResponse val2 = (PhantomSkinChangeResponse)msg;
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26665);
				}
				else
				{
					PhantomBattleData phantomItemDataByUniqueId = GetPhantomItemDataByUniqueId(uniqueId);
					phantomItemDataByUniqueId?.SetSkinId(skinId);
					if (changeDefault)
					{
						PhantomBattleModel instance = PhantomBattleModel.Instance;
						PhantomItem config = phantomItemDataByUniqueId.GetConfig();
						instance.SetDefaultSkin(config.MonsterId, skinId);
					}
					ScrollingTipsController.Instance.ShowTipsById("PhantomSkinUse");
					EventSystem.Instance.Emit(EEventName.OnVisionSkinEquip);
				}
			}), 0);
		}
	}

	public void RequestForTraceMonster(int monsterId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
		}
		else
		{
			if (!AdventureGuideModel.Instance.GetAllDetectMonsters().TryGetValue(monsterId, out MonsterDetectionRecord value))
			{
				return;
			}
			int[] array = AdventureGuideController.Instance.GetValidMonsterEntityIdsOfDetectConf(value.Conf);
			if (array.Length == 0)
			{
				MonsterDetection conf = value.Conf;
				int entityConfigId = conf.EntityConfigId;
				if (entityConfigId == 0)
				{
					GenericPromptController.Instance.ShowPromptByCode("NoMonster");
					return;
				}
				array = new int[1] { entityConfigId };
			}
			AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
			AdventureGuideController.Instance.RequestForDetection((DetectionType)0, array, monsterId);
		}
	}

	[AsyncStateMachine(typeof(_003COpenPhantomBattleFetterView_003Ed__25))]
	public UniTask OpenPhantomBattleFetterView(int selectedGroupId, int roleId, bool showFastFilter = true, List<int>? recommendGroupIds = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003COpenPhantomBattleFetterView_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.selectedGroupId = selectedGroupId;
		obj.roleId = roleId;
		obj.showFastFilter = showFastFilter;
		obj.recommendGroupIds = recommendGroupIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenPhantomBattleFetterView_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActiveBattleView()
	{
		if (PhantomBattleModel.Instance.QualityUnlockTipsList.Count > 0)
		{
			DoShowUnlockQualityView();
		}
		if (CalabashModel.Instance.CalabashUnlockTipsList.Count > 0)
		{
			DoShowNewItemView();
		}
	}

	private void DoShowUnlockQualityView()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.CalabashUnlockItemView) && UiManager.Instance.IsViewShow(EUiViewName.BattleView) && !SundryModel.Instance.IsBlockTips && PhantomBattleModel.Instance.QualityUnlockTipsList.Count > 0)
		{
			VisionUnlockQualityData param = PhantomBattleModel.Instance.QualityUnlockTipsList[0];
			PhantomBattleModel.Instance.QualityUnlockTipsList.RemoveAt(0);
			UiManager.Instance.OpenView(EUiViewName.CalabashUnlockItemView, param);
		}
	}

	private void DoShowNewItemView()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.CalabashUnlockItemView) && UiManager.Instance.IsViewShow(EUiViewName.BattleView) && !SundryModel.Instance.IsBlockTips && CalabashModel.Instance.CalabashUnlockTipsList.Count > 0)
		{
			VisionUnlockQualityData param = CalabashModel.Instance.CalabashUnlockTipsList[0];
			CalabashModel.Instance.CalabashUnlockTipsList.RemoveAt(0);
			UiManager.Instance.OpenView(EUiViewName.CalabashUnlockItemView, param);
		}
	}

	public bool CheckIsEquip(int uniqueId)
	{
		return PhantomBattleModel.Instance.CheckPhantomIsEquip(uniqueId);
	}

	public bool CheckIsEquipByMonsterId(int monsterId, int roleId)
	{
		return PhantomBattleModel.Instance.CheckMonsterIsEquipOnRole(roleId, monsterId);
	}

	public bool CheckIsMain(int id)
	{
		return PhantomBattleModel.Instance.CheckPhantomIsMain(id);
	}

	public bool CheckIsSub(int id)
	{
		return PhantomBattleModel.Instance.CheckPhantomIsSub(id);
	}

	public bool CheckFetterActivate(int fettersId, int roleId)
	{
		return PhantomBattleModel.Instance.CheckFetterActiveState(roleId, fettersId);
	}

	public bool CheckPhantomIsUnlock(int monsterId)
	{
		return PhantomBattleModel.Instance.GetPhantomIsUnlock(monsterId);
	}

	public int? GetEquipRole(int uniqueId)
	{
		return PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(uniqueId);
	}

	public void SetMeshShow(int itemId, Action? callBack, SkeletalObserverHandle observer, bool isChangeLocation = true)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase model = observer.Model;
		PhantomBattleInstance phantomInstance = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(itemId);
		PhantomItem value = phantomInstance.PhantomItem.Value;
		int meshId = value.MeshId;
		UiModelDataComponent uiModelDataComponent = model.CheckGetComponent<UiModelDataComponent>();
		UiModelActorComponent actorComponent;
		UiModelAnimationComponent animationComponent;
		if (uiModelDataComponent != null && uiModelDataComponent.ModelConfigId == meshId)
		{
			if (uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
			{
				callBack?.Invoke();
			}
		}
		else
		{
			if ((UnrealScriptStructProxy)(object)SkeletalObserverConfig.Instance.GetMeshConfig(meshId) == (UnrealScriptStructProxy)null)
			{
				return;
			}
			actorComponent = model.CheckGetComponent<UiModelActorComponent>();
			animationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
			animationComponent.StopAnimation();
			if (isChangeLocation)
			{
				SetMeshTransform(observer);
			}
			UiModelLoadComponent loadComponent = model.CheckGetComponent<UiModelLoadComponent>();
			animationComponent.SetAnimationMode((EAnimationMode)1);
			string standAnim = PhantomBattleModel.Instance.GetStandAnim(itemId);
			ResourceSystem.Instance.LoadAsync<UAnimationAsset>(standAnim, (Action<UAnimationAsset, string>)((UAnimationAsset? result, string _) =>
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				if (result != null)
				{
					UiModelLoadComponent uiModelLoadComponent = loadComponent;
					PhantomItem value2 = phantomInstance.PhantomItem.Value;
					uiModelLoadComponent.LoadModelByModelId(value2.MeshId, waitMeshStreaming: true, () =>
					{
						LoadFinishCallBack(result);
					});
				}
			}), 100, "Ui.PhantomUi");
		}
		void LoadFinishCallBack(UAnimationAsset asset)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			animationComponent.PlayAnimation(asset);
			FTransform meshTransform = PhantomBattleModel.Instance.GetMeshTransform(itemId);
			FHitResult sweepHitResult = new FHitResult();
			actorComponent.SetAllMeshComponentRelativeTransform(meshTransform, bSweep: false, ref sweepHitResult);
			callBack?.Invoke();
		}
	}

	public void SetMeshTransform(SkeletalObserverHandle observer)
	{
		observer.Model.CheckGetComponent<UiModelActorComponent>().SetTransformByTag("MonsterCase");
	}

	public EEquipType GetEquipState(int roleId, int index, int uniqueId)
	{
		return PhantomBattleModel.Instance.GetRolePhantomEquipState(roleId, index, uniqueId);
	}

	public int GetEquipByIndex(int roleId, int index)
	{
		return PhantomBattleModel.Instance.GetRoleIndexPhantomId(roleId, index);
	}

	public List<ItemInfo> GetLevelUpItemList(int uniqueId)
	{
		return new List<ItemInfo>(PhantomBattleModel.Instance.GetPhantomLevelUpItemSortList(uniqueId));
	}

	public int GetLevelUpNeedCost(int exp)
	{
		return PhantomBattleModel.Instance.GetLevelUpNeedCost(exp);
	}

	public int GetMaxLevel(int uniqueId)
	{
		return PhantomBattleModel.Instance.GetPhantomMaxLevel(uniqueId);
	}

	public bool CheckPhantomLevelSatisfied(int itemId, int level)
	{
		return PhantomBattleModel.Instance.CheckIfHasPhantomSatisfiedLevelCondition(itemId, level);
	}

	public bool CheckHasPhantomMaxLevel()
	{
		return PhantomBattleModel.Instance.CheckIfHasPhantomLevelMax();
	}

	[AsyncStateMachine(typeof(_003CGetProgressCurveValue_003Ed__45))]
	public UniTask<double> GetProgressCurveValue(float progress, double startPosition, double targetPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetProgressCurveValue_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<double>.Create();
		obj.progress = progress;
		obj.startPosition = startPosition;
		obj.targetPosition = targetPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetProgressCurveValue_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RecordVisionLevelUpSettingRedDot()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionLevelUpSettingRedDot, value: true);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VisionLevelUpIdentifyRedDot, value: true);
		EventSystem.Instance.Emit(EEventName.RefreshVisionLevelUpSettingRedPoint);
	}

	[AsyncStateMachine(typeof(_003CRequestPhBaPlanUsePlan_003Ed__47))]
	public UniTask<bool> RequestPhBaPlanUsePlan()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhBaPlanUsePlan_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhBaPlanUsePlan_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhBaPlanSaveUsePlan_003Ed__48))]
	public UniTask<bool> RequestPhBaPlanSaveUsePlan(bool isReset, HashSet<int> openIdSet)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhBaPlanSaveUsePlan_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isReset = isReset;
		obj.openIdSet = openIdSet;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhBaPlanSaveUsePlan_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhBaPlanFindPlan_003Ed__49))]
	public UniTask<PhBaPlanFindPlanResponse?> RequestPhBaPlanFindPlan(string code)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhBaPlanFindPlan_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PhBaPlanFindPlanResponse>.Create();
		obj.code = code;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhBaPlanFindPlan_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhBaPlanUpdatePlan_003Ed__50))]
	public UniTask<bool> RequestPhBaPlanUpdatePlan()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhBaPlanUpdatePlan_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhBaPlanUpdatePlan_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhBaPlanSetFiveStarSwitch_003Ed__51))]
	public UniTask<bool> RequestPhBaPlanSetFiveStarSwitch()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhBaPlanSetFiveStarSwitch_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhBaPlanSetFiveStarSwitch_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPhBaPlanSetPlanStatus_003Ed__52))]
	public UniTask<bool> RequestPhBaPlanSetPlanStatus(IEnumerable<int> fetterIdList, bool isOpen)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPhBaPlanSetPlanStatus_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.fetterIdList = fetterIdList;
		obj.isOpen = isOpen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPhBaPlanSetPlanStatus_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static PhantomBattleController GetOrCreateInstance()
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
		_Instance = new PhantomBattleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomBattleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
