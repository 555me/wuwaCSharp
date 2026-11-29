using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenTabItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RealmBetweenTabItem _003C_003E4__this;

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
			RealmBetweenTabItem realmBetweenTabItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = realmBetweenTabItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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

	protected RealmBetweenAreaData? Data;

	protected int Index;

	private Action<RealmBetweenAreaData, int>? SelectedCallBack;

	private Func<RealmBetweenAreaData, int, bool>? IsSelectedOnFunc;

	protected ActivityRealmBetweenData ActivityBaseData;

	public RealmBetweenTabItem(ActivityRealmBetweenData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleSelectOn)) };
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	public void BindSelectedCallBack(Action<RealmBetweenAreaData, int> callback)
	{
		SelectedCallBack = callback;
	}

	public void BindIsSelectedOn(Func<RealmBetweenAreaData, int, bool> isSelectedOn)
	{
		IsSelectedOnFunc = isSelectedOn;
	}

	private void OnToggleSelectOn(EToggleState state)
	{
		if (Data != null)
		{
			ActivityBaseData.SaveFirstCheckRedDotState(ERealmBetweenSaveFlag.AreaNewUnlock, Data.AreaId);
			RefreshByData(Data, Index);
			SelectedCallBack?.Invoke(Data, Index);
		}
		GetItem(5).SetUIActive(false);
	}

	public void Update(RealmBetweenAreaData data, int index)
	{
		RefreshByData(data, index);
		bool bOn = IsSelectedOnFunc?.Invoke(data, index) ?? false;
		SetSelected(bOn, bFireEvent: false);
	}

	public void SetSelected(bool bOn, bool bFireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bOn ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, bFireEvent, false, false);
	}

	private void RefreshByData(RealmBetweenAreaData data, int index)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Index = index;
		Area value = AreaConfig.Instance.GetAreaInfo(data.AreaId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
		bool uIActive = data.IsUnlock && ActivityBaseData.IsAreaTaskFinish(data.AreaId);
		bool flag = data.IsUnlock && ActivityBaseData.GetAreaRewardState(data.AreaId);
		bool areaNewUnlockState = ActivityBaseData.GetAreaNewUnlockState(data.AreaId);
		GetItem(2).SetUIActive(uIActive);
		GetItem(3).SetUIActive(!data.IsUnlock);
		GetItem(4).SetUIActive(flag && !areaNewUnlockState);
		GetItem(5).SetUIActive(areaNewUnlockState);
	}

	public void MarkNewUnlockSeen()
	{
		if (Data != null)
		{
			ActivityBaseData.SaveFirstCheckRedDotState(ERealmBetweenSaveFlag.AreaNewUnlock, Data.AreaId);
		}
		GetItem(5).SetUIActive(false);
	}
}
