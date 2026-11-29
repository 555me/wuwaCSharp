using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class PopupCaptionItem : UiPanelBase
{
	private static class EComponents
	{
		public const int TitleIcon = 0;

		public const int Title = 1;

		public const int HelpBtn = 2;

		public const int BackBtn = 3;

		public const int CostContent = 4;

		public const int ToggleRoot = 5;

		public const int HomeBtnRoot = 6;

		public const int TitleIconRoot = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaptionStateItem_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PopupCaptionItem _003C_003E4__this;

		public Action callback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PopupCaptionItem popupCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					popupCaptionItem.CaptionStateItem = new PopupCaptionStateItem();
					UniTask val = popupCaptionItem.CaptionStateItem.CreateByResourceIdAsync("PnlCaptionStateA", popupCaptionItem.GetItem(5));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionStateItem_003Ed__38>(ref val2, ref this);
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
				popupCaptionItem.CaptionStateItem.BindClick(callback);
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
	private struct _003CCreateToggleTab_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PopupCaptionItem _003C_003E4__this;

		public Action<EToggleState> callback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PopupCaptionItem popupCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					popupCaptionItem.ToggleItem = new PopupCaptionToggleItem();
					UniTask val = popupCaptionItem.ToggleItem.CreateByResourceIdAsync("TogTabCName", popupCaptionItem.GetItem(5));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToggleTab_003Ed__33>(ref val2, ref this);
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
				popupCaptionItem.ToggleItem.SetClickToggleCallback(callback);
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
	private struct _003CSetCurrencyItemList_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PopupCaptionItem _003C_003E4__this;

		public int[] itemIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PopupCaptionItem popupCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				if (popupCaptionItem.CurrencyItemListComponent != null)
				{
					UniTask val2 = popupCaptionItem.CurrencyItemListComponent.SetCurrencyItemList(itemIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCurrencyItemList_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_000e;
				IL_0078:
				val.GetResult();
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
	private struct _003CSetTitleIconAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PopupCaptionItem _003C_003E4__this;

		public string iconPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PopupCaptionItem popupCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = popupCaptionItem.SetSpriteAsync(iconPath, popupCaptionItem.GetSprite(0), setSize: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTitleIconAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003CSetTitleIconByResourceId_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string resourceId;

		public PopupCaptionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PopupCaptionItem popupCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					UniTask val = popupCaptionItem.SetSpriteAsync(resourcePath, popupCaptionItem.GetSprite(0), setSize: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTitleIconByResourceId_003Ed__23>(ref val2, ref this);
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

	private CommonCurrencyItemListComponent CurrencyItemListComponent;

	private PopupCaptionToggleItem ToggleItem;

	private PopupCaptionStateItem CaptionStateItem;

	protected Action OnClickCloseBtnCall;

	protected Action OnClickHelpBtnCall;

	public PopupCaptionItem(UUIItem? item = null)
	{
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickCloseBtn));
		num++;
		span2[num] = (2, new Action(OnClickHelpBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CurrencyItemListComponent = new CommonCurrencyItemListComponent(GetItem(4));
	}

	private void OnClickCloseBtn()
	{
		if (OnClickCloseBtnCall != null)
		{
			OnClickCloseBtnCall();
		}
	}

	private void OnClickHelpBtn()
	{
		if (OnClickHelpBtnCall != null)
		{
			OnClickHelpBtnCall();
		}
	}

	public void SetCloseBtnActive(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(3)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(state);
		}
		SetHomeBtnShowState(state);
	}

	public void SetHelpBtnActive(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(2)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(state);
		}
	}

	public void SetCloseCallBack(Action call)
	{
		OnClickCloseBtnCall = call;
	}

	public void SetHelpCallBack(Action call)
	{
		OnClickHelpBtnCall = call;
	}

	public void SetCloseBtnRaycast(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(3)).RootUIComp.Get();
		if (val != null)
		{
			val.SetRaycastTarget(state);
		}
	}

	public void SetCloseBtnShowState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(3)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(state);
		}
		SetHomeBtnShowState(state);
	}

	public void SetHomeBtnShowState(bool state)
	{
		GetItem(6).SetUIActive(state);
	}

	public void SetTitle(string title)
	{
		GetText(1).SetText(title, true);
	}

	public void SetTitleByTextIdAndArg(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textId, args);
	}

	public void SetTitleByTextIdAndArgNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetTitleByTitleData(CommonTabTitleData titleData)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), titleData.TextId, titleData.Args);
	}

	public void SetTitleLocalText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}

	[AsyncStateMachine(typeof(_003CSetTitleIconByResourceId_003Ed__23))]
	public UniTask SetTitleIconByResourceId(string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTitleIconByResourceId_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTitleIconByResourceId_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetTitleIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false);
	}

	[AsyncStateMachine(typeof(_003CSetTitleIconAsync_003Ed__25))]
	public UniTask SetTitleIconAsync(string iconPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTitleIconAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.iconPath = iconPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTitleIconAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetTitleTextActive(bool value)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(value);
		}
	}

	public void SetTitleIconVisible(bool bVisible)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bVisible);
		}
	}

	public void SetCurrencyItemVisible(bool bVisible)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	[AsyncStateMachine(typeof(_003CSetCurrencyItemList_003Ed__29))]
	public UniTask SetCurrencyItemList(int[] itemIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCurrencyItemList_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIdList = itemIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCurrencyItemList_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCurrencyItemResourceId(string resourceId)
	{
		CurrencyItemListComponent?.SetResourceId(resourceId);
	}

	public List<CommonCurrencyItem>? GetCurrencyItemList()
	{
		return CurrencyItemListComponent?.GetCurrencyItemList();
	}

	public void SetCurrencyItemBtnFunction(int itemId, Action<int> callBack)
	{
		List<CommonCurrencyItem> list = CurrencyItemListComponent?.GetCurrencyItemList();
		if (list == null)
		{
			return;
		}
		foreach (CommonCurrencyItem item in list)
		{
			if (item.ItemId == itemId)
			{
				item.SetButtonFunction(callBack);
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateToggleTab_003Ed__33))]
	public UniTask CreateToggleTab(Action<EToggleState> callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToggleTab_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToggleTab_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetToggleName(string name)
	{
		ToggleItem?.SetNameText(name);
	}

	public void SetToggleVisible(bool visible)
	{
		ToggleItem?.SetUiActive(visible);
	}

	public EToggleState GetToggleState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (ToggleItem == null)
		{
			return (EToggleState)0;
		}
		return ToggleItem.GetToggleState();
	}

	public UUIItem GetCostContent()
	{
		return GetItem(4);
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionStateItem_003Ed__38))]
	public UniTask CreateCaptionStateItem(Action callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionStateItem_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionStateItem_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCaptionStateTip(string localKey)
	{
		CaptionStateItem?.SetTipsLocalText(localKey);
	}

	public void SetCaptionStateActive(bool active)
	{
		CaptionStateItem?.SetActive(active);
	}

	public void SetCaptionChangeColor(bool useChangeColor)
	{
		CaptionStateItem?.SetCaptionChangeColor(useChangeColor);
	}

	public UUIItem GetToggleRootItem()
	{
		return GetItem(5);
	}

	public void CreateHomeBtn(EUiViewName viewName, string? tag = null, bool snapSize = false)
	{
		HomeBtnController.Instance.CreateHomeBtnFromUiItem(GetItem(6), viewName, tag, snapSize);
	}

	public UUIItem GetHomeBtnRootItem()
	{
		return GetItem(6);
	}

	public UUIItem? GetTitleIconRootItem()
	{
		return GetItem(7);
	}

	public UUIButtonComponent GetHelpBtn()
	{
		return GetButton(2);
	}

	public UUIButtonComponent GetCloseBtn()
	{
		return GetButton(3);
	}
}
