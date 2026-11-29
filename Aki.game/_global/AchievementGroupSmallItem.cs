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

public class AchievementGroupSmallItem : UiPanelBase, IDynamicScrollItem<AchievementGroupData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementGroupSmallItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementGroupSmallItem achievementGroupSmallItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = achievementGroupSmallItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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

	private AchievementGroupData? AchievementGroupData;

	private Vector2D? ItemSizeVector;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
		Destroy();
	}

	public AUIBaseActor GetUsingItem(AchievementGroupData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		return (AUIBaseActor)((UActorComponent)GetRootItem()).GetOwner();
	}

	public void Update(AchievementGroupData data, int index)
	{
		AchievementGroupData = data;
		RefreshDesc(data);
		RefreshRedPointState(data);
		RefreshToggleState();
		RefreshProgress();
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAchievementGroupChange, (Action)OnAchievementGroupChange);
		EventSystem.Instance.Add<int>(EEventName.OnAchievementGroupDataNotify, OnAchievementGroupDataNotify);
		EventSystem.Instance.Add<int>(EEventName.OnAchievementDataWithIdNotify, OnAchievementDataWithIdNotify);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementGroupChange, (Action)OnAchievementGroupChange);
		EventSystem.Instance.Remove(EEventName.OnAchievementGroupDataNotify, (Delegate)new Action<int>(OnAchievementGroupDataNotify));
		EventSystem.Instance.Remove(EEventName.OnAchievementDataWithIdNotify, (Delegate)new Action<int>(OnAchievementDataWithIdNotify));
	}

	private void OnAchievementDataWithIdNotify(int dataId)
	{
		if (AchievementModel.Instance.GetAchievementData(dataId).GetGroupId() == AchievementGroupData?.GetId())
		{
			RefreshProgress();
			RefreshRedPointState(AchievementGroupData);
		}
	}

	private void OnAchievementGroupDataNotify(int groupId)
	{
		AchievementGroupData? achievementGroupData = AchievementGroupData;
		if (achievementGroupData != null && achievementGroupData.GetId() == groupId)
		{
			RefreshProgress();
			RefreshRedPointState(AchievementGroupData);
		}
	}

	private void OnAchievementGroupChange()
	{
		RefreshToggleState();
	}

	private void OnClickToggle(EToggleState state)
	{
		AchievementModel.Instance.CurrentSelectGroup = AchievementGroupData;
		EventSystem.Instance.Emit(EEventName.OnAchievementGroupChange);
	}

	private void RefreshToggleState()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (AchievementGroupData != null && GetRootItem() != null)
		{
			EToggleState val = (EToggleState)((AchievementModel.Instance.CurrentSelectGroup == AchievementGroupData) ? 1 : 0);
			if (GetExtendToggle(1).ToggleState != val)
			{
				GetExtendToggle(1).SetToggleStateForce(val, false, false, false);
			}
		}
	}

	private void RefreshProgress()
	{
		string achievementGroupProgress = AchievementGroupData.GetAchievementGroupProgress();
		GetText(3).SetText(achievementGroupProgress, true);
	}

	private void RefreshDesc(AchievementGroupData data)
	{
		GetText(0).SetText(data.GetTitle(), true);
		UUITexture texture = GetTexture(2);
		SetTextureByPath(data.GetSmallIcon(), texture);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.GetRewards().Count > 0);
		}
	}

	private void RefreshRedPointState(AchievementGroupData data)
	{
		GetItem(4).SetUIActive(data.SmallItemRedPoint());
	}

	protected override void OnBeforeDestroy()
	{
		if (AchievementGroupData != null)
		{
			AchievementGroupData = null;
		}
		if (ItemSizeVector != null)
		{
			ItemSizeVector = null;
		}
		RemoveEventListener();
	}
}
