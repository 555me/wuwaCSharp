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

public class MechaListComponent : UiPanelBase
{
	private enum EComponent
	{
		ExpandPnl,
		ExpandScrollView,
		ExpandItem,
		FoldButton,
		FoldPnl,
		FoldItem,
		ExpandButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaListComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaListComponent mechaListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaListComponent.FoldItem = new MechaListItem();
					UniTask val = mechaListComponent.FoldItem.CreateThenShowByActorAsync(((UActorComponent)mechaListComponent.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
	private struct _003CRefreshByData_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaListComponent _003C_003E4__this;

		public IReadOnlyList<int> modelIdList;

		public int selectModelId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaListComponent mechaListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaListComponent.ModelIdList = modelIdList;
					mechaListComponent.SelectModelId = selectModelId;
					if (modelIdList.Count <= 1)
					{
						mechaListComponent.IsExpand = false;
					}
					if (mechaListComponent.GetSelectIndex() < 0)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("机甲Id", selectModelId);
						buffer[1] = ("列表长度", modelIdList.Count);
						instance.Error((ELogModule)357, (ELogAuthor)98, "选中的机甲不在列表数据里", (ReadOnlySpan<(string, object)>)buffer);
					}
					mechaListComponent.RefreshPanelState();
					UniTask val = mechaListComponent.RefreshContentAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByData_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshContentAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaListComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaListComponent mechaListComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (mechaListComponent.IsExpand)
				{
					UniTask val2 = mechaListComponent.ExpandScrollView.RefreshByDataAsync(mechaListComponent.ModelIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshContentAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				mechaListComponent.RefreshFoldItem();
				goto end_IL_000e;
				IL_0084:
				val.GetResult();
				mechaListComponent.RefreshExpandSelect();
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

	private GenericScrollViewNew<MechaListItem, int>? ExpandScrollView;

	private MechaListItem? FoldItem;

	private IReadOnlyList<int> ModelIdList = new List<int>();

	private Action<int>? OnSelectCallback;

	private int SelectModelId;

	private bool IsExpand;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickExpand));
		num++;
		span2[num] = (3, new Action(OnClickFold));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		FoldItem?.SetClickCallback(OnItemClick);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<MechaListItem> gridProxyCreateFunction = CreateExpandItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ExpandScrollView = new GenericScrollViewNew<MechaListItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		if (FoldItem != null)
		{
			FoldItem.Destroy();
			FoldItem = null;
		}
		ExpandScrollView = null;
		OnSelectCallback = null;
	}

	public void SetSelectCallback(Action<int> callback)
	{
		OnSelectCallback = callback;
	}

	[AsyncStateMachine(typeof(_003CRefreshByData_003Ed__12))]
	public UniTask RefreshByData(IReadOnlyList<int> modelIdList, int selectModelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByData_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.modelIdList = modelIdList;
		obj.selectModelId = selectModelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByData_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MechaListItem CreateExpandItem()
	{
		MechaListItem mechaListItem = new MechaListItem();
		mechaListItem.SetClickCallback(OnItemClick);
		return mechaListItem;
	}

	private void OnClickExpand()
	{
		SetExpand(isExpand: true);
	}

	private void OnClickFold()
	{
		SetExpand(isExpand: false);
	}

	private void SetExpand(bool isExpand)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (IsExpand != isExpand)
		{
			IsExpand = isExpand;
			RefreshPanelState();
			UniTaskExtensions.Forget(RefreshContentAsync());
		}
	}

	private void RefreshPanelState()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!IsExpand);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(IsExpand);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(ModelIdList.Count > 1);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshContentAsync_003Ed__18))]
	private UniTask RefreshContentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshContentAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshContentAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnItemClick(int modelId)
	{
		if (modelId != SelectModelId)
		{
			SelectModelId = modelId;
			if (IsExpand)
			{
				RefreshExpandSelect();
			}
			else
			{
				RefreshFoldItem();
			}
			OnSelectCallback?.Invoke(modelId);
		}
	}

	private void RefreshExpandSelect()
	{
		int selectIndex = GetSelectIndex();
		if (selectIndex >= 0)
		{
			ExpandScrollView?.SelectGridProxy(selectIndex);
		}
	}

	private void RefreshFoldItem()
	{
		int selectIndex = GetSelectIndex();
		if (FoldItem != null && selectIndex >= 0)
		{
			FoldItem.Refresh(ModelIdList[selectIndex], isSelected: true, selectIndex);
		}
	}

	private int GetSelectIndex()
	{
		for (int i = 0; i < ModelIdList.Count; i++)
		{
			if (ModelIdList[i] == SelectModelId)
			{
				return i;
			}
		}
		return -1;
	}
}
