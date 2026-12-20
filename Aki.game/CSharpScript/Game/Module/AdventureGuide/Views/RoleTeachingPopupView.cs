using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ComboTimeline;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class RoleTeachingPopupView : UiViewBase
{
	private enum EComponent
	{
		CloseButton,
		DungeonLayout,
		DungeonItem,
		LeaveButton,
		ConfirmButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConfirmSelectionAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTeachingPopupView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTeachingPopupView roleTeachingPopupView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					roleTeachingPopupView.IsRequesting = true;
					roleTeachingPopupView.RefreshButtons();
					val = AdventureGuideController.Instance.ConfirmTeachingPopupSelectionAsync(roleTeachingPopupView.Data.DungeonId, roleTeachingPopupView.SelectedDetectionId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConfirmSelectionAsync_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (!roleTeachingPopupView.IsDestroyOrDestroying && !roleTeachingPopupView.WaitToDestroy)
				{
					roleTeachingPopupView.IsRequesting = false;
					if (result)
					{
						roleTeachingPopupView.HasConfirmed = true;
						roleTeachingPopupView.ClosePopup();
					}
					else
					{
						roleTeachingPopupView.RefreshButtons();
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTeachingPopupView _003C_003E4__this;

		private List<DungeonDetection> _003Cdungeons_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTeachingPopupView CS_0024_003C_003E8__locals30 = _003C_003E4__this;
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
						goto IL_0224;
					}
					CS_0024_003C_003E8__locals30.Data = CS_0024_003C_003E8__locals30.OpenParam as RoleTeachingPopupViewData;
					CS_0024_003C_003E8__locals30.LeaveButton = new ButtonItem();
					CS_0024_003C_003E8__locals30.ConfirmButton = new ButtonItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals30.LeaveButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals30.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals30.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals30.GetItem(4)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				CS_0024_003C_003E8__locals30.LeaveButton.SetFunction(CS_0024_003C_003E8__locals30.OnLeave);
				CS_0024_003C_003E8__locals30.LeaveButton.SetLocalTextNew("RoleTeaching_PopupLeave");
				CS_0024_003C_003E8__locals30.LeaveButton.SetRedDotVisible(bVisible: false);
				CS_0024_003C_003E8__locals30.ConfirmButton.SetFunction(CS_0024_003C_003E8__locals30.OnConfirm);
				CS_0024_003C_003E8__locals30.ConfirmButton.SetRedDotVisible(bVisible: false);
				CS_0024_003C_003E8__locals30.ConfirmButton.SetEnableClick(state: false);
				UUIVerticalLayout verticalLayout = CS_0024_003C_003E8__locals30.GetVerticalLayout(1);
				Func<RoleTeachingPopupDungeonItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals30.CreateDungeonItem;
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals30.GetItem(2)).GetOwner();
				CS_0024_003C_003E8__locals30.DungeonLayout = new GenericLayout<RoleTeachingPopupDungeonItem, DungeonDetection>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				if (!(CS_0024_003C_003E8__locals30.Data == null))
				{
					_003Cdungeons_003E5__2 = AdventureGuideModel.Instance.GetTeachingPopupDungeonList(CS_0024_003C_003E8__locals30.Data.DungeonId);
					val2 = CS_0024_003C_003E8__locals30.DungeonLayout.RefreshByDataAsync(_003Cdungeons_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0224;
				}
				goto end_IL_000e;
				IL_0224:
				val.GetResult();
				if (!CS_0024_003C_003E8__locals30.IsDestroyOrDestroying && !CS_0024_003C_003E8__locals30.WaitToDestroy)
				{
					int num2 = _003Cdungeons_003E5__2.FindIndex((DungeonDetection dungeon) => dungeon.SubDungeonId == CS_0024_003C_003E8__locals30.Data.DungeonId);
					if (num2 >= 0)
					{
						DungeonDetection val3 = _003Cdungeons_003E5__2[num2];
						CS_0024_003C_003E8__locals30.SelectedDetectionId = val3.Id;
						CS_0024_003C_003E8__locals30.DungeonLayout.SelectGridProxy(num2);
					}
					CS_0024_003C_003E8__locals30.IsReady = true;
					CS_0024_003C_003E8__locals30.RefreshButtons();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdungeons_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdungeons_003E5__2 = null;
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

	private RoleTeachingPopupViewData? Data;

	private GenericLayout<RoleTeachingPopupDungeonItem, DungeonDetection>? DungeonLayout;

	private ButtonItem? LeaveButton;

	private ButtonItem? ConfirmButton;

	private int SelectedDetectionId;

	private bool IsRequesting;

	private bool CloseRequested;

	private bool HasConfirmed;

	private bool IsReady;

	private ConfirmBoxDataNew? LeaveConfirmData;

	private int? LeaveConfirmViewId;

	public RoleTeachingPopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ClosePopup));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		DungeonLayout?.PlayGridAnim();
		return UniTask.CompletedTask;
	}

	private RoleTeachingPopupDungeonItem CreateDungeonItem()
	{
		return new RoleTeachingPopupDungeonItem(Data.DungeonId, CanInteract, OnDungeonSelected);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)ClosePopup);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)ClosePopup);
	}

	private bool IsSourceAvailable()
	{
		if (Data != null && GameModeController.Instance.IsInInstance() && CreatureModel.Instance.GetInstanceId() == Data.DungeonId)
		{
			return !ComboTimelineReplayController.IsReplaying;
		}
		return false;
	}

	private bool CanInteract()
	{
		if (IsReady && !CloseRequested && !IsRequesting && LeaveConfirmData == null && IsSourceAvailable() && !ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			return !AdventureGuideController.Instance.IsTeachingDungeonOperationPending;
		}
		return false;
	}

	private void OnDungeonSelected(int index, int detectionId)
	{
		if (CanInteract())
		{
			SelectedDetectionId = detectionId;
			DungeonLayout.SelectGridProxy(index);
			RefreshButtons();
		}
	}

	private void RefreshButtons()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CanInteract();
		LeaveButton?.SetEnableClick(flag);
		ConfirmButton?.SetEnableClick(flag && SelectedDetectionId > 0);
		Nullable val = ((SelectedDetectionId > 0) ? AdventureGuideConfig.Instance.GetDungeonDetectionConfById(SelectedDetectionId) : ((Nullable)null));
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton == null)
		{
			return;
		}
		string textId;
		if (val.HasValue)
		{
			DungeonDetection value = val.Value;
			if (value.SubDungeonId == Data?.DungeonId)
			{
				textId = "RoleTeaching_PopupRestart";
				goto IL_00c2;
			}
		}
		textId = "RoleTeaching_PopupEnter";
		goto IL_00c2;
		IL_00c2:
		confirmButton.SetLocalTextNew(textId);
	}

	private void OnConfirm(int _)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CanInteract() && SelectedDetectionId > 0)
		{
			UniTaskExtensions.Forget(ConfirmSelectionAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CConfirmSelectionAsync_003Ed__24))]
	private UniTask ConfirmSelectionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CConfirmSelectionAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConfirmSelectionAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnLeave(int _)
	{
		if (CanInteract())
		{
			InstanceDungeonController instance = InstanceDungeonController.Instance;
			instance.OpenNormalInstanceDungeonExitConfirmBox(instance.GetExitConfirmBoxConfigId(), () =>
			{
				HasConfirmed = true;
				Data?.ExitData?.ConfirmBack?.Invoke();
				ClosePopup();
			}, null, Data?.ExitData?.IsButton ?? true, BindLeaveConfirm);
		}
	}

	private void BindLeaveConfirm(ConfirmBoxDataNew data)
	{
		LeaveConfirmData = data;
		data.FinishOpenFunction = (bool success, int viewId) =>
		{
			if (LeaveConfirmData != data || CloseRequested || IsDestroyOrDestroying || WaitToDestroy || !IsSourceAvailable())
			{
				data.FunctionMap.Clear();
				if (success)
				{
					UiManager.Instance.CloseViewById(viewId);
				}
			}
			else if (success)
			{
				LeaveConfirmViewId = viewId;
			}
			else
			{
				LeaveConfirmData = null;
				RefreshButtons();
			}
		};
		data.DestroyFunction = () =>
		{
			if (LeaveConfirmData == data)
			{
				LeaveConfirmData = null;
				LeaveConfirmViewId = null;
			}
		};
	}

	private void CloseLeaveConfirm()
	{
		ConfirmBoxDataNew leaveConfirmData = LeaveConfirmData;
		int? leaveConfirmViewId = LeaveConfirmViewId;
		LeaveConfirmData = null;
		LeaveConfirmViewId = null;
		leaveConfirmData?.FunctionMap.Clear();
		if (leaveConfirmViewId.HasValue && UiManager.Instance.GetView(leaveConfirmViewId.Value)?.OpenParam == leaveConfirmData)
		{
			UiManager.Instance.CloseViewById(leaveConfirmViewId.Value);
		}
	}

	private void ClosePopup()
	{
		if (!CloseRequested && !IsDestroyOrDestroying && !WaitToDestroy)
		{
			CloseRequested = true;
			CloseLeaveConfirm();
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		CloseLeaveConfirm();
		if (!HasConfirmed && !IsRequesting && IsSourceAvailable())
		{
			Data?.ExitData?.CancelBack?.Invoke();
		}
		DungeonLayout?.ClearChildren();
		DungeonLayout = null;
		LeaveButton?.Destroy();
		LeaveButton = null;
		ConfirmButton?.Destroy();
		ConfirmButton = null;
		Data = null;
	}
}
