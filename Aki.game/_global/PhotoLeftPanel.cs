using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoLeftPanel : UiPanelBase
{
	private enum EComponents
	{
		ItemMenu,
		BtnBack,
		ScrollMenu,
		ItemTypeTemplate,
		ItemTempContent,
		ItemMoveCtrl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTabContentAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoTab tabConfig;

		public PhotoLeftPanel _003C_003E4__this;

		private EPhotoTabType _003CtabType_003E5__2;

		private PhotoDetailPanelBase _003Cpanel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoLeftPanel photoLeftPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				}
				_003CtabType_003E5__2 = (EPhotoTabType)tabConfig.Type;
				Func<PhotoDetailPanelBase> value2;
				if (photoLeftPanel.DetailPanelCache.TryGetValue(_003CtabType_003E5__2, out PhotoDetailPanelBase value))
				{
					photoLeftPanel.ShowDetailPanel(value);
				}
				else if (PhotographDefine.PhotoTabDetailPanelMap.TryGetValue(_003CtabType_003E5__2, out value2) && photoLeftPanel.LoadingTabSet.Add(_003CtabType_003E5__2))
				{
					string detalPanelResId = tabConfig.DetalPanelResId;
					_003Cpanel_003E5__3 = value2();
					_003Cpanel_003E5__3.SetViewModel(photoLeftPanel.ViewModel);
					_003Cpanel_003E5__3.SetTabId(tabConfig.Id);
					UniTask val2 = _003Cpanel_003E5__3.CreateThenShowByResourceIdAsync(detalPanelResId, photoLeftPanel.GetItem(4));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTabContentAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0121;
				}
				goto end_IL_000e;
				IL_0121:
				val.GetResult();
				photoLeftPanel.LoadingTabSet.Remove(_003CtabType_003E5__2);
				photoLeftPanel.DetailPanelCache[_003CtabType_003E5__2] = _003Cpanel_003E5__3;
				if (photoLeftPanel.ViewModel.CurrentTabId != tabConfig.Id)
				{
					photoLeftPanel.HasPendingJump = false;
					_003Cpanel_003E5__3.HideDetail();
				}
				else
				{
					photoLeftPanel.ShowDetailPanel(_003Cpanel_003E5__3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoLeftPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoLeftPanel photoLeftPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					photoLeftPanel.TabScroll = new GenericScrollViewNew<PhotoTabItem, PhotoTab>(photoLeftPanel.GetScrollViewWithScrollbar(2), photoLeftPanel.CreatePhotoTabItem);
					list.Add(photoLeftPanel.RefreshTabScroll());
					photoLeftPanel.MoveCtrlPanel = new PhotoMoveCtrlPanel();
					photoLeftPanel.MoveCtrlPanel.SetViewModel(photoLeftPanel.ViewModel);
					list.Add(photoLeftPanel.MoveCtrlPanel.CreateThenShowByActorAsync(((UActorComponent)photoLeftPanel.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CRefreshTabScroll_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoLeftPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoLeftPanel photoLeftPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PhotoTab> list = new List<PhotoTab>();
					IReadOnlyList<PhotoTab> allPhotoTabConfig = PhotographConfig.Instance.GetAllPhotoTabConfig();
					if (allPhotoTabConfig != null)
					{
						list.AddRange(allPhotoTabConfig);
						list.Sort((PhotoTab a, PhotoTab b) => a.SortId - b.SortId);
					}
					UniTask val = photoLeftPanel.TabScroll.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabScroll_003Ed__18>(ref val2, ref this);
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

	private PhotoMainViewModel ViewModel;

	private GenericScrollViewNew<PhotoTabItem, PhotoTab>? TabScroll;

	private PhotoMoveCtrlPanel? MoveCtrlPanel;

	private readonly Dictionary<EPhotoTabType, PhotoDetailPanelBase> DetailPanelCache = new Dictionary<EPhotoTabType, PhotoDetailPanelBase>();

	private readonly HashSet<EPhotoTabType> LoadingTabSet = new HashSet<EPhotoTabType>();

	private PhotoDetailPanelBase? CurrentDetailPanel;

	private bool IsStickerEditing;

	private bool HasPendingJump;

	private int PendingJumpRetryFrame;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnBackClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnModeChanged = (Action<PhotoCameraType>)Delegate.Combine(viewModel.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotoMainViewModel viewModel2 = ViewModel;
		viewModel2.OnFilterDetailModeChanged = (Action<bool>)Delegate.Combine(viewModel2.OnFilterDetailModeChanged, new Action<bool>(OnFilterDetailModeChanged));
		MoveCtrlPanel?.RefreshByMode(ViewModel.CurrentMode);
		SetMoveCtrlActive(active: true);
	}

	public void TickCurrentDetail(float delta)
	{
		CurrentDetailPanel?.OnTick(delta);
		TickPendingJump();
	}

	private void TickPendingJump()
	{
		if (PendingJumpRetryFrame > 0)
		{
			PendingJumpRetryFrame--;
			if (UiNavigationNewController.Instance.JumpNavigationGroupByTag(string.Empty))
			{
				PendingJumpRetryFrame = 0;
			}
		}
	}

	public void TickMoveCtrl(float delta)
	{
		MoveCtrlPanel?.TickJoystick(delta);
	}

	public void SetStickerEditing(bool editing)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		SetMoveCtrlActive(!editing);
		if (editing)
		{
			IsStickerEditing = true;
			return;
		}
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			IsStickerEditing = false;
		}), (Stat)null, (string)null);
	}

	private void SetMoveCtrlActive(bool active)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(active && Info.Instance.IsInTouch());
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTabScroll_003Ed__18))]
	private UniTask RefreshTabScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabScroll_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabScroll_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTabContentAsync_003Ed__19))]
	private UniTask LoadTabContentAsync(PhotoTab tabConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTabContentAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tabConfig = tabConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTabContentAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowDetailPanel(PhotoDetailPanelBase panel)
	{
		if (CurrentDetailPanel != null && CurrentDetailPanel != panel)
		{
			CurrentDetailPanel.HideDetail();
		}
		CurrentDetailPanel = panel;
		panel.ShowDetail();
		JumpNavigationOnDetailPanelShown();
	}

	private void JumpNavigationOnDetailPanelShown()
	{
		if (HasPendingJump)
		{
			HasPendingJump = false;
			if (!UiNavigationNewController.Instance.JumpNavigationGroupByTag(string.Empty))
			{
				PendingJumpRetryFrame = 30;
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnModeChanged = (Action<PhotoCameraType>)Delegate.Remove(viewModel.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotoMainViewModel viewModel2 = ViewModel;
		viewModel2.OnFilterDetailModeChanged = (Action<bool>)Delegate.Remove(viewModel2.OnFilterDetailModeChanged, new Action<bool>(OnFilterDetailModeChanged));
	}

	private void ClearTabContent()
	{
		HasPendingJump = false;
		PendingJumpRetryFrame = 0;
		CurrentDetailPanel?.HideDetail();
		CurrentDetailPanel = null;
	}

	private void OnTabClick(PhotoTab data)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentDetailPanel == null)
		{
			ViewModel.OnDetailPanelOpened?.Invoke();
		}
		TabScroll?.GetGenericLayout()?.SelectGridProxyByKey(data.Id);
		ViewModel.SetTabId(data.Id);
		UniTaskExtensions.Forget(LoadTabContentAsync(data));
	}

	private PhotoTabItem CreatePhotoTabItem()
	{
		return new PhotoTabItem
		{
			OnTabClick = OnTabClick
		};
	}

	private void OnModeChanged(PhotoCameraType mode)
	{
		MoveCtrlPanel?.RefreshByMode(mode);
		CurrentDetailPanel?.RefreshLockState();
	}

	private void OnFilterDetailModeChanged(bool isDetail)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!isDetail);
		}
	}

	public void OpenLastDetailPanel()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentDetailPanel != null)
		{
			HasPendingJump = true;
			JumpNavigationOnDetailPanelShown();
			return;
		}
		Nullable val = ((ViewModel.LastTabId > 0) ? PhotographConfig.Instance.GetPhotoTabConfigById(ViewModel.LastTabId) : GetFirstTabConfig());
		if (val.HasValue)
		{
			HasPendingJump = true;
			OnTabClick(val.Value);
		}
	}

	private Nullable GetFirstTabConfig()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoTab> allPhotoTabConfig = PhotographConfig.Instance.GetAllPhotoTabConfig();
		if (allPhotoTabConfig == null || allPhotoTabConfig.Count == 0)
		{
			return null;
		}
		List<PhotoTab> list = new List<PhotoTab>(allPhotoTabConfig);
		list.Sort((PhotoTab a, PhotoTab b) => a.SortId - b.SortId);
		return list[0];
	}

	private void OnBackClick()
	{
		if (CurrentDetailPanel != null && (!IsStickerEditing || !Info.Instance.IsInGamepad()))
		{
			ViewModel.SetLastTabId(ViewModel.CurrentTabId);
			ViewModel.SetTabId(0);
			TabScroll?.GetGenericLayout()?.DeselectCurrentGridProxy();
			ClearTabContent();
			ViewModel.OnDetailPanelClosed?.Invoke();
		}
	}

	public void SetViewModel(PhotoMainViewModel viewModel)
	{
		ViewModel = viewModel;
	}
}
