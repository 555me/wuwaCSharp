using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class Formation3DTabComponent : UiPanelBase, IFormationTabComponent
{
	private enum EFormation3DTabComponent
	{
		Title,
		LoopScrollView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTabItemAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Formation3DTabComponent _003C_003E4__this;

		public int length;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Formation3DTabComponent formation3DTabComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<CommonTabItemData> list = new List<CommonTabItemData>();
					for (int i = 0; i < length; i++)
					{
						list.Add(new CommonTabItemData
						{
							Index = i,
							Data = formation3DTabComponent.TabComponentData.GetCommonData(i)
						});
					}
					formation3DTabComponent.TabLoopScrollView.DeselectCurrentGridProxy();
					UniTask val = formation3DTabComponent.TabLoopScrollView.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemAsync_003Ed__14>(ref val2, ref this);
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

	private readonly CommonTabComponentData<EditFormationTabItem> TabComponentData;

	private readonly Func<int, bool> IsCurrentTab;

	private CommonTabTitle? TabTitle;

	private LoopScrollView<Formation3DTabItem, CommonTabItemData>? TabLoopScrollView;

	private Func<int, bool>? CanExecuteChangeInternal;

	public Formation3DTabComponent(UUIItem uiItem, CommonTabComponentData<EditFormationTabItem> data, Func<int, bool> isCurrentTab)
	{
		TabComponentData = data;
		IsCurrentTab = isCurrentTab;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	void IFormationTabComponent.Destroy()
	{
		Destroy();
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(1);
		TabLoopScrollView = new LoopScrollView<Formation3DTabItem, CommonTabItemData>(loopScrollViewComponent, TWeakObjectPtr<AUIBaseActor>.op_Implicit(loopScrollViewComponent.TemplateGrid), ProxyCreate);
		TabTitle = new CommonTabTitle(GetItem(0));
	}

	protected override void OnBeforeDestroy()
	{
		TabTitle?.Destroy();
		TabTitle = null;
		TabLoopScrollView = null;
	}

	private Formation3DTabItem ProxyCreate()
	{
		Formation3DTabItem formation3DTabItem = new Formation3DTabItem(IsCurrentTab);
		formation3DTabItem.InitTabItem();
		formation3DTabItem.SetSelectedCallBack(ToggleCallBack);
		formation3DTabItem.SetCanExecuteChange(CanExecuteChange);
		return formation3DTabItem;
	}

	private bool CanExecuteChange(int index, bool forceSwitch)
	{
		if (TabLoopScrollView.GetSelectedGridIndex() == index && !forceSwitch)
		{
			return false;
		}
		return CanExecuteChangeInternal?.Invoke(index) ?? true;
	}

	private void ToggleCallBack(int index)
	{
		TabLoopScrollView.SelectGridProxy(index);
		CommonTabData commonTabData = TabComponentData.GetCommonData(index);
		if (commonTabData != null)
		{
			TabTitle.UpdateIcon(commonTabData.GetSmallIcon());
			TabTitle.UpdateTitle(commonTabData.GetTitleData());
		}
		TabComponentData.ToggleCallBack(index);
	}

	[AsyncStateMachine(typeof(_003CRefreshTabItemAsync_003Ed__14))]
	public UniTask RefreshTabItemAsync(int length)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false)
	{
		if (bIgnored)
		{
			TabLoopScrollView.DeselectCurrentGridProxy();
		}
		if (TabLoopScrollView.GetSelectedGridIndex() != index && CanExecuteChange(index, forceSwitch: true))
		{
			TabLoopScrollView.SelectGridProxy(index);
			ToggleCallBack(index);
		}
	}

	public int GetSelectedIndex()
	{
		return TabLoopScrollView.GetSelectedGridIndex();
	}

	public void ScrollToToggleByIndex(int index)
	{
		TabLoopScrollView.ScrollToGridIndexLate(index, playGridAnim: false);
	}

	public void SetInitialNavigationFocus()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		int selectedIndex = GetSelectedIndex();
		if (selectedIndex >= 0)
		{
			TabLoopScrollView.ScrollToGridIndex(selectedIndex, playGridAnim: false);
			EditFormationTabItem tabItemByIndex = GetTabItemByIndex(selectedIndex);
			if (tabItemByIndex != null && tabItemByIndex.GridIndex == selectedIndex)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(tabItemByIndex.GetRootItem(), checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	public EditFormationTabItem? GetTabItemByIndex(int index)
	{
		if (!TabLoopScrollView.IsGridDisplaying(index))
		{
			return null;
		}
		return TabLoopScrollView.UnsafeGetGridProxy(index);
	}

	public void RefreshTitleByIndex(int index)
	{
		CommonTabData commonTabData = TabComponentData.GetCommonData(index);
		if (commonTabData != null)
		{
			TabTitle.UpdateTitle(commonTabData.GetTitleData());
		}
	}

	public void SetCanChange(Func<int, bool> callback)
	{
		CanExecuteChangeInternal = callback;
	}
}
