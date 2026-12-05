using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemTipsWithButtonComponent : UiPanelBase
{
	private enum EItemTipsWithButtonNode
	{
		TipsItem,
		PanelBtn,
		Button,
		LockState,
		PanelPreview,
		BtnPreview
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemTipsWithButtonComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemTipsWithButtonComponent itemTipsWithButtonComponent = _003C_003E4__this;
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
						goto IL_00ff;
					}
					itemTipsWithButtonComponent.ItemTipsComponentContentComponent = new ItemTipsComponentContentComponent();
					val2 = itemTipsWithButtonComponent.ItemTipsComponentContentComponent.CreateByActorAsync(((UActorComponent)itemTipsWithButtonComponent.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				itemTipsWithButtonComponent.LockState = new ItemTipsLockState();
				val2 = itemTipsWithButtonComponent.LockState.Init(itemTipsWithButtonComponent.GetItem(3));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_00ff;
				IL_00ff:
				val.GetResult();
				itemTipsWithButtonComponent.LockState.SetActive(visibility: false);
				itemTipsWithButtonComponent.GetItem(4).SetUIActive(false);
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
	private struct _003CSetButtonEnableByIndex_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemTipsWithButtonComponent _003C_003E4__this;

		public int index;

		public bool bEnable;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemTipsWithButtonComponent itemTipsWithButtonComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (itemTipsWithButtonComponent.ReloadFinishState == null)
					{
						goto IL_007a;
					}
					UniTask promise = itemTipsWithButtonComponent.ReloadFinishState.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetButtonEnableByIndex_003Ed__15>(ref val, ref this);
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
				goto IL_007a;
				IL_007a:
				if (itemTipsWithButtonComponent.ButtonLayout.GetLayoutItemMap().TryGetValue(index, out LayoutButtonItem value))
				{
					value?.SetEnableClick(bEnable);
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
	private struct _003CSetButtonRedDotVisible_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemTipsWithButtonComponent _003C_003E4__this;

		public int index;

		public bool bVisible;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemTipsWithButtonComponent itemTipsWithButtonComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (itemTipsWithButtonComponent.ReloadFinishState == null)
					{
						goto IL_007a;
					}
					UniTask promise = itemTipsWithButtonComponent.ReloadFinishState.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetButtonRedDotVisible_003Ed__17>(ref val, ref this);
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
				goto IL_007a;
				IL_007a:
				if (itemTipsWithButtonComponent.ButtonLayout.GetLayoutItemMap().TryGetValue(index, out LayoutButtonItem value))
				{
					value?.SetRedDotVisible(bVisible);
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
	private struct _003CSetButtonTextByIndex_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemTipsWithButtonComponent _003C_003E4__this;

		public int index;

		public string text;

		public string[] textParams;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemTipsWithButtonComponent itemTipsWithButtonComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (itemTipsWithButtonComponent.ReloadFinishState == null)
					{
						goto IL_007d;
					}
					UniTask promise = itemTipsWithButtonComponent.ReloadFinishState.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetButtonTextByIndex_003Ed__14>(ref val, ref this);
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
				goto IL_007d;
				IL_007d:
				if (itemTipsWithButtonComponent.ButtonLayout.GetLayoutItemMap().TryGetValue(index, out LayoutButtonItem value))
				{
					value?.SetLocalText(text, textParams);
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

	private ItemTipsComponentContentComponent? ItemTipsComponentContentComponent;

	private GenericLayout<LayoutButtonItem, ButtonItemData>? ButtonLayout;

	private CustomPromise? ReloadFinishState;

	private ItemTipsLockState? LockState;

	private readonly Func<LayoutButtonItem> InitGridItem = () => new LayoutButtonItem();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickPreview));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<LayoutButtonItem> initGridItem = InitGridItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ButtonLayout = new GenericLayout<LayoutButtonItem, ButtonItemData>((UUILayoutBase)(object)horizontalLayout, initGridItem, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		ItemTipsComponentContentComponent.Destroy();
		ButtonLayout.ClearChildren();
	}

	public void RefreshTips(ItemTipsData tipsData)
	{
		ItemTipsComponentContentComponent.Refresh(tipsData);
	}

	public void SetTipsNumShow(bool isShow)
	{
		ItemTipsComponentContentComponent.SetTipsNumShow(isShow);
	}

	public void RefreshButton(List<IButtonInfo> buttonData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		ReloadFinishState = new CustomPromise();
		List<ButtonItemData> list = new List<ButtonItemData>();
		foreach (IButtonInfo buttonDatum in buttonData)
		{
			ButtonItemData buttonItemData = new ButtonItemData();
			buttonItemData.OnClickCallback = buttonDatum.Function;
			buttonItemData.ButtonText = buttonDatum.Text;
			buttonItemData.RedDotName = buttonDatum.RedDotName;
			buttonItemData.Index = buttonDatum.Index;
			list.Add(buttonItemData);
		}
		ButtonLayout.RefreshByData(list, () =>
		{
			if (!ReloadFinishState.IsFulfilled)
			{
				CustomPromise? reloadFinishState = ReloadFinishState;
				if (reloadFinishState != null)
				{
					reloadFinishState.SetResult();
				}
			}
		});
	}

	public void ClearButtonList()
	{
		ButtonLayout.RefreshByData(new List<ButtonItemData>());
	}

	[AsyncStateMachine(typeof(_003CSetButtonTextByIndex_003Ed__14))]
	public UniTask SetButtonTextByIndex(int index, string text, string[]? textParams = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetButtonTextByIndex_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.text = text;
		obj.textParams = textParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetButtonTextByIndex_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetButtonEnableByIndex_003Ed__15))]
	public UniTask SetButtonEnableByIndex(int index, bool bEnable)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetButtonEnableByIndex_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.bEnable = bEnable;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetButtonEnableByIndex_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetButtonPanelVisible(bool isVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetHorizontalLayout(1)).RootUIComp.Get().SetUIActive(isVisible);
	}

	[AsyncStateMachine(typeof(_003CSetButtonRedDotVisible_003Ed__17))]
	public UniTask SetButtonRedDotVisible(int index, bool bVisible)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetButtonRedDotVisible_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.bVisible = bVisible;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetButtonRedDotVisible_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetVisible(bool isShow)
	{
		SetActive(isShow);
	}

	public void SetTipsComponentLockButton(bool isShow)
	{
		ItemTipsComponentContentComponent.SetTipsComponentLockButton(isShow);
	}

	public void SetLockStateData(IItemTipsLockStateData? data = null)
	{
		LockState.UpdateData(data);
	}

	public void SetLockStateVisible(bool isShow = false)
	{
		LockState.SetActive(isShow);
	}

	public void SetPreviewVisible(bool isPreview = false)
	{
		GetItem(4).SetUIActive(isPreview);
	}

	private void OnClickPreview()
	{
		ESkipName tipsPreviewType = ItemTipsComponentContentComponent.GetTipsPreviewType();
		int tipsItemConfigId = ItemTipsComponentContentComponent.GetTipsItemConfigId();
		SkipTaskManager.Run(tipsPreviewType, tipsItemConfigId);
	}
}
