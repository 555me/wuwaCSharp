using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationScrollProxy
{
	private const float ERRORTOLERANCE = 0.001f;

	public UUIScrollViewWithScrollbarComponent? ScrollView;

	protected TsUiNavigationBehaviorListener Listener;

	private int FocusListenerIndexInMultiTemplateScrollView = -1;

	public bool IsVertical
	{
		get
		{
			if (ScrollView == null)
			{
				return false;
			}
			return ((UUIScrollViewComponent)ScrollView).Vertical;
		}
	}

	private float GetErrorTolerance(bool isVertical)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		FVector relativeScale3D = ((USceneComponent)((ULGUIBehaviour)Listener).RootUIComp.Get()).RelativeScale3D;
		float num = 0.0002f;
		if (isVertical && relativeScale3D.Y > 1f)
		{
			float num2 = relativeScale3D.Y - 1f;
			num += num2 * ((ULGUIBehaviour)Listener).RootUIComp.Get().Height / 2f;
		}
		else if (!isVertical && relativeScale3D.X > 1f)
		{
			float num3 = relativeScale3D.X - 1f;
			num += num3 * ((ULGUIBehaviour)Listener).RootUIComp.Get().Width / 2f;
		}
		return num;
	}

	public void InitScrollView(AActor scrollViewActor, TsUiNavigationBehaviorListener listener)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Listener = listener;
		UActorComponent componentByClass = scrollViewActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewWithScrollbarComponent.StaticClass()));
		ScrollView = (UUIScrollViewWithScrollbarComponent?)(object)((componentByClass is UUIScrollViewWithScrollbarComponent) ? componentByClass : null);
	}

	public bool IsScrollViewActive()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollView == null)
		{
			return false;
		}
		return ((ULGUIBehaviour)ScrollView).RootUIComp.Get().IsUIActiveInHierarchy();
	}

	public UUIInturnAnimController? GetInturnAnimController()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollView == null)
		{
			return null;
		}
		AUIBaseActor content = ((UUIScrollViewComponent)ScrollView).GetContent();
		UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		return (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
	}

	public bool HasNormalScrollView()
	{
		if (ScrollView == null)
		{
			return false;
		}
		if (HasLoopScrollView())
		{
			return false;
		}
		if (HasMultiTemplateScrollView())
		{
			return false;
		}
		if (HasDynamicScrollView())
		{
			return false;
		}
		return true;
	}

	public bool IsInNormalScrollDisplayByGridActor(AUIBaseActor gridBaseActor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		EOutOfBoundsType val = (EOutOfBoundsType)0;
		EOutOfBoundsType val2 = (EOutOfBoundsType)0;
		ScrollView.GetOutOfBottomBoundsType(gridBaseActor.GetUIItem(), ref val, ref val2, 0f);
		if (((UUIScrollViewComponent)ScrollView).Vertical)
		{
			return (int)val == 0;
		}
		return (int)val2 == 0;
	}

	public void BindScrollView(UUISelectableComponent selectableComponent)
	{
		if (HasLoopScrollView() || HasMultiTemplateScrollView())
		{
			ScrollView.BindParentUIItem(selectableComponent);
		}
	}

	public void UnBindScrollView(UUISelectableComponent selectableComponent)
	{
		if ((HasLoopScrollView() || HasMultiTemplateScrollView()) && ((UnrealObject)ScrollView).IsValid())
		{
			ScrollView.UnBindParentUIItem(selectableComponent);
		}
	}

	public bool HasLoopScrollView()
	{
		if (ScrollView == null)
		{
			return false;
		}
		if (!(ScrollView is UUILoopScrollViewComponent))
		{
			return false;
		}
		return true;
	}

	public void SetLoopScrollViewNavigationIndex(int gridIndex)
	{
		if (HasLoopScrollView())
		{
			UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
			((UUILoopScrollViewComponent)((scrollView is UUILoopScrollViewComponent) ? scrollView : null)).SetNavigationIndex(gridIndex);
		}
	}

	public int GetLoopScrollViewNavigationIndex()
	{
		if (!HasLoopScrollView())
		{
			return -1;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		return ((UUILoopScrollViewComponent)((scrollView is UUILoopScrollViewComponent) ? scrollView : null)).NavigationIndex;
	}

	public bool CheckLoopScrollChangeNavigation()
	{
		if (ScrollView == null)
		{
			return false;
		}
		if (!ScrollView.IsChangeNavigation)
		{
			return false;
		}
		ScrollView.ResetIsChangeNavigation();
		return true;
	}

	public bool IsInLoopScrollDisplay(int gridIndex)
	{
		if (!HasLoopScrollView())
		{
			return true;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		UUILoopScrollViewComponent val = (UUILoopScrollViewComponent)(object)((scrollView is UUILoopScrollViewComponent) ? scrollView : null);
		if (val.NavigationIndex == -1)
		{
			return true;
		}
		return val.NavigationIndex == gridIndex;
	}

	public bool IsInLoopScrollDisplayByGridActor(AUIBaseActor? gridBaseActor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		if (!HasLoopScrollView())
		{
			return true;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		UUILoopScrollViewComponent val = (UUILoopScrollViewComponent)(object)((scrollView is UUILoopScrollViewComponent) ? scrollView : null);
		EOutOfBoundsType val2 = (EOutOfBoundsType)0;
		EOutOfBoundsType val3 = (EOutOfBoundsType)0;
		float errorTolerance = GetErrorTolerance(((UUIScrollViewComponent)val).Vertical);
		UUIItem val4 = null;
		val4 = ((gridBaseActor == null) ? ((ULGUIBehaviour)Listener).RootUIComp.Get() : gridBaseActor.GetUIItem());
		((UUIScrollViewWithScrollbarComponent)val).GetOutOfBottomBoundsType(val4, ref val2, ref val3, errorTolerance);
		if (((UUIScrollViewComponent)val).Vertical)
		{
			return (int)val2 == 0;
		}
		return (int)val3 == 0;
	}

	public bool IsScrollDisplayByGridActor(AUIBaseActor? gridBaseActor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		if (ScrollView == null)
		{
			return true;
		}
		EOutOfBoundsType val = (EOutOfBoundsType)0;
		EOutOfBoundsType val2 = (EOutOfBoundsType)0;
		float errorTolerance = GetErrorTolerance(((UUIScrollViewComponent)ScrollView).Vertical);
		UUIItem val3 = null;
		val3 = ((gridBaseActor == null) ? ((ULGUIBehaviour)Listener).RootUIComp.Get() : gridBaseActor.GetUIItem());
		ScrollView.GetOutOfBottomBoundsType(val3, ref val, ref val2, errorTolerance);
		if (((UUIScrollViewComponent)ScrollView).Vertical)
		{
			return (int)val == 0;
		}
		return (int)val2 == 0;
	}

	public AActor? GetDynamicGridActor()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!HasDynamicScrollView())
		{
			return null;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		AUIBaseActor val = ((scrollView != null) ? ((UUIScrollViewComponent)scrollView).GetContent() : null);
		if (val == null)
		{
			return null;
		}
		AActor val2 = ((UActorComponent)((ULGUIBehaviour)Listener).RootUIComp.Get()).GetOwner();
		bool flag = false;
		while (val2 != null && ((UnrealObject)val2).IsValid() && (object)val2 != val)
		{
			if ((object)val2.GetAttachParentActor() == val)
			{
				flag = true;
				break;
			}
			val2 = val2.GetAttachParentActor();
		}
		if (!flag)
		{
			return null;
		}
		return val2;
	}

	public bool HasDynamicScrollView()
	{
		if (ScrollView == null)
		{
			return false;
		}
		if (!(ScrollView is UUIDynScrollViewComponent))
		{
			return false;
		}
		return true;
	}

	public bool IsInDynScrollDisplay(AUIBaseActor? gridBaseActor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		if (!HasDynamicScrollView())
		{
			return true;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((scrollView is UUIDynScrollViewComponent) ? scrollView : null);
		EOutOfBoundsType val2 = (EOutOfBoundsType)0;
		EOutOfBoundsType val3 = (EOutOfBoundsType)0;
		float errorTolerance = GetErrorTolerance(((UUIScrollViewComponent)val).Vertical);
		UUIItem val4 = null;
		val4 = ((gridBaseActor == null) ? ((ULGUIBehaviour)Listener).RootUIComp.Get() : gridBaseActor.GetUIItem());
		((UUIScrollViewWithScrollbarComponent)val).GetOutOfBottomBoundsType(val4, ref val2, ref val3, errorTolerance);
		if (((UUIScrollViewComponent)val).Vertical)
		{
			return (int)val2 == 0;
		}
		return (int)val3 == 0;
	}

	public bool GetMultiTemplateScrollPositiveFind(FVector direction, int lastIndex, int index)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollView == null)
		{
			return true;
		}
		if (((UUIScrollViewComponent)ScrollView).Vertical)
		{
			if (direction.Z != 0f)
			{
				if (!(direction.Z > 0f))
				{
					return index > lastIndex;
				}
				return index < lastIndex;
			}
			if (!(direction.X > 0f))
			{
				return index < lastIndex;
			}
			return index > lastIndex;
		}
		if (direction.X != 0f)
		{
			if (!(direction.X > 0f))
			{
				return index < lastIndex;
			}
			return index > lastIndex;
		}
		if (!(direction.Z > 0f))
		{
			return index > lastIndex;
		}
		return index < lastIndex;
	}

	public bool IsNeedSlideToEdge(int lastIndex, int findIndex, bool isPositiveFind, NavigationGroup groupConfig)
	{
		if (isPositiveFind)
		{
			return false;
		}
		if (findIndex < lastIndex && groupConfig.SlideToLeftOrTop)
		{
			return true;
		}
		if (findIndex > lastIndex && groupConfig.SlideToRightOrDown)
		{
			return true;
		}
		return false;
	}

	public bool IsNeedReturnBestPick(FVector direction, NavigationGroup groupConfig)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollView = ScrollView;
		if (scrollView == null)
		{
			return true;
		}
		if (((UUIScrollViewComponent)scrollView).CheckContentUnderSize())
		{
			return true;
		}
		if (((UUIScrollViewComponent)scrollView).Horizontal && direction.X != 0f)
		{
			UUIScrollbarComponent val = scrollView.HorizontalScrollbarComp.Get();
			if (val == null || !((UnrealObject)val).IsValid())
			{
				return true;
			}
			float value = val.Value;
			bool flag = direction.X > 0f;
			if (((value < 0.999f) & flag) && groupConfig.SlideToRightOrDown)
			{
				return false;
			}
			if (value > 0.001f && !flag && groupConfig.SlideToLeftOrTop)
			{
				return false;
			}
			return true;
		}
		if (((UUIScrollViewComponent)scrollView).Vertical && direction.Z != 0f)
		{
			UUIScrollbarComponent val2 = scrollView.VerticalScrollbarComp.Get();
			if (val2 == null || !((UnrealObject)val2).IsValid())
			{
				return true;
			}
			float value2 = val2.Value;
			bool flag2 = direction.Z < 0f;
			if (((value2 < 0.999f) & flag2) && groupConfig.SlideToRightOrDown)
			{
				return false;
			}
			if (value2 > 0.001f && !flag2 && groupConfig.SlideToLeftOrTop)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public void SetScrollProgress(bool isScrollToTop)
	{
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		if (scrollView != null)
		{
			((UUIScrollViewComponent)scrollView).SetScrollProgress((float)((!isScrollToTop) ? 1 : 0));
		}
	}

	public void TryMultiTemplateScrollToGridIndex(int lastIndex, int gridIndex)
	{
		if (ScrollView != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
			UUIMultiTemplateScrollViewComponent val = (UUIMultiTemplateScrollViewComponent)(object)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null);
			if (gridIndex > lastIndex)
			{
				val.TryScrollToGridIndex(gridIndex, false);
			}
			else
			{
				val.TryScrollToGridIndex(gridIndex, true);
			}
		}
	}

	public bool HasMultiTemplateScrollView()
	{
		if (ScrollView == null)
		{
			return false;
		}
		if (!(ScrollView is UUIMultiTemplateScrollViewComponent))
		{
			return false;
		}
		return true;
	}

	public void RecordFocusListenerIndexInMultiTemplateScrollView()
	{
		if (HasMultiTemplateScrollView())
		{
			UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
			UUIMultiTemplateScrollViewComponent val = (UUIMultiTemplateScrollViewComponent)(object)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null);
			FocusListenerIndexInMultiTemplateScrollView = val.GetGridIndexByChildComponent(Listener.GetSelectableComponent());
		}
	}

	public TsUiNavigationBehaviorListener GetCurrentFocusListenerInMultiTemplateScrollView()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!HasMultiTemplateScrollView())
		{
			return Listener;
		}
		if (FocusListenerIndexInMultiTemplateScrollView == -1)
		{
			return Listener;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		UUISelectableComponent navigationComponentByGridIndex = ((UUIMultiTemplateScrollViewComponent)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null)).GetNavigationComponentByGridIndex(FocusListenerIndexInMultiTemplateScrollView);
		object obj;
		if (navigationComponentByGridIndex == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)navigationComponentByGridIndex).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
		}
		if (!(obj is TsUiNavigationBehaviorListener result))
		{
			return Listener;
		}
		return result;
	}
}
