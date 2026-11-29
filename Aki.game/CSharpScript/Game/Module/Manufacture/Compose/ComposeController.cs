using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendBatchMaterialReplaceRequest_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int targetId;

		public Dictionary<int, int> consumeItems;

		public Action successCallback;

		private int _003CexchangeCount_003E5__2;

		private int _003CtargetNum_003E5__3;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Expected Obj, but got Unknown
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Expected Obj, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				int key;
				int value;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					_003CexchangeCount_003E5__2 = ComposeModel.Instance.GetExchangeCountByTargetId(targetId);
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					_003CtargetNum_003E5__3 = 0;
					Dictionary<int, int>.Enumerator enumerator = consumeItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.Deconstruct(out key, out value);
							int key2 = key;
							int num2 = (dictionary[key2] = value);
							_003CtargetNum_003E5__3 += num2 / _003CexchangeCount_003E5__2;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					BatchReplaceItem val = BatchReplaceItem.Create();
					val.TargetReplaceItemId = targetId;
					val.TargetNum = _003CtargetNum_003E5__3;
					val.ConsumeItems.Clear();
					enumerator = dictionary.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.Deconstruct(out value, out key);
							int num4 = value;
							int num5 = key;
							val.ConsumeItems[num4] = num5;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					BatchMaterialReplaceRequest val2 = BatchMaterialReplaceRequest.Create();
					val2.ReplaceItems.Add(val);
					val3 = Net.Instance.CallAsync((ERequestMessageId)20436, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendBatchMaterialReplaceRequest_003Ed__33>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BatchMaterialReplaceResponse val4 = (BatchMaterialReplaceResponse)val3.GetResult();
				if ((int)val4.Code == 0)
				{
					int num6 = 0;
					Dictionary<int, int>.Enumerator enumerator = consumeItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.Deconstruct(out key, out value);
							int num7 = value;
							num6 += num7 / _003CexchangeCount_003E5__2;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<RewardItemData> list = new List<RewardItemData>();
					RewardItemData item = new RewardItemData(targetId, num6);
					list.Add(item);
					if (successCallback != null)
					{
						successCallback();
					}
					else
					{
						ItemRewardController.Instance.OpenCompositeRewardView(2004, isSuccess: true, list);
					}
					SingleItemInfo item2 = new SingleItemInfo
					{
						ItemId = targetId,
						ItemNum = num6
					};
					ComposeModel.Instance.UpdateComposeItemList(new List<SingleItemInfo>(1) { item2 });
					EventSystem.Instance.Emit(EEventName.ComposeSuccess);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("targetId", targetId);
					buffer[1] = ("targetNum", _003CtargetNum_003E5__3);
					buffer[2] = ("code", val4.Code);
					buffer[3] = ("consumeItems", FormatConsumeMap(consumeItems));
					instance.Warn((ELogModule)179, (ELogAuthor)91, "批量置换被服务端拒绝", (ReadOnlySpan<(string, object)>)buffer);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.Code, 25369);
					EventSystem.Instance.Emit(EEventName.ComposeFail);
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
	private struct _003CSendExchangeItemRequest_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int targetId;

		public int consumeItemId;

		public int consumeCount;

		public Action successCallback;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MaterialReplaceRequest val = MaterialReplaceRequest.Create();
					val.TargetReplaceItemId = targetId;
					val.ConsumeItemId = consumeItemId;
					val.ConsumeItemNum = consumeCount;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25946, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendExchangeItemRequest_003Ed__32>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MaterialReplaceResponse val3 = (MaterialReplaceResponse)val2.GetResult();
				if ((int)val3.Code == 0)
				{
					int exchangeCountByTargetId = ComposeModel.Instance.GetExchangeCountByTargetId(targetId);
					List<IRewardProgress> progressQueue = null;
					List<RewardItemData> list = new List<RewardItemData>();
					int configId = targetId;
					int count = consumeCount / exchangeCountByTargetId;
					RewardItemData item = new RewardItemData(configId, count);
					list.Add(item);
					if (successCallback != null)
					{
						successCallback();
					}
					else
					{
						ItemRewardController.Instance.OpenCompositeRewardView(2004, isSuccess: true, list, progressQueue);
					}
					SingleItemInfo item2 = new SingleItemInfo
					{
						ItemId = targetId,
						ItemNum = consumeCount / exchangeCountByTargetId
					};
					ComposeModel.Instance.UpdateComposeItemList(new List<SingleItemInfo>(1) { item2 });
					EventSystem.Instance.Emit(EEventName.ComposeSuccess);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("targetId", targetId);
					buffer[1] = ("consumeItemId", consumeItemId);
					buffer[2] = ("consumeCount", consumeCount);
					buffer[3] = ("code", val3.Code);
					instance.Warn((ELogModule)179, (ELogAuthor)91, "置换被服务端拒绝", (ReadOnlySpan<(string, object)>)buffer);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 15578);
					EventSystem.Instance.Emit(EEventName.ComposeFail);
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
	private struct _003CSendExchangeRequest_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int consumeItemId;

		public int consumeCount;

		public int targetId;

		public ComposeController _003C_003E4__this;

		public Action successCallback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeController composeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
				}
				int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(consumeItemId);
				if (itemCountByConfigId >= consumeCount)
				{
					UniTask val2 = composeController.SendExchangeItemRequest(targetId, consumeItemId, consumeCount, successCallback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendExchangeRequest_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_0162;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("targetId", targetId);
				buffer[1] = ("consumeItemId", consumeItemId);
				buffer[2] = ("need", consumeCount);
				buffer[3] = ("have", itemCountByConfigId);
				instance.Warn((ELogModule)179, (ELogAuthor)91, "置换材料不足,本地拦截未发请求", (ReadOnlySpan<(string, object)>)buffer);
				composeController.PlayCompositeFailDisplay(composeController.PlayCompositeLoopDisplay);
				goto end_IL_000e;
				IL_0162:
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
	private struct _003CSendManufacture_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int configId;

		public int count;

		public ComposeController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeController composeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0217;
				}
				if (ComposeModel.Instance.CheckComposeMaterialEnough(configId))
				{
					if (ComposeModel.Instance.CurrentComposeListType == EComposeListType.ReagentProduction)
					{
						ComposeModel.Instance.CleanAddExp();
					}
					UniTask val2;
					if (ComposeModel.Instance.IsInPurificationList())
					{
						SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(configId).Value;
						int itemId = value.ItemId;
						List<SingleItemInfo> composeMaterialList = NoLinq.ToList<SingleItemInfo>((IEnumerable<SingleItemInfo>)ComposeModel.Instance.GetCurrentComposeMaterialList());
						ComposeModel.Instance.SetCurrentComposeMaterialList(null);
						val2 = composeController.SendSynthesisItemRequestNew(itemId, count, composeMaterialList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendManufacture_003Ed__58>(ref val, ref this);
							return;
						}
						goto IL_01a1;
					}
					val2 = composeController.SendSynthesisItemRequest(configId, composeController.GetCurrentRoleId(), count);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendManufacture_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_0217;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("configId", configId);
				buffer[1] = ("count", count);
				buffer[2] = ("listType", ComposeModel.Instance.CurrentComposeListType);
				instance.Warn((ELogModule)179, (ELogAuthor)91, "合成材料不足,本地拦截未发请求", (ReadOnlySpan<(string, object)>)buffer);
				composeController.PlayCompositeFailDisplay(composeController.PlayCompositeLoopDisplay);
				goto end_IL_000e;
				IL_01a1:
				val.GetResult();
				goto end_IL_000e;
				IL_0217:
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
	private struct _003CSendSynthesisInfoRequestAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeController composeController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SynthesisInfoRequest val = SynthesisInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)21698, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendSynthesisInfoRequestAsync_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SynthesisInfoResponse val3 = (SynthesisInfoResponse)val2.GetResult();
				if ((int)val3.Code == 0)
				{
					composeController.HandleSynthesisInfoRequestCore(val3);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 27603, null, showToScreen: true, isShowErrorCode: false);
					if (UiManager.Instance.IsViewShow(EUiViewName.ComposeCarryOnView))
					{
						UiManager.Instance.CloseView(EUiViewName.ComposeCarryOnView);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendSynthesisItemRequest_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public int roleId;

		public int composeCount;

		public ComposeController _003C_003E4__this;

		private SynthesisItemRequest _003CgetSynthesisItemRequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected Obj, but got Unknown
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeController composeController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					_003CgetSynthesisItemRequest_003E5__2 = SynthesisItemRequest.Create();
					_003CgetSynthesisItemRequest_003E5__2.Id = id;
					_003CgetSynthesisItemRequest_003E5__2.RoleId = roleId;
					_003CgetSynthesisItemRequest_003E5__2.Count = composeCount;
					_003CgetSynthesisItemRequest_003E5__2.InteractEntityId = ComposeModel.Instance.CurrentInteractCreatureDataLongId.GetValueOrDefault();
					val = Net.Instance.CallAsync((ERequestMessageId)19177, (IMessage)(object)_003CgetSynthesisItemRequest_003E5__2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendSynthesisItemRequest_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SynthesisItemResponse val2 = (SynthesisItemResponse)val.GetResult();
				if ((int)val2.Code == 0)
				{
					IBaseItemData baseItemData = null;
					if (baseItemData == null)
					{
						IStructureData structureDataById = ComposeModel.Instance.GetStructureDataById(val2.Id);
						if (structureDataById != null)
						{
							structureDataById.LastRoleId = val2.RoleId;
						}
						baseItemData = structureDataById;
					}
					if (baseItemData == null)
					{
						IReagentProductionData reagentProductionDataById = ComposeModel.Instance.GetReagentProductionDataById(val2.Id);
						if (reagentProductionDataById != null)
						{
							reagentProductionDataById.LastRoleId = val2.RoleId;
						}
						baseItemData = reagentProductionDataById;
					}
					if (baseItemData == null)
					{
						IPurificationData purificationDataById = ComposeModel.Instance.GetPurificationDataById(val2.Id);
						if (purificationDataById != null)
						{
							purificationDataById.LastRoleId = val2.RoleId;
						}
						baseItemData = purificationDataById;
					}
					if (baseItemData == null)
					{
						ICollectData collectDataById = ComposeModel.Instance.GetCollectDataById(val2.Id);
						if (collectDataById != null)
						{
							collectDataById.LastRoleId = val2.RoleId;
						}
						baseItemData = collectDataById;
					}
					RepeatedField<SingleItemInfo> itemInfos = val2.ItemInfos;
					if (val2.ExtraItemInfos.Count != 0)
					{
						itemInfos.AddRange((IEnumerable<SingleItemInfo>)val2.ExtraItemInfos);
					}
					composeController.ProcessComposeResponseSuccess((IList<SingleItemInfo>)itemInfos);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer = default;
					buffer[0] = ("id", id);
					buffer[1] = ("roleId", roleId);
					buffer[2] = ("count", composeCount);
					buffer[3] = ("interactEntityId", _003CgetSynthesisItemRequest_003E5__2.InteractEntityId);
					buffer[4] = ("code", val2.Code);
					instance.Warn((ELogModule)179, (ELogAuthor)91, "合成道具被服务端拒绝", (ReadOnlySpan<(string, object)>)buffer);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 15578);
					EventSystem.Instance.Emit(EEventName.ComposeFail);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgetSynthesisItemRequest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgetSynthesisItemRequest_003E5__2 = null;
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
	private struct _003CSendSynthesisItemRequestBatchNew_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<IComposePopupGridItemData> composeGridData;

		public Action successCallback;

		public ComposeController _003C_003E4__this;

		private BatchSynthesisItemRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Expected Obj, but got Unknown
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Expected Obj, but got Unknown
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			ComposeController composeController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d8;
				}
				_003Crequest_003E5__2 = BatchSynthesisItemRequest.Create();
				List<IComposePopupGridItemData>.Enumerator enumerator = composeGridData.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						IComposePopupGridItemData current = enumerator.Current;
						int valueOrDefault = current.UsedCount.GetValueOrDefault();
						int num2 = current.Item.Count - current.Item.SelectedCount + valueOrDefault;
						if (num2 <= 0)
						{
							continue;
						}
						List<SingleItemInfo> list = new List<SingleItemInfo>();
						List<ISelectedData>.Enumerator enumerator2 = current.ComposeList.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								ISelectedData current2 = enumerator2.Current;
								list.Add(new SingleItemInfo
								{
									ItemId = current2.ItemId,
									ItemNum = current2.Count
								});
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						BatchItem val2 = BatchItem.Create();
						val2.Id = current.Item.ItemId;
						val2.Count = num2;
						val2.CostItems.Clear();
						val2.CostItems.AddRange((IEnumerable<SingleItemInfo>)list);
						_003Crequest_003E5__2.BatchItems.Add(val2);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (_003Crequest_003E5__2.BatchItems.Count > 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)26306, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendSynthesisItemRequestBatchNew_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01d8;
				}
				successCallback?.Invoke();
				goto end_IL_000e;
				IL_01d8:
				BatchSynthesisItemResponse val3 = (BatchSynthesisItemResponse)val.GetResult();
				if ((int)val3.Code == 0)
				{
					List<SingleItemInfo> list2 = new List<SingleItemInfo>();
					IEnumerator<int> enumerator3 = val3.Items.Keys.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							int current3 = enumerator3.Current;
							list2.Add(new SingleItemInfo
							{
								ItemId = current3,
								ItemNum = val3.Items[current3]
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator3?.Dispose();
						}
					}
					composeController.ProcessComposeResponseSuccess(list2, successCallback);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("code", val3.Code);
					buffer[1] = ("batchItems", FormatBatchItems((IEnumerable<BatchItem>)_003Crequest_003E5__2.BatchItems));
					instance.Warn((ELogModule)179, (ELogAuthor)91, "批量合成被服务端拒绝", (ReadOnlySpan<(string, object)>)buffer);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 24787);
					EventSystem.Instance.Emit(EEventName.ComposeFail);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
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
	private struct _003CSendSynthesisItemRequestNew_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public int composeCount;

		public List<SingleItemInfo> composeMaterialList;

		public ComposeController _003C_003E4__this;

		public Action successCallback;

		private BatchSynthesisItemRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Expected Obj, but got Unknown
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			ComposeController composeController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Crequest_003E5__2 = BatchSynthesisItemRequest.Create();
					_003Crequest_003E5__2.BatchItems.Clear();
					BatchItem val = BatchItem.Create();
					val.Id = id;
					val.Count = composeCount;
					val.CostItems.Clear();
					val.CostItems.AddRange((IEnumerable<SingleItemInfo>)composeMaterialList.FindAll((SingleItemInfo item) => item.ItemNum > 0));
					_003Crequest_003E5__2.BatchItems.Add(val);
					val2 = Net.Instance.CallAsync((ERequestMessageId)26306, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendSynthesisItemRequestNew_003Ed__26>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BatchSynthesisItemResponse val3 = (BatchSynthesisItemResponse)val2.GetResult();
				if ((int)val3.Code == 0)
				{
					List<SingleItemInfo> list = new List<SingleItemInfo>();
					IEnumerator<int> enumerator = val3.Items.Keys.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list.Add(new SingleItemInfo
							{
								ItemId = current,
								ItemNum = val3.Items[current]
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					composeController.ProcessComposeResponseSuccess(list, successCallback);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("itemId", id);
					buffer[1] = ("count", composeCount);
					buffer[2] = ("code", val3.Code);
					buffer[3] = ("costItems", FormatItemInfoList((IEnumerable<SingleItemInfo>)_003Crequest_003E5__2.BatchItems[0].CostItems));
					instance.Warn((ELogModule)179, (ELogAuthor)91, "纯化合成被服务端拒绝", (ReadOnlySpan<(string, object)>)buffer);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 24787);
					EventSystem.Instance.Emit(EEventName.ComposeFail);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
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

	private const string ENTER_AUDIO_ID = "play_ui_fx_spl_gen_page_open";

	private const string LEAVE_AUDIO_ID = "play_ui_fx_spl_gen_page_close";

	private const string SUCCESS_AUDIO_ID = "play_ui_fx_spl_gen_robot_success_vo";

	private TimerHandle? CompositeDisplayTimerId;

	private Action? OnEnterDisplayFinished;

	private Action? OnWorkingDisplayFinished;

	private Action? OnFailDisplayFinished;

	private int? CurrentInteractionEntityId;

	private bool SendRewardFlag;

	private static ComposeController? _Instance;

	public int ComposeCoinId => ConfigCommonParamById.GetIntConfig("ComposeCost") ?? (-1);

	public static ComposeController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearCurrentInteractionEntityDisplay();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearCurrentInteractionEntityDisplay();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, UpdateHelpRoleItemDataList);
		EventSystem.Instance.Add(EEventName.SwitchViewType, (Delegate)new Action<CSharpScript.Game.Module.Manufacture.Common.EViewType>(SwitchViewType));
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)LoadNewList);
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, ShowComposeStudy);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ActiveRole, (Delegate)new Action<int>(UpdateHelpRoleItemDataList));
		EventSystem.Instance.Remove(EEventName.SwitchViewType, (Delegate)new Action<CSharpScript.Game.Module.Manufacture.Common.EViewType>(SwitchViewType));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)LoadNewList);
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(ShowComposeStudy));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	private void LoadNewList()
	{
		ComposeModel.Instance.CreatePurificationDataList();
	}

	private void SwitchViewType(CSharpScript.Game.Module.Manufacture.Common.EViewType viewType)
	{
		if (CommonManager.Instance.GetCurrentSystem() == ESystemType.ComposeSystem)
		{
			switch (viewType)
			{
			case CSharpScript.Game.Module.Manufacture.Common.EViewType.RoleViewType:
				ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeRoleType;
				break;
			case CSharpScript.Game.Module.Manufacture.Common.EViewType.LevelViewType:
				ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeLevelType;
				break;
			case CSharpScript.Game.Module.Manufacture.Common.EViewType.ManufactureViewType:
				ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeType;
				break;
			}
		}
	}

	private void ShowComposeStudy(int configId, int count)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ItemConfig.Instance.GetConfig(configId);
		ItemInfo value = config.Value;
		if (Array.IndexOf(value.ShowTypes(), 35) < 0)
		{
			value = config.Value;
			if (Array.IndexOf(value.ShowTypes(), 37) < 0)
			{
				return;
			}
		}
		Nullable synthesisFormulaByFormulaItemId = ComposeConfig.Instance.GetSynthesisFormulaByFormulaItemId(configId);
		ComposeConfig instance = ComposeConfig.Instance;
		SynthesisFormula value2 = synthesisFormulaByFormulaItemId.Value;
		string localText = instance.GetLocalText(value2.Name);
		GenericPromptController.Instance.ShowPromptByCode("ComposeStudy", localText);
		EventSystem.Instance.Emit(EEventName.UpdateFormula);
	}

	private void OnCloseView(EUiViewName view, int viewId)
	{
		if (view == EUiViewName.ItemTipsView)
		{
			ComposeModel.Instance.ComposeSelectItem = null;
		}
	}

	private static void UpdateHelpRoleItemDataList(int i)
	{
		ComposeModel.Instance.UpdateHelpRoleItemDataList();
	}

	public void RegisterCurrentInteractionEntity()
	{
		CurrentInteractionEntityId = InteractionModel.Instance.CurrentInteractEntityId;
	}

	public void ClearCurrentInteractionEntityDisplay()
	{
		if (CurrentInteractionEntityId.HasValue)
		{
			ClearCompositeDisplay();
			CurrentInteractionEntityId = null;
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29315, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SynthesisInfoUpdateNotify val = (SynthesisInfoUpdateNotify)msg;
			ComposeModel.Instance.UpdateComposeDataList((IList<OneSynthesisInfo>)val.SynthesisInfoList);
			ComposeModel.Instance.HideComposeDataList((IList<int>)val.HideSynthesisIdList);
		}));
		Net.Instance.Register((ENotifyMessageId)18762, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SynthesisLevelUpdateNotify val = (SynthesisLevelUpdateNotify)msg;
			ComposeModel.Instance.UpdateComposeInfo(val.LevelInfo);
			EventSystem.Instance.Emit(EEventName.UpdateComposeInfo);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29315);
		Net.Instance.UnRegister((ENotifyMessageId)18762);
	}

	private void HandleSynthesisInfoRequestCore(SynthesisInfoResponse? response)
	{
		ComposeModel.Instance.CreateComposeDataList((IList<OneSynthesisInfo>)response.SynthesisInfoList);
		ComposeModel.Instance.UpdateComposeByServerConfig((IList<OneSynthesisConfig>)response.SynthesisConfigs);
		ComposeModel.Instance.CreateComposeLevelInfo(response.LevelInfo);
		ComposeModel.Instance.SaveLimitRefreshTime(response.LimitRefreshTime);
	}

	[AsyncStateMachine(typeof(_003CSendSynthesisInfoRequestAsync_003Ed__24))]
	public UniTask SendSynthesisInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendSynthesisInfoRequestAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendSynthesisInfoRequestAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendSynthesisItemRequestBatchNew_003Ed__25))]
	public UniTask SendSynthesisItemRequestBatchNew(List<IComposePopupGridItemData> composeGridData, Action? successCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSendSynthesisItemRequestBatchNew_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.composeGridData = composeGridData;
		obj.successCallback = successCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendSynthesisItemRequestBatchNew_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendSynthesisItemRequestNew_003Ed__26))]
	public UniTask SendSynthesisItemRequestNew(int id, int composeCount, List<SingleItemInfo> composeMaterialList, Action? successCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSendSynthesisItemRequestNew_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.composeCount = composeCount;
		obj.composeMaterialList = composeMaterialList;
		obj.successCallback = successCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendSynthesisItemRequestNew_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendSynthesisItemRequest_003Ed__27))]
	public UniTask SendSynthesisItemRequest(int id, int roleId, int composeCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSendSynthesisItemRequest_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.roleId = roleId;
		obj.composeCount = composeCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendSynthesisItemRequest_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static string FormatItemInfoList(IEnumerable<SingleItemInfo> list)
	{
		List<string> list2 = new List<string>();
		foreach (SingleItemInfo item in list)
		{
			list2.Add($"{item.ItemId}x{item.ItemNum}");
		}
		return string.Join(",", list2);
	}

	private static string FormatBatchItems(IEnumerable<BatchItem> items)
	{
		List<string> list = new List<string>();
		foreach (BatchItem item in items)
		{
			list.Add($"{item.Id}x{item.Count}{{{FormatItemInfoList((IEnumerable<SingleItemInfo>)item.CostItems)}}}");
		}
		return string.Join("|", list);
	}

	private static string FormatConsumeMap(Dictionary<int, int> consumeItems)
	{
		List<string> list = new List<string>();
		foreach (var (value, value2) in consumeItems)
		{
			list.Add($"{value}x{value2}");
		}
		return string.Join(",", list);
	}

	private void ProcessComposeResponseSuccess(IList<SingleItemInfo> tmpList, Action? successCallback = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		ComposeModel instance = ComposeModel.Instance;
		IComposeLevelInfoData? composeInfo = instance.GetComposeInfo();
		int composeLevel = composeInfo.ComposeLevel;
		int composeMaxLevel = instance.GetComposeMaxLevel();
		Nullable composeLevelByLevel = instance.GetComposeLevelByLevel(composeMaxLevel);
		int totalProficiency = composeInfo.TotalProficiency;
		SynthesisLevel value = composeLevelByLevel.Value;
		int completeness = value.Completeness;
		List<IRewardProgress> rewardProgressList = null;
		if (instance.CurrentComposeListType == EComposeListType.ReagentProduction && (instance.LastExp < completeness || (composeLevel < composeMaxLevel && totalProficiency < completeness)))
		{
			Nullable composeLevelByLevel2 = instance.GetComposeLevelByLevel(Math.Min(composeMaxLevel, composeLevel + 1));
			RewardProgress rewardProgress = new RewardProgress
			{
				FromProgress = instance.LastExp,
				ToProgress = totalProficiency
			};
			value = composeLevelByLevel2.Value;
			rewardProgress.MaxProgress = value.Completeness;
			IRewardProgress rewardProgress2 = rewardProgress;
			int num = 1;
			List<IRewardProgress> list = new List<IRewardProgress>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<IRewardProgress> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = rewardProgress2;
			rewardProgressList = list;
		}
		instance.LastExp = totalProficiency;
		List<RewardItemData> rewardItemDataList = new List<RewardItemData>();
		foreach (SingleItemInfo tmp in tmpList)
		{
			int itemId = tmp.ItemId;
			int itemNum = tmp.ItemNum;
			RewardItemData item = new RewardItemData(itemId, itemNum);
			rewardItemDataList.Add(item);
		}
		if (successCallback != null)
		{
			successCallback();
		}
		else if (!PlayCompositeWorkingDisplay(() =>
		{
			PlayCompositeAudio("play_ui_fx_spl_gen_robot_success_vo");
			PlayCompositeLoopDisplay();
			ItemRewardController.Instance.OpenCompositeRewardView(2004, isSuccess: true, rewardItemDataList, rewardProgressList);
		}))
		{
			ItemRewardController.Instance.OpenCompositeRewardView(2004, isSuccess: true, rewardItemDataList, rewardProgressList);
		}
		ComposeModel.Instance.UpdateComposeItemList(tmpList);
		EventSystem.Instance.Emit(EEventName.ComposeSuccess);
	}

	[AsyncStateMachine(typeof(_003CSendExchangeItemRequest_003Ed__32))]
	public UniTask SendExchangeItemRequest(int targetId, int consumeItemId, int consumeCount, Action? successCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CSendExchangeItemRequest_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.targetId = targetId;
		obj.consumeItemId = consumeItemId;
		obj.consumeCount = consumeCount;
		obj.successCallback = successCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendExchangeItemRequest_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendBatchMaterialReplaceRequest_003Ed__33))]
	public UniTask SendBatchMaterialReplaceRequest(int targetId, Dictionary<int, int> consumeItems, Action? successCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSendBatchMaterialReplaceRequest_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.targetId = targetId;
		obj.consumeItems = consumeItems;
		obj.successCallback = successCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendBatchMaterialReplaceRequest_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendSynthesisLevelRewardRequest()
	{
		if (SendRewardFlag)
		{
			return;
		}
		SynthesisLevelRewardRequest val = SynthesisLevelRewardRequest.Create();
		SendRewardFlag = true;
		Net.Instance.Call((ERequestMessageId)20103, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			SynthesisLevelRewardResponse val2 = (SynthesisLevelRewardResponse)msg;
			SendRewardFlag = false;
			if ((int)val2.Code == 0)
			{
				EventSystem.Instance.Emit(EEventName.UpgradeComposeLevel);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 16846);
			}
		}), 0);
	}

	public void SendSynthesisFormulaUnlockRequest(int formulaId)
	{
		SynthesisFormulaUnlockRequest val = SynthesisFormulaUnlockRequest.Create();
		val.Id = formulaId;
		Net.Instance.Call((ERequestMessageId)20649, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			SynthesisFormulaUnlockResponse val2 = (SynthesisFormulaUnlockResponse)msg;
			if ((int)val2.Code == 0)
			{
				ComposeModel.Instance.UnlockReagentProductionData(val2.Id);
				ComposeModel.Instance.UnlockStructureData(val2.Id);
				Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(formulaId);
				ComposeConfig instance = ComposeConfig.Instance;
				SynthesisFormula value = synthesisFormulaById.Value;
				string localText = instance.GetLocalText(value.Name);
				GenericPromptController.Instance.ShowPromptByCode("ComposeStudy", localText);
				EventSystem.Instance.Emit(EEventName.UpdateComposeFormula);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 29383);
			}
		}), 0);
	}

	public bool CheckIsBuff(int roleId, int itemId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(itemId);
		int num = 0;
		while (true)
		{
			int num2 = num;
			SynthesisFormula value = synthesisFormulaById.Value;
			if (num2 >= value.RoleListLength)
			{
				break;
			}
			value = synthesisFormulaById.Value;
			if (value.RoleList(num) == roleId)
			{
				return true;
			}
			num++;
		}
		return false;
	}

	public string GetComposeInfoText(int roleId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		RoleInfo value = roleConfig.Value;
		IReadOnlyList<Skill>? skillList = instance.GetSkillList(value.SkillId);
		string result = "";
		foreach (Skill item in skillList)
		{
			Skill current = item;
			if (current.LeftSkillEffect != 0)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < current.SkillDetailNumLength; i++)
				{
					list.Add(current.SkillDetailNum(i));
				}
				result = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(current.SkillDescribe, (string)null), list.ToArray());
			}
		}
		return result;
	}

	public List<ICommonPopItemData>? GetComposeItemList()
	{
		return ComposeModel.Instance.GetComposeItemList();
	}

	public void SetSelectedComposeLevel(int level)
	{
		ComposeModel.Instance.SelectedComposeLevel = level;
	}

	public int GetSelectedComposeLevel()
	{
		return ComposeModel.Instance.SelectedComposeLevel;
	}

	public IComposeLevelInfoData? GetRewardLevelInfo()
	{
		return ComposeModel.Instance.GetComposeInfo();
	}

	public Nullable GetComposeLevelByLevel(int level)
	{
		return ComposeModel.Instance.GetComposeLevelByLevel(level);
	}

	public int GetSumExpByLevel(int level)
	{
		return ComposeModel.Instance.GetSumExpByLevel(level);
	}

	public int GetDropIdByLevel(int level)
	{
		return ComposeModel.Instance.GetDropIdByLevel(level);
	}

	public int GetComposeMaxLevel()
	{
		return ComposeModel.Instance.GetComposeMaxLevel();
	}

	public bool CheckCanReagentProduction(int id)
	{
		return ComposeModel.Instance.CheckCanReagentProduction(id);
	}

	public bool CheckCanPurification(int id)
	{
		return ComposeModel.Instance.CheckCanPurification(id);
	}

	public bool CheckCanCollect(int id)
	{
		return ComposeModel.Instance.CheckCanCollect(id);
	}

	public bool CheckCanExchange(int id)
	{
		return ComposeModel.Instance.CheckCanExchange(id);
	}

	public bool CheckCanStructure(int id)
	{
		return ComposeModel.Instance.CheckCanStructure(id);
	}

	public bool CheckIsBuffEx(int roleId, int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(itemId).Value;
		int[] array = value.RoleList();
		int[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i] == roleId)
			{
				return false;
			}
		}
		foreach (int roleId2 in RoleModel.Instance.GetRoleIdList())
		{
			if (Array.IndexOf(array, roleId2) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public string GetComposeText(int itemId)
	{
		return ComposeModel.Instance.GetComposeText(itemId);
	}

	public int GetComposeId(int itemId)
	{
		return ComposeModel.Instance.GetComposeId(itemId);
	}

	public bool CheckShowRoleView()
	{
		return true;
	}

	public int GetMaxCreateCount(int configId, IBaseItemData? itemData = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (ComposeModel.Instance.IsInPurificationList())
		{
			return ComposeModel.Instance.GetMaxCreateCountPurification(configId, itemData);
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(configId);
		SynthesisFormula value = synthesisFormulaById.Value;
		List<OneItemConfig> list = new List<OneItemConfig>(value.ConsumeItemsLength);
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = synthesisFormulaById.Value;
			if (num2 >= value.ConsumeItemsLength)
			{
				break;
			}
			value = synthesisFormulaById.Value;
			list.Add(value.ConsumeItems(num).Value);
			num++;
		}
		value = synthesisFormulaById.Value;
		int num3 = DoGetMaxCreateCount(list, value.LimitCount);
		if (itemData == null)
		{
			return num3;
		}
		if (itemData.TotalMakeCountInLimitTime <= 0)
		{
			return num3;
		}
		int val = itemData.TotalMakeCountInLimitTime - itemData.MadeCountInLimitTime;
		return Math.Min(num3, val);
	}

	private int DoGetMaxCreateCount(IList<OneItemConfig> itemMap, int limitCount)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		num = ((limitCount == 0) ? ConfigCommonParamById.GetIntConfig("max_cooking_count").Value : limitCount);
		foreach (OneItemConfig item in itemMap)
		{
			OneItemConfig current = item;
			int count = current.Count;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(current.ItemId);
			if (count > itemCountByConfigId)
			{
				return 0;
			}
			int num2 = itemCountByConfigId / count;
			num = ((num < num2) ? num : num2);
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003CSendManufacture_003Ed__58))]
	public UniTask SendManufacture(int configId, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSendManufacture_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.configId = configId;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendManufacture_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendExchangeRequest_003Ed__59))]
	public UniTask SendExchangeRequest(int targetId, int consumeItemId, int consumeCount, Action? successCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSendExchangeRequest_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetId = targetId;
		obj.consumeItemId = consumeItemId;
		obj.consumeCount = consumeCount;
		obj.successCallback = successCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendExchangeRequest_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetCurrentRoleId()
	{
		return ComposeModel.Instance.CurrentComposeRoleId;
	}

	public void SetCurrentRoleId(int roleId)
	{
		ComposeModel.Instance.CurrentComposeRoleId = roleId;
	}

	public List<ISingleItemInfo> GetManufactureMaterialList(int itemId)
	{
		return ComposeModel.Instance.GetComposeMaterialList(itemId);
	}

	public List<ICommonRoleItemData> GetHelpRoleItemDataList(int itemId)
	{
		return ComposeModel.Instance.GetHelpRoleItemDataList(itemId);
	}

	public int GetComposeRoleId(int itemId)
	{
		return ComposeModel.Instance.CurrentComposeListType switch
		{
			EComposeListType.ReagentProduction => ComposeModel.Instance.GetReagentProductionRoleId(itemId), 
			EComposeListType.Structure => ComposeModel.Instance.GetStructureRoleId(itemId), 
			EComposeListType.Purification => ComposeModel.Instance.GetPurificationRoleId(itemId), 
			EComposeListType.Collect => ComposeModel.Instance.GetCollectRoleId(itemId), 
			_ => 0, 
		};
	}

	public bool CheckCanShowExpItem()
	{
		if (ComposeModel.Instance.CurrentComposeListType == EComposeListType.ReagentProduction)
		{
			return true;
		}
		return false;
	}

	public bool CheckCanGetComposeLevel()
	{
		IComposeLevelInfoData composeInfo = ComposeModel.Instance.GetComposeInfo();
		if (composeInfo.ComposeLevel != ComposeModel.Instance.GetComposeMaxLevel())
		{
			int sumExpByLevel = ComposeModel.Instance.GetSumExpByLevel(composeInfo.ComposeLevel);
			if (composeInfo.TotalProficiency >= sumExpByLevel)
			{
				return true;
			}
		}
		return false;
	}

	public void PlayCompositeEnterDisplay(Action? onFinished = null)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		ClearCompositeDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			return;
		}
		PlayFlow composeEnterFlow = ComposeModel.Instance.ComposeEnterFlow;
		PlayCompositeFlow(composeEnterFlow);
		PlayCompositeAudio("play_ui_fx_spl_gen_page_open");
		Log.Instance.Info((ELogModule)86, (ELogAuthor)65, "[CompositeDisplay]播放进入合成表现", default(ReadOnlySpan<(string, object)>));
		int value = GameplayTagDefine.EGameplayTagId["关卡.场景交互物.进入"];
		currentEntityTagComponent.AddTag(value);
		OnEnterDisplayFinished = onFinished;
		CompositeDisplayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (OnEnterDisplayFinished != null)
			{
				OnEnterDisplayFinished();
			}
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	public void PlayCompositeLoopDisplay()
	{
		ClearCompositeDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent != null)
		{
			Log.Instance.Info((ELogModule)86, (ELogAuthor)65, "[CompositeDisplay]播放合成循环表现", default(ReadOnlySpan<(string, object)>));
			currentEntityTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.循环"]);
		}
	}

	public bool PlayCompositeWorkingDisplay(Action? onFinished = null)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		ClearCompositeDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.OnBeginPlayCompositeWorkingDisplay);
		Log.Instance.Info((ELogModule)86, (ELogAuthor)65, "[CompositeDisplay]播放合成工作中表现", default(ReadOnlySpan<(string, object)>));
		int value = GameplayTagDefine.EGameplayTagId["关卡.场景交互物.工作中"];
		currentEntityTagComponent.AddTag(value);
		OnWorkingDisplayFinished = onFinished;
		CompositeDisplayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EventSystem.Instance.Emit(EEventName.OnPlayCompositeWorkingDisplayFinished);
			if (OnWorkingDisplayFinished != null)
			{
				OnWorkingDisplayFinished();
			}
		}), 2000f, (Stat)null, (string)null, true, 1f);
		return true;
	}

	public void PlayCompositeFlow(PlayFlow? playFlow)
	{
		if (playFlow != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", playFlow.FlowListName);
			buffer[1] = ("StateId", playFlow.StateId);
			buffer[2] = ("FlowId", playFlow.FlowId);
			instance.Info((ELogModule)86, (ELogAuthor)65, "[PlayCompositeFlow]播放D级剧情", (ReadOnlySpan<(string, object)>)buffer);
			UiParam uiParam = new UiParam
			{
				ViewName = EUiViewName.ComposeCarryOnView,
				Position = EPlotLowLevelPosition.Center,
				TextWidth = EPlotTextWidthType.Short
			};
			FlowController.Instance.StartFlowForView(playFlow.FlowListName, playFlow.StateId, playFlow.FlowId, uiParam);
		}
	}

	private void PlayCompositeAudio(string audioId, PlayResult? result = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable audioPath = AudioConfig.Instance.GetAudioPath(audioId);
		if (audioPath.HasValue)
		{
			AudioController instance = AudioController.Instance;
			Audio value = audioPath.Value;
			instance.PostEventByUi(value.Path, result, (int?)null, (FOnAkPostEventCallback)null);
		}
	}

	public void PlayLeaveCompositeAudio()
	{
		PlayCompositeAudio("play_ui_fx_spl_gen_page_close");
	}

	public void PlayCompositeFailDisplay(Action? onFinished = null)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		ClearCompositeDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			return;
		}
		PlayFlow composeFailFlow = ComposeModel.Instance.ComposeFailFlow;
		PlayCompositeFlow(composeFailFlow);
		Log.Instance.Info((ELogModule)86, (ELogAuthor)65, "[CompositeDisplay]播放合成失败表现", default(ReadOnlySpan<(string, object)>));
		int value = GameplayTagDefine.EGameplayTagId["关卡.场景交互物.失败"];
		currentEntityTagComponent.AddTag(value);
		OnFailDisplayFinished = onFinished;
		CompositeDisplayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (OnFailDisplayFinished != null)
			{
				OnFailDisplayFinished();
			}
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	public void ClearCompositeDisplay()
	{
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent != null)
		{
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.失败"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.工作中"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.循环"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.进入"]);
			Log.Instance.Info((ELogModule)86, (ELogAuthor)65, "[CompositeDisplay]清理所有GameplayTag", default(ReadOnlySpan<(string, object)>));
		}
		OnEnterDisplayFinished = null;
		OnWorkingDisplayFinished = null;
		OnFailDisplayFinished = null;
		if (CompositeDisplayTimerId != null && TimerSystem.Instance.Has(CompositeDisplayTimerId))
		{
			TimerSystem.Instance.Remove(CompositeDisplayTimerId);
			CompositeDisplayTimerId = null;
		}
	}

	private LevelTagComponent? GetCurrentEntityTagComponent()
	{
		if (!CurrentInteractionEntityId.HasValue)
		{
			return null;
		}
		Entity val = EntitySystem.Instance.Get(CurrentInteractionEntityId.Value);
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<LevelTagComponent>();
	}

	public static ComposeController GetOrCreateInstance()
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
		_Instance = new ComposeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComposeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
