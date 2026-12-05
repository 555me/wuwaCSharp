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

public class RoleTowerTokenZoneItem : GridProxyAbstract<RoleTowerTokenZoneItemData>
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

		public RoleTowerTokenZoneItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerTokenZoneItem roleTowerTokenZoneItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)roleTowerTokenZoneItem).OnBeforeStartAsync();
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
				roleTowerTokenZoneItem.ItemLayout = new GenericLayout<RoleTowerTokenItem, RoleTowerTokenItemData>((UUILayoutBase)(object)roleTowerTokenZoneItem.GetGridLayout(1), roleTowerTokenZoneItem.CreateTokenItem);
				UUIGridLayout? gridLayout = roleTowerTokenZoneItem.GetGridLayout(1);
				object obj;
				if (gridLayout == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)gridLayout).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				}
				roleTowerTokenZoneItem.ItemListAnim = (UUIInturnAnimController?)((obj is UUIInturnAnimController) ? obj : null);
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

		public RoleTowerTokenZoneItem _003C_003E4__this;

		public RoleTowerTokenZoneItemData data;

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
			RoleTowerTokenZoneItem roleTowerTokenZoneItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTowerTokenZoneItem.ItemData = data;
					UniTask val = roleTowerTokenZoneItem.ItemLayout?.RefreshByDataAsync(roleTowerTokenZoneItem.ItemData?.TokenList ?? new List<RoleTowerTokenItemData>(), playGridAnim: true) ?? UniTask.CompletedTask;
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
				roleTowerTokenZoneItem.GetText(0).ShowTextNew(roleTowerTokenZoneItem.ItemData.Title);
				roleTowerTokenZoneItem.TryPlayListAnim();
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

	private RoleTowerTokenZoneItemData? ItemData;

	private GenericLayout<RoleTowerTokenItem, RoleTowerTokenItemData>? ItemLayout;

	public Action<RoleTowerTokenItemData>? OnItemClickCallback;

	private UUIInturnAnimController? ItemListAnim;

	private bool AlreadyPlayedListAnim;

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
	public override UniTask RefreshAsync(RoleTowerTokenZoneItemData data, bool isSelected, int gridIndex)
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

	public override void Refresh(RoleTowerTokenZoneItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		ItemLayout?.RefreshByData(ItemData?.TokenList ?? new List<RoleTowerTokenItemData>(), null, playGridAnim: true);
		GetText(0).ShowTextNew(ItemData.Title);
		TryPlayListAnim();
	}

	private void TryPlayListAnim()
	{
		if (!AlreadyPlayedListAnim)
		{
			AlreadyPlayedListAnim = true;
			UUIInturnAnimController? itemListAnim = ItemListAnim;
			if (itemListAnim != null)
			{
				itemListAnim.Play("", -1, false);
			}
		}
	}

	private RoleTowerTokenItem CreateTokenItem()
	{
		return new RoleTowerTokenItem
		{
			OnItemClickCallback = OnItemClickCallback
		};
	}

	public UUIItem? GetTokenUiItemByIndex(int index)
	{
		return ItemLayout?.GetItemByIndex(index);
	}

	public void UpdateTokenInfo()
	{
		List<RoleTowerTokenItem> list = ItemLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].UpdateTokenInfo();
			}
		}
	}

	public void UpdateTokenSelected()
	{
		List<RoleTowerTokenItem> list = ItemLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].UpdateTokenSelected();
			}
		}
	}
}
