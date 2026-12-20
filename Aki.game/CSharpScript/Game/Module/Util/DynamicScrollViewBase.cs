using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class DynamicScrollViewBase : IGridPreserver
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitInitThenScrollToIndex_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DynamicScrollViewBase _003C_003E4__this;

		public bool resetAlpha;

		public int index;

		public bool playGridAnim;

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
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DynamicScrollViewBase dynamicScrollViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dynamicScrollViewBase.WaitForInit();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitInitThenScrollToIndex_003Ed__38>(ref val2, ref this);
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
				if (resetAlpha)
				{
					UUIDynScrollViewComponent? dynamicScroll = dynamicScrollViewBase.DynamicScroll;
					AUIBaseActor obj = ((dynamicScroll != null) ? ((UUIScrollViewComponent)dynamicScroll).GetContent() : null);
					UActorComponent val3 = ((obj != null) ? ((AActor)obj).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
					if (val3 != null)
					{
						TArray<UUIItem> attachUIChildren = ((UUIItem)((val3 is UUIItem) ? val3 : null)).GetAttachUIChildren();
						for (int i = 0; i < attachUIChildren.Num(); i++)
						{
							UUIItem val4 = attachUIChildren.Get(i);
							if (((UnrealObject)val4).IsValid())
							{
								val4.SetAlpha(1f);
							}
						}
					}
				}
				dynamicScrollViewBase.DynamicScroll.ScrollToItemIndex(index, true, 0f, false);
				if (playGridAnim)
				{
					dynamicScrollViewBase.ResetGridController();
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

	protected readonly UUIDynScrollViewComponent? DynamicScroll;

	protected readonly UUIItem? TemplateActor;

	protected readonly Dictionary<int, Action> ScrollItemClearActionsMap = new Dictionary<int, Action>();

	protected readonly GridAppearAnimationBase? GridsController;

	public Action<float>? LateUpdateCallBack;

	private Action<float>? ReloadLateUpdateCallBack;

	protected readonly Dictionary<AUIBaseActor, UniTask> ActorInitPromise = new Dictionary<AUIBaseActor, UniTask>();

	private bool LateUpdateBindState;

	protected DynamicScrollViewBase(UUIDynScrollViewComponent scrollView, UUIItem templateActor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		templateActor.SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)scrollView).RootUIComp), false);
		TemplateActor = templateActor;
		DynamicScroll = scrollView;
		DynamicScroll.OnDestroyCallBack.Bind((Action)OnItemDestroy);
		GridsController = new InTurnGridAppearAnimation(this);
		GridsController.RegisterAnimController();
	}

	protected abstract FVector2D GetItemSize(int index);

	public int GetDisplayGridNum()
	{
		return DynamicScroll.DisplayItemArray.Num();
	}

	public int GetPreservedGridNum()
	{
		return DynamicScroll.DisplayItemArray.Num() + DynamicScroll.IdleItemArray.Num();
	}

	public int GetDisplayGridStartIndex()
	{
		int result = 0;
		DynamicScroll.GetItemIndex(0, ref result);
		return result;
	}

	public int GetDisplayGridEndIndex()
	{
		int num = DynamicScroll.DisplayItemArray.Num() - 1;
		if (num < 0)
		{
			return 0;
		}
		int result = 0;
		DynamicScroll.GetItemIndex(num, ref result);
		return result;
	}

	public UUIItem? GetGrid(int gridIndex)
	{
		AUIBaseActor item = DynamicScroll.GetItem(gridIndex);
		if (item == null)
		{
			return null;
		}
		return item.GetUIItem();
	}

	public void LateScrollTo(int index)
	{
		BindLateUpdate((float delta) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(ScrollToItemIndex(index));
			UnBindLateUpdate();
		});
	}

	public UUIItem? GetGridByDisplayIndex(int gridIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		DynamicScroll.GetItemDisplayIndex(gridIndex, ref num);
		return DynamicScroll.DisplayItemArray.Get(num).Get().GetUIItem();
	}

	public float GetGridAnimationInterval()
	{
		return DynamicScroll.GetGridAnimationInterval();
	}

	public float GetGridAnimationStartTime()
	{
		return DynamicScroll.GetGridAnimationStartTime();
	}

	public void NotifyAnimationStart()
	{
		DynamicScroll.SetInAnimation(true);
	}

	public void NotifyAnimationEnd()
	{
		DynamicScroll.SetInAnimation(false);
	}

	public bool CheckIfAllRefreshFinished()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		UUIDynScrollViewComponent? dynamicScroll = DynamicScroll;
		TMap<int, EScrollItemState> val = ((dynamicScroll != null) ? dynamicScroll.ItemStateMap : null);
		if (val == null)
		{
			return true;
		}
		Enumerator<int, EScrollItemState> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if ((int)enumerator.Current.Value == 1)
				{
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	private void CheckUnBindDynScollLateUpdate()
	{
		if (LateUpdateBindState)
		{
			((FScriptDelegate)((ULGUIBehaviour)DynamicScroll).OnLateUpdate).Unbind();
			LateUpdateBindState = false;
		}
	}

	private void CheckBindDynScrollLateUpdateStateAndBind()
	{
		if (!LateUpdateBindState)
		{
			((ULGUIBehaviour)DynamicScroll).OnLateUpdate.Bind((Action<float>)OnLateUpdate);
			LateUpdateBindState = true;
		}
	}

	private void OnItemDestroy()
	{
		CheckUnBindDynScollLateUpdate();
	}

	private void OnLateUpdate(float deltaTime)
	{
		LateUpdateCallBack?.Invoke(deltaTime);
		ReloadLateUpdateCallBack?.Invoke(deltaTime);
		CheckAndUnbindLateUpdate();
	}

	protected void PlayGridAnimate()
	{
		if (GridsController != null)
		{
			GridsController.PlayGridAnim(DynamicScroll.DisplayItemArray.Num(), isScrollViewItem: true);
		}
	}

	private void CheckAndUnbindLateUpdate()
	{
		if (LateUpdateCallBack == null && ReloadLateUpdateCallBack == null)
		{
			CheckUnBindDynScollLateUpdate();
		}
	}

	private void BindReloadLateUpdate(Action<float> callback)
	{
		ReloadLateUpdateCallBack = callback;
		CheckBindDynScrollLateUpdateStateAndBind();
	}

	public void UnBindReloadLateUpdate()
	{
		ReloadLateUpdateCallBack = null;
	}

	public void BindLateUpdate(Action<float> callback)
	{
		LateUpdateCallBack = callback;
		CheckBindDynScrollLateUpdateStateAndBind();
	}

	public void UnBindLateUpdate()
	{
		LateUpdateCallBack = null;
	}

	public void ClearChildren()
	{
		ClearScrollItemMap();
		ScrollItemClearActionsMap.Clear();
		CheckUnBindDynScollLateUpdate();
		((FScriptDelegate)DynamicScroll.OnItemUpdate).Unbind();
		((FScriptDelegate)DynamicScroll.OnItemClear).Unbind();
		((FScriptDelegate)DynamicScroll.ItemSizeDelegate).Unbind();
		((FScriptDelegate)DynamicScroll.OnDestroyCallBack).Unbind();
		GridsController?.Clear();
	}

	protected abstract void ClearScrollItemMap();

	public UniTask ScrollToItemIndex(int index, bool playGridAnim = true, bool resetAlpha = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return WaitInitThenScrollToIndex(index, playGridAnim, resetAlpha);
	}

	public bool IsValid()
	{
		UUIDynScrollViewComponent? dynamicScroll = DynamicScroll;
		if (dynamicScroll == null)
		{
			return false;
		}
		return ((UnrealObject)dynamicScroll).IsValid();
	}

	public UniTask WaitForInit()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.WhenAll((IEnumerable<UniTask>)ActorInitPromise.Values);
	}

	public void ScrollToBottom(UUIItem uiItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)DynamicScroll).ContentUIItem.Get()).RelativeLocation;
		FVector2D val = new FVector2D(relativeLocation.X, relativeLocation.Y);
		((UUIScrollViewWithScrollbarComponent)DynamicScroll).ScrollToBottom(ref val, uiItem, false);
	}

	[AsyncStateMachine(typeof(_003CWaitInitThenScrollToIndex_003Ed__38))]
	private UniTask WaitInitThenScrollToIndex(int index, bool playGridAnim = true, bool resetAlpha = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitInitThenScrollToIndex_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.playGridAnim = playGridAnim;
		obj.resetAlpha = resetAlpha;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitInitThenScrollToIndex_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetGridController()
	{
		if (GridsController != null)
		{
			GridsController.PlayGridAnim(GetDisplayGridNum(), isScrollViewItem: true);
		}
	}

	public UUIInturnAnimController? GetUiAnimController()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIDynScrollViewComponent? dynamicScroll = DynamicScroll;
		AUIBaseActor obj = ((dynamicScroll != null) ? ((UUIScrollViewComponent)dynamicScroll).GetContent() : null);
		UActorComponent obj2 = ((obj != null) ? ((AActor)obj).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		return (UUIInturnAnimController?)(object)((obj2 is UUIInturnAnimController) ? obj2 : null);
	}

	public void ScrollToItemIndexByOffset(int index)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		float num = DynamicScroll.PaddingVertical;
		int num2 = 0;
		for (int i = 0; i < index; i++)
		{
			AUIBaseActor item = DynamicScroll.GetItem(i);
			float? num3;
			if (item == null)
			{
				num3 = null;
			}
			else
			{
				UUIItem uIItem = item.GetUIItem();
				num3 = ((uIItem != null) ? new float?(uIItem.GetHeight()) : ((float?)null));
			}
			float? num4 = num3;
			if (num4.HasValue && num4 > 0f)
			{
				num += num4.Value + DynamicScroll.SpacingVertical;
				continue;
			}
			FVector2D itemSize = GetItemSize(i);
			num += itemSize.Y + DynamicScroll.SpacingVertical;
			num2++;
		}
		_ = 0;
		UUIItem val = ((UUIScrollViewComponent)DynamicScroll).ContentUIItem.Get();
		float num5 = ((val != null) ? val.GetHeight() : 0f);
		UUIItem val2 = ((UUIScrollViewComponent)DynamicScroll).ContentParentUIItem.Get();
		float num6 = ((val2 != null) ? val2.GetHeight() : 0f);
		float num7 = num5 - num6;
		if (num7 > 0f)
		{
			((UUIScrollViewComponent)DynamicScroll).SetScrollProgress(Math.Min(num / num7, 1f));
		}
	}
}
