using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourLevelItem : GridProxyAbstract<MotorParkourLevelData>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int TextureMap = 1;

		public const int ArtTextNum = 2;

		public const int ItemFinish = 3;

		public const int ItemLock = 4;

		public const int TextureTransitionMap = 5;

		public const int ItemRedDot = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorParkourLevelItem _003C_003E4__this;

		public MotorParkourLevelData data;

		private List<EToggleTransitionState> _003CuncheckedStates_003E5__2;

		private UUIExtendToggleTextureTransition _003CtextureBg_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorParkourLevelItem motorParkourLevelItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0159;
					}
					motorParkourLevelItem.Data = data;
					_003CuncheckedStates_003E5__2 = new List<EToggleTransitionState>
					{
						(EToggleTransitionState)0,
						(EToggleTransitionState)1,
						(EToggleTransitionState)2
					};
					List<EToggleTransitionState> list = new List<EToggleTransitionState>
					{
						(EToggleTransitionState)3,
						(EToggleTransitionState)4,
						(EToggleTransitionState)5
					};
					_003CtextureBg_003E5__3 = motorParkourLevelItem.GetUiExtendToggleTextureTransition(5);
					val2 = motorParkourLevelItem.SetExtendToggleTextureTransitionGroupByPath(data.SelectedSmallBgTexture, _003CtextureBg_003E5__3, list.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = motorParkourLevelItem.SetExtendToggleTextureTransitionGroupByPath(data.SmallBgTexture, _003CtextureBg_003E5__3, _003CuncheckedStates_003E5__2.ToArray());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0159;
				IL_0159:
				val.GetResult();
				UUIArtText? artText = motorParkourLevelItem.GetArtText(2);
				if (artText != null)
				{
					artText.SetText(data.Id.ToString());
				}
				UUIItem? item = motorParkourLevelItem.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(data.IsFinished);
				}
				UUIItem? item2 = motorParkourLevelItem.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(!data.IsUnLock);
				}
				UUIItem? item3 = motorParkourLevelItem.GetItem(6);
				if (item3 != null)
				{
					item3.SetUIActive(data.HasLevelRedDot);
				}
				if (motorParkourLevelItem.Data != null && !motorParkourLevelItem.Data.IsUnLock)
				{
					motorParkourLevelItem.AddTimer();
				}
				else
				{
					motorParkourLevelItem.RemoveTimer();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuncheckedStates_003E5__2 = null;
				_003CtextureBg_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuncheckedStates_003E5__2 = null;
			_003CtextureBg_003E5__3 = null;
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

	private MotorParkourLevelData Data;

	private TimerHandle? TimerHandle;

	public Action<MotorParkourLevelData> OnToggleCallback = (MotorParkourLevelData data) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__6))]
	public override UniTask RefreshAsync(MotorParkourLevelData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateUnlock()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && Data.IsUnLock)
		{
			RefreshAsync(Data, isSelected: false, 0);
		}
	}

	private void AddTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		RemoveTimer();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			UpdateUnlock();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		if (Data.HasLevelRedDot)
		{
			Data.ReadLevelRedDot();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Data.ActivityId);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(Data.HasLevelRedDot);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnToggleClick(EToggleState _)
	{
		if (!Data.IsUnLock)
		{
			OnDeselected(fireEvent: false);
		}
		OnToggleCallback?.Invoke(Data);
	}

	public override object GetKey(MotorParkourLevelData data, int displayIndex)
	{
		return data.Id;
	}
}
