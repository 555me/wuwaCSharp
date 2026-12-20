using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class GenericScrollViewNew<TProxy, TData> : GenericScrollViewNewBase where TProxy : class, IGridProxy<TData>
{
	private readonly GenericLayout<TProxy, TData>? GenericLayout;

	public GenericScrollViewNew(UUIScrollViewWithScrollbarComponent scrollView, Func<TProxy> gridProxyCreateFunction, AUIBaseActor? gridActor = null, bool isRefreshAsync = false, UUILayoutBase? layout = null)
		: base(scrollView)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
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

	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool playGridAnim = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return GenericLayout.RefreshByDataAsync(data, playGridAnim);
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

	public UniTask WaitLateUpdate()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> layoutUpdated = new CustomPromise<bool>();
		TTimerAction val2 = default;
		BindLateUpdate((float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float num) =>
				{
					layoutUpdated.SetResult(true);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			UnBindLateUpdate();
		});
		return UniTask<bool>.op_Implicit(layoutUpdated.Promise);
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
}
