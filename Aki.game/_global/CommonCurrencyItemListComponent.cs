using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonCurrencyItemListComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetCurrencyItemList_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonCurrencyItemListComponent _003C_003E4__this;

		public int[] itemIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonCurrencyItemListComponent commonCurrencyItemListComponent = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0033;
				}
				if (!commonCurrencyItemListComponent.IsExecuting)
				{
					commonCurrencyItemListComponent.IsExecuting = true;
					goto IL_0033;
				}
				commonCurrencyItemListComponent.PendingItemIdList = itemIdList;
				goto end_IL_000e;
				IL_0033:
				try
				{
					Awaiter val;
					UniTask val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0108;
						}
						val2 = commonCurrencyItemListComponent.SetCurrencyItemListInternal(itemIdList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCurrencyItemList_003Ed__9>(ref val, ref this);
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
					goto IL_010f;
					IL_0108:
					val.GetResult();
					goto IL_010f;
					IL_010f:
					if (commonCurrencyItemListComponent.PendingItemIdList != null)
					{
						int[] pendingItemIdList = commonCurrencyItemListComponent.PendingItemIdList;
						commonCurrencyItemListComponent.PendingItemIdList = null;
						val2 = commonCurrencyItemListComponent.SetCurrencyItemListInternal(pendingItemIdList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCurrencyItemList_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_0108;
					}
				}
				finally
				{
					if (num < 0)
					{
						commonCurrencyItemListComponent.IsExecuting = false;
					}
				}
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
	private struct _003CSetCurrencyItemListInternal_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonCurrencyItemListComponent _003C_003E4__this;

		public int[] itemIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonCurrencyItemListComponent commonCurrencyItemListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (commonCurrencyItemListComponent.CurrencyItemList == null)
					{
						commonCurrencyItemListComponent.CurrencyItemList = new List<CommonCurrencyItem>();
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = commonCurrencyItemListComponent.CurrencyItemList.Count; i < itemIdList.Length; i++)
					{
						CommonCurrencyItem currentItemByItemId = commonCurrencyItemListComponent.GetCurrentItemByItemId(itemIdList[i]);
						commonCurrencyItemListComponent.CurrencyItemList.Add(currentItemByItemId);
						UniTask item = currentItemByItemId.CreateByResourceIdAsync(commonCurrencyItemListComponent.ResourceId, commonCurrencyItemListComponent.RootItem);
						list.Add(item);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCurrencyItemListInternal_003Ed__8>(ref val2, ref this);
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
				for (int j = 0; j < itemIdList.Length; j++)
				{
					CommonCurrencyItem commonCurrencyItem = commonCurrencyItemListComponent.CurrencyItemList[j];
					commonCurrencyItem.RefreshTemp(itemIdList[j]);
					commonCurrencyItem.SetActive(visibility: true);
					commonCurrencyItem.RefreshAddButtonActive();
				}
				for (int k = itemIdList.Length; k < commonCurrencyItemListComponent.CurrencyItemList.Count; k++)
				{
					commonCurrencyItemListComponent.CurrencyItemList[k].SetActive(visibility: false);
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

	private List<CommonCurrencyItem> CurrencyItemList;

	private readonly UUIItem RootItem;

	private string ResourceId = "UIItem_CommonCurrencyItem";

	private bool IsExecuting;

	private int[]? PendingItemIdList;

	public CommonCurrencyItemListComponent(UUIItem rootItem)
	{
		RootItem = rootItem;
	}

	public void SetResourceId(string resourceId)
	{
		ResourceId = resourceId;
	}

	private CommonCurrencyItem GetCurrentItemByItemId(int itemId)
	{
		if (PowerModel.Instance.CheckItemIfPowerItem(itemId))
		{
			return new PowerCurrencyItem();
		}
		return new CommonCurrencyItem();
	}

	[AsyncStateMachine(typeof(_003CSetCurrencyItemListInternal_003Ed__8))]
	private UniTask SetCurrencyItemListInternal(int[] itemIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCurrencyItemListInternal_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIdList = itemIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCurrencyItemListInternal_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetCurrencyItemList_003Ed__9))]
	public UniTask SetCurrencyItemList(int[] itemIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCurrencyItemList_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIdList = itemIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCurrencyItemList_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public List<CommonCurrencyItem> GetCurrencyItemList()
	{
		return CurrencyItemList;
	}
}
