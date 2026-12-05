using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationModeModule : IStaticVariableResetter
{
	private readonly TsUiNavigationBehaviorListener Listener;

	private readonly float NavigateTolerance = 1E-08f;

	private readonly float NavigateToleranceReverse = 0.0001f;

	private ELGUINavigationDirection Direction;

	private static Vector? _tempValue;

	public static FindOppositeNavigationResult? _findOppositeNavigationResult;

	private static Vector TempValue => _tempValue;

	public static FindOppositeNavigationResult FindOppositeNavigationResult => _findOppositeNavigationResult;

	static UiNavigationModeModule()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public UiNavigationModeModule(TsUiNavigationBehaviorListener listener)
	{
		Listener = listener;
		NavigateTolerance = listener.NavigateTolerance;
		NavigateToleranceReverse = listener.NavigateToleranceReverse;
	}

	private static bool IsInItemRange(Vector offsetPosition, bool isVertical, TsUiNavigationBehaviorListener listener)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootComponent = ((ULGUIBehaviour)listener).GetRootComponent();
		if (rootComponent == null)
		{
			return false;
		}
		FVector2D localSpaceCenter = rootComponent.GetLocalSpaceCenter();
		FVector2D localSpaceLeftBottomPoint = rootComponent.GetLocalSpaceLeftBottomPoint();
		FVector2D localSpaceRightTopPoint = rootComponent.GetLocalSpaceRightTopPoint();
		if (isVertical)
		{
			double num = (double)localSpaceCenter.X - offsetPosition.X;
			if (!(num < (double)localSpaceLeftBottomPoint.X))
			{
				return !(num > (double)localSpaceRightTopPoint.X);
			}
			return false;
		}
		double num2 = (double)localSpaceCenter.Y - offsetPosition.Z;
		if (!(num2 < (double)localSpaceLeftBottomPoint.Y))
		{
			return !(num2 > (double)localSpaceRightTopPoint.Y);
		}
		return false;
	}

	private static bool ReplaceBestByDistance(double distance, double positiveDistance)
	{
		if (Math.Abs(distance - positiveDistance) < 0.0001 && (TempValue.X < 0.0 || TempValue.Z > 0.0))
		{
			return true;
		}
		if (positiveDistance - distance >= 0.0001)
		{
			return true;
		}
		return false;
	}

	private static bool CheckSkipByPriorityMode(UUIScrollViewWithScrollbarComponent? srcScrollView, TsUiNavigationBehaviorListener otherListener, UINavigationPriorityMode mode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)mode == 4)
		{
			return srcScrollView != otherListener.ScrollProxy?.ScrollView;
		}
		return false;
	}

	public static TsUiNavigationBehaviorListener? FindOppositeNavigationComponent(Vector srcPosition, TsUiNavigationBehaviorListener[] listenerArray, UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, bool isVertical, double navigateTolerance, double navigateToleranceReverse, float verticalScrollValue, float horizontalScrollValue, UUIScrollViewWithScrollbarComponent? srcScrollView, NavigationGroup groupConfig, bool forceReturnNegative = false)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Invalid comparison between Unknown and I4
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Invalid comparison between Unknown and I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected I4, but got Unknown
		double num = 0.0;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		bool flag = false;
		TsUiNavigationBehaviorListener result = null;
		double num4 = 0.0;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		int i = 0;
		for (int num7 = listenerArray.Length; i < num7; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = listenerArray[i];
			if (!tsUiNavigationBehaviorListener2.GetNavigationComponent().CheckFindOpposite() || CheckSkipByPriorityMode(srcScrollView, tsUiNavigationBehaviorListener2, priorityMode))
			{
				continue;
			}
			GetComponentPosition(tsUiNavigationBehaviorListener2).Subtraction(srcPosition, val);
			double num8 = val.Size();
			val2.DeepCopy(val);
			val2.Normalize(9.99999993922529E-09);
			double num9 = Vector.DotProduct(TempValue, val2);
			if (MathUtils.Instance.IsNearlyEqual(num9, 0.0, (double?)0.0001))
			{
				continue;
			}
			double num10 = (isVertical ? Math.Abs(val.Z) : Math.Abs(val.X));
			if (num9 > 0.0)
			{
				bool flag2 = MathUtils.Instance.IsNearlyEqual(num9, 1.0, (double?)navigateTolerance);
				bool flag3 = MathUtils.Instance.IsNearlyEqual(num, 1.0, (double?)navigateTolerance);
				bool flag4 = false;
				bool flag5 = false;
				switch ((int)priorityMode)
				{
				case 1:
					if (flag2 && num8 < num2)
					{
						flag4 = true;
					}
					break;
				case 0:
				case 4:
					flag5 = IsInItemRange(val, isVertical, tsUiNavigationBehaviorListener2);
					if (!flag5 || !flag)
					{
						if (ReplaceBestByDistance(num8, num2))
						{
							flag4 = true;
						}
					}
					else if (MathUtils.Instance.IsNearlyEqual(num10, num3, (double?)1.0))
					{
						if (ReplaceBestByDistance(num8, num2))
						{
							flag4 = true;
						}
					}
					else if (num10 < num3)
					{
						flag4 = true;
					}
					break;
				case 2:
					if (flag2)
					{
						if (!flag3 || (flag3 && num8 < num2))
						{
							flag4 = true;
						}
					}
					else if (!flag3 && num8 < num2)
					{
						flag4 = true;
					}
					break;
				case 3:
					if (flag2)
					{
						if (!flag3)
						{
							flag4 = true;
						}
						else if (num9 > num)
						{
							flag4 = true;
						}
					}
					break;
				}
				if (flag4)
				{
					num = num9;
					num2 = num8;
					result = tsUiNavigationBehaviorListener2;
					num3 = num10;
					flag = flag5;
				}
				continue;
			}
			bool flag6 = false;
			if ((int)priorityMode == 4)
			{
				if (MathUtils.Instance.IsNearlyEqual(num10, num6, (double?)1.0))
				{
					if (num8 < num5)
					{
						flag6 = true;
					}
				}
				else if (num10 > num6)
				{
					flag6 = true;
				}
			}
			else
			{
				bool flag7 = MathUtils.Instance.IsNearlyEqual(num9, -1.0, (double?)navigateToleranceReverse);
				bool flag8 = MathUtils.Instance.IsNearlyEqual(num4, -1.0, (double?)navigateToleranceReverse);
				if (flag7)
				{
					if (!flag8 || (flag8 && num8 > num5))
					{
						flag6 = true;
					}
				}
				else if (!flag8)
				{
					bool flag9 = MathUtils.Instance.IsNearlyEqual(num9, num4, (double?)null);
					if ((!flag9 && num9 < num4) || (flag9 && num8 > num5))
					{
						flag6 = true;
					}
				}
			}
			if (flag6)
			{
				num4 = num9;
				num6 = num10;
				num5 = num8;
				tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
			}
		}
		if (forceReturnNegative && tsUiNavigationBehaviorListener != null)
		{
			FindOppositeNavigationResult.IsOppositeNavigationPositive = false;
			return tsUiNavigationBehaviorListener;
		}
		if (!MathUtils.Instance.IsNearlyEqual(num, 0.0, (double?)null))
		{
			FindOppositeNavigationResult.IsOppositeNavigationPositive = true;
			return result;
		}
		if (srcScrollView is UUIDynScrollViewComponent && !((UUIDynScrollViewComponent)srcScrollView).IsAllItemDisplayed())
		{
			return null;
		}
		if ((int)wrapMode == 1 && IsNeedReturnBestPick(verticalScrollValue, horizontalScrollValue, tsUiNavigationBehaviorListener, srcScrollView, groupConfig))
		{
			FindOppositeNavigationResult.IsOppositeNavigationPositive = false;
			return tsUiNavigationBehaviorListener;
		}
		return null;
	}

	private static bool IsNeedReturnBestPick(float verticalScrollValue, float horizontalScrollValue, TsUiNavigationBehaviorListener? negativeBestPick, UUIScrollViewWithScrollbarComponent? scrollView, NavigationGroup groupConfig)
	{
		if (negativeBestPick?.ScrollProxy?.ScrollView == null || scrollView == null)
		{
			return true;
		}
		if (scrollView is UUIDynScrollViewComponent)
		{
			return true;
		}
		if (((UUIScrollViewComponent)scrollView).CheckContentUnderSize())
		{
			return true;
		}
		if (((UUIScrollViewComponent)scrollView).Horizontal && TempValue.X != 0.0)
		{
			bool flag = TempValue.X > 0.0;
			if (((horizontalScrollValue < 0.9999f) & flag) && groupConfig != null && groupConfig.SlideToRightOrDown)
			{
				return false;
			}
			if (horizontalScrollValue > 0.0001f && !flag && groupConfig != null && groupConfig.SlideToLeftOrTop)
			{
				return false;
			}
			return true;
		}
		if (((UUIScrollViewComponent)scrollView).Vertical && TempValue.Z != 0.0)
		{
			bool flag2 = TempValue.Z < 0.0;
			if (((verticalScrollValue < 0.9999f) & flag2) && groupConfig != null && groupConfig.SlideToRightOrDown)
			{
				return false;
			}
			if (verticalScrollValue > 0.0001f && !flag2 && groupConfig != null && groupConfig.SlideToLeftOrTop)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public static TsUiNavigationBehaviorListener? FindDynamicScrollViewNavigationComponent(NavigationDynamicScrollViewFindContext context)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (context.NextType != EDynamicScrollViewFindNextType.None)
		{
			if (context.NeedWaitScroll)
			{
				return null;
			}
			List<TsUiNavigationBehaviorListener> listenerListenerList = GetListenerListenerList(context.LastListener);
			int num = (context.IsScrollToEdge ? (-1) : listenerListenerList.IndexOf(context.LastListener));
			if (context.NextType == EDynamicScrollViewFindNextType.ToNext)
			{
				int num2 = ((num != -1) ? (num + 1) : 0);
				for (int i = num2; i < listenerListenerList.Count; i++)
				{
					TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = listenerListenerList[i];
					if (tsUiNavigationBehaviorListener.IsCanFocus())
					{
						return tsUiNavigationBehaviorListener;
					}
				}
				for (int j = 0; j < num2; j++)
				{
					TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = listenerListenerList[j];
					if (tsUiNavigationBehaviorListener2.IsCanFocus())
					{
						return tsUiNavigationBehaviorListener2;
					}
				}
			}
			else
			{
				int num3 = ((num == -1) ? (listenerListenerList.Count - 1) : (num - 1));
				for (int num4 = num3; num4 >= 0; num4--)
				{
					TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener3 = listenerListenerList[num4];
					if (tsUiNavigationBehaviorListener3.IsCanFocus())
					{
						return tsUiNavigationBehaviorListener3;
					}
				}
				for (int num5 = listenerListenerList.Count - 1; num5 > num3; num5--)
				{
					TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener4 = listenerListenerList[num5];
					if (tsUiNavigationBehaviorListener4.IsCanFocus())
					{
						return tsUiNavigationBehaviorListener4;
					}
				}
			}
			return null;
		}
		NavigationGroup groupConfig = context.GroupConfig;
		UUIScrollViewWithScrollbarComponent scrollView = context.ScrollView;
		UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((scrollView is UUIDynScrollViewComponent) ? scrollView : null);
		List<TsUiNavigationBehaviorListener> oppositeListenerListByListener = groupConfig.GetOppositeListenerListByListener(((UActorComponent)val).GetOwner(), null);
		return FindOppositeNavigationComponent(context.IsScrollToEdge ? context.LastListenerPosition : GetComponentPosition(context.LastListener), oppositeListenerListByListener.ToArray(), context.WrapMode, context.PriorityMode, context.IsVertical, context.NavigateTolerance, context.NavigateToleranceReverse, context.VerticalScrollValue, context.HorizontalScrollValue, (UUIScrollViewWithScrollbarComponent?)(object)val, context.GroupConfig, context.NegativeDirection);
	}

	private UUISelectableComponent? FindNavigationComponentByMultiTemplateScrollView(UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, bool isVertical)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return Listener.GetNavigationComponent().FindMultiTemplateScrollViewNavigationComponent(TempValue.ToUeVectorOld(), wrapMode, priorityMode, Direction, NavigateTolerance, NavigateToleranceReverse);
	}

	private ULGUIBehaviour? FindNavigationComponentOld(UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, bool isVertical)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		ULGUIBehaviour val = (ULGUIBehaviour)(object)Listener.GetNavigationComponent().FindLoopScrollViewNavigationComponent(TempValue.ToUeVectorOld(), wrapMode);
		if (val == null)
		{
			NavigationGroup navigationGroup = Listener.GetNavigationGroup();
			UUIScrollViewWithScrollbarComponent val2 = Listener.ScrollProxy?.ScrollView;
			AActor scrollViewActor = Listener.ScrollViewActor;
			AActor layoutActor = Listener.LayoutActor;
			List<TsUiNavigationBehaviorListener> oppositeListenerListByListener = navigationGroup.GetOppositeListenerListByListener(scrollViewActor, layoutActor);
			List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
			for (int i = 0; i < oppositeListenerListByListener.Count; i++)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = oppositeListenerListByListener[i];
				if (tsUiNavigationBehaviorListener != Listener)
				{
					list.Add(tsUiNavigationBehaviorListener);
				}
			}
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = FindOppositeNavigationComponent(GetComponentPosition(Listener), list.ToArray(), wrapMode, priorityMode, isVertical, NavigateTolerance, NavigateToleranceReverse, (val2 != null) ? ((UUIScrollViewComponent)val2).Progress.Y : 0f, (val2 != null) ? ((UUIScrollViewComponent)val2).Progress.X : 0f, val2, navigationGroup);
			val = (Listener.PanelConfig?.HandleAfterFindOpposite(Direction, Listener, tsUiNavigationBehaviorListener2, FindOppositeNavigationResult.IsOppositeNavigationPositive))?.GetBehaviorComponent();
			if (tsUiNavigationBehaviorListener2 == null && Listener.HasDynamicScrollView())
			{
				CreateDynamicNavigationContext(isVertical, wrapMode, priorityMode, navigationGroup, EDynamicScrollViewFindNextType.None);
			}
		}
		return val;
	}

	private ULGUIBehaviour? FindNavigationComponentByMode(UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, bool isVertical)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Listener.HasMultiTemplateScrollView())
		{
			return (ULGUIBehaviour?)(object)FindNavigationComponentByMultiTemplateScrollView(wrapMode, priorityMode, isVertical);
		}
		return FindNavigationComponentOld(wrapMode, priorityMode, isVertical);
	}

	private (int NeedScrollToIndex, bool NeedScrollNext, bool IsReversed, bool IsNegativeDirection) GetFindContextData(UUIDynScrollViewComponent scroll, NavigationGroup groupConfig, bool isPositive)
	{
		int totalItemNum = scroll.TotalItemNum;
		int startItemIndex = scroll.GetStartItemIndex();
		int endItemIndex = scroll.GetEndItemIndex();
		int num = -1;
		bool item = false;
		bool item2 = false;
		bool item3 = false;
		if ((endItemIndex == totalItemNum - 1) & isPositive)
		{
			bool flag = scroll.IsItemInViewportEdgeByIndex(totalItemNum - 1);
			if (groupConfig.SlideToRightOrDown && !flag)
			{
				num = totalItemNum - 1;
			}
			else
			{
				num = 0;
				item3 = true;
				item2 = true;
			}
		}
		else if (startItemIndex == 0 && !isPositive)
		{
			bool flag2 = scroll.IsItemInViewportEdgeByIndex(0);
			if (groupConfig.SlideToLeftOrTop && !flag2)
			{
				num = 0;
			}
			else
			{
				num = totalItemNum - 1;
				item3 = true;
				item2 = false;
			}
		}
		else
		{
			item = true;
			num = (isPositive ? (endItemIndex + 1) : (startItemIndex - 1));
			item2 = !isPositive;
		}
		return (NeedScrollToIndex: num, NeedScrollNext: item, IsReversed: item2, IsNegativeDirection: item3);
	}

	private void CreateDynamicNavigationContext(bool isVertical, UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, NavigationGroup groupConfig, EDynamicScrollViewFindNextType nextType)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		if (!Listener.HasDynamicScrollView())
		{
			return;
		}
		UUIScrollViewWithScrollbarComponent? obj = Listener.ScrollProxy?.ScrollView;
		UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((obj is UUIDynScrollViewComponent) ? obj : null);
		if ((val == null || isVertical == ((UUIScrollViewComponent)val).Vertical || (int)wrapMode != 0) && !val.IsAllItemDisplayed())
		{
			bool isPositive = (isVertical ? (TempValue.Z < 0.0) : (TempValue.X > 0.0));
			(int, bool, bool, bool) findContextData = GetFindContextData(val, groupConfig, isPositive);
			Vector componentPosition = GetComponentPosition(Listener);
			NavigationDynamicScrollViewFindContext navigationDynamicScrollViewFindContext = new NavigationDynamicScrollViewFindContext();
			navigationDynamicScrollViewFindContext.LastListenerPosition = componentPosition;
			navigationDynamicScrollViewFindContext.WrapMode = wrapMode;
			navigationDynamicScrollViewFindContext.IsVertical = isVertical;
			navigationDynamicScrollViewFindContext.PriorityMode = priorityMode;
			navigationDynamicScrollViewFindContext.ScrollView = (UUIScrollViewWithScrollbarComponent)(object)val;
			navigationDynamicScrollViewFindContext.GroupConfig = groupConfig;
			navigationDynamicScrollViewFindContext.NavigateTolerance = NavigateTolerance;
			navigationDynamicScrollViewFindContext.NavigateToleranceReverse = NavigateToleranceReverse;
			navigationDynamicScrollViewFindContext.NegativeDirection = findContextData.Item4;
			navigationDynamicScrollViewFindContext.Reversed = findContextData.Item3;
			navigationDynamicScrollViewFindContext.LastListener = Listener;
			navigationDynamicScrollViewFindContext.NextType = nextType;
			navigationDynamicScrollViewFindContext.NeedWaitScroll = findContextData.Item2;
			navigationDynamicScrollViewFindContext.IsScrollToEdge = !findContextData.Item2;
			UUIScrollbarComponent val2 = ((UUIScrollViewWithScrollbarComponent)val).VerticalScrollbarComp.Get();
			navigationDynamicScrollViewFindContext.VerticalScrollValue = ((val2 != null) ? val2.Value : 0f);
			UUIScrollbarComponent val3 = ((UUIScrollViewWithScrollbarComponent)val).HorizontalScrollbarComp.Get();
			navigationDynamicScrollViewFindContext.HorizontalScrollValue = ((val3 != null) ? val3.Value : 0f);
			if (isVertical == ((UUIScrollViewComponent)val).Vertical || findContextData.Item4)
			{
				Listener.PanelConfig?.MarkToFindDynamicGrid(navigationDynamicScrollViewFindContext);
			}
			float num = (isVertical ? ((ULGUIBehaviour)Listener).RootUIComp.Get().Height : ((ULGUIBehaviour)Listener).RootUIComp.Get().Width);
			val.ScrollToItemIndexForNavigation(findContextData.Item1, findContextData.Item3, num);
		}
	}

	private static List<TsUiNavigationBehaviorListener> GetListenerListenerList(TsUiNavigationBehaviorListener listener)
	{
		if (listener.HasDynamicScrollView())
		{
			return UiNavigationNewController.Instance.GetDynamicScrollListenerListByListener(listener);
		}
		return listener.GetNavigationGroup().ListenerList;
	}

	private ULGUIBehaviour? GetNextNavigationComponent(bool isVertical, UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		if (Listener.HasMultiTemplateScrollView())
		{
			TempValue.Set(1.0, 0.0, 0.0);
			return (ULGUIBehaviour?)(object)Listener.GetNavigationComponent().FindMultiTemplateScrollViewNavigationComponent(TempValue.ToUeVectorOld(), (UINavigationWrapMode)2, priorityMode, Direction, NavigateTolerance, NavigateToleranceReverse);
		}
		if (Listener.HasLoopScrollView())
		{
			TempValue.Set(1.0, 0.0, 0.0);
			UUISelectableComponent val = Listener.ScrollProxy.ScrollView.FindNavigationComponent(Listener.GetSelectableComponent(), TempValue.ToUeVectorOld(), (UINavigationWrapMode)2, false);
			if (val != null)
			{
				return (ULGUIBehaviour?)(object)val;
			}
		}
		List<TsUiNavigationBehaviorListener> listenerListenerList = GetListenerListenerList(Listener);
		int count = listenerListenerList.Count;
		if (count <= 0)
		{
			return Listener.GetBehaviorComponent();
		}
		int num = listenerListenerList.IndexOf(Listener);
		if (num == -1)
		{
			return null;
		}
		for (int i = num + 1; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = listenerListenerList[i];
			if (tsUiNavigationBehaviorListener.IsCanFocus())
			{
				FindOppositeNavigationResult.IsOppositeNavigationPositive = true;
				return tsUiNavigationBehaviorListener.GetBehaviorComponent();
			}
		}
		if (Listener.HasDynamicScrollView())
		{
			UUIScrollViewWithScrollbarComponent? obj = Listener.ScrollProxy?.ScrollView;
			if (!((UUIDynScrollViewComponent)((obj is UUIDynScrollViewComponent) ? obj : null)).IsAllItemDisplayed())
			{
				FindOppositeNavigationResult.IsOppositeNavigationPositive = false;
				CreateDynamicNavigationContext(isVertical, wrapMode, priorityMode, Listener.GetNavigationGroup(), EDynamicScrollViewFindNextType.ToNext);
				return null;
			}
		}
		for (int j = 0; j < num; j++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = listenerListenerList[j];
			if (tsUiNavigationBehaviorListener2.IsCanFocus())
			{
				FindOppositeNavigationResult.IsOppositeNavigationPositive = false;
				return tsUiNavigationBehaviorListener2.GetBehaviorComponent();
			}
		}
		return null;
	}

	private ULGUIBehaviour? GetPrevNavigationComponent(bool isVertical, UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		if (Listener.HasMultiTemplateScrollView())
		{
			TempValue.Set(-1.0, 0.0, 0.0);
			return (ULGUIBehaviour?)(object)Listener.GetNavigationComponent().FindMultiTemplateScrollViewNavigationComponent(TempValue.ToUeVectorOld(), (UINavigationWrapMode)2, priorityMode, Direction, NavigateTolerance, NavigateToleranceReverse);
		}
		if (Listener.HasLoopScrollView())
		{
			TempValue.Set(-1.0, 0.0, 0.0);
			UUISelectableComponent val = Listener.ScrollProxy.ScrollView.FindNavigationComponent(Listener.GetSelectableComponent(), TempValue.ToUeVectorOld(), (UINavigationWrapMode)2, false);
			if (val != null)
			{
				return (ULGUIBehaviour?)(object)val;
			}
		}
		List<TsUiNavigationBehaviorListener> listenerListenerList = GetListenerListenerList(Listener);
		int count = listenerListenerList.Count;
		if (count <= 0)
		{
			return Listener.GetBehaviorComponent();
		}
		int num = listenerListenerList.IndexOf(Listener);
		if (num == -1)
		{
			return null;
		}
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = listenerListenerList[num2];
			if (tsUiNavigationBehaviorListener.IsCanFocus())
			{
				FindOppositeNavigationResult.IsOppositeNavigationPositive = true;
				return tsUiNavigationBehaviorListener.GetBehaviorComponent();
			}
		}
		if (Listener.HasDynamicScrollView())
		{
			UUIScrollViewWithScrollbarComponent? obj = Listener.ScrollProxy?.ScrollView;
			if (!((UUIDynScrollViewComponent)((obj is UUIDynScrollViewComponent) ? obj : null)).IsAllItemDisplayed())
			{
				FindOppositeNavigationResult.IsOppositeNavigationPositive = false;
				CreateDynamicNavigationContext(isVertical, wrapMode, priorityMode, Listener.GetNavigationGroup(), EDynamicScrollViewFindNextType.ToPrev);
				return null;
			}
		}
		for (int num3 = count - 1; num3 > num; num3--)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = listenerListenerList[num3];
			if (tsUiNavigationBehaviorListener2.IsCanFocus())
			{
				FindOppositeNavigationResult.IsOppositeNavigationPositive = false;
				return tsUiNavigationBehaviorListener2.GetBehaviorComponent();
			}
		}
		return null;
	}

	private ULGUIBehaviour? FindNavigationComponent(NavigationGroup groupConfig)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		UINavigationWrapMode horizontalWrapMode;
		if (Math.Abs(TempValue.X) >= Math.Abs(TempValue.Z))
		{
			horizontalWrapMode = groupConfig.HorizontalWrapMode;
			if ((int)horizontalWrapMode > 1)
			{
				if ((int)horizontalWrapMode == 2)
				{
					if (TempValue.X > 0.0)
					{
						return GetNextNavigationComponent(isVertical: false, groupConfig.HorizontalWrapMode, groupConfig.HorizontalPriorityMode);
					}
					return GetPrevNavigationComponent(isVertical: false, groupConfig.HorizontalWrapMode, groupConfig.HorizontalPriorityMode);
				}
				return null;
			}
			TempValue.Set((double)Math.Sign(TempValue.X), 0.0, 0.0);
			return FindNavigationComponentByMode(groupConfig.HorizontalWrapMode, groupConfig.HorizontalPriorityMode, isVertical: false);
		}
		horizontalWrapMode = groupConfig.VerticalWrapMode;
		if ((int)horizontalWrapMode > 1)
		{
			if ((int)horizontalWrapMode == 2)
			{
				if (TempValue.Z < 0.0)
				{
					return GetNextNavigationComponent(isVertical: true, groupConfig.VerticalWrapMode, groupConfig.VerticalPriorityMode);
				}
				return GetPrevNavigationComponent(isVertical: true, groupConfig.VerticalWrapMode, groupConfig.VerticalPriorityMode);
			}
			return null;
		}
		TempValue.Set(0.0, 0.0, (double)Math.Sign(TempValue.Z));
		return FindNavigationComponentByMode(groupConfig.VerticalWrapMode, groupConfig.VerticalPriorityMode, isVertical: true);
	}

	private AActor? GetNavigationModeActor(ELGUINavigationDirection direction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		if ((int)direction == 3)
		{
			return Listener.NavigationMode.TopActor;
		}
		if ((int)direction == 4)
		{
			return Listener.NavigationMode.DownActor;
		}
		if ((int)direction == 1)
		{
			return Listener.NavigationMode.LeftActor;
		}
		if ((int)direction == 2)
		{
			return Listener.NavigationMode.RightActor;
		}
		return null;
	}

	private Nullable GetNavigationMode(ELGUINavigationDirection direction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)direction == 3)
		{
			return Listener.NavigationMode.TopMode;
		}
		if ((int)direction == 4)
		{
			return Listener.NavigationMode.DownMode;
		}
		if ((int)direction == 1)
		{
			return Listener.NavigationMode.LeftMode;
		}
		if ((int)direction == 2)
		{
			return Listener.NavigationMode.RightMode;
		}
		return null;
	}

	private void HandleTempValue(ELGUINavigationDirection direction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Direction = direction;
		if ((int)direction == 3)
		{
			FVectorDouble val = ((USceneComponent)((ULGUIBehaviour)Listener).GetRootComponent()).D_GetRightVector();
			TempValue.Set(val.X, val.Y, val.Z);
		}
		if ((int)direction == 4)
		{
			FVectorDouble val2 = ((USceneComponent)((ULGUIBehaviour)Listener).GetRootComponent()).D_GetRightVector();
			TempValue.Set(0.0 - val2.X, 0.0 - val2.Y, 0.0 - val2.Z);
		}
		if ((int)direction == 1)
		{
			FVectorDouble val3 = ((USceneComponent)((ULGUIBehaviour)Listener).GetRootComponent()).D_GetForwardVector();
			TempValue.Set(0.0 - val3.X, 0.0 - val3.Y, 0.0 - val3.Z);
		}
		if ((int)direction == 2)
		{
			FVectorDouble val4 = ((USceneComponent)((ULGUIBehaviour)Listener).GetRootComponent()).D_GetForwardVector();
			TempValue.Set(val4.X, val4.Y, val4.Z);
		}
	}

	private ULGUIBehaviour? FindSelectable()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)Listener).RootUIComp.Get();
		if (val == null)
		{
			return null;
		}
		ULGUICanvas renderCanvas = val.GetRenderCanvas();
		if (renderCanvas == null || renderCanvas.GetRootCanvas() == null)
		{
			return null;
		}
		if (val.IsScreenSpaceOverlayUI())
		{
			USceneComponent rootComponent = ((UActorComponent)val.GetRootCanvas()).GetOwner().RootComponent;
			return FindSelectableByCanvas(rootComponent);
		}
		return FindSelectableByCanvas(null);
	}

	private ULGUIBehaviour? FindSelectableByCanvas(USceneComponent? inParent)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		TempValue.Normalize(0.0);
		NavigationGroup navigationGroup = Listener.GetNavigationGroup();
		if (navigationGroup != null)
		{
			return FindNavigationComponent(navigationGroup);
		}
		Vector componentPosition = GetComponentPosition(Listener);
		double num = double.MinValue;
		ULGUIBehaviour behaviorComponent = Listener.GetBehaviorComponent();
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(((UActorComponent)inParent).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), false);
		int i = 0;
		for (int num2 = componentsInChildren.Num(); i < num2; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildren.Get(i) as TsUiNavigationBehaviorListener;
			if (tsUiNavigationBehaviorListener.GroupName != Listener.GroupName || !tsUiNavigationBehaviorListener.IsCanFocus())
			{
				continue;
			}
			Vector componentPosition2 = GetComponentPosition(tsUiNavigationBehaviorListener);
			componentPosition2.Subtraction(componentPosition, componentPosition2);
			double num3 = Vector.DotProduct(TempValue, componentPosition2);
			if (!(num3 <= 0.1))
			{
				double num4 = num3 / componentPosition2.SizeSquared();
				if (num4 > num)
				{
					num = num4;
					behaviorComponent = tsUiNavigationBehaviorListener.GetBehaviorComponent();
				}
			}
		}
		return behaviorComponent;
	}

	private static Vector GetComponentPosition(TsUiNavigationBehaviorListener listener)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FVector2D localSpaceCenter = ((ULGUIBehaviour)listener).GetRootComponent().GetLocalSpaceCenter();
		Vector val = Vector.Create((double)localSpaceCenter.X, (double)localSpaceCenter.Y, 0.0);
		Transform.Create((ITransform)(object)((ULGUIBehaviour)listener).GetRootSceneComponent().D_K2_GetComponentToWorld()).TransformPosition(val, val);
		return val;
	}

	public USceneComponent? FindActorByDirection(ELGUINavigationDirection direction, bool bCheckSelfActive = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Nullable navigationMode = GetNavigationMode(direction);
		if (navigationMode == (Nullable)2)
		{
			UUIItem val = ((ULGUIBehaviour)Listener).RootUIComp.Get();
			if (bCheckSelfActive && !val.IsUIActiveInHierarchy())
			{
				Log.Instance.Error((ELogModule)149, (ELogAuthor)10, "当前选中的导航监听组件按钮不可视", new ReadOnlySpan<(string, object)>(("DisplayName", (object)val.displayName)));
				return null;
			}
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = GetNavigationModeActor(direction).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) as TsUiNavigationBehaviorListener;
			if (tsUiNavigationBehaviorListener != null && !tsUiNavigationBehaviorListener.IsCanFocus())
			{
				return tsUiNavigationBehaviorListener.ModeModule?.FindActorByDirection(direction, bCheckSelfActive: false);
			}
			return tsUiNavigationBehaviorListener.GetBehaviorComponent().GetRootSceneComponent();
		}
		if (navigationMode == (Nullable)1)
		{
			HandleTempValue(direction);
			ULGUIBehaviour? val2 = FindSelectable();
			if (val2 == null)
			{
				return null;
			}
			return val2.GetRootSceneComponent();
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
		_tempValue = Vector.Create();
		_findOppositeNavigationResult = new FindOppositeNavigationResult();
	}

	public static void ResetStaticDefaultValue()
	{
		_tempValue = null;
		_findOppositeNavigationResult = null;
	}
}
