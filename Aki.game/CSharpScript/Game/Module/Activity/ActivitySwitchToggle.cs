using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class ActivitySwitchToggle : UiPanelBase, IDynamicScrollItem<IActivityCategoryTabData>
{
	private class ECategoryComponents
	{
		public const int ItemTypeTitle = 1;

		public const int PanelTab = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySwitchToggle _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySwitchToggle activitySwitchToggle = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySwitchToggle.TabItem = new CategoryToggleItem();
					activitySwitchToggle.TabItem.OnToggleClickCallBack = activitySwitchToggle.OnTabItemClicked;
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						activitySwitchToggle.CreateThenShowByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true),
						activitySwitchToggle.TabItem.CreateByActorAsync(((UActorComponent)activitySwitchToggle.GetItem(0)).GetOwner())
					});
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

	private IActivityCategoryTabData? Data { get; set; }

	private TOnToggleClickCb? OnToggleClick { get; set; }

	private CategoryToggleItem? TabItem { get; set; }

	private Dictionary<int, bool> RedDotStateMap { get; set; } = new Dictionary<int, bool>();

	private int RedDotCount { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__14))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshRedDotIds();
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, RefreshRedDot);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(RefreshRedDot));
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data = null;
		}
		RedDotStateMap.Clear();
	}

	private void OnTabItemClicked(EToggleState state)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClick?.Invoke(Data, TabItem.GetTabToggle(), state);
	}

	public void ClearItem()
	{
	}

	public AUIBaseActor GetUsingItem(IActivityCategoryTabData data)
	{
		if (data.IsLineType)
		{
			AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetRootItem()).GetOwner();
		return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void Update(IActivityCategoryTabData data, int index)
	{
		Data = data;
		if (data.IsLineType)
		{
			RefreshLineItem();
			return;
		}
		RefreshTabItem();
		List<int> list = new List<int>();
		foreach (ActivityBaseData activity in data.Activities)
		{
			list.Add(activity.Id);
		}
		BindRedDotIds(list);
	}

	public void InitData(IActivityCategoryTabData data)
	{
		Data = data;
	}

	public void SetOnToggleClicked(TOnToggleClickCb onToggleSelected)
	{
		OnToggleClick = onToggleSelected;
	}

	private void RefreshLineItem()
	{
		GetItem(1).SetUIActive(true);
		TabItem?.SetUiActive(visibility: false);
	}

	private void RefreshTabItem()
	{
		GetItem(1).SetUIActive(false);
		TabItem?.SetUiActive(visibility: true);
		TabItem?.SetIcon(Data.IconPath);
	}

	public void OnSelected(bool fireEvent)
	{
		CategoryToggleItem? tabItem = TabItem;
		if (tabItem != null)
		{
			tabItem.GetTabToggle().SetToggleStateForce((EToggleState)1, fireEvent, false, false);
		}
	}

	private void RefreshRedDotIds()
	{
		foreach (int key in RedDotStateMap.Keys)
		{
			RefreshRedDot(key);
		}
	}

	private void ChangeRedDotCount(bool addOrRemove)
	{
		int redDotCount = RedDotCount;
		if (addOrRemove)
		{
			RedDotCount++;
		}
		else
		{
			RedDotCount--;
		}
		if ((redDotCount > 0 && RedDotCount == 0) || (redDotCount == 0 && RedDotCount > 0))
		{
			SetRedDotState(RedDotCount > 0);
		}
	}

	public void SetRedDotState(bool bVisible)
	{
		TabItem.SetRedDotState(bVisible);
	}

	private void RefreshRedDot(int activityId)
	{
		if (RedDotStateMap.TryGetValue(activityId, out var value))
		{
			bool activityRedDotState = GetActivityRedDotState(activityId);
			RedDotStateMap[activityId] = activityRedDotState;
			if (value && !activityRedDotState)
			{
				ChangeRedDotCount(addOrRemove: false);
			}
			else if (!value & activityRedDotState)
			{
				ChangeRedDotCount(addOrRemove: true);
			}
		}
	}

	private bool GetActivityRedDotState(int id)
	{
		return ActivityModel.Instance.GetActivityRedDotState(id);
	}

	public void BindRedDotIds(IEnumerable<int> redDotIds)
	{
		RedDotStateMap = new Dictionary<int, bool>();
		RedDotCount = 0;
		foreach (int redDotId in redDotIds)
		{
			bool activityRedDotState = GetActivityRedDotState(redDotId);
			RedDotStateMap[redDotId] = activityRedDotState;
			if (activityRedDotState)
			{
				RedDotCount++;
			}
		}
		SetRedDotState(RedDotCount > 0);
	}
}
