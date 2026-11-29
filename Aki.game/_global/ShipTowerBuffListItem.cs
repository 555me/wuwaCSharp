using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerBuffListItem : GridProxyAbstract<ShipTowerBuffQuality>
{
	private static class EChildType
	{
		public const int TxtTitle = 0;

		public const int GridLayoutItemList = 1;

		public const int ItemItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerBuffListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerBuffListItem shipTowerBuffListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)shipTowerBuffListItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				shipTowerBuffListItem.ItemLayout = new GenericLayout<ShipTowerBuffItem, ShipTowerBuffData>((UUILayoutBase)(object)shipTowerBuffListItem.GetGridLayout(1), shipTowerBuffListItem.CreateBuffItem);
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
	private struct _003CRefreshAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerBuffListItem _003C_003E4__this;

		public ShipTowerBuffQuality data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerBuffListItem shipTowerBuffListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerBuffListItem.ItemData = data;
					UniTask val = shipTowerBuffListItem.ItemLayout?.RefreshByDataAsync(shipTowerBuffListItem.ItemData?.BuffList ?? new List<ShipTowerBuffData>(), playGridAnim: true) ?? UniTask.CompletedTask;
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__8>(ref val2, ref this);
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
				shipTowerBuffListItem.GetText(0).ShowTextNew(shipTowerBuffListItem.ItemData.Title);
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

	private ShipTowerBuffQuality? ItemData;

	private GenericLayout<ShipTowerBuffItem, ShipTowerBuffData>? ItemLayout;

	public Action<ShipTowerBuffData>? OnItemClickCallback;

	public Func<int?>? GetStageIdCallback;

	public Action? BuffComponentLoadedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__8))]
	public override UniTask RefreshAsync(ShipTowerBuffQuality data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(ShipTowerBuffQuality data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		ItemLayout?.RefreshByData(ItemData?.BuffList ?? new List<ShipTowerBuffData>(), null, playGridAnim: true);
		GetText(0).ShowTextNew(ItemData.Title);
	}

	private ShipTowerBuffItem CreateBuffItem()
	{
		return new ShipTowerBuffItem
		{
			OnItemClickCallback = OnItemClickCallback,
			GetStageIdCallback = GetStageIdCallback,
			AllComponentLoadedCallback = BuffComponentLoadedCallback
		};
	}

	public void UpdateBuffInfo()
	{
		List<ShipTowerBuffItem> list = ItemLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].UpdateBuffInfo();
			}
		}
	}

	public void UpdateBuffSelected()
	{
		List<ShipTowerBuffItem> list = ItemLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].UpdateBuffSelected();
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (ItemData == null || ItemData.BuffList.Count == 0)
		{
			return null;
		}
		if (configParams.Length != 3)
		{
			return null;
		}
		if (!int.TryParse(configParams[2], out var result) || result < 0 || result >= ItemData.BuffList.Count)
		{
			return null;
		}
		UUIItem val = ItemLayout?.GetItemByIndex(result);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
