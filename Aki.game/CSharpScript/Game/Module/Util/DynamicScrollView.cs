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

public class DynamicScrollView<T, TBase, TData> : DynamicScrollViewBase where T : class, IDynamicScrollItem<TData> where TBase : class, IDynamicScrollBaseItem<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForUpdateItem_003Ed__10 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForUpdateItem_003Ed__10>(ref val, ref this);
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

	private readonly TDynamicScrollViewCreate<T, TData>? CreateFunction;

	private readonly TBase? TemplateContent;

	private readonly Dictionary<int, T> ScrollItemMap = new Dictionary<int, T>();

	private IReadOnlyList<TData>? DataArray;

	private readonly Dictionary<AUIBaseActor, T> InitedActorMap = new Dictionary<AUIBaseActor, T>();

	public DynamicScrollView(UUIDynScrollViewComponent scrollView, UUIItem templateActor, TBase templateContent, TDynamicScrollViewCreate<T, TData> createFunction)
		: base(scrollView, templateActor)
	{
		CreateFunction = createFunction;
		TemplateContent = templateContent;
		InitedActorMap.Clear();
		DynamicScroll.OnItemUpdate.Bind((Func<int, AUIBaseActor, AUIBaseActor>)OnItemUpdate);
		DynamicScroll.OnItemClear.Bind((Action<int, AUIBaseActor>)OnItemClear);
		DynamicScroll.ItemSizeDelegate.Bind((Func<int, FVector2D>)GetItemSize);
	}

	public UniTask Init()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return TemplateContent.Init(TemplateActor);
	}

	protected override void ClearScrollItemMap()
	{
		ScrollItemMap.Clear();
	}

	public void RefreshByData(IReadOnlyList<TData> data, bool keepContentPosition = false, bool skipGridAnim = false)
	{
		DataArray = data;
		ScrollItemMap.Clear();
		ScrollItemClearActionsMap.Clear();
		AActor owner = ((UActorComponent)TemplateActor).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		TemplateActor.SetUIActive(true);
		DynamicScroll.RefreshByData(val, data.Count, keepContentPosition);
		TemplateActor.SetUIActive(false);
		DynamicScroll.SetInAnimation(true);
		if (!skipGridAnim)
		{
			PlayGridAnimate();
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

	[AsyncStateMachine(typeof(DynamicScrollView<, , >._003CWaitForUpdateItem_003Ed__10))]
	private UniTask WaitForUpdateItem(TData data, int index, AUIBaseActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForUpdateItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.index = index;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForUpdateItem_003Ed__10>(ref obj);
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

	protected override FVector2D GetItemSize(int index)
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

	public void AddListenerOnItemClear(int index, Action action)
	{
		if (ScrollItemMap.ContainsKey(index))
		{
			ScrollItemClearActionsMap[index] = action;
		}
	}
}
