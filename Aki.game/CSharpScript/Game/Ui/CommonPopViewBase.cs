using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public abstract class CommonPopViewBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetCurrencyItemList_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonPopViewBase _003C_003E4__this;

		public int[] itemIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonPopViewBase commonPopViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				UUIItem costParent = commonPopViewBase.GetCostParent();
				if (costParent != null)
				{
					if (commonPopViewBase.CurrencyItemListComponent == null)
					{
						commonPopViewBase.CurrencyItemListComponent = new CommonCurrencyItemListComponent(costParent);
					}
					UniTask val2 = commonPopViewBase.CurrencyItemListComponent.SetCurrencyItemList(itemIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCurrencyItemList_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				Log.Instance.Error((ELogModule)40, (ELogAuthor)28, "找不到CostParent", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_008f:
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

	private CommonCurrencyItemListComponent? CurrencyItemListComponent;

	private bool MaskCallable = true;

	private ICommonPopView? SelfItem;

	protected UUIItem? ContentItem;

	protected UiViewInfo? ViewInfo;

	protected Action? OnClickBtnBtnCall;

	private bool OverrideCloseBtnFuncState;

	public void AttachItem(UUIItem item, UUIItem viewRoot)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem attachParent = GetAttachParent();
		if (attachParent != null)
		{
			UIAnchorHorizontalAlign anchorHAlign = item.GetAnchorHAlign();
			UIAnchorVerticalAlign anchorVAlign = item.GetAnchorVAlign();
			float stretchBottom = item.GetStretchBottom();
			float stretchLeft = item.GetStretchLeft();
			float stretchRight = item.GetStretchRight();
			float stretchTop = item.GetStretchTop();
			item.SetUIParent(attachParent, false);
			item.SetAnchorAlign(anchorHAlign, anchorVAlign);
			item.SetStretchBottom(stretchBottom);
			item.SetStretchLeft(stretchLeft);
			item.SetStretchRight(stretchRight);
			item.SetStretchTop(stretchTop);
			if (viewRoot != item)
			{
				viewRoot.SetAnchorAlign(anchorHAlign, anchorVAlign);
				viewRoot.SetStretchBottom(stretchBottom);
				viewRoot.SetStretchLeft(stretchLeft);
				viewRoot.SetStretchRight(stretchRight);
				viewRoot.SetStretchTop(stretchTop);
			}
		}
	}

	protected void OnClickMaskButton()
	{
		if (MaskCallable)
		{
			TryHideSelf();
		}
	}

	protected void OnClickCloseBtn()
	{
		TryHideSelf();
	}

	public virtual UUIItem? GetAttachParent()
	{
		Log.Instance.Error((ELogModule)40, (ELogAuthor)28, "子类没有重写获取父物体方法", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public virtual void OnSetCloseBtnInteractive(bool state)
	{
	}

	public virtual void OnSetHelpButtonActive(bool state)
	{
	}

	public virtual void OnSetTitleByTextIdAndArg(string textId, params object[] args)
	{
	}

	public virtual void OnSetBackBtnShowState(bool state)
	{
	}

	public virtual void OnRefreshCost(CommonCurrencyItem[] commonCurrencyItemList)
	{
	}

	public virtual UUIItem? GetCostParent()
	{
		return null;
	}

	public void SetViewInfo(UiViewInfo info)
	{
		ViewInfo = info;
	}

	public void SetPopupViewBase()
	{
		if (this is ICommonPopView)
		{
			SelfItem = this as ICommonPopView;
		}
	}

	protected void TryHideSelf()
	{
		OnClickHideFunction();
	}

	public void OverrideBackBtnCallBack(Action call)
	{
		OnClickBtnBtnCall = call;
		OverrideCloseBtnFuncState = true;
	}

	private void OnClickHideFunction()
	{
		if (OverrideCloseBtnFuncState)
		{
			OnClickBtnBtnCall?.Invoke();
		}
		else if (ViewInfo != null)
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		}
	}

	public void SetCloseBtnInteractive(bool state)
	{
		SelfItem?.OnSetCloseBtnInteractive(state);
	}

	public void SetHelpButtonActive(bool state)
	{
		SelfItem?.OnSetHelpButtonActive(state);
	}

	public void SetTitleByTextIdAndArg(string textId, params object[] args)
	{
		SelfItem?.OnSetTitleByTextIdAndArg(textId, args);
	}

	public void SetBackBtnShowState(bool state)
	{
		SelfItem?.OnSetBackBtnShowState(state);
	}

	public void RefreshCost(CommonCurrencyItem[] commonCurrencyItemList)
	{
		SelfItem?.OnRefreshCost(commonCurrencyItemList);
	}

	public void SetMaskResponsibleState(bool state)
	{
		MaskCallable = state;
	}

	[AsyncStateMachine(typeof(_003CSetCurrencyItemList_003Ed__28))]
	public UniTask SetCurrencyItemList(int[] itemIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCurrencyItemList_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIdList = itemIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCurrencyItemList_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public CommonCurrencyItemListComponent? GetCurrencyComponent()
	{
		return CurrencyItemListComponent;
	}

	public virtual void SetTitleVisible(bool bVisible)
	{
	}

	public virtual void SetTitleText(string titleTextId)
	{
	}

	public virtual void SetTexBgVisible(bool bVisible)
	{
	}
}
