using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHonamiStoryPickAndEquipRequest_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public int pos;

		private HonamiStoryBagOperateRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected Obj, but got Unknown
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					_003Crequest_003E5__2 = HonamiStoryBagOperateRequest.Create();
					List<HonamiStoryBagUpdateContext> list = new List<HonamiStoryBagUpdateContext>();
					HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
					val.BackPackConfigId = 3;
					HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
					val2.BackPackConfigId = 4;
					HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(itemData);
					val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
					HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(itemData, pos);
					val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
					list.Add(val);
					list.Add(val2);
					_003Crequest_003E5__2.HonamiStoryBagUpdateContext.Add((IEnumerable<HonamiStoryBagUpdateContext>)list);
					_003Crequest_003E5__2.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val3 = Net.Instance.CallAsync((ERequestMessageId)25408, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CHonamiStoryPickAndEquipRequest_003Ed__38>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryBagOperateResponse val4 = (HonamiStoryBagOperateResponse)val3.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val4.ErrorCode, (EResponseMessageId)28939))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.UpdateBackPackContext((IReadOnlyList<HonamiStoryBagUpdateContext>)_003Crequest_003E5__2.HonamiStoryBagUpdateContext);
					HonamiStoryModel.Instance.SetQuickAllDirty();
					result = true;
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
	private struct _003CLeaveHonamiDungeon_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveHonamiDungeon_003Ed__31>(ref val, ref this);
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
				HonamiStoryModel.Instance.SetQuickAllDirty(needRefresh: false);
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
	private struct _003COpenHonamiStoryBag_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				int? num2;
				switch (num)
				{
				default:
				{
					num2 = null;
					if (!HonamiStoryUtil.CheckInHonamiStoryDungeon())
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.HonamiStoryBackpackView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenHonamiStoryBag_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_009e;
					}
					HonamiStoryItemDataBase[] honamiStoryItemDataInRange = HonamiStoryUtil.GetHonamiStoryItemDataInRange(HonamiStoryConfig.Instance.GetPickUpRange());
					HonamiStoryPickupBoxData honamiStoryPickupBoxData = HonamiStoryModel.Instance.GetBackPackData(3) as HonamiStoryPickupBoxData;
					HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(2);
					if (honamiStoryItemDataInRange.Length == 0)
					{
						honamiStoryPickupBoxData.SetCapacity(backPackData.GetCapacity());
						honamiStoryPickupBoxData.ClearBackpack();
						if (HonamiStoryModel.Instance.GetIsLastPickUpViewDirty())
						{
							HonamiStoryModel.Instance.SetQuickAllDirty();
						}
						HonamiStoryModel.Instance.SetIsLastPickUpViewDirty(value: false);
						val = UiManager.Instance.OpenViewAsync(EUiViewName.HonamiStoryBackpackView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenHonamiStoryBag_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_0192;
					}
					honamiStoryPickupBoxData.SetCapacity(backPackData.GetCapacity());
					honamiStoryPickupBoxData.ClearBackpack();
					bool isLastPickUpViewDirty = HonamiStoryModel.Instance.GetIsLastPickUpViewDirty();
					bool flag = false;
					HonamiStoryItemDataBase[] array = honamiStoryItemDataInRange;
					foreach (HonamiStoryItemDataBase honamiStoryItemDataBase in array)
					{
						bool flag2 = honamiStoryPickupBoxData.PushItemData(honamiStoryItemDataBase);
						if (honamiStoryItemDataBase.GetItemType() == EHonamiStoryItemType.Plugin)
						{
							flag = true;
						}
						if (!flag2)
						{
							break;
						}
					}
					if (isLastPickUpViewDirty | flag)
					{
						HonamiStoryModel.Instance.SetQuickAllDirty();
					}
					HonamiStoryModel.Instance.SetIsLastPickUpViewDirty(flag);
					honamiStoryPickupBoxData.ShaveCapacity();
					if (HonamiStoryUtil.IsMobileView())
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.HonamiStoryPickUpMobileView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenHonamiStoryBag_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_029b;
					}
					val = UiManager.Instance.OpenViewAsync(EUiViewName.HonamiStoryPickUpBackpackView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenHonamiStoryBag_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0311;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029b;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0311;
					}
					IL_029b:
					num2 = val.GetResult();
					break;
					IL_0192:
					hasValue = val.GetResult().HasValue;
					goto end_IL_0007;
					IL_009e:
					hasValue = val.GetResult().HasValue;
					goto end_IL_0007;
					IL_0311:
					num2 = val.GetResult();
					break;
				}
				hasValue = num2.HasValue;
				end_IL_0007:;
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
	private struct _003CRequestEquipFromPickUpBox_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public int equipPosition;

		public HonamiStoryItemDataBase exchangeItemData;

		public int bagPosition;

		private HonamiStoryBagOperateRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected Obj, but got Unknown
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val4;
				if (num != 0)
				{
					_003Crequest_003E5__2 = HonamiStoryBagOperateRequest.Create();
					List<HonamiStoryBagUpdateContext> list = new List<HonamiStoryBagUpdateContext>();
					HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
					val.BackPackConfigId = 3;
					HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
					val2.BackPackConfigId = 4;
					HonamiStoryBagUpdateContext val3 = HonamiStoryBagUpdateContext.Create();
					val3.BackPackConfigId = 2;
					HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(itemData);
					val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
					HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(itemData, equipPosition);
					val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
					HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo2 = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(exchangeItemData);
					val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo2);
					HonamiStoryBagUpdateInfo honamiStoryItemAddInfo2 = HonamiStoryUtil.GetHonamiStoryItemAddInfo(exchangeItemData, bagPosition);
					val3.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo2);
					list.Add(val);
					list.Add(val2);
					list.Add(val3);
					_003Crequest_003E5__2.HonamiStoryBagUpdateContext.Add((IEnumerable<HonamiStoryBagUpdateContext>)list);
					_003Crequest_003E5__2.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val4 = Net.Instance.CallAsync((ERequestMessageId)25408, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestEquipFromPickUpBox_003Ed__65>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryBagOperateResponse val5 = (HonamiStoryBagOperateResponse)val4.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val5.ErrorCode, (EResponseMessageId)28939))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.UpdateBackPackContext((IReadOnlyList<HonamiStoryBagUpdateContext>)_003Crequest_003E5__2.HonamiStoryBagUpdateContext);
					IEnumerator<HonamiStoryBagUpdateContext> enumerator = _003Crequest_003E5__2.HonamiStoryBagUpdateContext.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryBagUpdateContext current = enumerator.Current;
							EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, current);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					HonamiStoryModel.Instance.SetQuickAllDirty();
					result = true;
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
	private struct _003CRequestHonamiStoryLifeSupportUp_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					HonamiStoryLifeSupportUpRequest val = HonamiStoryLifeSupportUpRequest.Create();
					val.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19747, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestHonamiStoryLifeSupportUp_003Ed__62>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryLifeSupportUpResponse val3 = (HonamiStoryLifeSupportUpResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)25637))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.GetPlayerData().SetLifeSupportLevel(val3.LifeSupportLevel);
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryLifeSupportLevelUp);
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
	private struct _003CRequestHonamiStoryLockItem_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EHonamiStoryBackpack backType;

		public bool isLock;

		public int itemUid;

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
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					HonamiStoryLockItemRequest val = HonamiStoryLockItemRequest.Create();
					val.BackPackId = (int)backType;
					val.IsLock = isLock;
					val.ItemUid = itemUid;
					val2 = Net.Instance.CallAsync((ERequestMessageId)27863, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestHonamiStoryLockItem_003Ed__68>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryLockItemResponse val3 = (HonamiStoryLockItemResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27792))
				{
					result = false;
				}
				else
				{
					string textId = (isLock ? "HonamiStory_ItemLocked" : "HonamiStory_ItemUnLocked");
					ScrollingTipsController.Instance.ShowTipsByTextId(textId);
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
	private struct _003CRequestHonamiStoryQuickUnloadAll_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EHonamiStoryBackpack backpack;

		public HashSet<int> posList;

		public List<HonamiStoryItemDataBase> itemList;

		private List<HonamiStoryBagUpdateContext> _003CcontextList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Expected Obj, but got Unknown
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val4;
				if (num != 0)
				{
					HonamiStoryBagOperateRequest val = HonamiStoryBagOperateRequest.Create();
					_003CcontextList_003E5__2 = new List<HonamiStoryBagUpdateContext>();
					HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
					val2.BackPackConfigId = 4;
					HonamiStoryBagUpdateContext val3 = HonamiStoryBagUpdateContext.Create();
					val3.BackPackConfigId = (int)backpack;
					int num2 = 0;
					HashSet<int>.Enumerator enumerator = posList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							HonamiStoryItemDataBase itemData = itemList[num2];
							HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(itemData);
							val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
							HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(itemData, current);
							val3.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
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
					_003CcontextList_003E5__2.Add(val2);
					_003CcontextList_003E5__2.Add(val3);
					val.HonamiStoryBagUpdateContext.Add((IEnumerable<HonamiStoryBagUpdateContext>)_003CcontextList_003E5__2);
					val.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val4 = Net.Instance.CallAsync((ERequestMessageId)25408, (IMessage)(object)val, 0).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestHonamiStoryQuickUnloadAll_003Ed__42>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryBagOperateResponse val5 = (HonamiStoryBagOperateResponse)val4.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val5.ErrorCode, (EResponseMessageId)28939))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.UpdateBackPackContext(_003CcontextList_003E5__2);
					List<HonamiStoryBagUpdateContext>.Enumerator enumerator2 = _003CcontextList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							HonamiStoryBagUpdateContext current2 = enumerator2.Current;
							EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcontextList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcontextList_003E5__2 = null;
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
	private struct _003CRequestHonamiStorySellItem_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<IHonamiStoryItemSellInfo> itemInfoList;

		private List<HonamiStoryBagUpdateContext> _003CcontextList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Expected Obj, but got Unknown
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val4;
				if (num != 0)
				{
					HonamiStorySellItemRequest val = HonamiStorySellItemRequest.Create();
					val.ActivityId = HonamiStoryModel.Instance.ActivityId;
					Dictionary<int, HonamiStoryItemUidInfo> dictionary = new Dictionary<int, HonamiStoryItemUidInfo>();
					Dictionary<EHonamiStoryBackpack, HonamiStoryBagUpdateContext> dictionary2 = new Dictionary<EHonamiStoryBackpack, HonamiStoryBagUpdateContext>();
					_003CcontextList_003E5__2 = new List<HonamiStoryBagUpdateContext>();
					List<IHonamiStoryItemSellInfo>.Enumerator enumerator = itemInfoList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IHonamiStoryItemSellInfo current = enumerator.Current;
							EHonamiStoryBackpack backpackType = current.BackpackType;
							if (!dictionary2.ContainsKey(backpackType))
							{
								HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
								val2.BackPackConfigId = (int)backpackType;
								dictionary2[backpackType] = val2;
								dictionary[(int)backpackType] = HonamiStoryItemUidInfo.Create();
								_003CcontextList_003E5__2.Add(val2);
							}
							HonamiStoryBagUpdateContext val3 = dictionary2[backpackType];
							HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(current.ItemData);
							val3.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
							dictionary[(int)backpackType].ItemUId.Add(current.ItemData.GetIncId());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val.HonamiStoryItemUidInfos.Add((IDictionary<int, HonamiStoryItemUidInfo>)dictionary);
					val4 = Net.Instance.CallAsync((ERequestMessageId)21440, (IMessage)(object)val, 0).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestHonamiStorySellItem_003Ed__67>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStorySellItemResponse val5 = (HonamiStorySellItemResponse)val4.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val5.ErrorCode, (EResponseMessageId)18657))
				{
					result = false;
				}
				else
				{
					int num2 = 0;
					List<IHonamiStoryItemSellInfo>.Enumerator enumerator = itemInfoList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryItemDataBase itemData = enumerator.Current.ItemData;
							num2 += itemData.GetSellPrice();
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_SellSuccess", num2);
					bool flag = false;
					enumerator = itemInfoList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.ItemData.GetItemType() == EHonamiStoryItemType.Plugin)
							{
								flag = true;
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
					AudioSystem.Instance.PostEvent("play_ui_honamistory_backpack_coin");
					HonamiStoryModel.Instance.UpdateBackPackContext(_003CcontextList_003E5__2);
					List<HonamiStoryBagUpdateContext>.Enumerator enumerator2 = _003CcontextList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							HonamiStoryBagUpdateContext current2 = enumerator2.Current;
							EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (flag)
					{
						HonamiStoryModel.Instance.SetQuickAllDirty();
					}
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcontextList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcontextList_003E5__2 = null;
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
	private struct _003CRequestHonamiStoryUnlockSlot_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryRoleEquipSlotData slotData;

		public int rolePos;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected Obj, but got Unknown
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					HonamiStoryUnlockSlotRequest val = HonamiStoryUnlockSlotRequest.Create();
					int slotId = slotData.GetSlotId();
					val.RackIndex = rolePos;
					val.SlotId = slotId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29221, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestHonamiStoryUnlockSlot_003Ed__41>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryUnlockSlotResponse val3 = (HonamiStoryUnlockSlotResponse)val2.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)25289))
				{
					result = false;
				}
				else
				{
					slotData.SetIsUnlock(value: true);
					HonamiStoryModel.Instance.GetBackpackLogic()?.OnUnlockSlot(rolePos);
					HonamiStoryModel.Instance.SetQuickAllDirty();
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
	private struct _003CRequestSwitchInSameBag_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EHonamiStoryBackpack bag;

		public HonamiStoryItemDataBase itemData;

		public int position;

		private List<HonamiStoryBagUpdateContext> _003CcontextList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Expected Obj, but got Unknown
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					HonamiStoryBagOperateRequest val = HonamiStoryBagOperateRequest.Create();
					_003CcontextList_003E5__2 = new List<HonamiStoryBagUpdateContext>();
					HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
					val2.BackPackConfigId = (int)bag;
					HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemData, position);
					val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
					_003CcontextList_003E5__2.Add(val2);
					val.HonamiStoryBagUpdateContext.Add((IEnumerable<HonamiStoryBagUpdateContext>)_003CcontextList_003E5__2);
					val.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val3 = Net.Instance.CallAsync((ERequestMessageId)25408, (IMessage)(object)val, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSwitchInSameBag_003Ed__64>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryBagOperateResponse val4 = (HonamiStoryBagOperateResponse)val3.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val4.ErrorCode, (EResponseMessageId)28939))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.UpdateBackPackContext(_003CcontextList_003E5__2);
					List<HonamiStoryBagUpdateContext>.Enumerator enumerator = _003CcontextList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryBagUpdateContext current = enumerator.Current;
							EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcontextList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcontextList_003E5__2 = null;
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
	private struct _003CRequestSwitchItem_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EHonamiStoryBackpack sourceBag;

		public EHonamiStoryBackpack targetBag;

		public HonamiStoryItemDataBase itemData;

		public int equipPosition;

		public HonamiStoryItemDataBase exchangeItemData;

		public int position;

		private List<HonamiStoryBagUpdateContext> _003CcontextList_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected Obj, but got Unknown
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val4;
				if (num != 0)
				{
					HonamiStoryBagOperateRequest val = HonamiStoryBagOperateRequest.Create();
					_003CcontextList_003E5__2 = new List<HonamiStoryBagUpdateContext>();
					HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
					val2.BackPackConfigId = (int)sourceBag;
					HonamiStoryBagUpdateContext val3 = HonamiStoryBagUpdateContext.Create();
					val3.BackPackConfigId = (int)targetBag;
					HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(itemData);
					val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
					HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(itemData, equipPosition);
					val3.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
					if (exchangeItemData != null)
					{
						HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo2 = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(exchangeItemData);
						val3.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo2);
						HonamiStoryBagUpdateInfo honamiStoryItemAddInfo2 = HonamiStoryUtil.GetHonamiStoryItemAddInfo(exchangeItemData, position);
						val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo2);
					}
					_003CcontextList_003E5__2.Add(val2);
					_003CcontextList_003E5__2.Add(val3);
					val.HonamiStoryBagUpdateContext.Add((IEnumerable<HonamiStoryBagUpdateContext>)_003CcontextList_003E5__2);
					val.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val4 = Net.Instance.CallAsync((ERequestMessageId)25408, (IMessage)(object)val, 0).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSwitchItem_003Ed__63>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryBagOperateResponse val5 = (HonamiStoryBagOperateResponse)val4.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val5.ErrorCode, (EResponseMessageId)28939))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.UpdateBackPackContext(_003CcontextList_003E5__2);
					List<HonamiStoryBagUpdateContext>.Enumerator enumerator = _003CcontextList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryBagUpdateContext current = enumerator.Current;
							EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (sourceBag == EHonamiStoryBackpack.PickUpBox || targetBag == EHonamiStoryBackpack.PickUpBox)
					{
						HonamiStoryModel.Instance.SetQuickAllDirty();
					}
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcontextList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcontextList_003E5__2 = null;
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
	private struct _003CSendHonamiStoryBagOperateRequest_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<HonamiStoryBagUpdateContext> updateContext;

		private HonamiStoryBagOperateRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					_003Crequest_003E5__2 = HonamiStoryBagOperateRequest.Create();
					_003Crequest_003E5__2.HonamiStoryBagUpdateContext.Add((IEnumerable<HonamiStoryBagUpdateContext>)updateContext);
					_003Crequest_003E5__2.ActivityId = HonamiStoryModel.Instance.ActivityId;
					val = Net.Instance.CallAsync((ERequestMessageId)25408, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendHonamiStoryBagOperateRequest_003Ed__35>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryBagOperateResponse val2 = (HonamiStoryBagOperateResponse)val.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val2.ErrorCode, (EResponseMessageId)28939))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.UpdateBackPackContext((IReadOnlyList<HonamiStoryBagUpdateContext>)_003Crequest_003E5__2.HonamiStoryBagUpdateContext);
					bool flag = false;
					IEnumerator<HonamiStoryBagUpdateContext> enumerator = _003Crequest_003E5__2.HonamiStoryBagUpdateContext.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryBagUpdateContext current = enumerator.Current;
							if (current.BackPackConfigId == 3)
							{
								flag = true;
							}
							EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, current);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (flag)
					{
						HonamiStoryModel.Instance.SetQuickAllDirty();
					}
					result = true;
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
	private struct _003CSendHonamiStoryPickUpItemRequest_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public int position;

		public int backpackId;

		private HonamiStoryPickUpItemRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					_003Crequest_003E5__2 = HonamiStoryPickUpItemRequest.Create();
					_003Crequest_003E5__2.HonamiStoryBagUpdateInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(itemData, position);
					val = Net.Instance.CallAsync((ERequestMessageId)26983, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendHonamiStoryPickUpItemRequest_003Ed__37>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryPickUpItemResponse val2 = (HonamiStoryPickUpItemResponse)val.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val2.ErrorCode, (EResponseMessageId)15854))
				{
					result = false;
				}
				else
				{
					HonamiStoryModel.Instance.GetBackPackData(backpackId).UpdateByContext(new List<HonamiStoryBagUpdateInfo> { _003Crequest_003E5__2.HonamiStoryBagUpdateInfo });
					result = true;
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

	private static HonamiStoryController? _Instance;

	public static HonamiStoryController Instance => _Instance;

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryUnlockTipView);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityHonamiStoryGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new HonamiStoryActivityView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		HonamiStoryActivityData honamiStoryActivityData = new HonamiStoryActivityData();
		HonamiStoryModel.Instance.SetActivityData(honamiStoryActivityData);
		return honamiStoryActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		throw new NotImplementedException();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)OnLeaveDungeon);
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnEnterDungeon);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, ActivityInfoRequest);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, ActivityInfoRequest);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)OnLeaveDungeon);
		EventSystem.Instance.Remove<int, int>(EEventName.OnInstanceChange, OnEnterDungeon);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenSet, ActivityInfoRequest);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, ActivityInfoRequest);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29065, (Action<IMessage, CallbackStatus>)OnHonamiStoryBagInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20292, (Action<IMessage, CallbackStatus>)OnHonamiStoryInstInfoNotify);
		Net.Instance.Register((ENotifyMessageId)18980, (Action<IMessage, CallbackStatus>)OnHonamiStorySafeLeaveNotify);
		Net.Instance.Register((ENotifyMessageId)18072, (Action<IMessage, CallbackStatus>)OnHonamiStoryMascotInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20454, (Action<IMessage, CallbackStatus>)OnHonamiStoryAreaInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18670, (Action<IMessage, CallbackStatus>)OnHonamiStoryPermanentTaskInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)15610, (Action<IMessage, CallbackStatus>)OnHonamiStoryLimitTaskInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23253, (Action<IMessage, CallbackStatus>)OnHonamiStoryScoreRewardInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19378, (Action<IMessage, CallbackStatus>)OnHonamiStoryItemCollectionInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20877, (Action<IMessage, CallbackStatus>)OnHonamiStoryAreaTaskInfoRefreshNotify);
		Net.Instance.Register((ENotifyMessageId)18339, (Action<IMessage, CallbackStatus>)OnHonamiStoryAreaTaskInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)16725, (Action<IMessage, CallbackStatus>)OnHonamiStoryRoleUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)27186, (Action<IMessage, CallbackStatus>)OnHonamiStoryInstSettleNotify);
		Net.Instance.Register((ENotifyMessageId)27390, (Action<IMessage, CallbackStatus>)OnHonamiStoryPollutionUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)21136, (Action<IMessage, CallbackStatus>)OnHonamiStoryBagSizeUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17286, (Action<IMessage, CallbackStatus>)OnHonamiStoryAddWeaponNotify);
		Net.Instance.Register((ENotifyMessageId)19701, (Action<IMessage, CallbackStatus>)OnHonamiStoryInstTopTowerSettleNotify);
		Net.Instance.Register((ENotifyMessageId)25382, (Action<IMessage, CallbackStatus>)OnHonamiStorySetFormationNotify);
		Net.Instance.Register((ENotifyMessageId)17699, (Action<IMessage, CallbackStatus>)OnHonamiStoryTalentInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26304, (Action<IMessage, CallbackStatus>)OnHonamiStoryTotalRevenueNotify);
		Net.Instance.Register((ENotifyMessageId)29889, (Action<IMessage, CallbackStatus>)OnHonamiStoryLifeSupportNotify);
		Net.Instance.Register((ENotifyMessageId)17749, (Action<IMessage, CallbackStatus>)OnHonamiStoryTopInfoNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29065);
		Net.Instance.UnRegister((ENotifyMessageId)20292);
		Net.Instance.UnRegister((ENotifyMessageId)18980);
		Net.Instance.UnRegister((ENotifyMessageId)27186);
		Net.Instance.UnRegister((ENotifyMessageId)18072);
		Net.Instance.UnRegister((ENotifyMessageId)20454);
		Net.Instance.UnRegister((ENotifyMessageId)18670);
		Net.Instance.UnRegister((ENotifyMessageId)15610);
		Net.Instance.UnRegister((ENotifyMessageId)23253);
		Net.Instance.UnRegister((ENotifyMessageId)19378);
		Net.Instance.UnRegister((ENotifyMessageId)20877);
		Net.Instance.UnRegister((ENotifyMessageId)18339);
		Net.Instance.UnRegister((ENotifyMessageId)16725);
		Net.Instance.UnRegister((ENotifyMessageId)27390);
		Net.Instance.UnRegister((ENotifyMessageId)21136);
		Net.Instance.UnRegister((ENotifyMessageId)17286);
		Net.Instance.UnRegister((ENotifyMessageId)19701);
		Net.Instance.UnRegister((ENotifyMessageId)25382);
		Net.Instance.UnRegister((ENotifyMessageId)17699);
		Net.Instance.UnRegister((ENotifyMessageId)26304);
		Net.Instance.UnRegister((ENotifyMessageId)29889);
	}

	private void ActivityInfoRequest(EFunctionType id, bool isOpen)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (id != EFunctionType.HonamiStoryMainQuestFuncId || !isOpen)
		{
			return;
		}
		HonamiStoryActivityInfoRequest val = HonamiStoryActivityInfoRequest.Create();
		IReadOnlyList<HonamiStoryActivity> allActivityConfig = HonamiStoryConfig.Instance.GetAllActivityConfig();
		int actId = 0;
		foreach (HonamiStoryActivity item in allActivityConfig)
		{
			HonamiStoryActivity current = item;
			actId = current.ActivityId;
		}
		if (actId == 0)
		{
			return;
		}
		val.ActivityId = actId;
		Net.Instance.Call((ERequestMessageId)21740, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			HonamiStoryActivityInfoResponse val2 = (HonamiStoryActivityInfoResponse)msg;
			if (val2 != null && val2.HonamiStoryActivityInfo != null)
			{
				HonamiStoryModel.Instance.InitActivityInfo(actId, val2.HonamiStoryActivityInfo);
			}
		}), 0);
	}

	public void TryHonamiStoryInstLeave(bool showSafeLeaveUpdate = false)
	{
		HonamiStoryLeaveTipParams param = new HonamiStoryLeaveTipParams
		{
			LeaveType = ((!HonamiStoryModel.Instance.CanSafeLeave) ? EHonamiStoryLeaveType.DangerLeave : EHonamiStoryLeaveType.SafeLeave),
			ShowSafeLeaveUpdate = showSafeLeaveUpdate,
			ConfirmCallback = () =>
			{
				HonamiStoryInstLeaveRequest val = HonamiStoryInstLeaveRequest.Create();
				Net.Instance.Call((ERequestMessageId)18352, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? __) =>
				{
				}), 0);
			}
		};
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryLeaveTip, param);
	}

	[AsyncStateMachine(typeof(_003COpenHonamiStoryBag_003Ed__12))]
	public UniTask<bool> OpenHonamiStoryBag()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenHonamiStoryBag_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenHonamiStoryBag_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHonamiStoryLoadingInfoByResult(bool isSuccess)
	{
		EHonamiStoryLoadingTimingType honamiStoryLoadingInfoByTimingOnly = (isSuccess ? EHonamiStoryLoadingTimingType.SuccessLeave : EHonamiStoryLoadingTimingType.FailLeave);
		SetHonamiStoryLoadingInfoByTimingOnly(honamiStoryLoadingInfoByTimingOnly);
	}

	public void SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType timing)
	{
		HonamiStoryLoadingDataImpl gamePlayLoadingData = new HonamiStoryLoadingDataImpl
		{
			Timing = (int)timing
		};
		HonamiStoryModel.Instance.SetGamePlayLoadingData(gamePlayLoadingData);
	}

	public void SetHonamiStoryLoadingInfoByBtId(int btId)
	{
		HonamiStoryLoadingDataImpl gamePlayLoadingData = new HonamiStoryLoadingDataImpl
		{
			Timing = 2,
			BtId = btId
		};
		HonamiStoryModel.Instance.SetGamePlayLoadingData(gamePlayLoadingData);
	}

	public void OnHonamiStoryInstInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryInstInfoNotify val = (HonamiStoryInstInfoNotify)msg;
		HonamiStoryModel.Instance.SetIsLastPickUpViewDirty(value: false);
		HonamiStoryModel.Instance.InitBackPackInfoList((IEnumerable<HonamiStoryBagInfo>)val.HonamiStoryBagInfos);
		HonamiStoryModel.Instance.SetQuickAllDirty();
		UpdateHonamiStorySafeLeave(val.CanSafeLeave, showLeave: false);
		int dangerLevelId = val.DangerLevelId;
		if (dangerLevelId > 0)
		{
			Nullable config = ConfigHonamiStoryDangerLevelById.GetConfig(dangerLevelId, true);
			if (config.HasValue)
			{
				HonamiStoryModel instance = HonamiStoryModel.Instance;
				HonamiStoryDangerLevel value = config.Value;
				instance.MonsterBaseEnhanceLevel = value.MonsterEnhanceLevel;
				HonamiStoryModel instance2 = HonamiStoryModel.Instance;
				value = config.Value;
				instance2.DangerLevel = value.Level;
			}
			HonamiStoryModel.Instance.PollutionLevel = val.PollutionLevel;
			HonamiStoryModel.Instance.PollutionStarTime = MathUtils.Instance.LongToNumber(val.PollutionStartTime);
			Dictionary<int, IHonamiStoryPollution> dictionary = HonamiStoryModel.Instance.PollutionLevelMap;
			if (dictionary != null)
			{
				dictionary?.Clear();
			}
			else
			{
				dictionary = new Dictionary<int, IHonamiStoryPollution>();
				HonamiStoryModel.Instance.PollutionLevelMap = dictionary;
			}
			int pollutionGroup = val.PollutionGroup;
			Nullable config2 = ConfigHonamiStoryPollutionStageById.GetConfig(pollutionGroup, true);
			if (config2.HasValue)
			{
				HonamiStoryModel instance3 = HonamiStoryModel.Instance;
				HonamiStoryPollutionStage value2 = config2.Value;
				instance3.PollutionWarningLevel = value2.WarningLevel;
				HonamiStoryModel instance4 = HonamiStoryModel.Instance;
				value2 = config2.Value;
				instance4.PollutionDangerLevel = value2.DangerLevel;
			}
			IReadOnlyList<HonamiStoryPollution> configList = ConfigHonamiStoryPollutionByActivityId.GetConfigList(val.ActivityId, true);
			if (configList != null)
			{
				List<IHonamiStoryPollution> list = new List<IHonamiStoryPollution>();
				foreach (HonamiStoryPollution item in configList)
				{
					HonamiStoryPollution current = item;
					if (current.Group == pollutionGroup)
					{
						list.Add(new HonamiStoryPollution
						{
							PollutionLevel = current.Level,
							PersistMilliseconds = current.PersistSecond * 1000,
							MonsterEnhanceLevel = current.MonsterEnhanceLevel
						});
					}
				}
				list.Sort((IHonamiStoryPollution a, IHonamiStoryPollution b) => a.PollutionLevel - b.PollutionLevel);
				IHonamiStoryPollution honamiStoryPollution = null;
				foreach (IHonamiStoryPollution item2 in list)
				{
					if (honamiStoryPollution != null)
					{
						item2.MonsterEnhanceLevel += honamiStoryPollution.MonsterEnhanceLevel;
					}
					dictionary[item2.PollutionLevel] = item2;
					honamiStoryPollution = item2;
				}
				HonamiStoryModel.Instance.PollutionMaxLevel = list[list.Count - 1].PollutionLevel;
			}
		}
		HonamiStoryModel.Instance.MonsterLevelSafeOffset = ConfigCommonParamById.GetIntConfig("HonamiStorySafeLevelOffset").GetValueOrDefault();
		HonamiStoryModel.Instance.MonsterLevelDangerOffset = -ConfigCommonParamById.GetIntConfig("HonamiStoryDangerLevelOffset").GetValueOrDefault();
		HonamiStoryModel.Instance.CurAreaId = val.HonamiStoryAreaId;
		EventSystem.Instance.Emit(EEventName.OnHonamiStoryInstInfoUpdate);
	}

	private void OnHonamiStorySafeLeaveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStorySafeLeaveNotify val = (HonamiStorySafeLeaveNotify)msg;
		UpdateHonamiStorySafeLeave(val.CanSafeLeave, showLeave: true);
	}

	private void UpdateHonamiStorySafeLeave(bool canSafeLeave, bool showLeave)
	{
		if (HonamiStoryModel.Instance.CanSafeLeave == canSafeLeave)
		{
			if (canSafeLeave & showLeave)
			{
				TryHonamiStoryInstLeave();
			}
			return;
		}
		HonamiStoryModel.Instance.CanSafeLeave = canSafeLeave;
		if (canSafeLeave)
		{
			if (showLeave)
			{
				TryHonamiStoryInstLeave(showSafeLeaveUpdate: true);
			}
			else
			{
				ShowSafeLeaveUpdate();
			}
		}
	}

	public void ShowSafeLeaveUpdate()
	{
		if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiStorySafeLeaveUpdateView);
			EventSystem.Instance.Emit(EEventName.OnHonamiStoryLeaveButtonUpdate);
		}
		else
		{
			HonamiStoryModel.Instance.CacheShowSafeLeaveUpdate = true;
		}
	}

	private void OnHonamiStoryPollutionUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryPollutionUpdateNotify val = (HonamiStoryPollutionUpdateNotify)msg;
		int pollutionLevel = HonamiStoryModel.Instance.PollutionLevel;
		int pollutionLevel2 = val.PollutionLevel;
		long num = MathUtils.Instance.LongToNumber(val.PollutionStartTime);
		HonamiStoryModel.Instance.PollutionLevel = pollutionLevel2;
		HonamiStoryModel.Instance.PollutionStarTime = num;
		Dictionary<int, IHonamiStoryPollution> pollutionLevelMap = HonamiStoryModel.Instance.PollutionLevelMap;
		int num2 = ((pollutionLevelMap != null && pollutionLevelMap.TryGetValue(pollutionLevel2, out var value)) ? value.MonsterEnhanceLevel : 0);
		if (pollutionLevel != 0 && pollutionLevel < pollutionLevel2 && num > 0)
		{
			int num3 = ((pollutionLevelMap != null && pollutionLevelMap.TryGetValue(pollutionLevel, out var value2)) ? value2.MonsterEnhanceLevel : 0);
			HonamiStoryPollutionUpdateParams param = new HonamiStoryPollutionUpdateParams
			{
				PollutionLevel = pollutionLevel2,
				MonsterIncreaseLevel = num2 - num3
			};
			UiManager.Instance.OpenView(EUiViewName.HonamiStoryPollutionLevelUpdateView, param);
		}
		EventSystem.Instance.Emit(EEventName.OnHonamiStoryPollutionUpdate, num2);
	}

	private void OnHonamiStoryInstSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		HonamiStoryInstSettleNotify val = (HonamiStoryInstSettleNotify)msg;
		HonamiStoryModel.Instance.SetQuickAllDirty();
		List<IHonamiStorySettleItemParams> list = new List<IHonamiStorySettleItemParams>();
		list.Add(new HonamiStorySettleItemParams
		{
			Name = "HonamiStory_EvacuationInterface_2",
			Value = TimeUtil.Instance.GetTimeString(val.UseTime)
		});
		list.Add(new HonamiStorySettleItemParams
		{
			Name = "HonamiStory_EvacuationInterface_8",
			Value = val.InnerCoin.ToString()
		});
		list.Add(new HonamiStorySettleItemParams
		{
			Name = "HonamiStory_EvacuationInterface_1",
			Value = val.ItemTotalValue.ToString()
		});
		int talentAdd = val.TalentAdd;
		if (talentAdd > 0)
		{
			list.Add(new HonamiStorySettleItemParams
			{
				Name = "HonamiStory_EvacuationInterface_3",
				Value = talentAdd.ToString()
			});
		}
		SetHonamiStoryLoadingInfoByResult(val.IsSuccess);
		if (val.IsSuccess)
		{
			HonamiStorySettleSuccessViewParams param = new HonamiStorySettleSuccessViewParams
			{
				DisplayItems = list,
				TotalReward = val.TotalValue,
				IsNewRecord = val.IsUpdateTotalValue
			};
			UiManager.Instance.OpenView(EUiViewName.HonamiStorySettleSuccessView, param);
			return;
		}
		HonamiStorySettleFailViewParams failParams = new HonamiStorySettleFailViewParams
		{
			DisplayItems = list,
			TotalReward = val.TotalValue,
			IsNewRecord = val.IsUpdateTotalValue,
			FailAddProportion = (int)Math.Round((double)val.FailAddProportion / 100.0)
		};
		if (!val.IsDeadSettle)
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiStorySettleFailView, failParams);
			return;
		}
		UiManager.Instance.ResetToBattleView();
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UiManager.Instance.ResetToBattleView((bool flag) =>
			{
				UiManager.Instance.OpenView(EUiViewName.HonamiStorySettleFailView, failParams);
			});
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnHonamiStoryInstTopTowerSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryInstTopTowerSettleNotify val = (HonamiStoryInstTopTowerSettleNotify)msg;
		HonamiStoryModel.Instance.SetQuickAllDirty();
		int costItemId = 0;
		int costNum = 0;
		int dangerLevel = HonamiStoryModel.Instance.DangerLevel;
		if (dangerLevel > 0)
		{
			Nullable config = ConfigHonamiStoryDangerLevelById.GetConfig(dangerLevel, true);
			if (config.HasValue)
			{
				HonamiStoryDangerLevel value = config.Value;
				Dictionary<int, int> dictionary = value.ConsumeItems();
				if (dictionary != null && dictionary.Count > 0)
				{
					using Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
					if (enumerator.MoveNext())
					{
						KeyValuePair<int, int> current = enumerator.Current;
						costItemId = current.Key;
						costNum = current.Value;
					}
				}
			}
		}
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
		list.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_217_ButtonText_0",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.LeaveTower);
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			}
		});
		bool needCost = costItemId > 0 && costNum > 0;
		List<string> list2 = new List<string>();
		if (needCost)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(costItemId);
			string item = itemCountByConfigId.ToString();
			if (itemCountByConfigId < costNum)
			{
				item = $"<color=#c25757>{itemCountByConfigId}</color>";
			}
			list2.Add(item);
			string iconSmall = InventoryConfig.Instance.GetItemConfigData(costItemId).IconSmall;
			string item2 = "<texture=" + iconSmall + "/>";
			list2.Add(item2);
		}
		list.Add(new RewardExploreConfirmButtonData
		{
			ButtonTextId = "ConfirmBox_133_ButtonText_1",
			DescriptionTextId = (needCost ? "Text_RemainText_Text" : null),
			DescriptionArgs = (needCost ? new List<object>(list2) : null),
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = (int _) =>
			{
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				if (needCost)
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.HonamiStoryTowerRestart)
					{
						FunctionMap = { 
						{
							2,
							(Action)(() =>
							{
								//IL_0040: Unknown result type (might be due to invalid IL or missing references)
								if (InventoryModel.Instance.GetItemCountByConfigId(costItemId) < costNum)
								{
									ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_InsufficientBalance");
								}
								else
								{
									SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.Tower);
									InstanceDungeonEntranceController.Instance.RestartInstanceDungeon();
								}
							})
						} }
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				}
				else
				{
					SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.Tower);
					InstanceDungeonEntranceController.Instance.RestartInstanceDungeon();
				}
			}
		});
		List<RewardItemData> list3 = new List<RewardItemData>();
		foreach (RewardItem rewardItem in val.RewardItems)
		{
			RewardItemData item3 = new RewardItemData(rewardItem.Id, rewardItem.Count);
			list3.Add(item3);
		}
		List<IHonamiTowerRecordData> list4 = new List<IHonamiTowerRecordData>();
		list4.Add(new HonamiTowerRecordData
		{
			RecordName = "HonamiStory_EvacuationInterface_5",
			RecordValue = val.DangerLevel.ToString()
		});
		list4.Add(new HonamiTowerRecordData
		{
			RecordName = "HonamiStory_EvacuationInterface_6",
			RecordValue = val.PassFloor.ToString()
		});
		list4.Add(new HonamiTowerRecordData
		{
			RecordName = "HonamiStory_EvacuationInterface_7",
			RecordValue = TimeUtil.Instance.GetTimeString(val.UseTime)
		});
		IHonamiTowerRecordData[] array = new IHonamiTowerRecordData[list4.Count];
		for (int num = 0; num < list4.Count; num++)
		{
			array[num] = list4[num];
		}
		RewardItemData[] array2 = new RewardItemData[list3.Count];
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			array2[num2] = list3[num2];
		}
		HonamiTowerSuccessData honamiTowerSuccessData = new HonamiTowerSuccessData
		{
			RecordItemList = array,
			RewardItemList = array2
		};
		ItemRewardModel.Instance.ClearCurrentRewardData();
		ItemRewardController.Instance.OpenExploreRewardViewNew(new ExploreRewardViewData
		{
			ConfigId = 3031,
			IsSuccess = true,
			ButtonInfoList = list,
			HonamiTowerSuccessData = honamiTowerSuccessData,
			IsBagFull = false
		});
	}

	private void OnLeaveDungeon()
	{
		if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			HonamiStoryModel.Instance.CurTrackTaskData?.GetLevelPlayInfo()?.ResetTrackPriorityOverride();
			HonamiStoryModel.Instance.RemoveBackPack(2);
			HonamiStoryModel.Instance.RemoveBackPack(3);
			FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.HonamiStoryLifeSupport, OnHonamiStoryLifeSupportChanged);
		}
	}

	private void OnEnterDungeon(int _1, int _2)
	{
		if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.HonamiStoryLifeSupport, OnHonamiStoryLifeSupportChanged);
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		if (HonamiStoryModel.Instance.CacheShowSafeLeaveUpdate)
		{
			ShowSafeLeaveUpdate();
		}
		if (HonamiStoryUtil.CheckInHonamiStoryAreaDungeon())
		{
			Log.Instance.Info((ELogModule)287, (ELogAuthor)79, "OnWorldDoneAndCloseLoading 自动追踪第一个未完成的支线任务", default(ReadOnlySpan<(string, object)>));
			HonamiStoryModel.Instance.InitSubQuestTrack();
		}
	}

	private void OnHonamiStoryLifeSupportChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.OnHonamiStoryLifeSupportChanged, oldValue, newValue);
	}

	private void OnHonamiStoryMascotInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryMascotInfoUpdateNotify val = (HonamiStoryMascotInfoUpdateNotify)msg;
		HonamiStoryModel.Instance.GetActivityData().UpdateHonamiStoryMascotDataList((IEnumerable<HonamiStoryMascotInfo>)val.HonamiStoryMascotInfos);
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryMascotUnlockSet) ?? new HashSet<int>();
		foreach (HonamiStoryMascotInfo honamiStoryMascotInfo in val.HonamiStoryMascotInfos)
		{
			if (honamiStoryMascotInfo.Status == 1)
			{
				hashSet.Add(honamiStoryMascotInfo.HonamiStoryMascotId);
			}
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStoryMascotUnlockSet, hashSet);
	}

	public void SendHonamiStoryMascotRewardRequest(int mascotId, Action callback)
	{
		HonamiStoryMascotRewardRequest val = HonamiStoryMascotRewardRequest.Create();
		val.HonamiStoryMascotId = mascotId;
		Net.Instance.Call((ERequestMessageId)29464, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryMascotRewardResponse val2 = (HonamiStoryMascotRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27581);
				}
				else
				{
					HonamiStoryModel.Instance.GetActivityData().GetHonamiStoryMascotData(mascotId).UpdateState(EHonamiStoryCollectState.GotReward);
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryMascotRewardReceive, mascotId);
					callback();
				}
			}
		}), 0);
	}

	private void OnHonamiStoryAreaInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryAreaInfoUpdateNotify val = (HonamiStoryAreaInfoUpdateNotify)msg;
		HonamiStoryModel.Instance.GetActivityData().UpdateHonamiStoryAreaDataList((IEnumerable<HonamiStoryAreaInfo>)val.HonamiStoryAreaInfo);
	}

	public void SendHonamiStoryAreaSecretRewardRequest(int areaSecretId, Action callback)
	{
		HonamiStoryAreaSecretRewardRequest val = HonamiStoryAreaSecretRewardRequest.Create();
		val.AreaSecretId = areaSecretId;
		Net.Instance.Call((ERequestMessageId)27237, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryAreaSecretRewardResponse val2 = (HonamiStoryAreaSecretRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16521);
				}
				else
				{
					HonamiStoryModel.Instance.GetActivityData().GetHonamiStoryAreaData(areaSecretId).UpdateCollectMascotState(EHonamiStoryCollectState.GotReward);
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryAreaSecretRewardReceive, areaSecretId);
					callback();
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CLeaveHonamiDungeon_003Ed__31))]
	public UniTask<bool> LeaveHonamiDungeon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveHonamiDungeon_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveHonamiDungeon_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CanOpenBackpack(EUiViewName viewName, object _)
	{
		return FunctionModel.Instance.IsOpen(10102);
	}

	private void OnHonamiStorySetFormationNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStorySetFormationNotify val = (HonamiStorySetFormationNotify)msg;
		HonamiStoryPlayerBackpackData playerBackpackData = HonamiStoryModel.Instance.GetPlayerBackpackData();
		playerBackpackData.RefreshEquipInfo((IReadOnlyList<HonamiStoryRackInfo>)val.HonamiStoryRackInfos);
		if (val.EquipRack != null)
		{
			playerBackpackData.RefreshGridItemInfo((IEnumerable<HonamiStoryBagItemInfo>)val.EquipRack.HonamiStoryBagItemInfos);
		}
		HonamiStoryModel.Instance.SetQuickAllDirty();
	}

	private void OnHonamiStoryBagInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryBagInfoUpdateNotify updateInfo = (HonamiStoryBagInfoUpdateNotify)msg;
		HonamiStoryModel.Instance.UpdateBackpackInfo(updateInfo);
		HonamiStoryModel.Instance.SetQuickAllDirty();
	}

	[AsyncStateMachine(typeof(_003CSendHonamiStoryBagOperateRequest_003Ed__35))]
	public UniTask<bool> SendHonamiStoryBagOperateRequest(List<HonamiStoryBagUpdateContext> updateContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendHonamiStoryBagOperateRequest_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.updateContext = updateContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendHonamiStoryBagOperateRequest_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestHonamiStoryEquipRole(IEnumerable<int> roleList)
	{
		HonamiStoryEquipRoleRequest val = HonamiStoryEquipRoleRequest.Create();
		val.ActivityId = HonamiStoryModel.Instance.ActivityId;
		val.RoleId.Add(roleList);
		Net.Instance.Call((ERequestMessageId)16975, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryEquipRoleResponse val2 = (HonamiStoryEquipRoleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15617);
				}
				else
				{
					RepeatedField<int> roleId = val2.RoleId;
					HonamiStoryModel.Instance.UpdateRoleList(new List<int>((IEnumerable<int>)roleId));
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryRoleEquipChanged);
					HonamiStoryModel.Instance.SetQuickAllDirty();
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendHonamiStoryPickUpItemRequest_003Ed__37))]
	public UniTask<bool> SendHonamiStoryPickUpItemRequest(int backpackId, HonamiStoryItemDataBase itemData, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSendHonamiStoryPickUpItemRequest_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.backpackId = backpackId;
		obj.itemData = itemData;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendHonamiStoryPickUpItemRequest_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHonamiStoryPickAndEquipRequest_003Ed__38))]
	public UniTask<bool> HonamiStoryPickAndEquipRequest(HonamiStoryItemDataBase itemData, int pos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHonamiStoryPickAndEquipRequest_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemData = itemData;
		obj.pos = pos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHonamiStoryPickAndEquipRequest_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendHonamiStoryDiscardItemRequest(HonamiStoryBagUpdateContext updateContext)
	{
		HonamiStoryDiscardItemRequest request = HonamiStoryDiscardItemRequest.Create();
		request.HonamiStoryBagUpdateContext = updateContext;
		Net.Instance.Call((ERequestMessageId)17006, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryDiscardItemResponse val = (HonamiStoryDiscardItemResponse)msg;
			if (val != null)
			{
				if ((int)val.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 19118);
				}
				else
				{
					bool flag = updateContext.BackPackConfigId == 4;
					if (!flag && updateContext.BackPackConfigId != 3)
					{
						HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(2);
						foreach (HonamiStoryBagUpdateInfo item in updateContext.HonamiStoryBagUpdateInfo)
						{
							HonamiStoryItemDataBase honamiStoryItemDataBase = backPackData?.GetItemDataByInstanceId(item.ItemIncrId);
							if (honamiStoryItemDataBase != null)
							{
								HonamiStoryModel.Instance.ShowDiscardTips(honamiStoryItemDataBase);
								if (honamiStoryItemDataBase.GetItemType() == EHonamiStoryItemType.Plugin)
								{
									flag = true;
									break;
								}
							}
						}
					}
					else
					{
						foreach (HonamiStoryBagUpdateInfo item2 in updateContext.HonamiStoryBagUpdateInfo)
						{
							HonamiStoryItemDataBase equipItemDataByIncId = HonamiStoryModel.Instance.GetEquipItemDataByIncId(item2.ItemIncrId);
							if (equipItemDataByIncId != null)
							{
								HonamiStoryModel.Instance.ShowDiscardTips(equipItemDataByIncId);
							}
						}
					}
					HonamiStoryModel.Instance.UpdateBackPackContext(new List<HonamiStoryBagUpdateContext> { request.HonamiStoryBagUpdateContext });
					EventSystem.Instance.Emit<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, updateContext);
					if (flag)
					{
						HonamiStoryModel.Instance.SetQuickAllDirty();
					}
				}
			}
		}), 0);
	}

	private void OnHonamiStoryBagSizeUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		MapField<int, int> bagSize = ((HonamiStoryBagSizeUpdateNotify)msg).BagSize;
		HonamiStoryModel.Instance.UpdateBackpackSize(new Dictionary<int, int>((IDictionary<int, int>)bagSize));
	}

	[AsyncStateMachine(typeof(_003CRequestHonamiStoryUnlockSlot_003Ed__41))]
	public UniTask<bool> RequestHonamiStoryUnlockSlot(HonamiStoryRoleEquipSlotData slotData, int rolePos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestHonamiStoryUnlockSlot_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.slotData = slotData;
		obj.rolePos = rolePos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestHonamiStoryUnlockSlot_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestHonamiStoryQuickUnloadAll_003Ed__42))]
	public UniTask<bool> RequestHonamiStoryQuickUnloadAll(List<HonamiStoryItemDataBase> itemList, HashSet<int> posList, EHonamiStoryBackpack backpack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestHonamiStoryQuickUnloadAll_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemList = itemList;
		obj.posList = posList;
		obj.backpack = backpack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestHonamiStoryQuickUnloadAll_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnHonamiStoryPermanentTaskInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryResidentTaskInfoUpdateNotify val = (HonamiStoryResidentTaskInfoUpdateNotify)msg;
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		activityData.UpdatePermanentTaskDataList((IEnumerable<ConditionTask>)val.ConditionTasks);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
	}

	public void SendHonamiStoryPermanentTaskRewardRequest(List<int> taskIds, Action callback)
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		HonamiStoryResidentTaskRewardRequest val = HonamiStoryResidentTaskRewardRequest.Create();
		val.ActivityId = activityData.Id;
		val.ResidentTaskIds.Add((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)23885, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryResidentTaskRewardResponse val2 = (HonamiStoryResidentTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17098);
				}
				else
				{
					foreach (int taskId in taskIds)
					{
						activityData.GetPermanentTaskData(taskId).UpdateState(EActivityTaskState.FinishedAndClaimed);
					}
					callback();
				}
			}
		}), 0);
	}

	private void OnHonamiStoryLimitTaskInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryLimitTaskInfoUpdateNotify val = (HonamiStoryLimitTaskInfoUpdateNotify)msg;
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		activityData.UpdateLimitTaskDataList((IEnumerable<ConditionTask>)val.ConditionTasks);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
	}

	public void SendHonamiStoryLimitTaskRewardRequest(List<int> taskIds, Action callback)
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		HonamiStoryLimitTaskRewardRequest val = HonamiStoryLimitTaskRewardRequest.Create();
		val.ActivityId = activityData.Id;
		val.LimitTaskIds.Add((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)27219, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryLimitTaskRewardResponse val2 = (HonamiStoryLimitTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21739);
				}
				else
				{
					foreach (int taskId in taskIds)
					{
						activityData.GetLimitTaskData(taskId).UpdateState(EActivityTaskState.FinishedAndClaimed);
					}
					callback();
				}
			}
		}), 0);
	}

	public void OnHonamiStoryScoreRewardInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryScoreRewardInfoUpdateNotify val = (HonamiStoryScoreRewardInfoUpdateNotify)msg;
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		activityData.UpdateScoreRewardDataList((IEnumerable<HonamiStoryScoreRewardInfo>)val.HonamiStoryScoreRewardInfos);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
	}

	public void SendHonamiStoryScoreRewardRequest(List<int> scoreRewardIds, Action callback)
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		HonamiStoryScoreRewardRequest val = HonamiStoryScoreRewardRequest.Create();
		val.ActivityId = activityData.Id;
		val.ScoreRewardId.Add((IEnumerable<int>)scoreRewardIds);
		Net.Instance.Call((ERequestMessageId)16156, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryScoreRewardResponse val2 = (HonamiStoryScoreRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23826);
				}
				else
				{
					HonamiStoryActivityData activityData2 = HonamiStoryModel.Instance.GetActivityData();
					foreach (int scoreRewardId in scoreRewardIds)
					{
						activityData2.GetScoreRewardData(scoreRewardId).UpdateState(EHonamiStoryCollectState.GotReward);
					}
					callback();
				}
			}
		}), 0);
	}

	private void OnHonamiStoryAddWeaponNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryAddWeaponNotify val = (HonamiStoryAddWeaponNotify)msg;
		HonamiStoryModel.Instance.UpdateWeaponDataList((IEnumerable<int>)val.WeaponIds);
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (int weaponId in val.WeaponIds)
		{
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet) ?? new HashSet<int>();
			hashSet.Add(weaponId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet, hashSet);
			HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(weaponId);
			if (weaponData != null && weaponData.IsShowReward)
			{
				RewardItemData item = new RewardItemData(weaponId, 1);
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			OpenHonamiWeaponRewardView(list);
		}
	}

	public void SendHonamiStoryWeaponDressRequest(int selectWeaponId, int selectPosition, Action callback)
	{
		HonamiStoryWeaponDressRequest val = HonamiStoryWeaponDressRequest.Create();
		val.WeaponItemId = selectWeaponId;
		val.RackIndex = selectPosition;
		val.ActivityId = HonamiStoryModel.Instance.ActivityId;
		Net.Instance.Call((ERequestMessageId)22435, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryWeaponDressResponse val2 = (HonamiStoryWeaponDressResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16832);
				}
				else
				{
					int weaponItemId = val2.WeaponItemId;
					int rackIndex = val2.RackIndex;
					HonamiStoryRoleEquipData weaponEquipState = HonamiStoryModel.Instance.GetWeaponEquipState(weaponItemId);
					if (weaponEquipState != null)
					{
						int position = weaponEquipState.GetPosition();
						int weaponId = HonamiStoryModel.Instance.GetRoleEquipDataByPosition(rackIndex)?.GetWeaponId() ?? 0;
						HonamiStoryModel.Instance.UpdateWeaponByPosition(weaponId, position);
					}
					HonamiStoryModel.Instance.UpdateWeaponByPosition(weaponItemId, rackIndex);
					callback();
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryRoleEquipChanged);
					HonamiStoryModel.Instance.SetQuickAllDirty();
				}
			}
		}), 0);
	}

	private void OnHonamiStoryItemCollectionInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryItemCollectionInfoUpdateNotify val = (HonamiStoryItemCollectionInfoUpdateNotify)msg;
		HonamiStoryModel.Instance.GetActivityData().UpdateItemCollectionDataList((IEnumerable<HonamiStoryItemCollectionInfo>)val.HonamiStoryItemCollectionInfos);
	}

	public void SendHonamiStoryItemEnterRequest(bool isTower, int dangerLv, bool isBuy)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		int count = activityData.GetHonamiStoryAreaDataList().Count;
		if (!isTower && dangerLv <= count && !activityData.GetHonamiStoryAreaData(dangerLv).IsAreaCanEnter)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_LevelUnlockedPrompt");
			return;
		}
		HonamiStoryEnterCtx honamiStoryEnterCtx = new HonamiStoryEnterCtx
		{
			IsUpTower = isTower,
			DangerLevel = dangerLv,
			BuySafeLeave = isBuy,
			ActivityId = activityData.Id
		};
		InstanceDungeonModel.Instance.InstanceEnterContentText.HonamiStoryEnterCtx = honamiStoryEnterCtx;
		int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
		int areaInstId = activityData.AreaInstId;
		List<int> roleIds = new List<int>(allRoleIdList);
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(areaInstId, roleIds), (Action<bool>)((bool value) =>
		{
			HonamiStoryModel.Instance.SetQuickAllDirty();
		}));
	}

	public void SendHonamiStoryItemCollectionRequest(List<int> itemCollectionIdList)
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		HonamiStoryItemCollectionRequest val = HonamiStoryItemCollectionRequest.Create();
		val.HonamiStoryItemCollectionId.Add((IEnumerable<int>)itemCollectionIdList);
		val.ActivityId = activityData.Id;
		Net.Instance.Call((ERequestMessageId)20247, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryItemCollectionResponse val2 = (HonamiStoryItemCollectionResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29280);
				}
				else if (val2.HonamiStoryItemCollectionId.Count > 0)
				{
					foreach (int item in val2.HonamiStoryItemCollectionId)
					{
						activityData.GetItemCollectionData(item).UpdateState(EHonamiStoryCollectState.GotReward);
					}
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryItemCollectGetReward);
				}
			}
		}), 0);
	}

	public void SendHonamiStoryActivateTalentRequest(int talentId, Action callback)
	{
		HonamiStoryActivateTalentRequest val = HonamiStoryActivateTalentRequest.Create();
		val.TalentId = talentId;
		Net.Instance.Call((ERequestMessageId)17650, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivateTalentResponse val2 = (HonamiStoryActivateTalentResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29643);
				}
				else
				{
					callback();
				}
			}
		}), 0);
	}

	private void OnHonamiStoryTalentInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryTalentInfoUpdateNotify val = (HonamiStoryTalentInfoUpdateNotify)msg;
		HonamiStoryModel.Instance.RefreshTalentInfos((IReadOnlyList<HonamiStoryTalentInfo>)val.HonamiStoryTalentInfos);
		EventSystem.Instance.Emit(EEventName.OnHonamiStoryTechNodeLevelUpdate);
	}

	private void OnHonamiStoryTotalRevenueNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryTotalRevenueNotify val = (HonamiStoryTotalRevenueNotify)msg;
		HonamiStoryModel.Instance.SetTotalRevenueInternal(val.TotalRevenue);
	}

	private void OnHonamiStoryAreaTaskInfoRefreshNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryAreaTaskInfoRefreshNotify val = (HonamiStoryAreaTaskInfoRefreshNotify)msg;
		HonamiStoryModel.Instance.GetActivityData().InitSubQuestTaskDataList((IReadOnlyList<ConditionTask>)val.ConditionTasks);
	}

	private void OnHonamiStoryAreaTaskInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryAreaTaskInfoUpdateNotify val = (HonamiStoryAreaTaskInfoUpdateNotify)msg;
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		activityData.UpdateSubQuestTaskDataList((IEnumerable<ConditionTask>)val.ConditionTasks);
		foreach (ConditionTask conditionTask in val.ConditionTasks)
		{
			HonamiStorySubQuestData subQuestTaskData = activityData.GetSubQuestTaskData(conditionTask.Id);
			if (subQuestTaskData != null && subQuestTaskData.IsFinished())
			{
				UiManager.Instance.OpenView(EUiViewName.HonamiStoryQuestFinishView, subQuestTaskData);
				HonamiStoryModel.Instance.InitSubQuestTrack();
			}
		}
	}

	private void OnHonamiStoryRoleUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryRoleUpdateNotify val = (HonamiStoryRoleUpdateNotify)msg;
		HonamiStoryModel.Instance.GetPlayerBackpackData().RefreshRoleInfo((IReadOnlyList<int>)val.RoleId);
	}

	private void OnHonamiStoryLifeSupportNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryLifeSupportNotify val = (HonamiStoryLifeSupportNotify)msg;
		HonamiStoryModel.Instance.GetPlayerData().SetLifeSupportLevel(val.LifeSupportLevel);
		EventSystem.Instance.Emit(EEventName.OnHonamiStoryLifeSupportLevelUp);
	}

	private void OnHonamiStoryTopInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		HonamiStoryTopInfoNotify val = (HonamiStoryTopInfoNotify)msg;
		HonamiStoryModel.Instance.GetActivityData().RefreshTowerData((IEnumerable<HonamiStoryTopInfo>)val.HonamiStoryTopInfos);
	}

	[AsyncStateMachine(typeof(_003CRequestHonamiStoryLifeSupportUp_003Ed__62))]
	public UniTask<bool> RequestHonamiStoryLifeSupportUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestHonamiStoryLifeSupportUp_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestHonamiStoryLifeSupportUp_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSwitchItem_003Ed__63))]
	public UniTask<bool> RequestSwitchItem(HonamiStoryItemDataBase itemData, HonamiStoryItemDataBase? exchangeItemData, int position, int equipPosition, EHonamiStoryBackpack sourceBag, EHonamiStoryBackpack targetBag)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSwitchItem_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemData = itemData;
		obj.exchangeItemData = exchangeItemData;
		obj.position = position;
		obj.equipPosition = equipPosition;
		obj.sourceBag = sourceBag;
		obj.targetBag = targetBag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSwitchItem_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSwitchInSameBag_003Ed__64))]
	public UniTask<bool> RequestSwitchInSameBag(HonamiStoryItemDataBase itemData, int position, EHonamiStoryBackpack bag)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSwitchInSameBag_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemData = itemData;
		obj.position = position;
		obj.bag = bag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSwitchInSameBag_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEquipFromPickUpBox_003Ed__65))]
	public UniTask<bool> RequestEquipFromPickUpBox(HonamiStoryItemDataBase itemData, HonamiStoryItemDataBase exchangeItemData, int equipPosition, int bagPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEquipFromPickUpBox_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemData = itemData;
		obj.exchangeItemData = exchangeItemData;
		obj.equipPosition = equipPosition;
		obj.bagPosition = bagPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEquipFromPickUpBox_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestDiscardItem(HonamiStoryItemDataBase itemData, EHonamiStoryBackpack sourceBag)
	{
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = (int)sourceBag;
		HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(itemData);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
		SendHonamiStoryDiscardItemRequest(val);
	}

	[AsyncStateMachine(typeof(_003CRequestHonamiStorySellItem_003Ed__67))]
	public UniTask<bool> RequestHonamiStorySellItem(List<IHonamiStoryItemSellInfo> itemInfoList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestHonamiStorySellItem_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemInfoList = itemInfoList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestHonamiStorySellItem_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestHonamiStoryLockItem_003Ed__68))]
	public UniTask<bool> RequestHonamiStoryLockItem(int itemUid, EHonamiStoryBackpack backType, bool isLock)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestHonamiStoryLockItem_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemUid = itemUid;
		obj.backType = backType;
		obj.isLock = isLock;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestHonamiStoryLockItem_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenHonamiWeaponRewardView(List<RewardItemData> rewardItemDataList)
	{
		RewardData<ICommonRewardInfo> rewardData = ItemRewardModel.Instance.RefreshCommonRewardDataFromConfig(1009, EUiViewName.HonamiWeaponRewardView, rewardItemDataList);
		if (rewardData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiWeaponRewardView, rewardData);
		}
	}

	public static HonamiStoryController GetOrCreateInstance()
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
		_Instance = new HonamiStoryController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HonamiStoryController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
