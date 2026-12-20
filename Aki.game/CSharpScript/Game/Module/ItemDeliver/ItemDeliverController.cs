using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.ItemDeliver;

[Controller(0)]
public class ItemDeliverController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenItemDeliverView_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DeliverData itemDeliverData;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				if (!UiManager.Instance.IsViewOpen(EUiViewName.ItemDeliverView))
				{
					ItemDeliverModel.Instance.SetItemDeliverData(itemDeliverData);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.ItemDeliverView, itemDeliverData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenItemDeliverView_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				result = true;
				goto end_IL_0007;
				IL_00a0:
				result = val.GetResult().HasValue;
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
	private struct _003COpenItemDeliverViewByHandInItem_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<IHandInItem> items;

		public string npcName;

		public string titleTextId;

		public string descriptionTextId;

		public GeneralContext content;

		public ItemDeliverExtraParam extraParam;

		public ItemDeliverController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Invalid comparison between Unknown and I4
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemDeliverController itemDeliverController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021f;
				}
				if (items == null || items.Count <= 0)
				{
					result = false;
				}
				else
				{
					if (!UiManager.Instance.IsViewOpen(EUiViewName.ItemDeliverView))
					{
						InventoryModel instance = InventoryModel.Instance;
						DeliverData deliverData = new DeliverData(npcName, titleTextId, descriptionTextId, content, extraParam);
						List<IHandInItem>.Enumerator enumerator = items.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								IHandInItem current = enumerator.Current;
								EHandInItemType handInType = current.HandInType;
								if ((int)handInType == 0)
								{
									List<int> itemIds = current.ItemIds;
									int count = current.Count;
									DeliverSlotData deliverSlotData = deliverData.AddSlotData(itemIds, count, handInType);
									if (itemIds.Count == 1)
									{
										int itemConfigId = itemIds[0];
										int itemCountByConfigId = instance.GetItemCountByConfigId(itemConfigId);
										deliverSlotData?.SetItem(itemConfigId, Math.Min(count, itemCountByConfigId));
									}
								}
								else
								{
									if ((int)handInType != 1)
									{
										continue;
									}
									List<int> itemIds2 = current.ItemIds;
									List<int> list = new List<int>();
									ItemConfig instance2 = ItemConfig.Instance;
									List<int>.Enumerator enumerator2 = itemIds2.GetEnumerator();
									try
									{
										while (enumerator2.MoveNext())
										{
											int current2 = enumerator2.Current;
											IEnumerator<ItemInfo> enumerator3 = instance2.GetConfigListByItemType(current2).GetEnumerator();
											try
											{
												while (enumerator3.MoveNext())
												{
													ItemInfo current3 = enumerator3.Current;
													int id = current3.Id;
													list.Add(id);
												}
											}
											finally
											{
												if (num < 0)
												{
													enumerator3?.Dispose();
												}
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
									deliverData.AddSlotData(list, current.Count, handInType);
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
						val = itemDeliverController.OpenItemDeliverView(deliverData).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenItemDeliverViewByHandInItem_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_021f;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_021f:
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

	private static ItemDeliverController? _Instance;

	public static ItemDeliverController Instance => _Instance;

	public void HandInItemRequest(GeneralContext context, List<PbHandInItem> handInItem, Action<bool>? onResponseCallback = null)
	{
		if (context.Type != EGeneralContextType.GeneralLogicTree)
		{
			onResponseCallback?.Invoke(obj: false);
			return;
		}
		if (!(context is GeneralLogicTreeContext generalLogicTreeContext))
		{
			Log.Instance.Warn((ELogModule)54, (ELogAuthor)64, "ItemDeliverController::HandInItemRequest context is " + context.GetType().Name + ", not GeneralLogicTreeContext", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int? behaviorTreeOwnerId = GeneralLogicTreeModel.Instance.GetBehaviorTreeOwnerId(generalLogicTreeContext.TreeIncId);
		HandInItemRequest val = HandInItemRequest.Create();
		val.TreeOwnerId = behaviorTreeOwnerId.Value;
		val.TreeIncId = generalLogicTreeContext.TreeIncId;
		val.NodeId = generalLogicTreeContext.NodeId;
		val.HandInItem.AddRange((IEnumerable<PbHandInItem>)handInItem);
		Net.Instance.Call((ERequestMessageId)21354, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			HandInItemResponse val2 = (HandInItemResponse)msg;
			if (val2 == null)
			{
				onResponseCallback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, (EResponseMessageId)16887);
				onResponseCallback?.Invoke(obj: false);
			}
			else
			{
				onResponseCallback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void ItemUseRequest(GeneralContext context, int itemConfigId, int itemCount, Action<bool>? onResponseCallback = null)
	{
		if (context.Type != EGeneralContextType.Entity)
		{
			onResponseCallback?.Invoke(obj: false);
			return;
		}
		ItemUseRequest request = ItemUseRequest.Create();
		request.Count = 1;
		request.ItemId = itemConfigId;
		request.Count = itemCount;
		Net.Instance.Call((ERequestMessageId)15964, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ItemUseResponse val = (ItemUseResponse)msg;
			if (val == null)
			{
				onResponseCallback?.Invoke(obj: false);
			}
			else if ((int)val.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrCode, (EResponseMessageId)25131);
				onResponseCallback?.Invoke(obj: false);
			}
			else
			{
				onResponseCallback?.Invoke(obj: true);
				EventSystem.Instance.Emit(EEventName.OnDeliveryProps, request.ItemId);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenItemDeliverView_003Ed__2))]
	public UniTask<bool> OpenItemDeliverView(DeliverData itemDeliverData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenItemDeliverView_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.itemDeliverData = itemDeliverData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenItemDeliverView_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenItemDeliverViewByHandInItem_003Ed__3))]
	public UniTask<bool> OpenItemDeliverViewByHandInItem(List<IHandInItem> items, string npcName, string? titleTextId = null, string? descriptionTextId = null, GeneralContext? content = null, ItemDeliverExtraParam? extraParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003COpenItemDeliverViewByHandInItem_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.items = items;
		obj.npcName = npcName;
		obj.titleTextId = titleTextId;
		obj.descriptionTextId = descriptionTextId;
		obj.content = content;
		obj.extraParam = extraParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenItemDeliverViewByHandInItem_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenItemDeliverViewByHandInGroup(IHandInGroup handInGroup, string npcName, string? titleTextId = null, string? descriptionTextId = null, GeneralContext? content = null, ItemDeliverExtraParam? extraParam = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (handInGroup == null || UiManager.Instance.IsViewOpen(EUiViewName.ItemDeliverView))
		{
			return;
		}
		InventoryModel instance = InventoryModel.Instance;
		DeliverData deliverData = new DeliverData(npcName, titleTextId, descriptionTextId, content, extraParam);
		EHandInItemType handInType = ((IHandInItem)handInGroup).HandInType;
		List<int> itemIds = ((IHandInItem)handInGroup).ItemIds;
		int count = ((IHandInItem)handInGroup).Count;
		for (int i = 0; i < handInGroup.Slot; i++)
		{
			if ((int)handInType == 0)
			{
				DeliverSlotData deliverSlotData = deliverData.AddSlotData(itemIds, count, handInType);
				if (itemIds.Count == 1)
				{
					int itemConfigId = itemIds[0];
					int itemCountByConfigId = instance.GetItemCountByConfigId(itemConfigId);
					deliverSlotData?.SetItem(itemConfigId, Math.Min(count, itemCountByConfigId));
				}
			}
			else
			{
				if ((int)handInType != 1)
				{
					continue;
				}
				List<int> list = new List<int>();
				ItemConfig instance2 = ItemConfig.Instance;
				foreach (int item in itemIds)
				{
					foreach (ItemInfo item2 in instance2.GetConfigListByItemType(item))
					{
						ItemInfo current2 = item2;
						int id = current2.Id;
						list.Add(id);
					}
				}
				deliverData.AddSlotData(list, count, handInType);
			}
		}
		OpenItemDeliverView(deliverData);
	}

	public static ItemDeliverController GetOrCreateInstance()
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
		_Instance = new ItemDeliverController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemDeliverController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
