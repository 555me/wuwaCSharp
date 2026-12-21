using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.HonamiStory.Data;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

[Model(0)]
public class HonamiStoryModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoPickUpLogic_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IPickUpItemInfo info;

		public HonamiStoryModel _003C_003E4__this;

		private HonamiStoryItemDataBase _003CitemDataBase_003E5__2;

		private Entity _003Centity_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryModel honamiStoryModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				}
				if (num != 1)
				{
					_003CitemDataBase_003E5__2 = info.ItemData;
					HonamiStoryBackpackData backPackData = honamiStoryModel.GetBackPackData(2);
					IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(backPackData.GetEmptyGridSet(), _003CitemDataBase_003E5__2, backPackData.GetWidthCount());
					_003CitemDataBase_003E5__2.SetIsDragCross(honamiStoryAvailablePosInfo.IsCross);
					EventSystem.Instance.Emit(EEventName.OnPickUpHonamiStoryItem, _003CitemDataBase_003E5__2);
					_003Centity_003E5__3 = info.EntitySelf;
					if (honamiStoryAvailablePosInfo.Position >= 0)
					{
						val = honamiStoryModel.PickUpFromWorld(_003CitemDataBase_003E5__2, honamiStoryAvailablePosInfo.Position).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoPickUpLogic_003Ed__122>(ref val, ref this);
							return;
						}
						goto IL_00fd;
					}
					if (_003CitemDataBase_003E5__2.GetItemType() != EHonamiStoryItemType.Plugin)
					{
						goto IL_01e7;
					}
					val = honamiStoryModel.TryQuickEquipOnEmpty(_003CitemDataBase_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoPickUpLogic_003Ed__122>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					goto IL_01e7;
				}
				_003CitemDataBase_003E5__2.SetNewInBackpack(value: true);
				honamiStoryModel.AddHonamiStoryItemNewGetTipsList(_003CitemDataBase_003E5__2);
				honamiStoryModel.PickedEntityId.Add(((ObjectBase)_003Centity_003E5__3).Id);
				result = true;
				goto end_IL_000e;
				IL_00fd:
				bool result2 = val.GetResult();
				_003CitemDataBase_003E5__2.SetNewInBackpack(value: true);
				honamiStoryModel.AddHonamiStoryItemNewGetTipsList(_003CitemDataBase_003E5__2);
				honamiStoryModel.PickedEntityId.Add(((ObjectBase)_003Centity_003E5__3).Id);
				result = result2;
				goto end_IL_000e;
				IL_01e7:
				_003Centity_003E5__3.CheckGetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "HonamiStoryPickUp");
				honamiStoryModel.ClearPickUpQueue();
				if (FunctionModel.Instance.IsOpen(10102))
				{
					FunctionController.Instance.OpenFunctionRelateView(EFunctionType.HonamiStoryBackpack);
				}
				honamiStoryModel.PickedEntityId.Clear();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemDataBase_003E5__2 = null;
				_003Centity_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemDataBase_003E5__2 = null;
			_003Centity_003E5__3 = null;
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
	private struct _003CExecutePickUp_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryModel _003C_003E4__this;

		public IPickUpItemInfo info;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryModel honamiStoryModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = honamiStoryModel.DoPickUpLogic(info).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecutePickUp_003Ed__121>(ref val, ref this);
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
				honamiStoryModel.PickUpTime = Time.Instance.Now;
				if (!result)
				{
					info.EntitySelf.CheckGetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "HonamiStoryPickUp");
					honamiStoryModel.PickUpItemDataQueue.Insert(0, info);
				}
				honamiStoryModel.OnPickUpEnd();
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
	private struct _003CPickUpFromWorld_003Ed__134 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public int position;

		public HonamiStoryModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryModel honamiStoryModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (itemData.GetItemType() == EHonamiStoryItemType.Normal)
					{
						val = HonamiStoryController.Instance.SendHonamiStoryPickUpItemRequest(2, itemData, position).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPickUpFromWorld_003Ed__134>(ref val, ref this);
							return;
						}
						goto IL_009b;
					}
					honamiStoryModel.SetQuickAllDirty();
					val = honamiStoryModel.TryQuickEquipOnEmpty(itemData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPickUpFromWorld_003Ed__134>(ref val, ref this);
						return;
					}
					goto IL_010d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0181:
					if (!val.GetResult())
					{
						val = HonamiStoryController.Instance.SendHonamiStoryPickUpItemRequest(2, itemData, position).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPickUpFromWorld_003Ed__134>(ref val, ref this);
							return;
						}
						break;
					}
					result = true;
					goto end_IL_000e;
					IL_010d:
					if (!val.GetResult())
					{
						val = honamiStoryModel.TryQuickEquipInstead(itemData, position).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPickUpFromWorld_003Ed__134>(ref val, ref this);
							return;
						}
						goto IL_0181;
					}
					result = true;
					goto end_IL_000e;
					IL_009b:
					result = val.GetResult();
					goto end_IL_000e;
				}
				result = val.GetResult();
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
	private struct _003CSellSingleItem_003Ed__140 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public EHonamiStoryBackpack backpack;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0110;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				HonamiStoryItemSellInfo info = new HonamiStoryItemSellInfo
				{
					ItemData = itemData,
					BackpackType = backpack
				};
				if (!itemData.IsLock())
				{
					if (itemData.GetQuality() >= 4)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.HonamiStoryQualitySellConfirm);
						CustomPromise<bool> promise = new CustomPromise<bool>();
						confirmBoxDataNew.FunctionMap.Add(2, () =>
						{
							//IL_002c: Unknown result type (might be due to invalid IL or missing references)
							//IL_0050: Unknown result type (might be due to invalid IL or missing references)
							HonamiStoryController instance = HonamiStoryController.Instance;
							int num2 = 1;
							List<IHonamiStoryItemSellInfo> list = new List<IHonamiStoryItemSellInfo>(num2);
							CollectionsMarshal.SetCount(list, num2);
							Span<IHonamiStoryItemSellInfo> span = CollectionsMarshal.AsSpan(list);
							int index = 0;
							span[index] = info;
							UniTaskExtensions.ContinueWith<bool>(instance.RequestHonamiStorySellItem(list), (Action<bool>)((bool result2) =>
							{
								promise.SetResult(result2);
							}));
						});
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
						val = promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSellSingleItem_003Ed__140>(ref val, ref this);
							return;
						}
						goto IL_0110;
					}
					val = HonamiStoryController.Instance.RequestHonamiStorySellItem(new List<IHonamiStoryItemSellInfo>(1) { info }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSellSingleItem_003Ed__140>(ref val, ref this);
						return;
					}
					goto IL_018b;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_ShowTips_CantSellLockItem");
				result = false;
				goto end_IL_0007;
				IL_018b:
				result = val.GetResult();
				goto end_IL_0007;
				IL_0110:
				result = val.GetResult();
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
	private struct _003CTryQuickEquipInstead_003Ed__138 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryModel _003C_003E4__this;

		public HonamiStoryItemDataBase itemDataBase;

		public int position;

		private int _003CequipPosition_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryModel honamiStoryModel = _003C_003E4__this;
			bool result;
			try
			{
				bool flag;
				Awaiter<bool> val2;
				if (num != 0)
				{
					(int, HonamiStoryItemDataBase) tuple = honamiStoryModel.CheckCanEquipInstead(itemDataBase);
					_003CequipPosition_003E5__2 = tuple.Item1;
					HonamiStoryItemDataBase item = tuple.Item2;
					HonamiStoryBackpackData backPackData = honamiStoryModel.GetBackPackData(3);
					flag = false;
					if (_003CequipPosition_003E5__2 == -1)
					{
						goto IL_0114;
					}
					HonamiStoryPosInfo val = HonamiStoryPosInfo.Create();
					val.Position = 0;
					val.IsCross = false;
					itemDataBase.UpdatePositionInfo(val);
					backPackData.PushItemData(itemDataBase);
					val2 = HonamiStoryController.Instance.RequestEquipFromPickUpBox(itemDataBase, item, _003CequipPosition_003E5__2, position).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryQuickEquipInstead_003Ed__138>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = val2.GetResult();
				if (flag)
				{
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryPickUpAutoEquip, _003CequipPosition_003E5__2);
				}
				goto IL_0114;
				IL_0114:
				result = flag;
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
	private struct _003CTryQuickEquipOnEmpty_003Ed__136 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryModel _003C_003E4__this;

		public HonamiStoryItemDataBase itemDataBase;

		private int _003Cpos_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryModel honamiStoryModel = _003C_003E4__this;
			bool result;
			try
			{
				bool flag;
				Awaiter<bool> val;
				if (num != 0)
				{
					_003Cpos_003E5__2 = honamiStoryModel.CheckCanEquipOnEmpty(itemDataBase);
					flag = false;
					if (_003Cpos_003E5__2 == -1)
					{
						goto IL_00d8;
					}
					honamiStoryModel.SetQuickAllDirty();
					honamiStoryModel.GetBackPackData(3).PushItemData(itemDataBase);
					val = HonamiStoryController.Instance.HonamiStoryPickAndEquipRequest(itemDataBase, _003Cpos_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryQuickEquipOnEmpty_003Ed__136>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = val.GetResult();
				if (flag)
				{
					EventSystem.Instance.Emit(EEventName.OnHonamiStoryPickUpAutoEquip, _003Cpos_003E5__2);
				}
				goto IL_00d8;
				IL_00d8:
				result = flag;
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

	public int ActivityId;

	public HonamiStoryQuickEquipAllManager QuickAllManager = new HonamiStoryQuickEquipAllManager();

	protected HonamiStoryBackpackLogicController? CurBackpackLogicController;

	private HonamiStoryGamepadLogicController? CurGamepadLogicController;

	protected List<IPickUpItemInfo> PickUpItemDataQueue = new List<IPickUpItemInfo>();

	protected double PickUpTime;

	protected bool IsPickingUp;

	public HashSet<int> PickedEntityId = new HashSet<int>();

	public readonly FRotator NormalRotation = Rotator.Create(0f, 0f, 0f).ToUeRotator();

	public readonly FRotator TransRotation = Rotator.Create(0f, 90f, 0f).ToUeRotator();

	protected bool IsLastPickUpViewDirty;

	public bool CanSafeLeave;

	public bool CacheShowSafeLeaveUpdate;

	public int PollutionLevel;

	public int PollutionMaxLevel;

	public float PollutionStarTime;

	public Dictionary<int, IHonamiStoryPollution>? PollutionLevelMap;

	public int PollutionWarningLevel;

	public int PollutionDangerLevel;

	public int MonsterBaseEnhanceLevel;

	public int DangerLevel;

	public int MonsterLevelSafeOffset;

	public int MonsterLevelDangerOffset;

	public int? ScanMarkId;

	public HashSet<int> ScanMarkItemIds = new HashSet<int>();

	public int CurrentUnlockFogId;

	public int CurAreaId;

	private IHonamiStoryLoadingData? MainTaskParam;

	private IHonamiStoryLoadingData? GamePlayParam;

	private HonamiStoryActivityData? ActivityData;

	public HonamiStoryPlayerData PlayerData = HonamiStoryPlayerData.Create();

	private HonamiStoryPlayerBackpackData PlayerBackpackData;

	private readonly Dictionary<int, HonamiStoryWeaponData> WeaponDataMap = new Dictionary<int, HonamiStoryWeaponData>();

	public int LastRecordRevenue;

	private int TotalRevenueInternal;

	private HonamiStoryBackpackData? WareHouseBackpackData;

	private readonly Dictionary<int, HonamiStoryTechNodeData> TechNodeDataMap = new Dictionary<int, HonamiStoryTechNodeData>();

	private readonly Dictionary<int, HonamiStoryTechAreaData> TechAreaDataMap = new Dictionary<int, HonamiStoryTechAreaData>();

	public HonamiStoryTechNodeData? CurrentSelectNode;

	public HonamiStoryTechnologyNodeItem? CurrentSelectNodeItem;

	public Dictionary<int, int> RoleParentMap = new Dictionary<int, int>();

	public Dictionary<int, HonamiStoryItemDataBase> ItemDataMap = new Dictionary<int, HonamiStoryItemDataBase>();

	public Dictionary<int, CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData> WeaponSuitMap = new Dictionary<int, CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData>();

	public int[] AddLevel = new int[2] { -1, -1 };

	public HonamiStoryQuestDataBase? CurTrackTaskData;

	private readonly Dictionary<EHonamiStoryQuestType, List<HonamiStoryQuestDataBase>> QuestDataMapCache = new Dictionary<EHonamiStoryQuestType, List<HonamiStoryQuestDataBase>>();

	private readonly Dictionary<int, HonamiStoryBackpackData> BackpackDataMap = new Dictionary<int, HonamiStoryBackpackData>();

	private readonly Comparison<HonamiStoryItemDataBase> NormalSort = (HonamiStoryItemDataBase a, HonamiStoryItemDataBase b) =>
	{
		if (a.IsLock() != b.IsLock())
		{
			if (!a.IsLock())
			{
				return 1;
			}
			return -1;
		}
		int num = a.GetGridHeight() * a.GetGridWidth();
		int num2 = b.GetGridHeight() * b.GetGridWidth();
		if (num != num2)
		{
			return num2 - num;
		}
		if (a.GetSubType() != b.GetSubType())
		{
			return b.GetSubType() - a.GetSubType();
		}
		if (a.GetQuality() != b.GetQuality())
		{
			return b.GetQuality() - a.GetQuality();
		}
		return (a.GetItemId() != b.GetItemId()) ? (a.GetItemId() - b.GetItemId()) : (a.GetIncId() - b.GetIncId());
	};

	private readonly Comparison<HonamiStoryItemDataBase> PluginSort = (HonamiStoryItemDataBase a, HonamiStoryItemDataBase b) =>
	{
		if (a.IsLock() != b.IsLock())
		{
			if (!a.IsLock())
			{
				return 1;
			}
			return -1;
		}
		if (a.GetSubType() != b.GetSubType())
		{
			return b.GetSubType() - a.GetSubType();
		}
		if (a.GetQuality() != b.GetQuality())
		{
			return b.GetQuality() - a.GetQuality();
		}
		return (a.GetItemId() != b.GetItemId()) ? (a.GetItemId() - b.GetItemId()) : (a.GetIncId() - b.GetIncId());
	};

	private static HonamiStoryModel? _Instance;

	public int TotalRevenue
	{
		get
		{
			if (TotalRevenueInternal >= 99999999)
			{
				return 99999999;
			}
			return TotalRevenueInternal;
		}
	}

	public HonamiStoryTechAreaData[] GetTechAreaDataList
	{
		get
		{
			List<HonamiStoryTechAreaData> list = new List<HonamiStoryTechAreaData>();
			foreach (KeyValuePair<int, HonamiStoryTechAreaData> item in TechAreaDataMap)
			{
				if (item.Key != 0)
				{
					list.Add(item.Value);
				}
			}
			return list.ToArray();
		}
	}

	public static HonamiStoryModel Instance => _Instance;

	protected override bool OnInit()
	{
		ActivityData = null;
		ItemDataMap.Clear();
		AddOpenViewCheck();
		return true;
	}

	protected override bool OnClear()
	{
		QuestDataMapCache.Clear();
		RemoveOpenViewCheck();
		return true;
	}

	private void AddOpenViewCheck()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.HonamiStoryBackpackView, HonamiStoryController.Instance.CanOpenBackpack, "HonamiStoryController.CanOpenView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.HonamiStoryPickUpBackpackView, HonamiStoryController.Instance.CanOpenBackpack, "HonamiStoryController.CanOpenView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.HonamiStoryPickUpMobileView, HonamiStoryController.Instance.CanOpenBackpack, "HonamiStoryController.CanOpenView");
	}

	private void RemoveOpenViewCheck()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.HonamiStoryBackpackView, HonamiStoryController.Instance.CanOpenBackpack);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.HonamiStoryPickUpBackpackView, HonamiStoryController.Instance.CanOpenBackpack);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.HonamiStoryPickUpMobileView, HonamiStoryController.Instance.CanOpenBackpack);
	}

	protected override bool OnLeaveLevel()
	{
		CurTrackTaskData = null;
		CanSafeLeave = false;
		CacheShowSafeLeaveUpdate = false;
		PollutionLevel = 0;
		PollutionMaxLevel = 0;
		PollutionStarTime = 0f;
		PollutionLevelMap?.Clear();
		PollutionWarningLevel = 0;
		PollutionDangerLevel = 0;
		PollutionLevelMap = null;
		MonsterBaseEnhanceLevel = 0;
		DangerLevel = 0;
		MapModel.Instance.ClearHonamiScanMarkInfo();
		return true;
	}

	public void SetActivityData(HonamiStoryActivityData activityData)
	{
		ActivityData = activityData;
		QuestDataMapCache.Clear();
	}

	public HonamiStoryActivityData? GetActivityData(bool needErrorLog = true)
	{
		if (ActivityData == null)
		{
			if (needErrorLog)
			{
				Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "HonamiStoryActivityData is undefined", default(ReadOnlySpan<(string, object)>));
			}
			return null;
		}
		return ActivityData;
	}

	public HonamiStoryPlayerData GetPlayerData()
	{
		return PlayerData;
	}

	public void InitActivityInfo(int activityId, HonamiStoryActivityInfo activityInfo)
	{
		ActivityId = activityId;
		InitPlayerInfo(activityId, activityInfo.HonamiStoryPlayerBagInfo);
		InitBackPackInfo(activityInfo.HonamiStoryPlayerBagInfo.Warehouse);
		InitTechNodeData();
		RefreshTalentInfos((IReadOnlyList<HonamiStoryTalentInfo>)activityInfo.HonamiStoryTalentInfos);
		UpdateLiefSupport(activityInfo.LifeSupportLevel);
	}

	public void UpdateActivityInfo(int activityId, HonamiStoryActivityInfo activityInfo)
	{
		UpdatePlayerInfo(activityId, activityInfo.HonamiStoryPlayerBagInfo);
		UpdateBackPackInfo(activityInfo.HonamiStoryPlayerBagInfo.Warehouse);
		RefreshTalentInfos((IReadOnlyList<HonamiStoryTalentInfo>)activityInfo.HonamiStoryTalentInfos);
		UpdateLiefSupport(activityInfo.LifeSupportLevel);
	}

	private void UpdateLiefSupport(int curLevel)
	{
		PlayerData.SetLifeSupportLevel(curLevel);
	}

	private void InitPlayerInfo(int activityId, HonamiStoryPlayerBagInfo? playerInfo)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (playerInfo == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "InitPlayerBagInfo 无效playerInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PlayerBackpackData = new HonamiStoryPlayerBackpackData();
		PlayerBackpackData.Init(playerInfo);
		foreach (HonamiStoryWeapon honamiStoryWeaponConfig in HonamiStoryConfig.Instance.GetHonamiStoryWeaponConfigList(activityId))
		{
			HonamiStoryWeapon current = honamiStoryWeaponConfig;
			HonamiStoryWeaponData value = new HonamiStoryWeaponData(current.Id);
			WeaponDataMap[current.Id] = value;
		}
		UpdateWeaponDataList((IEnumerable<int>)playerInfo.UnlockWeapon);
	}

	private void UpdatePlayerInfo(int activityId, HonamiStoryPlayerBagInfo? playerInfo)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (playerInfo == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "InitPlayerBagInfo 无效playerInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PlayerBackpackData.RefreshEquipInfo((IReadOnlyList<HonamiStoryRackInfo>)playerInfo.HonamiStoryRackInfos);
		if (playerInfo.EquipRack != null)
		{
			PlayerBackpackData.RefreshGridItemInfo((IEnumerable<HonamiStoryBagItemInfo>)playerInfo.EquipRack.HonamiStoryBagItemInfos);
		}
		foreach (HonamiStoryWeapon honamiStoryWeaponConfig in HonamiStoryConfig.Instance.GetHonamiStoryWeaponConfigList(activityId))
		{
			HonamiStoryWeapon current = honamiStoryWeaponConfig;
			HonamiStoryWeaponData value = new HonamiStoryWeaponData(current.Id);
			WeaponDataMap[current.Id] = value;
		}
		UpdateWeaponDataList((IEnumerable<int>)playerInfo.UnlockWeapon);
	}

	public void UpdateRoleList(List<int> roleList)
	{
		PlayerBackpackData.RefreshRoleInfo(roleList);
	}

	public void UpdateRoleByPosition(int roleId, int position)
	{
		PlayerBackpackData.RefreshRoleInfoByPosition(roleId, position);
	}

	public void UpdateWeaponByPosition(int weaponId, int position)
	{
		PlayerBackpackData.RefreshWeaponInfoByPosition(weaponId, position);
	}

	public void UpdatePlayerBackPack(HonamiStoryBagUpdateContext updateContext)
	{
		PlayerBackpackData.UpdateByContext((IEnumerable<HonamiStoryBagUpdateInfo>)updateContext.HonamiStoryBagUpdateInfo);
	}

	public HonamiStoryPlayerBackpackData GetPlayerBackpackData()
	{
		return PlayerBackpackData;
	}

	public int[] GetAllRoleIdList()
	{
		List<int> list = new List<int>();
		foreach (HonamiStoryRoleEquipData roleEquipData in PlayerBackpackData.GetRoleEquipDataList())
		{
			list.Add(roleEquipData.GetRoleId());
		}
		return list.ToArray();
	}

	public HonamiStoryRoleEquipData? GetRoleItemDataByPosition(int position)
	{
		return PlayerBackpackData.GetRoleItemDataByPosition(position);
	}

	public HonamiStoryRoleEquipData? GetRoleEquipDataByPosition(int position)
	{
		return PlayerBackpackData.GetRoleEquipDataByPosition(position);
	}

	public HonamiStoryRoleEquipData? GetRoleEquipDataByRoleId(int roleId)
	{
		return PlayerBackpackData.GetRoleEquipDataByRoleId(roleId);
	}

	public HonamiStoryItemDataBase? GetEquipItemDataByIncId(int incId)
	{
		foreach (HonamiStoryRoleEquipData roleEquipData in PlayerBackpackData.GetRoleEquipDataList())
		{
			foreach (HonamiStoryRoleEquipSlotData slot in roleEquipData.GetSlotList())
			{
				HonamiStoryEquipItemData itemData = slot.GetItemData();
				if (itemData != null && itemData.GetIncId() == incId)
				{
					return itemData;
				}
			}
		}
		return null;
	}

	public EHonamiStoryWeaponType[] GetWeaponTypeList()
	{
		HashSet<EHonamiStoryWeaponType> hashSet = new HashSet<EHonamiStoryWeaponType>();
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		foreach (HonamiStoryWeaponData value in WeaponDataMap.Values)
		{
			if (flag)
			{
				if (GetWeaponEquipState(value.WeaponId) != null)
				{
					hashSet.Add(value.WeaponType);
				}
			}
			else
			{
				hashSet.Add(value.WeaponType);
			}
		}
		List<EHonamiStoryWeaponType> list = new List<EHonamiStoryWeaponType>();
		foreach (EHonamiStoryWeaponType item in hashSet)
		{
			list.Add(item);
		}
		return list.ToArray();
	}

	public List<HonamiStoryWeaponData> GetWeaponDataListByType(EHonamiStoryWeaponType type)
	{
		List<HonamiStoryWeaponData> list = new List<HonamiStoryWeaponData>();
		foreach (HonamiStoryWeaponData value in WeaponDataMap.Values)
		{
			if (value.WeaponType == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void UpdateWeaponDataList(IEnumerable<int> weaponIdList)
	{
		foreach (int weaponId in weaponIdList)
		{
			GetWeaponData(weaponId)?.SetUnlock(isUnlock: true);
		}
	}

	public HonamiStoryWeaponData? GetWeaponData(int weaponId)
	{
		if (WeaponDataMap.TryGetValue(weaponId, out HonamiStoryWeaponData value))
		{
			return value;
		}
		return null;
	}

	public EHonamiStoryWeaponState CheckSelectWeaponState(int weaponId, HonamiStoryRoleEquipData equipData)
	{
		int weaponId2 = equipData.GetWeaponId();
		if (weaponId2 == 0)
		{
			return EHonamiStoryWeaponState.Equip;
		}
		if (weaponId == weaponId2)
		{
			return EHonamiStoryWeaponState.Remove;
		}
		return EHonamiStoryWeaponState.Change;
	}

	public HonamiStoryRoleEquipData? GetWeaponEquipState(int weaponId)
	{
		if (weaponId == 0)
		{
			return null;
		}
		foreach (HonamiStoryRoleEquipData roleEquipData in PlayerBackpackData.GetRoleEquipDataList())
		{
			if (roleEquipData.GetWeaponId() == weaponId)
			{
				return roleEquipData;
			}
		}
		return null;
	}

	public void SetTotalRevenueInternal(int value)
	{
		Log.Instance.Info((ELogModule)287, (ELogAuthor)79, "SetTotalRevenueInternal", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		TotalRevenueInternal = value;
	}

	public HonamiStoryBackpackData? GetInventory()
	{
		return WareHouseBackpackData;
	}

	public void SetInventory(HonamiStoryBackpackData newData)
	{
		WareHouseBackpackData = newData;
	}

	public bool CheckIsNewInInventory()
	{
		if (WareHouseBackpackData == null)
		{
			return false;
		}
		if (WareHouseBackpackData.CheckIsNewInBackpack())
		{
			return true;
		}
		return (LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet) ?? new HashSet<int>()).Count > 0;
	}

	private void InitTechNodeData()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		TechNodeDataMap.Clear();
		TechAreaDataMap.Clear();
		foreach (HonamiStoryTalent honamiStoryTalentConfig in HonamiStoryConfig.Instance.GetHonamiStoryTalentConfigList(ActivityId))
		{
			HonamiStoryTalent current = honamiStoryTalentConfig;
			HonamiStoryTechNodeData value = new HonamiStoryTechNodeData(current);
			TechNodeDataMap[current.Id] = value;
			if (!TechAreaDataMap.TryGetValue(current.Area, out HonamiStoryTechAreaData value2))
			{
				value2 = new HonamiStoryTechAreaData();
				value2.AreaId = current.Area;
				value2.NodeIds = new List<int>();
			}
			value2.NodeIds.Add(current.Id);
			TechAreaDataMap[value2.AreaId] = value2;
		}
	}

	public bool CheckNodeCanActiveAndIsEnough(HonamiStoryTechNodeData data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return false;
		}
		if (data.GetNodeStatus == ENodeStatus.CanActive)
		{
			HonamiStoryTalent getConfig = data.GetConfig;
			Dictionary<int, int> dictionary = getConfig.ConsumeItems();
			if (dictionary == null)
			{
				return true;
			}
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				if (InventoryModel.Instance.GetItemCountByConfigId(item.Key) < item.Value)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public void RefreshTalentInfos(IReadOnlyList<HonamiStoryTalentInfo> techNodeList)
	{
		if (techNodeList == null)
		{
			return;
		}
		foreach (HonamiStoryTalentInfo techNode in techNodeList)
		{
			int talentId = techNode.TalentId;
			int status = techNode.Status;
			if (TechNodeDataMap.TryGetValue(talentId, out HonamiStoryTechNodeData value))
			{
				value.SetNodeStatus(status);
			}
		}
	}

	public HonamiStoryTechNodeData? GetTechNodeData(int id)
	{
		if (!TechNodeDataMap.TryGetValue(id, out HonamiStoryTechNodeData value))
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryTechNodeData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return null;
		}
		return value;
	}

	public HonamiStoryTechAreaData? GetTechAreaData(int id)
	{
		if (!TechAreaDataMap.TryGetValue(id, out HonamiStoryTechAreaData value))
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryTechAreaData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return null;
		}
		return value;
	}

	public void CheckCurrentTalentTreeNode()
	{
		HonamiStoryTechNodeData honamiStoryTechNodeData = null;
		HonamiStoryTechNodeData honamiStoryTechNodeData2 = null;
		List<HonamiStoryTechNodeData> list = new List<HonamiStoryTechNodeData>();
		foreach (HonamiStoryTechNodeData value in TechNodeDataMap.Values)
		{
			list.Add(value);
		}
		list.Sort((HonamiStoryTechNodeData a, HonamiStoryTechNodeData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryTalent getConfig = a.GetConfig;
			int indexSortId = getConfig.IndexSortId;
			getConfig = b.GetConfig;
			return indexSortId - getConfig.IndexSortId;
		});
		foreach (HonamiStoryTechNodeData item in list)
		{
			if (item.GetNodeStatus == ENodeStatus.IsActive)
			{
				continue;
			}
			if (item.GetNodeStatus == ENodeStatus.CanActive)
			{
				if (CheckNodeCanActiveAndIsEnough(item))
				{
					CurrentSelectNode = item;
					return;
				}
				if (honamiStoryTechNodeData == null)
				{
					honamiStoryTechNodeData = item;
				}
			}
			else if (honamiStoryTechNodeData2 == null)
			{
				honamiStoryTechNodeData2 = item;
			}
		}
		CurrentSelectNode = honamiStoryTechNodeData ?? honamiStoryTechNodeData2;
		if (CurrentSelectNode == null)
		{
			CurrentSelectNode = ((list.Count > 0) ? list[0] : null);
		}
	}

	public HonamiStoryTechNodeData? GetFirstTechnologyNode()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryTechNodeData result = null;
		foreach (KeyValuePair<int, HonamiStoryTechNodeData> item in TechNodeDataMap)
		{
			HonamiStoryTalent getConfig = item.Value.GetConfig;
			if (getConfig.Area == 0)
			{
				result = item.Value;
			}
		}
		return result;
	}

	public bool IsTechHasRedDot()
	{
		foreach (HonamiStoryTechNodeData value in TechNodeDataMap.Values)
		{
			if (CheckNodeCanActiveAndIsEnough(value))
			{
				return true;
			}
		}
		return false;
	}

	public HonamiStoryTechNodeData[] GetAllTechNodeDataList()
	{
		List<HonamiStoryTechNodeData> list = new List<HonamiStoryTechNodeData>();
		foreach (HonamiStoryTechNodeData value in TechNodeDataMap.Values)
		{
			list.Add(value);
		}
		return list.ToArray();
	}

	public HonamiStoryTechAreaData[] GetAllTechAreaDataList()
	{
		List<HonamiStoryTechAreaData> list = new List<HonamiStoryTechAreaData>();
		foreach (HonamiStoryTechAreaData value in TechAreaDataMap.Values)
		{
			list.Add(value);
		}
		return list.ToArray();
	}

	public HonamiStoryTechNodeData[] GetAllActiveTechNodeDataList()
	{
		List<HonamiStoryTechNodeData> list = new List<HonamiStoryTechNodeData>();
		foreach (HonamiStoryTechNodeData value in TechNodeDataMap.Values)
		{
			if (value.GetNodeStatus == ENodeStatus.IsActive)
			{
				list.Add(value);
			}
		}
		return list.ToArray();
	}

	public int GetSubTaskBonusDataList()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryTechNodeData[] allActiveTechNodeDataList = GetAllActiveTechNodeDataList();
		int num = 1;
		HonamiStoryTechNodeData[] array = allActiveTechNodeDataList;
		for (int i = 0; i < array.Length; i++)
		{
			HonamiStoryTalent getConfig = array[i].GetConfig;
			int[] array2 = getConfig.EffectIds();
			foreach (int id in array2)
			{
				Nullable effectConfig = HonamiStoryConfig.Instance.GetEffectConfig(id);
				if (effectConfig.HasValue)
				{
					HonamiStoryEffect value = effectConfig.Value;
					if (value.EffectType == 5)
					{
						value = effectConfig.Value;
						int num2 = int.Parse(value.Param()[0]);
						num += num2 / 10000;
					}
				}
			}
		}
		return num;
	}

	public bool IsShopHasRedDot()
	{
		if (ActivityData == null)
		{
			return false;
		}
		int shopId = ActivityData.ShopId;
		return PayShopModel.Instance.CheckShopItemCheckFlag((PayShopDefine.EPayShopTabType)shopId);
	}

	public Nullable GetRandomDialogData(int dialogType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HonamiStoryOutDialog> honamiStoryOutDialogList = HonamiStoryConfig.Instance.GetHonamiStoryOutDialogList(ActivityId);
		List<HonamiStoryOutDialog> list = new List<HonamiStoryOutDialog>();
		foreach (HonamiStoryOutDialog item in honamiStoryOutDialogList)
		{
			HonamiStoryOutDialog current = item;
			if (current.Type == dialogType)
			{
				list.Add(current);
			}
		}
		int count = list.Count;
		switch (count)
		{
		case 0:
			return null;
		case 1:
			return list[0];
		default:
		{
			int index = (int)Math.Floor(new Random().NextDouble() * (double)count);
			return list[index];
		}
		}
	}

	public CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData GetWeaponSuitData(int suitId)
	{
		if (!WeaponSuitMap.TryGetValue(suitId, out CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData value))
		{
			value = (WeaponSuitMap[suitId] = new CSharpScript.Game.Module.HonamiStory.Data.HonamiStoryWeaponSuitData(suitId));
		}
		return value;
	}

	public int GetParentRoleId(int id)
	{
		if (!RoleParentMap.TryGetValue(id, out var value))
		{
			value = RoleConfig.Instance.GetBaseRoleId(id);
			RoleParentMap[id] = value;
		}
		return RoleParentMap[id];
	}

	public bool CheckItemPlayerAlreadyPick(int incId)
	{
		HonamiStoryBackpackData? backPackData = GetBackPackData(2);
		HonamiStoryPlayerBackpackData playerBackpackData = GetPlayerBackpackData();
		if (backPackData.GetItemDataByInstanceId(incId, needLog: false) != null)
		{
			return true;
		}
		return playerBackpackData.CheckItemByIncId(incId);
	}

	public HonamiStoryItemDataBase CreateHonamiStoryItemData(HonamiStoryItemInfo itemInfo, HonamiStoryPosInfo? posInfo = null)
	{
		if (!ItemDataMap.TryGetValue(itemInfo.IncrId, out HonamiStoryItemDataBase value))
		{
			value = CreateItemData(itemInfo.HonamiStoryItemId);
		}
		value.Init(itemInfo);
		value.UpdatePositionInfo(posInfo);
		ItemDataMap[value.GetIncId()] = value;
		return value;
	}

	private HonamiStoryItemDataBase CreateItemData(int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItem value = HonamiStoryConfig.Instance.GetHonamiStoryItem(itemId).Value;
		if (value.ItemType == 1)
		{
			return new HonamiStoryEquipItemData();
		}
		return new HonamiStoryItemDataBase();
	}

	public HonamiStoryItemDataBase? GetItemData(int instanceId)
	{
		if (!ItemDataMap.TryGetValue(instanceId, out HonamiStoryItemDataBase value))
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, $"ItemDataMap not found instanceId: {instanceId}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return value;
	}

	public void RemoveItemData(int instanceId)
	{
		if (GetItemData(instanceId) == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, $"ItemDataMap not found instanceId: {instanceId}", default(ReadOnlySpan<(string, object)>));
		}
	}

	public List<HonamiStoryQuestDataBase> GetQuestDataListByQuestType(EHonamiStoryQuestType taskType)
	{
		if (ActivityData == null)
		{
			return new List<HonamiStoryQuestDataBase>();
		}
		if (QuestDataMapCache.TryGetValue(taskType, out List<HonamiStoryQuestDataBase> value))
		{
			return value;
		}
		switch (taskType)
		{
		case EHonamiStoryQuestType.Main:
		{
			List<HonamiStoryQuestDataBase> list = new List<HonamiStoryQuestDataBase>();
			list.Add(new HonamiStoryMainQuestData());
			QuestDataMapCache[taskType] = list;
			break;
		}
		case EHonamiStoryQuestType.Sub:
		{
			List<HonamiStoryQuestDataBase> subQuestTaskDataList = ActivityData.GetSubQuestTaskDataList();
			QuestDataMapCache[taskType] = subQuestTaskDataList;
			break;
		}
		}
		return QuestDataMapCache[taskType];
	}

	public void SetSubQuestTrack(HonamiStoryQuestDataBase taskData)
	{
		if (taskData.TaskType != EHonamiStoryQuestType.Sub)
		{
			Log.Instance.Warn((ELogModule)287, (ELogAuthor)79, $"SetSubQuestTrack 任务类型错误: {taskData.Id}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (taskData.IsFinished())
		{
			Log.Instance.Warn((ELogModule)287, (ELogAuthor)79, $"SetSubQuestTrack 任务已结束: {taskData.Id}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool num = CurTrackTaskData?.Id == taskData.Id;
		bool flag = CurTrackTaskData?.DoMapTrack(isTrack: false) ?? false;
		if (CurTrackTaskData != null)
		{
			Log.Instance.Info((ELogModule)287, (ELogAuthor)79, "SetSubQuestTrack 取消追踪任务" + (flag ? "成功" : "失败") + ": " + ConfigMultiTextLang.GetLocalTextNew(CurTrackTaskData.GetNameKey(), (string)null), default(ReadOnlySpan<(string, object)>));
		}
		if (flag)
		{
			CurTrackTaskData = null;
		}
		if (!num)
		{
			bool flag2 = taskData.DoMapTrack(isTrack: true);
			Log.Instance.Info((ELogModule)287, (ELogAuthor)79, "SetSubQuestTrack 设置追踪任务" + (flag2 ? "成功" : "失败") + ": " + ConfigMultiTextLang.GetLocalTextNew(taskData.GetNameKey(), (string)null), default(ReadOnlySpan<(string, object)>));
			if (flag2)
			{
				CurTrackTaskData = taskData;
			}
		}
	}

	public void InitSubQuestTrack()
	{
		if (CurTrackTaskData != null && !CurTrackTaskData.IsFinished())
		{
			return;
		}
		List<HonamiStoryQuestDataBase> questDataListByQuestType = GetQuestDataListByQuestType(EHonamiStoryQuestType.Sub);
		if (questDataListByQuestType == null || questDataListByQuestType.Count <= 0)
		{
			return;
		}
		foreach (HonamiStoryQuestDataBase item in questDataListByQuestType)
		{
			if (!item.IsFinished())
			{
				SetSubQuestTrack(item);
				break;
			}
		}
	}

	public void InitBackPackInfoList(IEnumerable<HonamiStoryBagInfo> backpackInfoList)
	{
		foreach (HonamiStoryBagInfo backpackInfo in backpackInfoList)
		{
			InitBackPackInfo(backpackInfo);
		}
	}

	public void InitBackPackInfo(HonamiStoryBagInfo? bagInfo)
	{
		if (bagInfo == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "InitBackPackInfo 无效bagInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (bagInfo.BagConfigId == 1)
		{
			HonamiStoryBackpackData honamiStoryBackpackData = new HonamiStoryBackpackData();
			SetInventory(honamiStoryBackpackData);
			honamiStoryBackpackData.Init(bagInfo);
			return;
		}
		HonamiStoryBackpackData honamiStoryBackpackData2 = GetBackPackData(bagInfo.BagConfigId, notLog: true);
		if (honamiStoryBackpackData2 == null)
		{
			honamiStoryBackpackData2 = ((bagInfo.BagConfigId == 3) ? new HonamiStoryPickupBoxData() : new HonamiStoryBackpackData());
			BackpackDataMap[bagInfo.BagConfigId] = honamiStoryBackpackData2;
		}
		else
		{
			honamiStoryBackpackData2.ClearBackpack();
		}
		honamiStoryBackpackData2.Init(bagInfo);
	}

	public void UpdateBackPackInfo(HonamiStoryBagInfo? bagInfo)
	{
		if (bagInfo == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "InitBackPackInfo 无效bagInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (bagInfo.BagConfigId == 1)
		{
			if (WareHouseBackpackData == null)
			{
				HonamiStoryBackpackData honamiStoryBackpackData = new HonamiStoryBackpackData();
				SetInventory(honamiStoryBackpackData);
				honamiStoryBackpackData.Init(bagInfo);
			}
			else
			{
				WareHouseBackpackData.Init(bagInfo);
			}
			return;
		}
		HonamiStoryBackpackData honamiStoryBackpackData2 = GetBackPackData(bagInfo.BagConfigId, notLog: true);
		if (honamiStoryBackpackData2 == null)
		{
			honamiStoryBackpackData2 = ((bagInfo.BagConfigId == 3) ? new HonamiStoryPickupBoxData() : new HonamiStoryBackpackData());
			BackpackDataMap[bagInfo.BagConfigId] = honamiStoryBackpackData2;
		}
		else
		{
			honamiStoryBackpackData2.ClearBackpack();
		}
		honamiStoryBackpackData2.Init(bagInfo);
	}

	public bool GetSkillDescMode()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySkillDescMode, defaultValue: false);
	}

	public void SetSkillDescMode(bool isSimple)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySkillDescMode, isSimple);
		EventSystem.Instance.Emit(EEventName.OnHonamiStorySkillDescModeChange, isSimple);
	}

	public void RemoveBackPack(int backpackId)
	{
		HonamiStoryBackpackData backPackData = GetBackPackData(backpackId);
		if (backPackData == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, $"RemoveBackPack 无效backpackId: {backpackId}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			backPackData.ClearBackpack();
			BackpackDataMap.Remove(backpackId);
		}
	}

	public void UpdateBackpackInfo(HonamiStoryBagInfoUpdateNotify updateInfo)
	{
		foreach (HonamiStoryBagInfo honamiStoryBagInfo in updateInfo.HonamiStoryBagInfos)
		{
			HonamiStoryBackpackData? backPackData = GetBackPackData(honamiStoryBagInfo.BagConfigId);
			backPackData.SetCapacity(honamiStoryBagInfo.BagSize);
			backPackData.Update((IEnumerable<HonamiStoryBagItemInfo>)honamiStoryBagInfo.HonamiStoryBagItemInfos);
		}
	}

	public void UpdateBackpackSize(Dictionary<int, int> updateInfo)
	{
		foreach (KeyValuePair<int, int> item in updateInfo)
		{
			int key = item.Key;
			GetBackPackData(key)?.SetCapacity(item.Value);
		}
	}

	public void UpdateBackPackContext(IReadOnlyList<HonamiStoryBagUpdateContext> updateContext)
	{
		foreach (HonamiStoryBagUpdateContext item in updateContext)
		{
			int backPackConfigId = item.BackPackConfigId;
			if (backPackConfigId == 4)
			{
				UpdatePlayerBackPack(item);
				continue;
			}
			RepeatedField<HonamiStoryBagUpdateInfo> honamiStoryBagUpdateInfo = item.HonamiStoryBagUpdateInfo;
			if (backPackConfigId == 1)
			{
				GetInventory()?.UpdateByContext((IEnumerable<HonamiStoryBagUpdateInfo>)honamiStoryBagUpdateInfo);
			}
			else
			{
				GetBackPackData(backPackConfigId).UpdateByContext((IEnumerable<HonamiStoryBagUpdateInfo>)honamiStoryBagUpdateInfo);
			}
		}
	}

	public HonamiStoryBackpackData? GetBackPackData(int backpackId, bool notLog = false)
	{
		if (backpackId == 1)
		{
			HonamiStoryBackpackData inventory = GetInventory();
			if (!notLog && inventory == null)
			{
				Log.Instance.Error((ELogModule)287, (ELogAuthor)59, $"GetBackPackData 无效backpackId: {backpackId}", default(ReadOnlySpan<(string, object)>));
			}
			return inventory;
		}
		if (!BackpackDataMap.TryGetValue(backpackId, out HonamiStoryBackpackData value))
		{
			if (!notLog)
			{
				Log.Instance.Error((ELogModule)287, (ELogAuthor)59, $"GetBackPackData 无效backpackId: {backpackId}", default(ReadOnlySpan<(string, object)>));
			}
			return null;
		}
		return value;
	}

	public bool IsPickUpViewOpened()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) == null)
		{
			return UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpMobileView) != null;
		}
		return true;
	}

	public void TryPickUp(HonamiStoryItemDataBase itemDataBase, Entity entity)
	{
		HonamiStoryBackpackData backPackData = GetBackPackData(2);
		itemDataBase.SetBackpackWidth(backPackData.GetWidthCount());
		if (IsPickUpViewOpened())
		{
			IsPickingUp = false;
			entity.CheckGetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "HonamiStoryPickUp");
			ClearPickUpQueue();
			PickedEntityId.Clear();
		}
		else if (IsPickingUp)
		{
			foreach (IPickUpItemInfo item in PickUpItemDataQueue)
			{
				if (item.ItemData.GetIncId() == itemDataBase.GetIncId())
				{
					return;
				}
			}
			PickUpItemDataQueue.Add(new PickUpItemInfo
			{
				ItemData = itemDataBase,
				EntitySelf = entity
			});
		}
		else
		{
			PickedEntityId.Clear();
			IsPickingUp = true;
			PickUpItemDataQueue.Add(new PickUpItemInfo
			{
				ItemData = itemDataBase,
				EntitySelf = entity
			});
			OnPickUpEnd();
		}
	}

	public void OnPickUpEnd()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		if (PickUpItemDataQueue.Count == 0)
		{
			IsPickingUp = false;
			ClearPickUpQueue();
			return;
		}
		IPickUpItemInfo itemData = PickUpItemDataQueue[0];
		PickUpItemDataQueue.RemoveAt(0);
		if (itemData == null)
		{
			IsPickingUp = false;
			ClearPickUpQueue();
			return;
		}
		double now = Time.Instance.Now;
		if (now - PickUpTime < 200.0)
		{
			double num = Math.Max(200.0 - (now - PickUpTime), 20.0);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(ExecutePickUp(itemData));
			}), (float)num, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			UniTaskExtensions.Forget(ExecutePickUp(itemData));
		}
	}

	[AsyncStateMachine(typeof(_003CExecutePickUp_003Ed__121))]
	private UniTask ExecutePickUp(IPickUpItemInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePickUp_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePickUp_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDoPickUpLogic_003Ed__122))]
	protected UniTask<bool> DoPickUpLogic(IPickUpItemInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDoPickUpLogic_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoPickUpLogic_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearPickUpQueue()
	{
		foreach (IPickUpItemInfo item in PickUpItemDataQueue)
		{
			item.EntitySelf.CheckGetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "HonamiStoryPickUp");
		}
		PickUpItemDataQueue.Clear();
	}

	private void AddHonamiStoryItemNewGetTipsList(HonamiStoryItemDataBase itemData)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		int itemId = itemData.GetItemId();
		Nullable honamiStoryItem = HonamiStoryConfig.Instance.GetHonamiStoryItem(itemId);
		if (!honamiStoryItem.HasValue)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, $"AddHonamiStoryItemNewGetTipsList 无效itemId: {itemId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = -1;
		if (HonamiStoryUtil.CheckInHonamiStoryMainDungeon())
		{
			num = HonamiStoryUtil.GetDropQualityInMainQuest();
		}
		else
		{
			HonamiStoryDangerLevel value = HonamiStoryConfig.Instance.GetDangerLevelConfig(DangerLevel).Value;
			num = value.HightQuality;
		}
		HonamiStoryItem value2 = honamiStoryItem.Value;
		if (value2.QualityId >= num)
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiStoryNewTipsView, itemData);
			return;
		}
		ItemHintModel instance = ItemHintModel.Instance;
		value2 = honamiStoryItem.Value;
		instance.AddItemToPriorInterfaceData(itemId, 1, value2.QualityId);
	}

	public HonamiStoryBackpackLogicController? GetBackpackLogic()
	{
		return CurBackpackLogicController;
	}

	public void SetBackpackLogic(HonamiStoryBackpackLogicController? value)
	{
		if (CurBackpackLogicController != null)
		{
			CurBackpackLogicController.Destroy();
		}
		CurBackpackLogicController = value;
	}

	public EHonamiStoryBackpackLogicState GetBackpackLogicState()
	{
		return CurBackpackLogicController.GetLogicState();
	}

	public void SetBackpackLogicState(EHonamiStoryBackpackLogicState state)
	{
		CurBackpackLogicController.SetLogicState(state);
	}

	public void ShowDiscardTips(HonamiStoryItemDataBase item)
	{
		string name = item.GetName();
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(name, name);
		ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_DiscardItemTips", multiTextByKey);
	}

	public HonamiStoryInteractController GetInteractController()
	{
		return CurBackpackLogicController.GetInteractController();
	}

	public int GetCurrencyCount()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryActivity value = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(ActivityData.Id).Value;
		int outCoinItemId = value.OutCoinItemId;
		return InventoryModel.Instance.GetItemCountByConfigId(outCoinItemId);
	}

	public void QuickPickUpFromPickUpBox(HonamiStoryItemDataBase itemData, int curPos)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryBackpackData backPackData = GetBackPackData(2);
		if (backPackData == null)
		{
			return;
		}
		int num = CheckCanEquipOnEmpty(itemData);
		if (num != -1)
		{
			UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.RequestSwitchItem(itemData, null, curPos, num, EHonamiStoryBackpack.PickUpBox, EHonamiStoryBackpack.Player));
			return;
		}
		IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(backPackData.GetEmptyGridSet(), itemData, backPackData.GetWidthCount());
		var (num2, exchangeItemData) = CheckCanEquipInstead(itemData);
		if (honamiStoryAvailablePosInfo.Position >= 0)
		{
			itemData.SetIsDragCross(honamiStoryAvailablePosInfo.IsCross);
			if (num2 == -1)
			{
				UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.RequestSwitchItem(itemData, null, curPos, honamiStoryAvailablePosInfo.Position, EHonamiStoryBackpack.PickUpBox, EHonamiStoryBackpack.Backpack));
			}
			else
			{
				UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.RequestEquipFromPickUpBox(itemData, exchangeItemData, num2, honamiStoryAvailablePosInfo.Position));
			}
		}
		else if (itemData.GetItemType() == EHonamiStoryItemType.Normal)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
		}
		else
		{
			string textId = ((num2 >= 0) ? "HonamiStory_NoEnoughForQuickInstead" : "HonamiStory_NoEnoughSpace");
			ScrollingTipsController.Instance.ShowTipsByTextId(textId);
		}
	}

	public bool QuickEquipFromBackpack(HonamiStoryItemDataBase itemData, int curPos)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (itemData.GetItemType() == EHonamiStoryItemType.Normal)
		{
			return false;
		}
		int num = CheckCanEquipOnEmpty(itemData);
		EHonamiStoryBackpack sourceBag = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		if (num != -1)
		{
			UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.RequestSwitchItem(itemData, null, curPos, num, sourceBag, EHonamiStoryBackpack.Player));
			return true;
		}
		var (num2, exchangeItemData) = CheckCanEquipInstead(itemData);
		if (num2 != -1)
		{
			UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.RequestSwitchItem(itemData, exchangeItemData, curPos, num2, sourceBag, EHonamiStoryBackpack.Player));
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CPickUpFromWorld_003Ed__134))]
	public UniTask<bool> PickUpFromWorld(HonamiStoryItemDataBase itemData, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPickUpFromWorld_003Ed__134 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPickUpFromWorld_003Ed__134>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int CheckCanEquipOnEmpty(HonamiStoryItemDataBase itemDataBase)
	{
		if (itemDataBase.GetItemType() == EHonamiStoryItemType.Normal)
		{
			return -1;
		}
		if (!(itemDataBase is HonamiStoryEquipItemData itemData))
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)78, "获取道具类型出现错误", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		List<HonamiStoryRoleEquipData> roleEquipDataList = GetPlayerBackpackData().GetRoleEquipDataList();
		HonamiStoryRoleEquipData honamiStoryRoleEquipData = null;
		int num = 0;
		foreach (HonamiStoryRoleEquipData item in roleEquipDataList)
		{
			int num2 = item.CheckEquipOnEmpty(itemData);
			if (num2 > num)
			{
				num = num2;
				honamiStoryRoleEquipData = item;
			}
		}
		return honamiStoryRoleEquipData?.GetNextEmptySlot() ?? (-1);
	}

	[AsyncStateMachine(typeof(_003CTryQuickEquipOnEmpty_003Ed__136))]
	public UniTask<bool> TryQuickEquipOnEmpty(HonamiStoryItemDataBase itemDataBase)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryQuickEquipOnEmpty_003Ed__136 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.itemDataBase = itemDataBase;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryQuickEquipOnEmpty_003Ed__136>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public (int equipPosition, HonamiStoryItemDataBase? equippedItemData) CheckCanEquipInstead(HonamiStoryItemDataBase itemDataBase)
	{
		if (itemDataBase.GetItemType() == EHonamiStoryItemType.Normal)
		{
			return (equipPosition: -1, equippedItemData: null);
		}
		if (!(itemDataBase is HonamiStoryEquipItemData itemData))
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)78, "获取道具类型出现错误", default(ReadOnlySpan<(string, object)>));
			return (equipPosition: -1, equippedItemData: null);
		}
		List<HonamiStoryRoleEquipData> roleEquipDataList = GetPlayerBackpackData().GetRoleEquipDataList();
		int num = 0;
		int item = -1;
		HonamiStoryItemDataBase item2 = null;
		foreach (HonamiStoryRoleEquipData item3 in roleEquipDataList)
		{
			var (num2, num3, honamiStoryEquipItemData) = item3.CheckEquipInstead(itemData);
			if (num3 > num)
			{
				num = num3;
				item = num2;
				item2 = honamiStoryEquipItemData;
			}
		}
		return (equipPosition: item, equippedItemData: item2);
	}

	[AsyncStateMachine(typeof(_003CTryQuickEquipInstead_003Ed__138))]
	public UniTask<bool> TryQuickEquipInstead(HonamiStoryItemDataBase itemDataBase, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryQuickEquipInstead_003Ed__138 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.itemDataBase = itemDataBase;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryQuickEquipInstead_003Ed__138>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool SetItemIntoBag(HonamiStoryItemDataBase itemData, EHonamiStoryBackpack curBackpack, EHonamiStoryBackpack toBackpack)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryBackpackData backPackData = GetBackPackData((int)toBackpack);
		if (backPackData == null)
		{
			return false;
		}
		IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(backPackData.GetEmptyGridSet(), itemData, backPackData.GetWidthCount());
		if (honamiStoryAvailablePosInfo.Position == -1)
		{
			return false;
		}
		foreach (int item in itemData.GetGridFillPositionByPosition(honamiStoryAvailablePosInfo.Position, honamiStoryAvailablePosInfo.IsCross))
		{
			if (item >= backPackData.GetCapacity())
			{
				return false;
			}
		}
		itemData.SetIsDragCross(honamiStoryAvailablePosInfo.IsCross);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(HonamiStoryController.Instance.RequestSwitchItem(itemData, null, -1, honamiStoryAvailablePosInfo.Position, curBackpack, toBackpack), (Action<bool>)((bool _) =>
		{
			if (toBackpack == EHonamiStoryBackpack.PickUpBox)
			{
				ShowDiscardTips(itemData);
			}
		})));
		return true;
	}

	[AsyncStateMachine(typeof(_003CSellSingleItem_003Ed__140))]
	public UniTask<bool> SellSingleItem(HonamiStoryItemDataBase itemData, EHonamiStoryBackpack backpack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSellSingleItem_003Ed__140 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemData = itemData;
		obj.backpack = backpack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSellSingleItem_003Ed__140>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetIsLastPickUpViewDirty(bool value)
	{
		IsLastPickUpViewDirty = value;
	}

	public bool GetIsLastPickUpViewDirty()
	{
		if (!HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			return false;
		}
		return IsLastPickUpViewDirty;
	}

	public void SetQuickAllDirty(bool needRefresh = true)
	{
		QuickAllManager.SetDirty();
		if (needRefresh && GetBackpackLogic() != null)
		{
			QuickAllRefresh();
			GetBackpackLogic().RefreshNeedQuickAll();
		}
	}

	public bool QuickAllRefresh(bool force = false)
	{
		return QuickAllManager.Refresh(force);
	}

	public bool QuickAllCheck(bool needVirtual = true)
	{
		if (QuickAllManager.GetDirty())
		{
			QuickAllRefresh();
		}
		int powerLevel = GetPlayerBackpackData().GetPowerLevel(!needVirtual);
		return (needVirtual ? QuickAllManager.GetCurPowerLevel() : QuickAllManager.GetRealPowerLevel()) > powerLevel;
	}

	public void ApplyQuickAll()
	{
		if (!QuickAllCheck())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_QuickEquip_BestAlready");
			return;
		}
		if (QuickAllManager.GetDirty())
		{
			QuickAllRefresh();
		}
		QuickAllManager.ApplyQuickAll();
	}

	public void QuickUnloadAllSlot()
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		List<HonamiStoryRoleEquipData> roleEquipDataList = GetPlayerBackpackData().GetRoleEquipDataList();
		List<HonamiStoryItemDataBase> list = new List<HonamiStoryItemDataBase>();
		foreach (HonamiStoryRoleEquipData item in roleEquipDataList)
		{
			foreach (HonamiStoryRoleEquipSlotData slot in item.GetSlotList())
			{
				HonamiStoryEquipItemData itemData = slot.GetItemData();
				if (itemData != null)
				{
					list.Add(itemData);
				}
			}
		}
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		EHonamiStoryBackpack eHonamiStoryBackpack = ((!flag) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		HonamiStoryBackpackData backPackData = GetBackPackData((int)eHonamiStoryBackpack);
		if (backPackData == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int capacity = backPackData.GetCapacity();
		foreach (HonamiStoryItemDataBase item2 in list)
		{
			IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(backPackData.GetEmptyGridSet(), item2, backPackData.GetWidthCount(), hashSet);
			if (!flag && honamiStoryAvailablePosInfo.Position >= capacity)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
				return;
			}
			if (honamiStoryAvailablePosInfo.Position == -1)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
				return;
			}
			hashSet.Add(honamiStoryAvailablePosInfo.Position);
		}
		if (hashSet.Count != list.Count)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
		}
		else
		{
			UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.RequestHonamiStoryQuickUnloadAll(list, hashSet, eHonamiStoryBackpack));
		}
	}

	protected HonamiStoryBagUpdateContext? GetSortContext(EHonamiStoryBackpack backpack, Dictionary<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo> sortMap)
	{
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = (int)backpack;
		foreach (KeyValuePair<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo> item in sortMap)
		{
			HonamiStoryItemDataBase key = item.Key;
			IHonamiStoryAvailablePosInfo value = item.Value;
			if (key.GetPosition() != value.Position || value.IsCross != key.GetIsCross())
			{
				key.SetIsDragCross(value.IsCross);
				HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(key, value.Position);
				val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
			}
		}
		if (val.HonamiStoryBagUpdateInfo.Count == 0)
		{
			return null;
		}
		return val;
	}

	public void SortBackpack()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		EHonamiStoryBackpack backpack = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		(bool sortFailTips, HonamiStoryBagUpdateContext? context) tuple = TrySort(backpack, needTips: true);
		bool item = tuple.sortFailTips;
		HonamiStoryBagUpdateContext item2 = tuple.context;
		List<HonamiStoryBagUpdateContext> list = new List<HonamiStoryBagUpdateContext>();
		if (item2 != null)
		{
			list.Add(item2);
		}
		if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			HonamiStoryBagUpdateContext item3 = TrySort(EHonamiStoryBackpack.PickUpBox, needTips: false).context;
			if (item3 != null)
			{
				list.Add(item3);
			}
		}
		if (list.Count > 0)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(HonamiStoryController.Instance.SendHonamiStoryBagOperateRequest(list), (Action<bool>)((bool task) =>
			{
				if (task)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_SortSuccess");
					EventSystem.Instance.Emit(EEventName.OnHonamiStorySortSuccess);
				}
			})));
		}
		else if (!item)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_SortSuccess");
			EventSystem.Instance.Emit(EEventName.OnHonamiStorySortSuccess);
		}
	}

	public (bool sortFailTips, HonamiStoryBagUpdateContext? context) TrySort(EHonamiStoryBackpack backpack, bool needTips)
	{
		HonamiStoryBackpackData? backPackData = GetBackPackData((int)backpack);
		int widthCount = backPackData.GetWidthCount();
		int capacity = backPackData.GetCapacity();
		List<HonamiStoryItemDataBase> itemDataList = backPackData.GetItemDataList();
		List<HonamiStoryItemDataBase> list = new List<HonamiStoryItemDataBase>();
		List<HonamiStoryItemDataBase> list2 = new List<HonamiStoryItemDataBase>();
		foreach (HonamiStoryItemDataBase item2 in itemDataList)
		{
			if (item2.GetItemType() == EHonamiStoryItemType.Normal)
			{
				list2.Add(item2);
			}
			else
			{
				list.Add(item2);
			}
		}
		list.Sort(PluginSort);
		list2.Sort(NormalSort);
		var (flag, item) = FirstSortBackpack(backpack, list, list2, capacity, widthCount);
		if (flag)
		{
			return (sortFailTips: false, context: item);
		}
		var (val, num) = SecondSortBackpack(backpack, list, list2, capacity, widthCount);
		if (val == null && num > 0)
		{
			if (needTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_CantSortBackpack", num);
			}
			return (sortFailTips: true, context: null);
		}
		return (sortFailTips: false, context: val);
	}

	protected (bool valid, HonamiStoryBagUpdateContext? context) FirstSortBackpack(EHonamiStoryBackpack backpackId, List<HonamiStoryItemDataBase> pluginList, List<HonamiStoryItemDataBase> normalList, int capacity, int width)
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < capacity; i++)
		{
			hashSet.Add(i);
		}
		Dictionary<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo> dictionary = new Dictionary<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo>();
		foreach (HonamiStoryItemDataBase plugin in pluginList)
		{
			IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(hashSet, plugin, width);
			if (honamiStoryAvailablePosInfo.Position == -1)
			{
				return (valid: false, context: null);
			}
			hashSet.Remove(honamiStoryAvailablePosInfo.Position);
			dictionary[plugin] = honamiStoryAvailablePosInfo;
		}
		foreach (HonamiStoryItemDataBase normal in normalList)
		{
			IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo2 = HonamiStoryUtil.FindFirstAvailablePosition(hashSet, normal, width);
			if (honamiStoryAvailablePosInfo2.Position == -1)
			{
				return (valid: false, context: null);
			}
			foreach (int item in normal.GetGridFillPositionByPosition(honamiStoryAvailablePosInfo2.Position, honamiStoryAvailablePosInfo2.IsCross))
			{
				hashSet.Remove(item);
			}
			dictionary[normal] = honamiStoryAvailablePosInfo2;
		}
		return (valid: true, context: GetSortContext(backpackId, dictionary));
	}

	protected (HonamiStoryBagUpdateContext? context, int count) SecondSortBackpack(EHonamiStoryBackpack backpackId, List<HonamiStoryItemDataBase> pluginList, List<HonamiStoryItemDataBase> normalList, int capacity, int width)
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < capacity; i++)
		{
			hashSet.Add(i);
		}
		Dictionary<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo> dictionary = new Dictionary<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo>();
		int num = -1;
		bool flag = false;
		int num2 = 0;
		foreach (HonamiStoryItemDataBase normal in normalList)
		{
			if (flag)
			{
				num2 += normal.GetGridHeight() * normal.GetGridWidth();
				continue;
			}
			IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(hashSet, normal, width);
			if (honamiStoryAvailablePosInfo.Position == -1)
			{
				flag = true;
				num2 += normal.GetGridHeight() * normal.GetGridWidth();
				continue;
			}
			foreach (int item in normal.GetGridFillPositionByPosition(honamiStoryAvailablePosInfo.Position, honamiStoryAvailablePosInfo.IsCross))
			{
				num = Math.Max(num, item);
				hashSet.Remove(item);
			}
			dictionary[normal] = honamiStoryAvailablePosInfo;
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		if (!flag)
		{
			int num3 = (int)(Math.Floor((double)(num + 1) / (double)width) * (double)width + (double)(((num + 1) % width != 0) ? width : 0));
			int num4 = capacity - num3;
			for (int j = 0; j < capacity; j++)
			{
				if (j < num4 || hashSet.Contains(j - num4))
				{
					hashSet2.Add(j);
				}
			}
			foreach (KeyValuePair<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo> item2 in dictionary)
			{
				item2.Value.Position += num4;
			}
		}
		foreach (HonamiStoryItemDataBase plugin in pluginList)
		{
			if (flag)
			{
				num2 += plugin.GetGridHeight() * plugin.GetGridWidth();
				continue;
			}
			IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo2 = HonamiStoryUtil.FindFirstAvailablePosition(hashSet2, plugin, width);
			if (honamiStoryAvailablePosInfo2.Position == -1)
			{
				flag = true;
				num2 += plugin.GetGridHeight() * plugin.GetGridWidth();
			}
			else
			{
				hashSet2.Remove(honamiStoryAvailablePosInfo2.Position);
				dictionary[plugin] = honamiStoryAvailablePosInfo2;
			}
		}
		if (flag)
		{
			return (context: null, count: num2);
		}
		HashSet<int> hashSet3 = new HashSet<int>();
		foreach (KeyValuePair<HonamiStoryItemDataBase, IHonamiStoryAvailablePosInfo> item3 in dictionary)
		{
			if (!hashSet3.Contains(item3.Value.Position))
			{
				hashSet3.Add(item3.Value.Position);
			}
		}
		return (context: GetSortContext(backpackId, dictionary), count: 0);
	}

	public HonamiStoryGamepadLogicController? GetGamepadLogic()
	{
		if (CurGamepadLogicController == null)
		{
			CurGamepadLogicController = new HonamiStoryGamepadLogicController();
		}
		return CurGamepadLogicController;
	}

	public void SetGamepadLogic(HonamiStoryGamepadLogicController? value)
	{
		CurGamepadLogicController = value;
	}

	public void SetMainTaskLoadingData(IHonamiStoryLoadingData data)
	{
		MainTaskParam = data;
	}

	public void SetGamePlayLoadingData(IHonamiStoryLoadingData data)
	{
		GamePlayParam = data;
	}

	public void ClearCurLoadingData()
	{
		MainTaskParam = null;
		GamePlayParam = null;
	}

	public IHonamiStoryLoadingData? GetCurLoadingData()
	{
		return MainTaskParam ?? GamePlayParam;
	}

	public EUiViewName? GetCurLoadViewName()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		IHonamiStoryLoadingData curLoadingData = GetCurLoadingData();
		if (curLoadingData == null)
		{
			return null;
		}
		Nullable val = null;
		int? loadingId = curLoadingData.LoadingId;
		bool num = loadingId.HasValue && loadingId.GetValueOrDefault() > 0;
		loadingId = curLoadingData.BtId;
		bool flag = loadingId.HasValue && loadingId.GetValueOrDefault() > 0;
		loadingId = curLoadingData.Timing;
		bool flag2 = loadingId.HasValue && loadingId.GetValueOrDefault() > 0;
		if (num)
		{
			val = HonamiStoryConfig.Instance.GetLoadingPerformConfigById(curLoadingData.LoadingId.Value);
		}
		else if (flag2)
		{
			if (flag)
			{
				val = HonamiStoryConfig.Instance.GetLoadingPerformConfigByBtAndTime(curLoadingData.BtId.Value, curLoadingData.Timing.Value);
			}
			else
			{
				IReadOnlyList<HonamiStoryLoadingPerform> loadingPerformConfigListByTiming = HonamiStoryConfig.Instance.GetLoadingPerformConfigListByTiming(curLoadingData.Timing.Value);
				if (loadingPerformConfigListByTiming.Count > 0)
				{
					val = loadingPerformConfigListByTiming[0];
				}
			}
		}
		if (!val.HasValue)
		{
			return null;
		}
		HonamiStoryLoadingPerform value = val.Value;
		if (value.PerformType == 5)
		{
			return EUiViewName.HonamiStoryMainLoadingView;
		}
		return EUiViewName.HonamiStoryLoadingView;
	}

	public static HonamiStoryModel GetOrCreateInstance()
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
		_Instance = new HonamiStoryModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HonamiStoryModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public HonamiStoryModel()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
	}
}
