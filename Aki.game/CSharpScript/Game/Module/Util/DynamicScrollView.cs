using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class DynamicScrollView<T, TBase, TData> : IGridPreserver where T : class, IDynamicScrollItem<TData> where TBase : class, IDynamicScrollBaseItem<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DynamicScrollView<T, TBase, TData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DynamicScrollView<T, TBase, TData> dynamicScrollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dynamicScrollView.TemplateContent.Init(dynamicScrollView.TemplateActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__14>(ref val2, ref this);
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
	private struct _003CScrollToItemIndex_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DynamicScrollView<T, TBase, TData> _003C_003E4__this;

		public int index;

		public bool playGridAnim;

		public bool resetAlpha;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DynamicScrollView<T, TBase, TData> dynamicScrollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dynamicScrollView.WaitInitThenScrollToIndex(index, playGridAnim, resetAlpha);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CScrollToItemIndex_003Ed__51>(ref val2, ref this);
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
	private struct _003CWaitForInit_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DynamicScrollView<T, TBase, TData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DynamicScrollView<T, TBase, TData> dynamicScrollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)dynamicScrollView.ActorInitPromise.Values);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForInit_003Ed__54>(ref val2, ref this);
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
	private struct _003CWaitForUpdateItem_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DynamicScrollView<T, TBase, TData> _003C_003E4__this;

		public AUIBaseActor actor;

		public TData data;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DynamicScrollView<T, TBase, TData> dynamicScrollView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				}
				if (dynamicScrollView.ActorInitPromise.TryGetValue(actor, out var value))
				{
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForUpdateItem_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_007c;
				}
				goto end_IL_000e;
				IL_007c:
				val.GetResult();
				if (dynamicScrollView.InitedActorMap.TryGetValue(actor, out var value2))
				{
					value2.Update(data, index);
					if (dynamicScrollView.DynamicScroll != null && ((UnrealObject)dynamicScrollView.DynamicScroll).IsValid())
					{
						dynamicScrollView.DynamicScroll.SetScrollItemState(index, (EScrollItemState)2);
					}
				}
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
	private struct _003CWaitInitThenScrollToIndex_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DynamicScrollView<T, TBase, TData> _003C_003E4__this;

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
			DynamicScrollView<T, TBase, TData> dynamicScrollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dynamicScrollView.WaitForInit();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitInitThenScrollToIndex_003Ed__56>(ref val2, ref this);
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
					UUIDynScrollViewComponent? dynamicScroll = dynamicScrollView.DynamicScroll;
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
				dynamicScrollView.DynamicScroll.ScrollToItemIndex(index, true, 0f, false);
				if (playGridAnim)
				{
					dynamicScrollView.ResetGridController();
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

	private readonly TDynamicScrollViewCreate<T, TData>? CreateFunction;

	private readonly UUIDynScrollViewComponent? DynamicScroll;

	private readonly TBase? TemplateContent;

	private readonly Dictionary<int, T> ScrollItemMap = new Dictionary<int, T>();

	private readonly Dictionary<int, Action> ScrollItemClearActionsMap = new Dictionary<int, Action>();

	private IReadOnlyList<TData>? DataArray;

	private readonly UUIItem? TemplateActor;

	private readonly GridAppearAnimationBase? GridsController;

	private readonly Dictionary<AUIBaseActor, T> InitedActorMap = new Dictionary<AUIBaseActor, T>();

	public Action<float>? LateUpdateCallBack;

	private Action<float>? ReloadLateUpdateCallBack;

	private readonly Dictionary<AUIBaseActor, UniTask> ActorInitPromise = new Dictionary<AUIBaseActor, UniTask>();

	private bool LateUpdateBindState;

	private Dictionary<int, AUIBaseActor?> _tempActorCache = new Dictionary<int, AUIBaseActor>();

	private bool Refreshing;

	public DynamicScrollView(UUIDynScrollViewComponent scrollView, UUIItem templateActor, TBase templateContent, TDynamicScrollViewCreate<T, TData> createFunction)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		CreateFunction = createFunction;
		TemplateContent = templateContent;
		templateActor.SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)scrollView).RootUIComp), false);
		InitedActorMap.Clear();
		TemplateActor = templateActor;
		DynamicScroll = scrollView;
		DynamicScroll.OnItemUpdate.Bind((Func<int, AUIBaseActor, AUIBaseActor>)OnItemUpdate);
		DynamicScroll.OnItemClear.Bind((Action<int, AUIBaseActor>)OnItemClear);
		DynamicScroll.ItemSizeDelegate.Bind((Func<int, FVector2D>)GetItemSize);
		DynamicScroll.OnDestroyCallBack.Bind((Action)OnItemDestroy);
		GridsController = new InTurnGridAppearAnimation(this);
		GridsController.RegisterAnimController();
	}

	[AsyncStateMachine(typeof(DynamicScrollView<, , >._003CInit_003Ed__14))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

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

	public void RefreshByData(IReadOnlyList<TData> data, bool keepContentPosition = false, bool skipGridAnim = false)
	{
		DataArray = data;
		ScrollItemMap.Clear();
		ScrollItemClearActionsMap.Clear();
		AActor owner = ((UActorComponent)TemplateActor).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		TemplateActor.SetUIActive(true);
		_tempActorCache.Clear();
		Refreshing = true;
		DynamicScroll.RefreshByData(val, data.Count, keepContentPosition);
		Refreshing = false;
		TemplateActor.SetUIActive(false);
		DynamicScroll.SetInAnimation(true);
		if (!skipGridAnim)
		{
			PlayGridAnimate();
		}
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

	private AUIBaseActor? OnItemUpdate(int index, AUIBaseActor? actor)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		TData data = DataArray[index];
		T tempItem;
		if (InitedActorMap.TryGetValue(actor, out var value))
		{
			tempItem = value;
			UniTaskExtensions.Forget(WaitForUpdateItem(data, index, actor));
		}
		else
		{
			tempItem = CreateFunction(data, actor.GetUIItem(), index);
			UniTaskCompletionSource uniTaskCompletionSource = new UniTaskCompletionSource();
			UniTaskExtensions.Forget(UniTaskExtension.Finally(tempItem.Init(actor.GetUIItem()), (Action)(() =>
			{
				tempItem.Update(data, index);
				if (DynamicScroll != null && ((UnrealObject)DynamicScroll).IsValid())
				{
					DynamicScroll.SetScrollItemState(index, (EScrollItemState)2);
				}
				uniTaskCompletionSource.TrySetResult();
			})));
			InitedActorMap[actor] = tempItem;
			ActorInitPromise[actor] = uniTaskCompletionSource.Task;
		}
		CheckIfNeedSetItemActiveWhenInit(tempItem, index);
		tempItem.SkipDestroyActor = true;
		ScrollItemMap[index] = tempItem;
		return tempItem.GetUsingItem(data);
	}

	[AsyncStateMachine(typeof(DynamicScrollView<, , >._003CWaitForUpdateItem_003Ed__33))]
	private UniTask WaitForUpdateItem(TData data, int index, AUIBaseActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForUpdateItem_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.index = index;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForUpdateItem_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckIfNeedSetItemActiveWhenInit(T item, int index)
	{
		item.SetUiActive(visibility: true);
	}

	private void OnItemClear(int index, AUIBaseActor? actor)
	{
		UUIItem grid = GetGrid(index);
		EventSystem.Instance.Emit<UUIItem>(EEventName.OnDynamicScrollViewClearItem, grid);
		ScrollItemMap.Remove(index);
		if (ScrollItemClearActionsMap.TryGetValue(index, out Action value))
		{
			value();
			ScrollItemClearActionsMap.Remove(index);
		}
	}

	private void OnItemDestroy()
	{
		CheckUnBindDynScollLateUpdate();
	}

	private FVector2D GetItemSize(int index)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TData data = DataArray[index];
		return TemplateContent.GetItemSize(data);
	}

	public FVector2D GetItemSizeFromData(TData data)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return TemplateContent.GetItemSize(data);
	}

	public T? GetScrollItemFromIndex(int index)
	{
		ScrollItemMap.TryGetValue(index, out var value);
		return value;
	}

	public int GetScrollItemCount()
	{
		return ScrollItemMap.Count;
	}

	public T[] GetScrollItemItems()
	{
		T[] array = new T[ScrollItemMap.Count];
		ScrollItemMap.Values.CopyTo(array, 0);
		return array;
	}

	private void OnLateUpdate(float deltaTime)
	{
		LateUpdateCallBack?.Invoke(deltaTime);
		ReloadLateUpdateCallBack?.Invoke(deltaTime);
		CheckAndUnbindLateUpdate();
	}

	private void PlayGridAnimate()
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

	public void AddListenerOnItemClear(int index, Action action)
	{
		if (ScrollItemClearActionsMap.ContainsKey(index))
		{
			ScrollItemClearActionsMap[index] = action;
		}
		else
		{
			ScrollItemClearActionsMap.Add(index, action);
		}
	}

	public void ClearChildren()
	{
		ScrollItemMap.Clear();
		ScrollItemClearActionsMap.Clear();
		CheckUnBindDynScollLateUpdate();
		((FScriptDelegate)DynamicScroll.OnItemUpdate).Unbind();
		((FScriptDelegate)DynamicScroll.OnItemClear).Unbind();
		((FScriptDelegate)DynamicScroll.ItemSizeDelegate).Unbind();
		((FScriptDelegate)DynamicScroll.OnDestroyCallBack).Unbind();
		GridsController?.Clear();
	}

	[AsyncStateMachine(typeof(DynamicScrollView<, , >._003CScrollToItemIndex_003Ed__51))]
	public UniTask ScrollToItemIndex(int index, bool playGridAnim = true, bool resetAlpha = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CScrollToItemIndex_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.playGridAnim = playGridAnim;
		obj.resetAlpha = resetAlpha;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScrollToItemIndex_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	public void ScrollToItemIndexByOffset(int index)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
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
			TData data = DataArray[i];
			FVector2D itemSize = TemplateContent.GetItemSize(data);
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

	[AsyncStateMachine(typeof(DynamicScrollView<, , >._003CWaitForInit_003Ed__54))]
	public UniTask WaitForInit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForInit_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForInit_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	[AsyncStateMachine(typeof(DynamicScrollView<, , >._003CWaitInitThenScrollToIndex_003Ed__56))]
	private UniTask WaitInitThenScrollToIndex(int index, bool playGridAnim = true, bool resetAlpha = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitInitThenScrollToIndex_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.playGridAnim = playGridAnim;
		obj.resetAlpha = resetAlpha;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitInitThenScrollToIndex_003Ed__56>(ref obj);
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
}
