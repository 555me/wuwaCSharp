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

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedResultView : UiViewBase
{
	private class EComponent
	{
		public const int RoleLayout = 0;

		public const int RoleItem = 1;

		public const int ConfirmItem = 2;

		public const int ContentRoot = 3;

		public const int TitleText = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleOnActivitySequenceEmitEventInternalAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSpeedResultView solarSpeedResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSpeedResultView.RoleLayout.RefreshByDataAsync(solarSpeedResultView.Data.RoleDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleOnActivitySequenceEmitEventInternalAsync_003Ed__15>(ref val2, ref this);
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
				solarSpeedResultView.RoleLayout.SetActive(bActive: true);
				solarSpeedResultView.RolePlayer.Play("Start", -1, false);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSpeedResultView solarSpeedResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIItem? item = solarSpeedResultView.GetItem(3);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					solarSpeedResultView.RoleLayout = new GenericLayout<SolarSpeedRolePanelBase, ISolarSpeedRolePanelData>((UUILayoutBase)(object)solarSpeedResultView.GetHorizontalLayout(0), solarSpeedResultView.BuildSolarSpeedRolePanel);
					solarSpeedResultView.RolePlayer = solarSpeedResultView.RoleLayout.GetUiAnimController();
					solarSpeedResultView.ConfirmItem = new ButtonItem(solarSpeedResultView.GetItem(2));
					solarSpeedResultView.ConfirmItem.SetFunction(solarSpeedResultView.HandleOnClickConfirm);
					solarSpeedResultView.ConfirmItem.SetLocalTextNew("PrefabTextItem_1234291298_Text");
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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

	private GenericLayout<SolarSpeedRolePanelBase, ISolarSpeedRolePanelData> RoleLayout;

	private ButtonItem ConfirmItem;

	private UUIInturnAnimController RolePlayer;

	private ISolarSpeedResultViewData Data;

	public SolarSpeedResultView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		Data = OpenParam as ISolarSpeedResultViewData;
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleLayout.SetActive(bActive: false);
		RefreshTitle();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, HandleOnActivitySequenceEmitEvent);
		EventSystem.Instance.Add<int>(EEventName.ApplicationSent, HandleApplicationSent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(HandleOnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.ApplicationSent, (Delegate)new Action<int>(HandleApplicationSent));
	}

	private SolarSpeedRolePanelBase BuildSolarSpeedRolePanel()
	{
		return Data.PanelType();
	}

	private void HandleOnClickConfirm(int _)
	{
		Data.ConfirmClick?.Invoke();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void HandleOnActivitySequenceEmitEvent(string passData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HandleOnActivitySequenceEmitEventInternalAsync();
	}

	private void HandleApplicationSent(int playerId)
	{
		foreach (SolarSpeedRolePanelBase layoutItem in RoleLayout.GetLayoutItemList())
		{
			layoutItem.RefreshAddFriendByPlayerIdExternal(playerId);
		}
	}

	[AsyncStateMachine(typeof(_003CHandleOnActivitySequenceEmitEventInternalAsync_003Ed__15))]
	private UniTask HandleOnActivitySequenceEmitEventInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleOnActivitySequenceEmitEventInternalAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleOnActivitySequenceEmitEventInternalAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTitle()
	{
		if (!StringUtils.IsEmpty(Data.TitleId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), Data.TitleId);
		}
	}
}
