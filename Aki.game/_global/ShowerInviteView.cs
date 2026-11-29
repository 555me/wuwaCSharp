using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShowerInviteView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int RoleInfoScrollView = 0;

		public const int RoleInfoItem = 1;

		public const int ConfirmButton = 2;

		public const int ConfirmText = 3;

		public const int CaptionItem = 4;

		public const int MaxCountText = 5;

		public const int LeftButton = 6;

		public const int RightButton = 7;

		public const int PosNameText = 8;

		public const int FirstRole = 9;

		public const int SecondRole = 10;

		public const int ThirdRole = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShowerInviteView _003C_003E4__this;

		private UUIItem _003CsecondRole_003E5__2;

		private UUIItem _003CthirdRole_003E5__3;

		private ShowerRoleItem _003CfirstRoleItem_003E5__4;

		private ShowerRoleItem _003CsecondRoleItem_003E5__5;

		private ShowerRoleItem _003CthirdRoleItem_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShowerInviteView showerInviteView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				UUIItem item2;
				switch (num)
				{
				default:
				{
					UUIItem item = showerInviteView.GetItem(4);
					showerInviteView.CaptionItem = new PopupCaptionItem();
					val2 = showerInviteView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0186;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0205;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0186:
					val.GetResult();
					_003CsecondRoleItem_003E5__5 = new ShowerRoleItem();
					val2 = _003CsecondRoleItem_003E5__5.CreateThenShowByActorAsync(((UActorComponent)_003CsecondRole_003E5__2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0205;
					IL_00a0:
					val.GetResult();
					showerInviteView.CaptionItem.SetCloseCallBack(showerInviteView.OnClickBack);
					loopScrollViewComponent = showerInviteView.GetLoopScrollViewComponent(0);
					owner = ((UActorComponent)showerInviteView.GetItem(1)).GetOwner();
					showerInviteView.RoleInfoScrollView = new LoopScrollView<ShowerInviteItem, IShowerInviteItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), showerInviteView.CreateRoleInfoItem);
					item2 = showerInviteView.GetItem(9);
					_003CsecondRole_003E5__2 = showerInviteView.GetItem(10);
					_003CthirdRole_003E5__3 = showerInviteView.GetItem(11);
					_003CfirstRoleItem_003E5__4 = new ShowerRoleItem();
					val2 = _003CfirstRoleItem_003E5__4.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0186;
					IL_0205:
					val.GetResult();
					_003CthirdRoleItem_003E5__6 = new ShowerRoleItem();
					val2 = _003CthirdRoleItem_003E5__6.CreateThenShowByActorAsync(((UActorComponent)_003CthirdRole_003E5__3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				showerInviteView.RoleItems.Clear();
				showerInviteView.RoleItems.Add(_003CfirstRoleItem_003E5__4);
				showerInviteView.RoleItems.Add(_003CsecondRoleItem_003E5__5);
				showerInviteView.RoleItems.Add(_003CthirdRoleItem_003E5__6);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsecondRole_003E5__2 = null;
				_003CthirdRole_003E5__3 = null;
				_003CfirstRoleItem_003E5__4 = null;
				_003CsecondRoleItem_003E5__5 = null;
				_003CthirdRoleItem_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsecondRole_003E5__2 = null;
			_003CthirdRole_003E5__3 = null;
			_003CfirstRoleItem_003E5__4 = null;
			_003CsecondRoleItem_003E5__5 = null;
			_003CthirdRoleItem_003E5__6 = null;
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

	private LoopScrollView<ShowerInviteItem, IShowerInviteItemData>? RoleInfoScrollView;

	private PopupCaptionItem? CaptionItem;

	private readonly List<IShowerInviteItemData> RoleDataList = new List<IShowerInviteItemData>();

	private readonly List<ShowerRoleItem> RoleItems = new List<ShowerRoleItem>();

	private int RoleShowCount;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(4, typeof(UUIItem)),
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnConfirmButtonClick)),
			(6, new Action(OnLeftButtonClick)),
			(7, new Action(OnRightButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		List<int> showerSeatConfigIds = OpenParam as List<int>;
		ShowerModel.Instance.SetShowerSeatConfigIds(showerSeatConfigIds);
	}

	protected override void OnBeforeShow()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<int> currentFormationList = FormationModel.Instance.CurrentFormationData?.RoleIdList;
		List<int> originalIdList = new List<int>();
		foreach (int item3 in currentFormationList)
		{
			if (item3 > 100000)
			{
				List<int> list = originalIdList;
				Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(item3);
				int item;
				if (!trialRoleConfig.HasValue)
				{
					item = 0;
				}
				else
				{
					TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
					item = valueOrDefault.ParentId;
				}
				list.Add(item);
			}
		}
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (!RoleModel.Instance.IsMainRole(roleInstance.GetRoleId()))
			{
				ShowerInviteItemData item2 = new ShowerInviteItemData
				{
					RoleInstance = roleInstance,
					IsInFormation = (currentFormationList.Contains(roleInstance.GetRoleId()) || originalIdList.Contains(roleInstance.GetRoleId()))
				};
				RoleDataList.Add(item2);
			}
		}
		RoleDataList.Sort((IShowerInviteItemData a, IShowerInviteItemData b) =>
		{
			RoleInstance roleInstance2 = a.RoleInstance;
			RoleInstance roleInstance3 = b.RoleInstance;
			bool flag = currentFormationList.Contains(roleInstance2.GetRoleId()) || originalIdList.Contains(roleInstance2.GetRoleId());
			bool flag2 = currentFormationList.Contains(roleInstance3.GetRoleId()) || originalIdList.Contains(roleInstance3.GetRoleId());
			if (!flag && !flag2)
			{
				int favorLevel = roleInstance2.GetFavorData().GetFavorLevel();
				int favorLevel2 = roleInstance3.GetFavorData().GetFavorLevel();
				if (favorLevel != favorLevel2)
				{
					return favorLevel2 - favorLevel;
				}
				return roleInstance3.GetRoleCreateTime() - roleInstance2.GetRoleCreateTime();
			}
			if (flag & flag2)
			{
				return 0;
			}
			return flag ? 1 : (-1);
		});
		foreach (ShowerRoleItem roleItem in RoleItems)
		{
			roleItem.SetUiActive(visibility: false);
		}
		ShowerModel.Instance.ResetCurInviteRoles();
		OnPosSwitchCallback(ShowerModel.Instance.CurSelectPosIndex);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnUiBlendInTimeCameraFinished, (Delegate)new Action<UiCameraHandleData>(OnCameraFinish));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnUiBlendInTimeCameraFinished, (Delegate)new Action<UiCameraHandleData>(OnCameraFinish));
	}

	private void OnCameraFinish(UiCameraHandleData handleData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		if (handleData.GetViewName() == EUiViewName.ShowerInviteView)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)79, "OnCameraFinish:ShowerInviteView OnCameraFinish", default(ReadOnlySpan<(string, object)>));
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				InitRoleItems();
			}), (Stat)null, (string)null);
		}
	}

	private ShowerInviteItem CreateRoleInfoItem()
	{
		ShowerInviteItem showerInviteItem = new ShowerInviteItem();
		showerInviteItem.BindRoleSelectCallback(OnRoleSelectCallback);
		return showerInviteItem;
	}

	private void InitRoleItems()
	{
		int num = Math.Min(ShowerModel.Instance.PosCount, RoleItems.Count);
		RoleShowCount = 0;
		for (int i = 0; i < num; i++)
		{
			ShowerRoleItem showerRoleItem = RoleItems[i];
			WorldEntity showerSeatEntityByPos = ShowerModel.Instance.GetShowerSeatEntityByPos(i);
			bool flag = showerRoleItem.SetPos(i, showerSeatEntityByPos);
			showerRoleItem.SetUiActive(flag);
			if (flag)
			{
				RoleShowCount++;
			}
		}
		for (int j = 0; j < RoleShowCount; j++)
		{
			RoleItems[j].BindPosChangeCallback(OnPosSwitchCallback);
		}
		RefreshRoleItems();
	}

	private void RefreshRoleItems()
	{
		for (int i = 0; i < RoleShowCount; i++)
		{
			RoleItems[i].RefreshRoleInfo(roleInstance: ShowerModel.Instance.GetRoleInstanceByPos(i), curSelectPosIndex: ShowerModel.Instance.CurSelectPosIndex);
		}
	}

	private void OnRoleSelectCallback(RoleInstance roleInstance)
	{
		ShowerModel.Instance.InviteRole(roleInstance);
		RefreshView();
	}

	private void OnPosSwitchCallback(int posIndex)
	{
		ShowerModel.Instance.ChangePos(posIndex);
		RefreshView();
		SetSelectedRoleItem();
	}

	private void RefreshView()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "ShowerInvitePos", new _003C_003Ez__ReadOnlySingleElementList<object>(ShowerModel.Instance.CurSelectPosIndex + 1));
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "ShowerInviteNumber", new _003C_003Ez__ReadOnlySingleElementList<object>(ShowerModel.Instance.GetInviteNumString()));
		RoleInfoScrollView?.RefreshByData(RoleDataList);
		RefreshRoleItems();
	}

	private void SetSelectedRoleItem()
	{
		RoleInstance roleInstanceByPos = ShowerModel.Instance.GetRoleInstanceByPos(ShowerModel.Instance.CurSelectPosIndex);
		if (roleInstanceByPos != null)
		{
			int i = 0;
			RoleInfoScrollView.DeselectCurrentGridProxy();
			for (; i < RoleDataList.Count && roleInstanceByPos.GetRoleId() != RoleDataList[i].RoleInstance.GetRoleId(); i++)
			{
			}
			RoleInfoScrollView.ScrollToGridIndex(i);
			RoleInfoScrollView.SelectGridProxy(i);
		}
	}

	private void OnConfirmButtonClick()
	{
		ShowerModel.Instance.SendAndSave();
		UiManager.Instance.CloseAndOpenView(EUiViewName.ShowerInviteView, EUiViewName.ShowerMainView);
	}

	private void OnLeftButtonClick()
	{
		ShowerModel.Instance.LeftPos();
		RefreshView();
		SetSelectedRoleItem();
	}

	private void OnRightButtonClick()
	{
		ShowerModel.Instance.RightPos();
		RefreshView();
		SetSelectedRoleItem();
	}

	private void OnClickBack()
	{
		if (ShowerModel.Instance.IsInShower)
		{
			UiManager.Instance.CloseAndOpenView(EUiViewName.ShowerInviteView, EUiViewName.ShowerMainView);
		}
		else
		{
			ShowerModel.Instance.ClearCurInviteRoles();
			CloseMe();
		}
		AudioSystem.Instance.PostEvent("play_ui_com_cam_whoosh");
	}
}
