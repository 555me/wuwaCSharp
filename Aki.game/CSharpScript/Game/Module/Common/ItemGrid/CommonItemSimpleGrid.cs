using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.ItemGrid;

public class CommonItemSimpleGrid : GridProxyAbstract<TItem>
{
	private enum EChildComponentType
	{
		SpriteQuality,
		TextureIcon,
		TextCount,
		NumItem,
		ToggleClick,
		CanReceiveSprite,
		LockSprite,
		ReceivedItem
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public CustomPromise texturePromise;

		public CustomPromise spritePromise;

		internal void _003CUpdateViewAsync_003Eb__0(bool _)
		{
			texturePromise.SetResult();
		}

		internal void _003CUpdateViewAsync_003Eb__1(bool _)
		{
			spritePromise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshItemAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonItemSimpleGrid _003C_003E4__this;

		public int itemConfigId;

		public int itemCount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonItemSimpleGrid commonItemSimpleGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					commonItemSimpleGrid.ItemConfigId = itemConfigId;
					UniTask val = commonItemSimpleGrid.UpdateViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemAsync_003Ed__27>(ref val2, ref this);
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
				commonItemSimpleGrid.SetCount(itemCount);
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
	private struct _003CUpdateViewAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonItemSimpleGrid _003C_003E4__this;

		private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Expected Obj, but got Unknown
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonItemSimpleGrid commonItemSimpleGrid = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask promise;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0169;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass28_0();
					_003C_003E8__1.texturePromise = new CustomPromise();
					commonItemSimpleGrid.SetItemIcon(commonItemSimpleGrid.GetTexture(1), commonItemSimpleGrid.ItemConfigId, null, (bool _) =>
					{
						_003C_003E8__1.texturePromise.SetResult();
					});
					promise = _003C_003E8__1.texturePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewAsync_003Ed__28>(ref val, ref this);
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
				_003C_003E8__1.spritePromise = new CustomPromise();
				commonItemSimpleGrid.SetItemQualityIcon(commonItemSimpleGrid.GetSprite(0), commonItemSimpleGrid.ItemConfigId, null, (EQualityIconType)0, (bool _) =>
				{
					_003C_003E8__1.spritePromise.SetResult();
				});
				promise = _003C_003E8__1.spritePromise.Promise;
				val = promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewAsync_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_0169;
				IL_0169:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private int ItemConfigId;

	private string CountTextId = "ShowCount";

	private EUiViewName? BelongViewName;

	private Action<int>? ClickCallback;

	public int GetItemId()
	{
		return ItemConfigId;
	}

	public CommonItemSimpleGrid()
	{
		ClickCallback = (int itemConfigId) =>
		{
			ItemController.Instance.OpenItemTipsByItemId(itemConfigId);
		};
	}

	public CommonItemSimpleGrid(AActor? commonItemActor = null)
	{
		ClickCallback = (int itemConfigId) =>
		{
			ItemController.Instance.OpenItemTipsByItemId(itemConfigId);
		};
		if (commonItemActor != null)
		{
			CreateThenShowByActor(commonItemActor);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int, int>(EEventName.CloseItemTips, OnCloseItemTips);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.CloseItemTips, (Delegate)new Action<int, int>(OnCloseItemTips));
	}

	private void OnCloseItemTips(int itemId, int i)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (itemId == ItemConfigId)
		{
			GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (ClickCallback != null && (int)state == 1)
		{
			ClickCallback(ItemConfigId);
		}
	}

	public void ResetToggleClick()
	{
		((FMulticastScriptDelegate)GetExtendToggle(4).OnStateChange).Clear();
		GetExtendToggle(4).OnStateChange.Add((Action<EToggleState>)OnToggleClick);
	}

	private void UpdateView()
	{
		UUITexture texture = GetTexture(1);
		SetItemIcon(texture, ItemConfigId, BelongViewName);
		UUISprite sprite = GetSprite(0);
		SetItemQualityIcon(sprite, ItemConfigId, BelongViewName, (EQualityIconType)0);
	}

	public override void Refresh(TItem data, bool isSelect, int gridIndex)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		RefreshItem(itemData.ItemId, count);
	}

	public void SetQualityActive(bool isShow)
	{
		((UUIItem)GetSprite(0)).SetUIActive(isShow);
	}

	public void SetCanReceiveActive(bool isShow)
	{
		((UUIItem)GetSprite(5)).SetUIActive(false);
	}

	public void SetLockReceiveActive(bool isShow)
	{
		((UUIItem)GetSprite(6)).SetUIActive(isShow);
	}

	public void SetReceivedActive(bool isShow)
	{
		GetItem(7).SetUIActive(isShow);
	}

	public void SetBelongViewName(EUiViewName viewName)
	{
		BelongViewName = viewName;
	}

	public void RefreshItem(int itemConfigId, int itemCount = 0)
	{
		ItemConfigId = itemConfigId;
		UpdateView();
		SetCount(itemCount);
	}

	public void BindClickCallback(Action<int> clickCallback)
	{
		ClickCallback = clickCallback;
	}

	private void SetCount(int count = 0)
	{
		if (count == 0)
		{
			GetCountItem().SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalText(GetCountText(), CountTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(count));
		GetCountItem().SetUIActive(true);
	}

	private UUIText? GetCountText()
	{
		return GetText(2);
	}

	private UUIItem? GetCountItem()
	{
		return GetItem(3);
	}

	public void SetCountTextId(string textId)
	{
		CountTextId = textId;
	}

	[AsyncStateMachine(typeof(_003CRefreshItemAsync_003Ed__27))]
	public UniTask RefreshItemAsync(int itemConfigId, int itemCount = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemConfigId = itemConfigId;
		obj.itemCount = itemCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateViewAsync_003Ed__28))]
	private UniTask UpdateViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateViewAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateViewAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
