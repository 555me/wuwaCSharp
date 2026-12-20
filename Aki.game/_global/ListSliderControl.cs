using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ListSliderControl<T> where T : SliderItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetNewItem_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public ListSliderControl<T> _003C_003E4__this;

		private T _003CsliderItem_003E5__2;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ListSliderControl<T> listSliderControl = _003C_003E4__this;
			T result2;
			try
			{
				Awaiter val;
				UUIItem val2;
				Awaiter<UiPoolActor> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ce;
					}
					_003CsliderItem_003E5__2 = null;
					if (listSliderControl.ChildrenPool.Count > 0)
					{
						_003CsliderItem_003E5__2 = listSliderControl.ChildrenPool[0];
						listSliderControl.ChildrenPool.RemoveAt(0);
						goto IL_01d5;
					}
					val2 = null;
					if (listSliderControl.ResourceId == null)
					{
						val2 = LguiUtil.Instance.CopyItem(listSliderControl.ChildTemplate, (USceneComponent?)(object)listSliderControl.ParentUiItem);
						goto IL_0155;
					}
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(listSliderControl.ResourceId);
					val3 = UiActorPool.Instance.GetAsync(resourcePath, listSliderControl.ParentUiItem).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CGetNewItem_003Ed__28>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val3.GetResult();
				result.UiItem.SetAnchorHAlign((UIAnchorHorizontalAlign)1);
				result.UiItem.SetAnchorVAlign((UIAnchorVerticalAlign)1);
				result.UiItem.SetUIActive(false);
				listSliderControl.PoolActorList.Add(result);
				val2 = result.UiItem;
				if (listSliderControl.ChildHeight == 0f)
				{
					listSliderControl.ChildHeight = val2.GetHeight();
				}
				goto IL_0155;
				IL_01ce:
				val.GetResult();
				goto IL_01d5;
				IL_0155:
				_003CsliderItem_003E5__2 = listSliderControl.CreateProxyFunction();
				UniTask val4 = _003CsliderItem_003E5__2.CreateByActorAsync(((UActorComponent)val2).GetOwner());
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetNewItem_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_01ce;
				IL_01d5:
				listSliderControl.ChildrenList.Add(_003CsliderItem_003E5__2);
				result2 = _003CsliderItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsliderItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsliderItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private readonly IListSliderControlData<T>? Data;

	private readonly UUIItem? ParentUiItem;

	private readonly UUIVerticalLayout? Layout;

	private readonly UUIItem? ChildTemplate;

	private float ChildHeight;

	private float NeedSliderHeight;

	private int OffsetIndex;

	private bool LastActiveStatus;

	public bool IsFinish;

	private EItemLoadState LoadState;

	private int ShowItemCount;

	private int LastMaxCount;

	private float NextItemAddTime;

	private readonly ESliderMode SliderMode;

	private readonly ETickItemMode TickItemMode;

	private T? CacheItem;

	private string? ResourceId;

	private readonly List<T> ChildrenList = new List<T>();

	private List<T>? ChildrenPool = new List<T>();

	private readonly List<UiPoolActor> PoolActorList = new List<UiPoolActor>();

	public ListSliderControl(IListSliderControlData<T> data)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (data == null)
		{
			return;
		}
		ParentUiItem = data.ParentUi;
		if (!string.IsNullOrEmpty(data.ChildResourceId))
		{
			ResourceId = data.ChildResourceId;
		}
		else if (data.ChildTemplate != null)
		{
			ChildTemplate = data.ChildTemplate;
		}
		else
		{
			ChildTemplate = data.ParentUi.GetAttachUIChild(0);
		}
		if (ChildTemplate != null)
		{
			UUIItem? childTemplate = ChildTemplate;
			if (childTemplate != null)
			{
				childTemplate.SetUIActive(false);
			}
			ChildHeight = ChildTemplate.GetHeight();
		}
		LastActiveStatus = data.ParentUi.IsUIActiveInHierarchy();
		UActorComponent componentByClass = ((UActorComponent)data.ParentUi).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
		Layout = (UUIVerticalLayout?)(object)((componentByClass is UUIVerticalLayout) ? componentByClass : null);
		SliderMode = data.SliderMode ?? ESliderMode.SliderWhenPlayEndFinish;
		TickItemMode = data.TickMode.GetValueOrDefault();
		LastMaxCount = data.MaxShowCount ?? 8;
		OffsetIndex = 0;
	}

	public void SetDynamicLoadResourceId(string resourceId)
	{
		ResourceId = resourceId;
	}

	public void DisEnableParentLayout()
	{
		if (ParentUiItem == null)
		{
			Log.Instance.Error((ELogModule)55, (ELogAuthor)8, "ListSliderControl错误, ParentUiItem为null", default(ReadOnlySpan<(string, object)>));
		}
		else if (Layout == null)
		{
			Log.Instance.Error((ELogModule)55, (ELogAuthor)8, "ListSliderControl错误, 父节点不包含UIVerticalLayout组件", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			((ULGUIBehaviour)Layout).SetEnable(false);
		}
	}

	public void Tick(float delta)
	{
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		UpdateLastActiveStatus();
		UpdateLastMaxCount();
		if (!LastActiveStatus)
		{
			return;
		}
		if (ChildrenList.Count <= 0 && !CheckNext())
		{
			if (!IsFinish)
			{
				IsFinish = true;
				Data?.FinishCallback?.Invoke();
			}
			return;
		}
		if (IsFinish)
		{
			IsFinish = false;
		}
		float num = delta;
		if (num > 20f)
		{
			num = 20f;
		}
		int num2 = 0;
		for (int i = 0; i < ChildrenList.Count; i++)
		{
			T val = ChildrenList[i];
			UpdateItemPosition(val, i);
			SliderItemTick(val, num, i);
			if (SliderMode != ESliderMode.SliderWhenPlayEnd || val.Status < EStatus.Over)
			{
				num2++;
			}
		}
		UpdateSliderProcess(num);
		RecycleItem();
		if (num2 > LastMaxCount)
		{
			return;
		}
		if (ShowItemCount != num2)
		{
			ShowItemCount = num2;
			SetParentHeight();
		}
		if (LoadState == EItemLoadState.Loading && NextItemAddTime > 2000f)
		{
			CacheItem.Status = EStatus.Destroy;
			CacheItem = null;
			LoadState = EItemLoadState.None;
			NextItemAddTime = 0f;
		}
		if (!CheckNext())
		{
			if (LoadState == EItemLoadState.Loading)
			{
				NextItemAddTime += num;
			}
			else if (LoadState == EItemLoadState.Loaded)
			{
				Log.Instance.Info((ELogModule)55, (ELogAuthor)10, "[ListSliderControl::Tick]检查不到下个对象,执行缓存对象逻辑,到None", default(ReadOnlySpan<(string, object)>));
				CacheItem.SetActive(visibility: true);
				CacheItem.Play();
				CacheItem = null;
				LoadState = EItemLoadState.None;
				NextItemAddTime = 0f;
			}
			return;
		}
		float addItemTime = GetAddItemTime();
		if (NextItemAddTime >= addItemTime && LoadState == EItemLoadState.Loaded)
		{
			if (CacheItem != null)
			{
				CacheItem.SetActive(visibility: true);
				CacheItem.Play();
				CacheItem = null;
			}
			NextItemAddTime = 0f;
			LoadState = EItemLoadState.None;
		}
		if (LoadState == EItemLoadState.None)
		{
			LoadState = EItemLoadState.Loading;
			UniTaskExtensions.ContinueWith<T>(GetNewItem(), (Action<T>)((T item) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				CacheItem = item;
				try
				{
					UniTaskExtensions.ContinueWith(CacheItem.AsyncLoadUiResource(), (Action)(() =>
					{
						if (CacheItem != null)
						{
							CacheItem.InitData();
							CacheItem.SetActive(visibility: false);
							LoadState = EItemLoadState.Loaded;
						}
					}));
				}
				catch (Exception item2)
				{
					CacheItem.Status = EStatus.Destroy;
					CacheItem = null;
					LoadState = EItemLoadState.None;
					NextItemAddTime = 0f;
					Log.Instance.Info((ELogModule)55, (ELogAuthor)10, "[ListSliderControl::Tick]异步加载格子失败,到None", new ReadOnlySpan<(string, object)>(("Exception", (object)item2)));
				}
			}));
		}
		NextItemAddTime += num;
	}

	private void UpdateLastActiveStatus()
	{
		bool flag = ParentUiItem.IsUIActiveInHierarchy();
		if (flag == LastActiveStatus)
		{
			return;
		}
		LastActiveStatus = flag;
		foreach (T children in ChildrenList)
		{
			children.ActiveStatusChange(flag);
		}
	}

	private void UpdateLastMaxCount()
	{
		int maxShowCount = GetMaxShowCount();
		if (maxShowCount == LastMaxCount)
		{
			return;
		}
		Log.Instance.Info((ELogModule)55, (ELogAuthor)10, "[ListSliderControl::Tick]最大数量发生变化", default(ReadOnlySpan<(string, object)>));
		LastMaxCount = maxShowCount;
		if (GetAddItemTime() != 0f)
		{
			return;
		}
		foreach (T children in ChildrenList)
		{
			children.AddShowTime = 0f;
		}
	}

	private void UpdateItemPosition(T sliderItem, int index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = sliderItem.GetRootItem();
		float anchorOffsetY = 0f - NeedSliderHeight - Layout.Padding.Top - ChildHeight * 0.5f - (float)(index + OffsetIndex) * (ChildHeight + Layout.Spacing);
		rootItem.SetAnchorOffsetY(anchorOffsetY);
	}

	public void SliderItemTick(T sliderItem, float delta, int index)
	{
		sliderItem.Tick(delta);
		if (TickItemMode == ETickItemMode.TickOnlyTop && index != 0)
		{
			return;
		}
		if (sliderItem.Status == EStatus.Halfway)
		{
			sliderItem.AddShowTime += delta;
		}
		if (SliderMode != ESliderMode.SliderWhenPlayEnd && index != 0)
		{
			return;
		}
		if (sliderItem.Status == EStatus.Finish)
		{
			sliderItem.Status = EStatus.Destroy;
		}
		else if (sliderItem.Status == EStatus.Halfway && sliderItem.AddShowTime >= GetItemShowTime())
		{
			sliderItem.Status = EStatus.Over;
			sliderItem.PlayEnd();
			if (SliderMode == ESliderMode.SliderWhenPlayEnd)
			{
				OffsetIndex--;
				AddNeedSliderHeight();
			}
		}
	}

	[AsyncStateMachine(typeof(ListSliderControl<>._003CGetNewItem_003Ed__28))]
	private UniTask<T> GetNewItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetNewItem_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetNewItem_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateSliderProcess(float delta)
	{
		if (!(NeedSliderHeight <= 0f))
		{
			NeedSliderHeight -= ChildHeight / GetItemSliderTime() * delta;
			if (!(NeedSliderHeight > 0f))
			{
				NeedSliderHeight = 0f;
			}
		}
	}

	private void RecycleItem()
	{
		List<T> childrenList = ChildrenList;
		while (childrenList.Count > 0)
		{
			T val = childrenList[0];
			if (val.Status != EStatus.Destroy)
			{
				break;
			}
			val.Status = EStatus.None;
			childrenList.RemoveAt(0);
			val.SetActive(visibility: false);
			ChildrenPool.Add(val);
			if (SliderMode == ESliderMode.SliderWhenPlayEndFinish)
			{
				AddNeedSliderHeight();
			}
			else if (SliderMode == ESliderMode.SliderWhenPlayEnd)
			{
				OffsetIndex++;
			}
		}
	}

	private void AddNeedSliderHeight()
	{
		NeedSliderHeight += ChildHeight + Layout.Spacing;
	}

	public void DestroyMe()
	{
		if (Layout != null)
		{
			((ULGUIBehaviour)Layout).SetEnable(true);
		}
		foreach (UiPoolActor poolActor in PoolActorList)
		{
			UiActorPool.Instance.RecycleAsync(poolActor, poolActor.Path);
		}
		ChildrenPool = null;
	}

	private void SetParentHeight()
	{
		ParentUiItem.SetHeight((float)ShowItemCount * ChildHeight);
	}

	private T CreateProxyFunction()
	{
		return Data.CreateProxyFunction();
	}

	private bool CheckNext()
	{
		return Data.CheckNext();
	}

	private int GetMaxShowCount()
	{
		return Data?.MaxShowCount ?? 8;
	}

	private float GetAddItemTime()
	{
		return Data?.AddItemTime ?? 100f;
	}

	private float GetItemSliderTime()
	{
		return Data?.ItemSliderTime ?? 100f;
	}

	private float GetItemShowTime()
	{
		return Data?.ItemShowTime ?? 2000f;
	}
}
