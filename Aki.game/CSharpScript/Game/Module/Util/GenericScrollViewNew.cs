using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class GenericScrollViewNew<TProxy, TData> where TProxy : class, IGridProxy<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericScrollViewNew<TProxy, TData> _003C_003E4__this;

		public IReadOnlyList<TData> data;

		public bool playGridAnim;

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
			GenericScrollViewNew<TProxy, TData> genericScrollViewNew = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = genericScrollViewNew.GenericLayout.RefreshByDataAsync(data, playGridAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CWaitLateUpdate_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericScrollViewNew<TProxy, TData> _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericScrollViewNew<TProxy, TData> genericScrollViewNew = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					GenericScrollViewNew<TProxy, TData> genericScrollViewNew2 = _003C_003E4__this;
					CustomPromise<bool> layoutUpdated = new CustomPromise<bool>();
					TTimerAction val3 = default;
					genericScrollViewNew.BindLateUpdate((float _) =>
					{
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						//IL_001e: Expected Obj, but got Unknown
						//IL_0023: Expected Obj, but got Unknown
						TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
						TTimerAction val2 = val3;
						if (val2 == null)
						{
							val3 = (float num2) =>
							{
								layoutUpdated.SetResult(true);
							};
							TTimerAction val4 = val3;
							val3 = val3;
							val2 = val4;
						}
						gameplayTimeInstance.Next(val2, (Stat)null, (string)null);
						genericScrollViewNew2.UnBindLateUpdate();
					});
					val = layoutUpdated.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitLateUpdate_003Ed__25>(ref val, ref this);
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

	private readonly UUIScrollViewWithScrollbarComponent? TargetScroll;

	private readonly GenericLayout<TProxy, TData>? GenericLayout;

	public bool IsExpand
	{
		get
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			if (((UUIScrollViewComponent)TargetScroll).Horizontal)
			{
				float width = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get().Width;
				return ((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get().Width > width;
			}
			float height = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get().Height;
			return ((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get().Height > height;
		}
	}

	public Nullable ContentItem
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((UUIScrollViewComponent)TargetScroll).ContentUIItem;
		}
	}

	public float ScrollWidth
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			UUIItem val = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get();
			if (val == null)
			{
				return 0f;
			}
			return val.Width;
		}
	}

	public float ScrollHeight
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			UUIItem val = ((ULGUIBehaviour)TargetScroll).RootUIComp.Get();
			if (val == null)
			{
				return 0f;
			}
			return val.Height;
		}
	}

	public GenericScrollViewNew(UUIScrollViewWithScrollbarComponent scrollView, Func<TProxy> gridProxyCreateFunction, AUIBaseActor? gridActor = null, bool isRefreshAsync = false, UUILayoutBase? layout = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		TargetScroll = scrollView;
		object obj = layout;
		if (obj == null)
		{
			UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)TargetScroll).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
			obj = ((componentByClass is UUILayoutBase) ? componentByClass : null);
		}
		UUILayoutBase layout2 = (UUILayoutBase)obj;
		GenericLayout = new GenericLayout<TProxy, TData>(layout2, gridProxyCreateFunction, gridActor, isRefreshAsync);
		GenericLayout<TProxy, TData>? genericLayout = GenericLayout;
		UActorComponent obj2 = ((scrollView != null) ? ((UActorComponent)scrollView).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		genericLayout.AnimControllerComponent = (UUIInturnAnimController?)(object)((obj2 is UUIInturnAnimController) ? obj2 : null);
	}

	public void RefreshByData(IReadOnlyList<TData> data, Action? callBack = null, bool playGridAnim = false)
	{
		GenericLayout.RefreshByData(data, callBack, playGridAnim);
	}

	[AsyncStateMachine(typeof(GenericScrollViewNew<, >._003CRefreshByDataAsync_003Ed__12))]
	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool playGridAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHorizontalScrollEnable(bool enable)
	{
		((UUIScrollViewComponent)TargetScroll).SetHorizontal(enable);
	}

	public void SetVerticalScrollEnable(bool enable)
	{
		((UUIScrollViewComponent)TargetScroll).SetVertical(enable);
	}

	public UUIItem? GetItemByIndex(int index)
	{
		return GenericLayout.GetItemByIndex(index);
	}

	public UUIItem? GetItemByKey(object key)
	{
		return GenericLayout.GetItemByKey(key);
	}

	public TProxy? GetScrollItemByIndex(int index)
	{
		return GenericLayout.GetLayoutItemByIndex(index);
	}

	public TProxy? GetScrollItemByKey(object key)
	{
		return GenericLayout.GetLayoutItemByKey(key);
	}

	public Dictionary<object, TProxy> GetScrollItemMap()
	{
		return GenericLayout.GetLayoutItemMap();
	}

	public List<TProxy> GetScrollItemList()
	{
		return GenericLayout.GetLayoutItemList();
	}

	public void ScrollTo(UUIItem uiItem, bool bTweenAnim = false)
	{
		TargetScroll.ScrollTo(uiItem, bTweenAnim);
	}

	public void ScrollToItemByKey(object key)
	{
		UUIItem itemByKey = GenericLayout.GetItemByKey(key);
		if (itemByKey != null)
		{
			TargetScroll.ScrollTo(itemByKey, false);
		}
	}

	public void LateScrollTo(UUIItem uiItem, Action? callBack = null, bool bTweenAnim = false)
	{
		TTimerAction val2 = default;
		BindLateUpdate((float delta) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					ScrollTo(uiItem, bTweenAnim);
					callBack?.Invoke();
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			UnBindLateUpdate();
		});
	}

	public void LateScrollToLeft(object key)
	{
		TTimerAction val2 = default;
		BindLateUpdate((float delta) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					ScrollToLeft(key);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			UnBindLateUpdate();
		});
	}

	[AsyncStateMachine(typeof(GenericScrollViewNew<, >._003CWaitLateUpdate_003Ed__25))]
	public UniTask WaitLateUpdate()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLateUpdate_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLateUpdate_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ScrollToLeft(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itemByKey = GenericLayout.GetItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToLeft(ref val, itemByKey, false);
	}

	public void ScrollToLeftByItem(UUIItem scrollItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToLeft(ref val, scrollItem, false);
	}

	public void ScrollToRight(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itemByKey = GenericLayout.GetItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToRight(ref val, itemByKey, false);
	}

	public void ScrollToTop(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itemByKey = GenericLayout.GetItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToTop(ref val, itemByKey, false);
	}

	public void ScrollToTopByIndex(int index)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itemByIndex = GetItemByIndex(index);
		if (itemByIndex != null)
		{
			FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
			FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
			TargetScroll.ScrollToTop(ref val, itemByIndex, false);
		}
	}

	public void ScrollToBottom(object key)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itemByKey = GenericLayout.GetItemByKey(key);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)TargetScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		TargetScroll.ScrollToBottom(ref val, itemByKey, false);
	}

	public void SetActive(bool bActive)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)TargetScroll).RootUIComp.Get().SetUIActive(bActive);
	}

	public void BindScrollValueChange(Action<FVector2D> callback)
	{
		((UUIScrollViewComponent)TargetScroll).OnScrollValueChange.Bind(callback);
	}

	public void UnBindScrollValueChange()
	{
		((FScriptDelegate)((UUIScrollViewComponent)TargetScroll).OnScrollValueChange).Unbind();
	}

	public void BindLateUpdate(Action<float> callBack)
	{
		GenericLayout.BindLateUpdate(callBack);
	}

	public void UnBindLateUpdate()
	{
		GenericLayout.UnBindLateUpdate();
	}

	public GenericLayout<TProxy, TData>? GetGenericLayout()
	{
		return GenericLayout;
	}

	public void SelectGridProxy(int gridIndex = -1, bool fireEvent = false)
	{
		GenericLayout?.SelectGridProxy(gridIndex, fireEvent);
	}

	public int GetSelectedIndex()
	{
		return GenericLayout?.GetSelectedGridIndex() ?? (-1);
	}

	public void PlayTurnAnimation()
	{
		GenericLayout<TProxy, TData>? genericLayout = GenericLayout;
		if (genericLayout != null)
		{
			UUIInturnAnimController? uiAnimController = genericLayout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Play("", -1, false);
			}
		}
	}

	public EOutOfBoundsType IsItemInViewport(UUIItem item, float tolerance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EOutOfBoundsType result = (EOutOfBoundsType)0;
		EOutOfBoundsType result2 = (EOutOfBoundsType)0;
		TargetScroll.GetOutOfBottomBoundsType(item, ref result, ref result2, tolerance);
		if (((UUIScrollViewComponent)TargetScroll).Vertical)
		{
			return result;
		}
		return result2;
	}

	public EOutOfBoundsType IsItemFullyOutOfViewport(UUIItem item, float tolerance)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		float num = (((UUIScrollViewComponent)TargetScroll).Vertical ? item.GetHeight() : item.GetWidth());
		float tolerance2 = tolerance + num;
		return IsItemInViewport(item, tolerance2);
	}
}
