using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class MechaSystemController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenLevelUpView_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MechaRootViewModel viewModel;

		private Awaiter<int?> _003C_003Eu__1;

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
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MechaLevelUpView, viewModel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenLevelUpView_003Ed__44>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003COpenRootView_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MechaRootViewModel viewModel;

		public EUiTabViewName? selectTabName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					if (viewModel == null)
					{
						viewModel = new MechaRootViewModel();
						viewModel.Init(0, selectTabName);
					}
					else if (selectTabName.HasValue)
					{
						viewModel.SetCurSelectTabName(selectTabName.Value);
					}
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MechaRootView, viewModel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenRootView_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003COpenTestView_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int modelId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					MechaRootViewModel mechaRootViewModel = new MechaRootViewModel();
					mechaRootViewModel.Init(modelId);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.MechaTestView, mechaRootViewModel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenTestView_003Ed__43>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CRequestCreatePresetAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public MechaSystemController _003C_003E4__this;

		public string name;

		public MechaSuitData suitData;

		public Action<bool> onFinish;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Invalid comparison between Unknown and I4
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSystemController mechaSystemController = _003C_003E4__this;
			ErrorCode result2;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					val = mechaSystemController.RequestCreatePresetAsync(name, suitData.GetModelId(), ConvertSuitParts(suitData)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CRequestCreatePresetAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ErrorCode result = val.GetResult();
				onFinish?.Invoke((int)result == 0);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCreatePresetAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int modelId;

		public string name;

		public IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> parts;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00c8;
				}
				if (!MechaSystemModel.Instance.IsPresetCountReached(modelId))
				{
					MechaCreatePresetRequest val2 = new MechaCreatePresetRequest
					{
						PresetPlan = BuildPresetPlan(0, name, modelId, parts)
					};
					val = Net.Instance.CallAsync((ERequestMessageId)25693, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestCreatePresetAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PresetSaveMaxTips");
				result = (ErrorCode)1900443;
				goto end_IL_0007;
				IL_00c8:
				MechaCreatePresetResponse val3 = (MechaCreatePresetResponse)val.GetResult();
				if (val3 == null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView((ErrorCode)3, 24696);
					result = (ErrorCode)3;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24696);
					result = val3.ErrorCode;
				}
				else
				{
					RefreshPresetPlans(val3.PresetPlans);
					result = val3.ErrorCode;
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
	private struct _003CRequestDiyInfoAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSystemController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSystemController mechaSystemController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MechaDiyInfoRequest val = new MechaDiyInfoRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19088, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestDiyInfoAsync_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MechaDiyInfoResponse val3 = (MechaDiyInfoResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode == 0)
				{
					mechaSystemController.RefreshMechaDiy(val3.MechaDiy);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestEditPresetAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public MechaSystemController _003C_003E4__this;

		public int planId;

		public string name;

		public MechaSuitData suitData;

		public Action<bool> onFinish;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Invalid comparison between Unknown and I4
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSystemController mechaSystemController = _003C_003E4__this;
			ErrorCode result2;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					val = mechaSystemController.RequestEditPresetAsync(planId, name, suitData.GetModelId(), ConvertSuitParts(suitData)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CRequestEditPresetAsync_003Ed__21>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ErrorCode result = val.GetResult();
				onFinish?.Invoke((int)result == 0);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestEditPresetAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int planId;

		public string name;

		public int modelId;

		public IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> parts;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MechaEditPresetRequest val = new MechaEditPresetRequest
					{
						PresetPlan = BuildPresetPlan(planId, name, modelId, parts)
					};
					val2 = Net.Instance.CallAsync((ERequestMessageId)25496, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestEditPresetAsync_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MechaEditPresetResponse val3 = (MechaEditPresetResponse)val2.GetResult();
				if (val3 == null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView((ErrorCode)3, 20559);
					result = (ErrorCode)3;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 20559);
					result = val3.ErrorCode;
				}
				else
				{
					RefreshPresetPlans(val3.PresetPlans);
					result = val3.ErrorCode;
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
	private struct _003CRequestGrowthInfoAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MechaGrowthInfoRequest val = new MechaGrowthInfoRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19955, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGrowthInfoAsync_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val2.GetResult();
				MechaGrowthInfoResponse val3 = (MechaGrowthInfoResponse)(object)((result is MechaGrowthInfoResponse) ? result : null);
				if (val3 != null && (int)val3.ErrorCode == 0)
				{
					RefreshGrowthsAndExpItemGainDaily(val3.Growths, val3.ExpItemGainDaily);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchToRootView_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					MechaRootViewModel mechaRootViewModel = new MechaRootViewModel();
					mechaRootViewModel.Init();
					val = UiManager.Instance.CloseAndOpenViewAsync(EUiViewName.VehicleSwitchView, EUiViewName.MechaRootView, mechaRootViewModel, callJs: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchToRootView_003Ed__42>(ref val, ref this);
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

	private readonly Random RandomNumberGenerator = new Random();

	private static MechaSystemController? _Instance;

	public static MechaSystemController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16763, (Action<IMessage, CallbackStatus>)OnMechaDiyFullChange);
		Net.Instance.Register((ENotifyMessageId)21155, (Action<IMessage, CallbackStatus>)OnMechaOwnedAdd);
		Net.Instance.Register((ENotifyMessageId)23379, (Action<IMessage, CallbackStatus>)OnMechaDiyEquippedChange);
		Net.Instance.Register((ENotifyMessageId)25707, (Action<IMessage, CallbackStatus>)OnMechaSceneUnlock);
		Net.Instance.Register((ENotifyMessageId)18777, (Action<IMessage, CallbackStatus>)OnMechaExpGain);
		Net.Instance.Register((ENotifyMessageId)16127, (Action<IMessage, CallbackStatus>)OnMechaStuntUnlock);
		Net.Instance.Register((ENotifyMessageId)25793, (Action<IMessage, CallbackStatus>)OnMechaGrowthFullChange);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16763);
		Net.Instance.UnRegister((ENotifyMessageId)21155);
		Net.Instance.UnRegister((ENotifyMessageId)23379);
		Net.Instance.UnRegister((ENotifyMessageId)25707);
		Net.Instance.UnRegister((ENotifyMessageId)18777);
		Net.Instance.UnRegister((ENotifyMessageId)16127);
		Net.Instance.UnRegister((ENotifyMessageId)25793);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.OnServerStorageInfoInited, (Action)OnServerStorageInfoInited);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.OnServerStorageInfoInited, (Action)OnServerStorageInfoInited);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.MechaRootView, CanOpenView, "MechaSystemController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.MechaRootView, CanOpenView);
	}

	public bool CanOpenView(EUiViewName viewName, object? arg = null)
	{
		return FunctionModel.Instance.IsOpen(EFunctionType.MechaDevelop);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RequestGrowthInfoAsync());
		UniTaskExtensions.Forget(RequestDiyInfoAsync());
	}

	private static void OnServerStorageInfoInited()
	{
		MechaSystemModel.Instance.OnStuntStorageInitialized();
	}

	[AsyncStateMachine(typeof(_003CRequestGrowthInfoAsync_003Ed__10))]
	public UniTask RequestGrowthInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGrowthInfoAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGrowthInfoAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestLevelUp(int modelId, int targetLevel)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		int fromLevel = MechaSystemModel.Instance.GetMechaLevel(modelId);
		MechaLevelUpRequest val = new MechaLevelUpRequest
		{
			ModelId = modelId,
			TargetLevel = targetLevel
		};
		Net.Instance.Call((ERequestMessageId)24906, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			MechaLevelUpResponse val2 = (MechaLevelUpResponse)(object)((msg is MechaLevelUpResponse) ? msg : null);
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				MechaSystemModel.Instance.RefreshMechaLevelUp(modelId, val2.Level, (IEnumerable<ArrayIntInt>?)val2.Prop);
				List<RewardItemData> list = new List<RewardItemData>();
				foreach (KeyValuePair<int, int> item in val2.ItemMap)
				{
					list.Add(new RewardItemData(item.Key, item.Value));
				}
				EventSystem.Instance.Emit(EEventName.MechaLevelUpReceiveItem, list);
				EventSystem.Instance.Emit(EEventName.MechaLevelUp, modelId, fromLevel, val2.Level);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
			}
		}), 0);
	}

	public void RequestSkillUp(int modelId, int skillId, Action<bool>? onFinish = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		MechaSkillUpRequest val = new MechaSkillUpRequest
		{
			ModelId = modelId,
			SkillId = skillId
		};
		Net.Instance.Call((ERequestMessageId)28594, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Invalid comparison between Unknown and I4
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			MechaSkillUpResponse val2 = (MechaSkillUpResponse)(object)((msg is MechaSkillUpResponse) ? msg : null);
			if (val2 == null)
			{
				onFinish?.Invoke(obj: false);
			}
			else
			{
				bool flag = (int)val2.ErrorCode == 0;
				if (flag)
				{
					MechaSystemModel.Instance.RefreshMechaSkillUp(modelId, val2.SkillId, val2.Level);
					EventSystem.Instance.Emit(EEventName.MechaSkillLevelUp, val2.SkillId);
					EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)26505);
				}
				onFinish?.Invoke(flag);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestDiyInfoAsync_003Ed__13))]
	public UniTask RequestDiyInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestDiyInfoAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestDiyInfoAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestUseModel(int modelId, Action<bool>? onFinish = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		MechaUseModelRequest val = new MechaUseModelRequest();
		val.ModelId = modelId;
		Net.Instance.Call((ERequestMessageId)22049, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			MechaUseModelResponse val2 = (MechaUseModelResponse)msg;
			onFinish?.Invoke(val2 != null && (int)val2.ErrorCode == 0);
		}), 0);
	}

	public void RequestChangePart(int modelId, int partTypeId, int partId, Action<bool>? onFinish = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		MechaChangePartRequest val = new MechaChangePartRequest();
		val.ModelId = modelId;
		val.PartTypeId = partTypeId;
		val.PartId = partId;
		Net.Instance.Call((ERequestMessageId)22027, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			MechaChangePartResponse val2 = (MechaChangePartResponse)msg;
			onFinish?.Invoke(val2 != null && (int)val2.ErrorCode == 0);
		}), 0);
	}

	public void RequestPaintPart(int modelId, int partId, IReadOnlyList<int>? zoneColors, int chromaId, Action<bool>? onFinish = null)
	{
		RequestPaintParts(modelId, new List<(int, IReadOnlyList<int>, int)> { (partId, zoneColors, chromaId) }, onFinish);
	}

	public void RequestPaintParts(int modelId, IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> paints, Action<bool>? onFinish = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		MechaPaintPartRequest val = new MechaPaintPartRequest();
		val.ModelId = modelId;
		foreach (var paint in paints)
		{
			val.Paints.Add(BuildPartPaint(paint.PartId, paint.ZoneColors, paint.ChromaId));
		}
		Net.Instance.Call((ERequestMessageId)22944, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			MechaPaintPartResponse val2 = (MechaPaintPartResponse)msg;
			onFinish?.Invoke(val2 != null && (int)val2.ErrorCode == 0);
		}), 0);
	}

	public void RequestPaintZoneMulti(int modelId, int zoneId, IEnumerable<(int PartId, int ColorId)> paints, Action<bool>? onFinish = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		MechaPaintZoneMultiRequest val = new MechaPaintZoneMultiRequest();
		val.ModelId = modelId;
		val.ZoneId = zoneId;
		foreach (var paint in paints)
		{
			MechaZonePaintPb val2 = new MechaZonePaintPb();
			val2.PartId = paint.PartId;
			val2.ColorId = paint.ColorId;
			val.Paints.Add(val2);
		}
		Net.Instance.Call((ERequestMessageId)20582, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			MechaPaintZoneMultiResponse val3 = (MechaPaintZoneMultiResponse)msg;
			onFinish?.Invoke(val3 != null && (int)val3.ErrorCode == 0);
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestCreatePresetAsync_003Ed__19))]
	public UniTask<ErrorCode> RequestCreatePresetAsync(string name, MechaSuitData suitData, Action<bool>? onFinish = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCreatePresetAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj.suitData = suitData;
		obj.onFinish = onFinish;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCreatePresetAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestCreatePresetAsync_003Ed__20))]
	private UniTask<ErrorCode> RequestCreatePresetAsync(string name, int modelId, IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> parts)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCreatePresetAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.name = name;
		obj.modelId = modelId;
		obj.parts = parts;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCreatePresetAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEditPresetAsync_003Ed__21))]
	public UniTask<ErrorCode> RequestEditPresetAsync(int planId, string name, MechaSuitData suitData, Action<bool>? onFinish = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEditPresetAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj._003C_003E4__this = this;
		obj.planId = planId;
		obj.name = name;
		obj.suitData = suitData;
		obj.onFinish = onFinish;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEditPresetAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEditPresetAsync_003Ed__22))]
	private UniTask<ErrorCode> RequestEditPresetAsync(int planId, string name, int modelId, IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> parts)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEditPresetAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.planId = planId;
		obj.name = name;
		obj.modelId = modelId;
		obj.parts = parts;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEditPresetAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestDeletePreset(int planId, Action<bool>? onFinish = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		MechaDeletePresetRequest val = new MechaDeletePresetRequest();
		val.Id = planId;
		Net.Instance.Call((ERequestMessageId)28613, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Invalid comparison between Unknown and I4
			MechaDeletePresetResponse val2 = (MechaDeletePresetResponse)msg;
			if (val2 == null)
			{
				onFinish?.Invoke(obj: false);
			}
			else
			{
				if ((int)val2.ErrorCode == 0)
				{
					RefreshPresetPlans(val2.PresetPlans);
				}
				onFinish?.Invoke((int)val2.ErrorCode == 0);
			}
		}), 0);
	}

	public void RequestApplyPreset(int officialPresetId, int playerPresetId, Action<bool, IReadOnlyList<int>?>? onFinish = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		MechaApplyPresetRequest val = new MechaApplyPresetRequest
		{
			OfficialPresetId = officialPresetId,
			PlayerPresetId = playerPresetId
		};
		Net.Instance.Call((ERequestMessageId)18420, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			MechaApplyPresetResponse val2 = (MechaApplyPresetResponse)msg;
			if (val2 == null)
			{
				onFinish?.Invoke(arg1: false, null);
			}
			else
			{
				onFinish?.Invoke((int)val2.ErrorCode == 0, NoLinq.ToList<int>((IEnumerable<int>)val2.MissingIds));
			}
		}), 0);
	}

	public void RequestEquipFreeStunt(int modelId, int slotIndex, int stuntId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		MechaEquipFreeStuntRequest val = new MechaEquipFreeStuntRequest
		{
			ModelId = modelId,
			SlotIndex = slotIndex,
			StuntId = stuntId
		};
		Net.Instance.Call((ERequestMessageId)20078, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			MechaEquipFreeStuntResponse val2 = (MechaEquipFreeStuntResponse)(object)((msg is MechaEquipFreeStuntResponse) ? msg : null);
			if (val2 != null && MechaSystemModel.Instance.RefreshFreeStuntWheelSlots(modelId, (IReadOnlyList<int>)val2.FreeStuntSlots))
			{
				EventSystem.Instance.Emit(EEventName.MechaFreeStuntWheelSlotsChanged, modelId);
			}
		}), 0);
	}

	public void RequestReplaceDynamicStunt(int modelId, int typeId, int stuntId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		MechaReplaceDynamicStuntRequest val = new MechaReplaceDynamicStuntRequest
		{
			ModelId = modelId,
			TypeId = typeId,
			StuntId = stuntId
		};
		Net.Instance.Call((ERequestMessageId)20172, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			MechaReplaceDynamicStuntResponse val2 = (MechaReplaceDynamicStuntResponse)(object)((msg is MechaReplaceDynamicStuntResponse) ? msg : null);
			if (val2 != null && MechaSystemModel.Instance.RefreshDynamicStuntMap(modelId, (IReadOnlyList<int>)val2.DynamicStunts))
			{
				EventSystem.Instance.Emit(EEventName.MechaDynamicStuntMapChanged, modelId, typeId);
			}
		}), 0);
	}

	private static MechaPartPaintPb BuildPartPaint(int partId, IReadOnlyList<int>? zoneColors, int chromaId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		MechaPartPaintPb val = new MechaPartPaintPb
		{
			PartId = partId
		};
		if (chromaId != 0)
		{
			val.Chroma = new MechaChromaPaintPb
			{
				ChromaId = chromaId
			};
			return val;
		}
		MechaDyePaintPb val2 = new MechaDyePaintPb();
		if (zoneColors != null)
		{
			val2.ZoneColors.AddRange((IEnumerable<int>)zoneColors);
		}
		val.Dye = val2;
		return val;
	}

	private static MechaPresetPlanPb BuildPresetPlan(int planId, string name, int modelId, IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> parts)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		MechaPresetPlanPb val = new MechaPresetPlanPb
		{
			Id = planId,
			Name = name,
			ModelId = modelId
		};
		foreach (var part in parts)
		{
			val.Parts.Add(BuildPartPaint(part.PartId, part.ZoneColors, part.ChromaId));
		}
		return val;
	}

	private static List<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)> ConvertSuitParts(MechaSuitData suitData)
	{
		List<(int, IReadOnlyList<int>, int)> list = new List<(int, IReadOnlyList<int>, int)>(5);
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			MechaPartPaintData mechaPartPaintData = ((partId != 0) ? suitData.GetPartPaint(partId) : null);
			list.Add((partId, mechaPartPaintData?.GetZoneColors(), mechaPartPaintData?.GetChromaId() ?? 0));
		}
		return list;
	}

	private void OnMechaDiyFullChange(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaDiyFullChangeNotify val = (MechaDiyFullChangeNotify)msg;
		if (val != null)
		{
			RefreshMechaDiy(val.MechaDiy);
		}
	}

	private void OnMechaOwnedAdd(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaOwnedAddNotify val = (MechaOwnedAddNotify)msg;
		if (val != null)
		{
			MechaSystemModel.Instance.AddDiyOwned((IEnumerable<int>?)val.ModelAdded, (IEnumerable<int>?)val.PartAdded, (IEnumerable<int>?)val.DyeColorAdded, (IEnumerable<int>?)val.ChromaAdded);
		}
	}

	private void OnMechaDiyEquippedChange(IMessage? msg, CallbackStatus? status)
	{
		MechaDiyEquippedChangeNotify val = (MechaDiyEquippedChangeNotify)(object)((msg is MechaDiyEquippedChangeNotify) ? msg : null);
		if (val == null)
		{
			return;
		}
		MechaSystemModel.Instance.RefreshModelEquipped(val.ModelEquipped);
		if (val != null)
		{
			MechaSuitPb suit = val.Suit;
			if (suit != null)
			{
				MechaSystemModel.Instance.RefreshMechaSuit(suit.ModelId, NoLinq.ToArray<int>((IEnumerable<int>)suit.Parts), NoLinq.Select<MechaPartPaintPb, (int, IReadOnlyList<int>, int)>((IEnumerable<MechaPartPaintPb>)suit.PartPaints, (Func<MechaPartPaintPb, (int, IReadOnlyList<int>, int)>)ConvertPartPaint));
			}
		}
		EventSystem.Instance.Emit(EEventName.MechaDiyEquippedChange);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private void OnMechaSceneUnlock(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MechaSceneUnlockNotify val = (MechaSceneUnlockNotify)msg;
		if (val != null)
		{
			MechaSystemModel.Instance.AddDiySceneUnlocked((IEnumerable<int>?)val.SceneAdded);
		}
	}

	private static void OnMechaExpGain(IMessage? msg, CallbackStatus? status)
	{
		MechaExpGainNotify val = (MechaExpGainNotify)(object)((msg is MechaExpGainNotify) ? msg : null);
		if (val != null)
		{
			MechaSystemModel.Instance.ExpItemGainedDaily = val.ExpItemGainDaily;
		}
	}

	private static void OnMechaStuntUnlock(IMessage? msg, CallbackStatus? status)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		MechaStuntUnlockNotify val = (MechaStuntUnlockNotify)(object)((msg is MechaStuntUnlockNotify) ? msg : null);
		if (val == null)
		{
			return;
		}
		UnlockOneofCase unlockCase = val.UnlockCase;
		if ((int)unlockCase == 0)
		{
			return;
		}
		EMechaStuntType p;
		RepeatedField<int> stuntIds;
		if ((int)unlockCase != 1)
		{
			if ((int)unlockCase != 5)
			{
				return;
			}
			p = EMechaStuntType.FreeStunt;
			stuntIds = val.FreeStunt.StuntIds;
			MechaSystemModel.Instance.AddUnlockedFreeStunts((IReadOnlyList<int>)stuntIds);
		}
		else
		{
			p = EMechaStuntType.DynamicStunt;
			stuntIds = val.DynamicStunt.StuntIds;
			MechaSystemModel.Instance.AddUnlockedDynamicStunts((IReadOnlyList<int>)stuntIds);
		}
		MechaSystemModel.Instance.MarkStuntsRedDot((IReadOnlyList<int>)stuntIds);
		if (stuntIds.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.MechaStuntUnlockChanged, p, (IReadOnlyList<int>)stuntIds);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	private static void OnMechaGrowthFullChange(IMessage? msg, CallbackStatus? status)
	{
		MechaGrowthFullChangeNotify val = (MechaGrowthFullChangeNotify)(object)((msg is MechaGrowthFullChangeNotify) ? msg : null);
		if (val != null)
		{
			RefreshGrowthsAndExpItemGainDaily(val.Growths, val.ExpItemGainDaily);
		}
	}

	private static void RefreshGrowthsAndExpItemGainDaily(RepeatedField<MechaGrowthPb> growths, int expItemGainDaily)
	{
		MechaSystemModel instance = MechaSystemModel.Instance;
		foreach (MechaGrowthPb growth in growths)
		{
			instance.RefreshMechaGrowth(growth.ModelId, growth.Level, (IDictionary<int, int>?)growth.SkillLevels, NoLinq.Select<MechaLevelPropPb, (int, IEnumerable<ArrayIntInt>)>((IEnumerable<MechaLevelPropPb>)growth.LevelsProp, (Func<MechaLevelPropPb, (int, IEnumerable<ArrayIntInt>)>)((MechaLevelPropPb levelProp) => (Level: levelProp.Level, (IEnumerable<ArrayIntInt>)levelProp.Prop))), (IEnumerable<ArrayIntInt>?)growth.AddProp, (IReadOnlyList<int>)growth.FreeStuntSlots, (IReadOnlyList<int>)growth.DynamicStunts, (IReadOnlyList<int>)growth.UnlockedFreeStunts, (IReadOnlyList<int>)growth.UnlockedDynamicStunts);
		}
		instance.ExpItemGainedDaily = expItemGainDaily;
		EventSystem.Instance.Emit(EEventName.MechaGrowthInfoChanged);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private void RefreshMechaDiy(MechaDiyPb? diy)
	{
		if (diy == null)
		{
			return;
		}
		MechaSystemModel instance = MechaSystemModel.Instance;
		int modelEquipped = diy.ModelEquipped;
		MechaOwnedPb owned = diy.Owned;
		RepeatedField<int> modelOwned = ((owned != null) ? owned.ModelOwned : null);
		MechaOwnedPb owned2 = diy.Owned;
		RepeatedField<int> partOwned = ((owned2 != null) ? owned2.PartOwned : null);
		MechaOwnedPb owned3 = diy.Owned;
		RepeatedField<int> dyeColorOwned = ((owned3 != null) ? owned3.DyeColorOwned : null);
		MechaOwnedPb owned4 = diy.Owned;
		instance.RefreshDiyOwned(modelEquipped, (IEnumerable<int>?)modelOwned, (IEnumerable<int>?)partOwned, (IEnumerable<int>?)dyeColorOwned, (IEnumerable<int>?)((owned4 != null) ? owned4.ChromaOwned : null));
		MechaSystemModel.Instance.RefreshDiySceneUnlocked((IEnumerable<int>?)diy.SceneUnlocked);
		foreach (MechaSuitPb suit in diy.Suits)
		{
			MechaSystemModel.Instance.RefreshMechaSuit(suit.ModelId, NoLinq.ToList<int>((IEnumerable<int>)suit.Parts), NoLinq.Select<MechaPartPaintPb, (int, IReadOnlyList<int>, int)>((IEnumerable<MechaPartPaintPb>)suit.PartPaints, (Func<MechaPartPaintPb, (int, IReadOnlyList<int>, int)>)ConvertPartPaint));
		}
		RefreshPresetPlans(diy.PresetPlans);
		EventSystem.Instance.Emit(EEventName.MechaDiyRedDotChanged);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	private static void RefreshPresetPlans(RepeatedField<MechaPresetPlanPb> plans)
	{
		MechaSystemModel.Instance.GetDiyData().ClearPresetPlans();
		foreach (MechaPresetPlanPb plan in plans)
		{
			MechaSystemModel.Instance.RefreshPresetPlan(plan.Id, plan.Name, plan.ModelId, NoLinq.SelectToList<MechaPartPaintPb, (int, IReadOnlyList<int>, int)>((IEnumerable<MechaPartPaintPb>)plan.Parts, (Func<MechaPartPaintPb, (int, IReadOnlyList<int>, int)>)ConvertPartPaint));
		}
	}

	private static (int, IReadOnlyList<int>?, int) ConvertPartPaint(MechaPartPaintPb paint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if ((int)paint.PaintCase == 5)
		{
			return (paint.PartId, null, paint.Chroma.ChromaId);
		}
		if ((int)paint.PaintCase == 4 && paint.Dye.ZoneColors.Count > 0)
		{
			return (paint.PartId, NoLinq.ToList<int>((IEnumerable<int>)paint.Dye.ZoneColors), 0);
		}
		return (paint.PartId, null, 0);
	}

	[AsyncStateMachine(typeof(_003COpenRootView_003Ed__41))]
	public UniTask<bool> OpenRootView(MechaRootViewModel? viewModel = null, EUiTabViewName? selectTabName = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRootView_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewModel = viewModel;
		obj.selectTabName = selectTabName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRootView_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchToRootView_003Ed__42))]
	public UniTask<bool> SwitchToRootView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchToRootView_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchToRootView_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenTestView_003Ed__43))]
	public UniTask<bool> OpenTestView(int modelId = 90700009)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTestView_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.modelId = modelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTestView_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenLevelUpView_003Ed__44))]
	public UniTask<bool> OpenLevelUpView(MechaRootViewModel viewModel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLevelUpView_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewModel = viewModel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLevelUpView_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenPresetView(EMechaDiyPresetViewMode mode, MechaSuitData suitData)
	{
		UiManager.Instance.OpenView(EUiViewName.MechaDiyPresetRootView, new MechaDiyPresetRootData(mode, suitData));
	}

	public void PlayOnEnterVoice(int modelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (mechaModelConfig.HasValue)
		{
			MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
			if (valueOrDefault.OnEnterVoicePoolLength != 0)
			{
				int num = RandomNumberGenerator.Next(valueOrDefault.OnEnterVoicePoolLength);
				AudioSystem.Instance.PostEvent(valueOrDefault.OnEnterVoicePool(num));
			}
		}
	}

	public void PlayOnDiySuccessVoice(int modelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (mechaModelConfig.HasValue)
		{
			MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
			if (valueOrDefault.OnDiySuccessVoicePoolLength != 0)
			{
				int num = RandomNumberGenerator.Next(valueOrDefault.OnDiySuccessVoicePoolLength);
				AudioSystem.Instance.PostEvent(valueOrDefault.OnDiySuccessVoicePool(num));
			}
		}
	}

	public static MechaSystemController GetOrCreateInstance()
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
		_Instance = new MechaSystemController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaSystemController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
