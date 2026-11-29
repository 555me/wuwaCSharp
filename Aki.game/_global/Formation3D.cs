using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class Formation3D(UiViewInfo viewInfo) : FormationFlavorViewBase(viewInfo)
{
	private enum EChildType
	{
		TabComponent,
		ConfirmButton,
		ConfirmText,
		CloseButton,
		QuickSelectButton,
		LoadingItem,
		DescToggleItem,
		TeamRoleSlot1,
		TeamRoleSlot2,
		TeamRoleSlot3,
		PanelPresetForm,
		BtnPresetForm,
		BtnEditFormName,
		PanelRoleItemAll,
		DragRoleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllSlotsAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Formation3D _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Formation3D CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals6.Presenter.CreateAllAsync(new ISlotPresenterCreateConfig
					{
						GetItem = (int k) => CS_0024_003C_003E8__locals6.GetItem(k),
						SlotKeys = new int[3] { 7, 8, 9 },
						DragRoleItemKey = 14,
						OnAddRole = CS_0024_003C_003E8__locals6.OnAddRoleButtonClicked,
						ExchangeCallback = CS_0024_003C_003E8__locals6.ExchangeRoleCallBack,
						Provider = CS_0024_003C_003E8__locals6.Provider
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllSlotsAsync_003Ed__42>(ref val2, ref this);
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
				List<FormationRoleItem>.Enumerator enumerator = CS_0024_003C_003E8__locals6.Presenter.RoleItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetFormation3DViewActive(active: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Formation3D _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Formation3D formation3D = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					formation3D.HoldOpeningTransition();
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = ((UiViewBase)formation3D).OnBeforeShowAsyncImplementImplement();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__27>(ref val2, ref this);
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
				catch
				{
					formation3D.ReleaseOpeningTransition();
					throw;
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Formation3D _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Formation3D formation3D = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					formation3D.HoldOpeningTransition();
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = ((FormationFlavorViewBase)formation3D).OnBeforeStartAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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
				catch
				{
					formation3D.ReleaseOpeningTransition();
					throw;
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
	private struct _003CRefreshAllRoleViewAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<long?> _003C_003Et__builder;

		public int formationId;

		public Formation3D _003C_003E4__this;

		public int[] needRefreshPosition;

		private long _003CloadStartTimeMs_003E5__2;

		private Awaiter<long?[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Formation3D formation3D = _003C_003E4__this;
			long? result;
			try
			{
				Awaiter<long?[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				}
				if (FormationModel.Instance.GetEditingRoleIdList(formationId).Length != 0)
				{
					_003CloadStartTimeMs_003E5__2 = DateTimeOffset.Now.ToUnixTimeMilliseconds();
					List<UniTask<long?>> list = new List<UniTask<long?>>();
					for (int i = 1; i <= 3; i++)
					{
						if (needRefreshPosition == null || Array.IndexOf(needRefreshPosition, i) != -1)
						{
							IRoleSlotDisplayData roleSlotDisplayData = formation3D.Provider.BuildSlotDisplayData(formationId, i);
							if (roleSlotDisplayData.ConfigId <= 0)
							{
								formation3D.Presenter.Reset(i);
							}
							else
							{
								list.Add(formation3D.Presenter.RefreshAndWaitModelLoaded(i, roleSlotDisplayData));
							}
						}
					}
					val = UniTask.WhenAll<long?>((IEnumerable<UniTask<long?>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<long?[]>, _003CRefreshAllRoleViewAsync_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_011f;
				}
				formation3D.Presenter.ResetAll();
				result = 0L;
				goto end_IL_000e;
				IL_011f:
				long?[] result2 = val.GetResult();
				bool flag = false;
				for (int j = 0; j < result2.Length; j++)
				{
					if (!result2[j].HasValue)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					result = null;
				}
				else
				{
					long num2 = 0L;
					for (int k = 0; k < result2.Length; k++)
					{
						long valueOrDefault = result2[k].GetValueOrDefault();
						if (k == 0 || valueOrDefault > num2)
						{
							num2 = valueOrDefault;
						}
					}
					result = ((num2 > 0) ? (num2 - _003CloadStartTimeMs_003E5__2) : 0);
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
			_003C_003Et__builder.SetResult(result);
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

	private bool SkipNextCameraAdapt;

	private Nullable InitialCameraLocation;

	private bool IsWaitingCameraResetForRoleItems;

	private int RoleSelectDeployEffectPosition;

	private readonly Formation3DResourcePreload BackgroundResources = new Formation3DResourcePreload();

	private bool IsBackgroundPreloadActive;

	private bool IsOpeningTransitionHeld;

	private Formation3DNearMipPreload? NearMipPreload;

	private TimerHandle? NearMipPreloadTimer;

	private bool AllowNearMipBackground;

	protected override SlotPresenter3D Presenter { get; } = new SlotPresenter3D();

	protected override EUiViewName RoleSelectViewName { get; } = EUiViewName.TeamSceneRoleSelectView;

	private string OpeningTransitionTag => $"Formation3D.UiReady.{GetViewId()}";

	protected override FormationActionKeys FormationActionKeys { get; } = new FormationActionKeys
	{
		PresetForm = 11,
		EditFormName = 12
	};

	protected override FormationViewKeys Keys { get; } = new FormationViewKeys
	{
		Close = 3,
		Tab = 0,
		Confirm = 1,
		QuickSelect = 4,
		Loading = 5,
		ConfirmText = 2,
		DescToggleItem = 6
	};

	private bool IsNearMipPreloadPending => NearMipPreload?.IsLoading ?? false;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickConfirm));
		num++;
		span2[num] = (3, new Action(OnClickClose));
		num++;
		span2[num] = (4, new Action(OnClickQuickSelect));
		num++;
		span2[num] = (11, new Action(OnClickPresetForm));
		num++;
		span2[num] = (12, new Action(OnClickEditFormName));
		BtnBindInfo = list2;
	}

	protected override IFormationTabComponent CreateFormationTabComponent(UUIItem uiItem, CommonTabComponentData<EditFormationTabItem> data)
	{
		return new Formation3DTabComponent(uiItem, data, IsCurrentTab);
	}

	public override string GetBlackScreenStyleOnOpen()
	{
		FormationModel instance = FormationModel.Instance;
		if (instance == null || !instance.IsViewSwitching())
		{
			return "Default";
		}
		return "Formation3D";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__27))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HoldOpeningTransition()
	{
		if (!IsOpeningTransitionHeld && Formation3DLoadSettings.IsOptimizationEnabled())
		{
			FormationModel instance = FormationModel.Instance;
			if (instance != null && instance.IsViewSwitching())
			{
				IsOpeningTransitionHeld = true;
				BlackScreenController.Instance.AddBlackScreen("None", OpeningTransitionTag, "Black", "Formation3D");
			}
		}
	}

	private void ReleaseOpeningTransition()
	{
		if (IsOpeningTransitionHeld)
		{
			IsOpeningTransitionHeld = false;
			BlackScreenController.Instance.RemoveBlackScreen("None", OpeningTransitionTag, "Formation3D");
		}
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Formation3DLoadSettings.IsOptimizationEnabled())
		{
			UiViewSequence?.StopSequenceByKey(UiViewSequence.StartSequenceName.ToString(), needEvent: true, toLastFrame: true);
		}
		return base.OnPlayingStartSequenceAsync();
	}

	protected override void OnBeforeShow()
	{
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			roleItem.SetFormation3DViewActive(active: true);
		}
		base.OnBeforeShow();
		if (!GameModeModel.Instance.IsMulti)
		{
			((Formation3DTabComponent)TabComponent).SetInitialNavigationFocus();
		}
		UiSceneManager.Instance.SetUiShowRoomFloorReflection(enable: false);
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.RoleWeaponTabView);
	}

	protected override void OnBeforeHide()
	{
		ReleaseOpeningTransition();
		IsBackgroundPreloadActive = false;
		BackgroundResources.Clear();
		AllowNearMipBackground = false;
		FinishCameraResetForRoleItems();
		base.OnBeforeHide();
	}

	protected override void OnAfterShow()
	{
		ReleaseOpeningTransition();
		base.OnAfterShow();
		AllowNearMipBackground = true;
		StartNearMipPreload();
		if (Formation3DLoadSettings.IsBackgroundPreloadEnabled())
		{
			IsBackgroundPreloadActive = true;
			BackgroundResources.Start(EditFormationId);
		}
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (!IsBackgroundPreloadActive)
		{
			return;
		}
		if (!Formation3DLoadSettings.IsBackgroundPreloadEnabled())
		{
			IsBackgroundPreloadActive = false;
			BackgroundResources.Clear();
			return;
		}
		bool flag = WaitingClose || UiSceneManager.Instance.SelectFormationPosition != -1;
		if (!flag)
		{
			foreach (FormationRoleItem roleItem in Presenter.RoleItems)
			{
				if (roleItem.IsModelLoading)
				{
					flag = true;
					break;
				}
			}
		}
		BackgroundResources.Tick(delta, flag || IsNearMipPreloadPending);
	}

	protected override void OnBeforeDestroy()
	{
		StopNearMipPreload();
		ReleaseOpeningTransition();
		IsBackgroundPreloadActive = false;
		BackgroundResources.Clear();
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			roleItem.SetFormation3DViewActive(active: false);
		}
		base.OnBeforeDestroy();
	}

	protected override void OnFormationEditViewOpenChanged(bool isOpen)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(!isOpen && !GameModeModel.Instance.IsMulti);
		}
		for (int i = 1; i <= 3; i++)
		{
			bool flag = FormationModel.Instance.GetEditingRoleId(EditFormationId, i) > 0;
			Presenter.GetByPosition(i)?.SetSlotVisibleWithSequence(!isOpen || !flag);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPlayCameraAnimationFinish, (Delegate)new Action<UiCameraDefine.IFinishData>(OnPlayCameraAnimationFinish));
		if (GameModeModel.Instance.IsMulti)
		{
			EventSystem.Instance.Add<int, ENetPingState>(EEventName.OnRefreshPlayerPing, OnRefreshPlayerPing);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPlayCameraAnimationFinish, (Delegate)new Action<UiCameraDefine.IFinishData>(OnPlayCameraAnimationFinish));
		if (EventSystem.Instance.Has(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing)))
		{
			EventSystem.Instance.Remove<int, ENetPingState>(EEventName.OnRefreshPlayerPing, OnRefreshPlayerPing);
		}
	}

	private void OnPlayCameraAnimationFinish(UiCameraDefine.IFinishData finishData)
	{
		if (IsWaitingCameraResetForRoleItems && finishData.FinishType == ECameraAnimationFinishType.Finished && !(finishData.ToHandleData.GetViewName() != ViewInfo.Name) && UiSceneManager.Instance.SelectFormationPosition == -1)
		{
			FinishCameraResetForRoleItems();
		}
	}

	private void OnRefreshPlayerPing(int playerId, ENetPingState ping)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			if (roleItem.GetOnlineIndex().GetValueOrDefault() > 0 && roleItem.GetPlayer() == playerId)
			{
				roleItem.RefreshPing(ping);
			}
		}
	}

	private void ExchangeRoleCallBack(int dropPosition, int fromPosition, int fromRoleId, int dropRoleId)
	{
		FormationModel instance = FormationModel.Instance;
		instance.SetEditingRoleId(EditFormationId, dropPosition, fromRoleId);
		instance.SetEditingRoleId(EditFormationId, fromPosition, dropRoleId);
		OnRefreshRoleView(new int[2] { dropPosition, fromPosition });
	}

	[AsyncStateMachine(typeof(_003CCreateAllSlotsAsync_003Ed__42))]
	protected override UniTask CreateAllSlotsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllSlotsAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllSlotsAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshAllRoleView(int formationId, int[]? needRefreshPosition = null)
	{
		if (formationId != EditFormationId)
		{
			foreach (FormationRoleItem roleItem in Presenter.RoleItems)
			{
				roleItem.RequestStartSequenceOnRoleChanged();
			}
		}
		base.RefreshAllRoleView(formationId, needRefreshPosition);
	}

	[AsyncStateMachine(typeof(_003CRefreshAllRoleViewAsync_003Ed__44))]
	protected override UniTask<long?> RefreshAllRoleViewAsync(int formationId, int[]? needRefreshPosition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAllRoleViewAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<long?>.Create();
		obj._003C_003E4__this = this;
		obj.formationId = formationId;
		obj.needRefreshPosition = needRefreshPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAllRoleViewAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override TeamRoleSelectViewData GetRoleSelectViewData()
	{
		TeamRoleSelectViewData roleSelectViewData = base.GetRoleSelectViewData();
		Action<int> confirmCallback = roleSelectViewData.ConfirmCallBack;
		roleSelectViewData.ConfirmCallBack = (int roleId) =>
		{
			confirmCallback?.Invoke(roleId);
			RoleSelectDeployEffectPosition = ((FormationModel.Instance.GetEditingRoleId(EditFormationId, EditPosition) == roleId) ? EditPosition : 0);
		};
		Action backCallback = roleSelectViewData.BackCallBack;
		roleSelectViewData.BackCallBack = () =>
		{
			RoleSelectDeployEffectPosition = 0;
			backCallback?.Invoke();
		};
		roleSelectViewData.SetHideFinishCallBack(OnRoleSelectHideFinished);
		roleSelectViewData.OnRoleSelect = OnRoleSelect;
		roleSelectViewData.OnModelLoadingAnchorChanged = OnModelLoadingAnchorChanged;
		roleSelectViewData.OnDetailOpen = OnRoleDetailOpen;
		roleSelectViewData.OnDetailClose = OnRoleDetailClose;
		return roleSelectViewData;
	}

	private void OnRoleSelectHideFinished()
	{
		int roleSelectDeployEffectPosition = RoleSelectDeployEffectPosition;
		RoleSelectDeployEffectPosition = 0;
		if (roleSelectDeployEffectPosition > 0)
		{
			Presenter.GetByPosition(roleSelectDeployEffectPosition)?.RequestDeployEffectOnNextRefresh();
		}
		OnRefreshRoleView();
		SetRoleSelectPreviewMode(isPreview: false);
	}

	private void SetRoleSelectPreviewMode(bool isPreview)
	{
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			roleItem.SetRoleSelectPreviewMode(isPreview);
		}
	}

	private void OnModelLoadingAnchorChanged(UUIItem? anchor)
	{
		Presenter.GetByPosition(EditPosition)?.SetModelLoadingAnchor(anchor);
	}

	private void OnRoleDetailOpen()
	{
		UiSceneManager.Instance.SetRoleFormationActorsVisibleExcept(-1, othersVisible: false);
	}

	private void OnRoleDetailClose()
	{
		UiSceneManager.Instance.SetRoleFormationActorsVisibleExcept(EditPosition, othersVisible: false);
		Presenter.GetByPosition(EditPosition)?.RefreshRoleOrnaments();
	}

	private void OnRoleSelect(int roleId)
	{
		FormationRoleItem byPosition = Presenter.GetByPosition(EditPosition);
		if (byPosition != null)
		{
			RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(roleId);
			if (roleDataBase == null)
			{
				byPosition.ResetRole();
				return;
			}
			int roleSkinId = roleDataBase.GetRoleSkinId();
			int level = roleDataBase.GetLevelData()?.GetLevel() ?? 0;
			string roleName = RoleModel.Instance.GetRoleName(roleId);
			int playerId = CreatureModel.Instance?.GetPlayerId() ?? 0;
			string thirdPartyOnlineId = PlayerInfoModel.Instance?.GetThirdPartyOnlineId() ?? "";
			IRoleSlotDisplayData data = new IRoleSlotDisplayData
			{
				ConfigId = roleId,
				SkinId = roleSkinId,
				Level = level,
				Name = roleName,
				OnlineIndex = 0,
				PlayerId = playerId,
				ThirdPartyOnlineId = thirdPartyOnlineId,
				CanUseSpecialTrialRole = CanUseSpecialTrailRole,
				IsDead = false,
				IsTrialRole = roleDataBase.IsTrialRole(),
				IsSelf = true,
				IsMultiContext = false,
				IsThirdPartyVisible = false
			};
			int editPosition = EditPosition;
			byPosition.Refresh(data);
			AdaptRoleSelectCameraToPreview(editPosition, roleId, roleSkinId);
			RequestNearMipPreload(editPosition);
		}
	}

	private void AdaptRoleSelectCameraToPreview(int position, int roleId, int skinId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (UiSceneManager.Instance.SelectFormationPosition != position)
		{
			return;
		}
		if (SkipNextCameraAdapt)
		{
			SkipNextCameraAdapt = false;
			return;
		}
		Nullable val = BuildRoleFocusTransform(position, roleId, skinId);
		if (val.HasValue)
		{
			UiCameraModel.Instance.RefreshCurrentTransformHandle(val.Value);
		}
	}

	protected override void OnEnterRoleSelectScene(int position)
	{
		RoleSelectDeployEffectPosition = 0;
		SetRoleSelectPreviewMode(isPreview: true);
		UiSceneManager.Instance.SelectFormationPosition = position;
		CacheRoleSelectInitialCameraLocation();
		IRoleSlotDisplayData roleSlotDisplayData = Provider.BuildSlotDisplayData(EditFormationId, position);
		bool flag = roleSlotDisplayData.ConfigId > 0;
		UiSceneManager.Instance.SetRoleFormationActorsVisibleExcept(flag ? position : (-1), othersVisible: false);
		string viewName = FormationDefine.FormationPositionToCameraRecord[position];
		Nullable transform = ((roleSlotDisplayData.ConfigId != 0) ? BuildRoleFocusTransform(position, roleSlotDisplayData.ConfigId, roleSlotDisplayData.SkinId) : ((Nullable)null));
		SkipNextCameraAdapt = transform.HasValue;
		UiCameraModel.Instance.PushTransformCameraHandleByViewName(viewName, transform);
		RequestNearMipPreload(position);
	}

	private Nullable BuildRoleFocusTransform(int position, int roleId, int skinId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		int? num;
		if (!RoleUtils.IsTrialRole(roleId))
		{
			num = null;
		}
		else
		{
			TrialRoleConfig instance = TrialRoleConfig.Instance;
			if (instance == null)
			{
				num = null;
			}
			else
			{
				Nullable trialRoleConfig = instance.GetTrialRoleConfig(roleId);
				if (!trialRoleConfig.HasValue)
				{
					num = null;
				}
				else
				{
					TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
					num = valueOrDefault.ParentId;
				}
			}
		}
		int? num2 = num;
		int roleId2 = ((num2.HasValue && num2.GetValueOrDefault() > 0) ? num2.Value : roleId);
		Nullable val = FormationConfig.Instance?.GetFormationMotionConfigByRoleIdAndPosition(roleId2, position, skinId);
		Nullable val2;
		FormationMotion valueOrDefault2;
		if (!val.HasValue)
		{
			val2 = null;
		}
		else
		{
			valueOrDefault2 = val.GetValueOrDefault();
			val2 = valueOrDefault2.FocusPos;
		}
		Nullable val3 = val2;
		if (!val3.HasValue)
		{
			return null;
		}
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName($"RoleCase{position}").Value, (ECollectActorType)1);
		Nullable val4 = ((actorWithTag != null) ? new Nullable(actorWithTag.D_GetTransform()) : ((Nullable)null));
		if (!val4.HasValue)
		{
			return null;
		}
		FTransformDouble value = val4.Value;
		Vector val5 = val3.Value;
		double num3 = val5.X;
		val5 = val3.Value;
		double num4 = val5.Y;
		val5 = val3.Value;
		FVectorDouble val6 = new FVectorDouble(num3, num4, (double)val5.Z);
		FVectorDouble focusWorldLocation = value.TransformPosition(ref val6);
		Nullable val7;
		if (!val.HasValue)
		{
			val7 = null;
		}
		else
		{
			valueOrDefault2 = val.GetValueOrDefault();
			val7 = valueOrDefault2.Offset;
		}
		Nullable val8 = val7;
		Nullable val9;
		if (!val.HasValue)
		{
			val9 = null;
		}
		else
		{
			valueOrDefault2 = val.GetValueOrDefault();
			val9 = valueOrDefault2.OffsetRotation;
		}
		Nullable val10 = val9;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("Formation3DCameraOffsetLocation");
		IReadOnlyList<int> intArrayConfig2 = ConfigCommonParamById.GetIntArrayConfig("Formation3DCameraOffsetRotation");
		if (!InitialCameraLocation.HasValue)
		{
			return null;
		}
		val6 = InitialCameraLocation.Value;
		FRotator val11 = UKismetMathLibrary.D_FindLookAtRotation(ref val6, ref focusWorldLocation);
		FVectorDouble val12 = BuildRoleFocusCameraLocation(focusWorldLocation, intArrayConfig, val11);
		double x = val12.X;
		float num5;
		if (!val8.HasValue)
		{
			num5 = 0f;
		}
		else
		{
			val5 = val8.GetValueOrDefault();
			num5 = val5.X;
		}
		double num6 = x + (double)num5;
		double y = val12.Y;
		float num7;
		if (!val8.HasValue)
		{
			num7 = 0f;
		}
		else
		{
			val5 = val8.GetValueOrDefault();
			num7 = val5.Y;
		}
		double num8 = y + (double)num7;
		double z = val12.Z;
		float num9;
		if (!val8.HasValue)
		{
			num9 = 0f;
		}
		else
		{
			val5 = val8.GetValueOrDefault();
			num9 = val5.Z;
		}
		FVectorDouble val13 = new FVectorDouble(num6, num8, z + (double)num9);
		float num10 = val11.Pitch + (float)GetListValue(intArrayConfig2, 1);
		float num11;
		if (!val10.HasValue)
		{
			num11 = 0f;
		}
		else
		{
			val5 = val10.GetValueOrDefault();
			num11 = val5.Y;
		}
		float num12 = num10 + num11;
		float num13 = val11.Yaw + (float)GetListValue(intArrayConfig2, 2);
		float num14;
		if (!val10.HasValue)
		{
			num14 = 0f;
		}
		else
		{
			val5 = val10.GetValueOrDefault();
			num14 = val5.Z;
		}
		float num15 = num13 + num14;
		float num16 = val11.Roll + (float)GetListValue(intArrayConfig2, 0);
		float num17;
		if (!val10.HasValue)
		{
			num17 = 0f;
		}
		else
		{
			val5 = val10.GetValueOrDefault();
			num17 = val5.X;
		}
		FRotator val14 = new FRotator(num12, num15, num16 + num17);
		val6 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val15 = FVectorDouble.op_Implicit(ref val6);
		return new FTransformDouble(ref val14, ref val13, ref val15);
	}

	private void CacheRoleSelectInitialCameraLocation()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!InitialCameraLocation.HasValue)
		{
			Nullable val = UiCameraModel.Instance.GetLastHandleData()?.GetTargetLocation();
			if (val.HasValue)
			{
				InitialCameraLocation = new FVectorDouble(val.Value.X, val.Value.Y, val.Value.Z);
			}
		}
	}

	private FVectorDouble BuildRoleFocusCameraLocation(FVectorDouble focusWorldLocation, IReadOnlyList<int>? commonOffset, FRotator baseRotation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = baseRotation.VectorDouble();
		FVector rightVector = UKismetMathLibrary.GetRightVector(baseRotation);
		return new FVectorDouble(focusWorldLocation.X + val.X * (double)GetListValue(commonOffset, 0) + (double)(rightVector.X * (float)GetListValue(commonOffset, 1)), focusWorldLocation.Y + val.Y * (double)GetListValue(commonOffset, 0) + (double)(rightVector.Y * (float)GetListValue(commonOffset, 1)), focusWorldLocation.Z + val.Z * (double)GetListValue(commonOffset, 0) + (double)(rightVector.Z * (float)GetListValue(commonOffset, 1)) + (double)GetListValue(commonOffset, 2));
	}

	private static int GetListValue(IReadOnlyList<int>? values, int index)
	{
		if (values == null || values.Count <= index)
		{
			return 0;
		}
		return values[index];
	}

	protected override void OnExitRoleSelectScene()
	{
		UiSceneManager.Instance.SelectFormationPosition = -1;
		UiSceneManager.Instance.SetRoleFormationActorsVisibleExcept(-1, othersVisible: true);
		IsWaitingCameraResetForRoleItems = true;
		SetRoleItemsVisible(visible: false);
		PlayTabStartSequence();
		UiCameraModel.Instance.PushCameraHandleByViewName(ViewInfo.Name);
		if (!UiCameraModel.Instance.IsPlayingAnimation())
		{
			FinishCameraResetForRoleItems();
		}
	}

	private void FinishCameraResetForRoleItems()
	{
		if (IsWaitingCameraResetForRoleItems)
		{
			IsWaitingCameraResetForRoleItems = false;
			SetRoleItemsVisible(visible: true);
		}
	}

	private void SetRoleItemsVisible(bool visible)
	{
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			roleItem.SetSlotVisibleWithSequence(visible, immediateHide: true);
		}
	}

	private void StartNearMipPreload()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		if (!Formation3DLoadSettings.IsMipRequestEnabled())
		{
			return;
		}
		if (NearMipPreload == null)
		{
			NearMipPreload = new Formation3DNearMipPreload(CreateNearMipPreloadRequest);
		}
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			roleItem.SetNearMipPreloadCallbacks(RequestNearMipPreload, InvalidateNearMipPreload);
		}
		if (NearMipPreloadTimer == null)
		{
			NearMipPreloadTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)TickNearMipPreload, 100f, 1f, (Stat)null, "Formation3DNearMipPreload", true);
		}
	}

	private void RequestNearMipPreload(int position)
	{
		if (Formation3DLoadSettings.IsMipRequestEnabled())
		{
			StartNearMipPreload();
			NearMipPreload?.Request(position);
			TickNearMipPreload(0f);
		}
	}

	private void InvalidateNearMipPreload(int position)
	{
		NearMipPreload?.Reset(position);
	}

	private void TickNearMipPreload(float deltaMs)
	{
		if (IsDestroyOrDestroying || !Formation3DLoadSettings.IsMipRequestEnabled() || UKismetSystemLibrary.GetConsoleVariableIntValue("r.Streaming.KuroMipStreamer") == 0 || UKismetSystemLibrary.GetConsoleVariableIntValue("r.TextureStreaming") == 0)
		{
			StopNearMipPreload();
			return;
		}
		int selectFormationPosition = UiSceneManager.Instance.SelectFormationPosition;
		string text = UiCameraModel.Instance.CurrentHandle?.GetViewName();
		bool flag = text == EUiViewName.Formation3DView.ToString();
		bool flag2 = FormationDefine.FormationPositionToCameraRecord.TryGetValue(selectFormationPosition, out string value) && text == value;
		UiCameraNormalMode uiCameraNormalMode = UiCameraModel.Instance.UiCamera?.GetMode<UiCameraNormalMode>();
		bool flag3 = WaitingClose || (!flag && !flag2) || (uiCameraNormalMode != null && uiCameraNormalMode.IsPlayingSequence) || (uiCameraNormalMode != null && uiCameraNormalMode.IsPlayingBlendInSequence) || (uiCameraNormalMode?.IsCameraOutputTakenOverBySequence() ?? false);
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			flag3 |= roleItem.IsModelLoading;
		}
		NearMipPreload?.Tick(deltaMs, flag3, AllowNearMipBackground && Formation3DLoadSettings.IsBackgroundPreloadEnabled(), selectFormationPosition);
	}

	private TargetMipRequest? CreateNearMipPreloadRequest(int position)
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		FormationRoleItem byPosition = Presenter.GetByPosition(position);
		if (byPosition != null && !byPosition.IsModelLoading)
		{
			int? configId = byPosition.GetConfigId();
			if (configId.HasValue && configId.GetValueOrDefault() > 0)
			{
				UiCameraModel instance = UiCameraModel.Instance;
				UCineCameraComponent val = instance.UiCamera?.CineCameraComponent;
				string text = FormationDefine.FormationPositionToCameraRecord[position];
				if (val == null || !((UnrealObject)val).IsValid())
				{
					return null;
				}
				UiCameraHandleData uiCameraHandleData = instance.CurrentHandle;
				if (uiCameraHandleData?.GetViewName() != text)
				{
					string nearMipHandleName = GetNearMipHandleName(text, byPosition);
					if (string.IsNullOrEmpty(nearMipHandleName))
					{
						return null;
					}
					SUiCameraAnimationSettings? uiCameraAnimationConfig = UiCameraConfig.Instance.GetUiCameraAnimationConfig(nearMipHandleName);
					if (uiCameraAnimationConfig != null && uiCameraAnimationConfig.bTargetActorAsCenter)
					{
						return null;
					}
					IRoleSlotDisplayData roleSlotDisplayData = Provider.BuildSlotDisplayData(EditFormationId, position);
					if (roleSlotDisplayData.ConfigId <= 0 || roleSlotDisplayData.ConfigId != byPosition.GetConfigId())
					{
						return null;
					}
					CacheRoleSelectInitialCameraLocation();
					Nullable val2 = BuildRoleFocusTransform(position, roleSlotDisplayData.ConfigId, roleSlotDisplayData.SkinId);
					if (!val2.HasValue)
					{
						return null;
					}
					uiCameraHandleData = UiCameraUtil.CreateTransformHandleData(nearMipHandleName, val2.Value, text);
					if (uiCameraHandleData == null || !uiCameraHandleData.Refresh(instance))
					{
						return null;
					}
				}
				if (!Formation3DNearMipPreload.IsTargetCameraVerified(uiCameraHandleData))
				{
					return null;
				}
				FVectorDouble targetLocation = uiCameraHandleData.GetTargetLocation();
				FVectorDouble targetArmOffsetLocation = uiCameraHandleData.GetTargetArmOffsetLocation();
				float targetFieldOfView = uiCameraHandleData.GetTargetFieldOfView();
				float targetArmLength = uiCameraHandleData.GetTargetArmLength();
				if (!float.IsFinite(targetFieldOfView) || targetFieldOfView <= 1f || targetFieldOfView >= 179f || !float.IsFinite(targetArmLength) || targetArmLength < 0f)
				{
					return null;
				}
				TargetMipRequestView view = new TargetMipRequestView
				{
					Camera = (UCameraComponent)(object)val,
					Root = new FVector((float)targetLocation.X, (float)targetLocation.Y, (float)targetLocation.Z),
					Rotation = uiCameraHandleData.GetTargetRotation(),
					ArmOffset = new FVector((float)targetArmOffsetLocation.X, (float)targetArmOffsetLocation.Y, (float)targetArmOffsetLocation.Z),
					ArmRotation = uiCameraHandleData.GetTargetArmOffsetRotation(),
					ArmLength = targetArmLength,
					FieldOfView = targetFieldOfView,
					DisplayStateVerified = true
				};
				return byPosition.CreateNearMipPreloadRequest(view);
			}
		}
		return null;
	}

	private static string? GetNearMipHandleName(string viewName, FormationRoleItem item)
	{
		UiCameraConfig instance = UiCameraConfig.Instance;
		string defaultHandleName = instance.GetDefaultHandleName(viewName);
		if (string.IsNullOrEmpty(defaultHandleName) || defaultHandleName == "None")
		{
			return null;
		}
		switch (instance.GetBodyTargetType(viewName))
		{
		case EUiCameraAnimationTargetType.None:
			return defaultHandleName;
		default:
			return null;
		case EUiCameraAnimationTargetType.UiSceneFormationRole:
		{
			string nearMipBodyKey = item.GetNearMipBodyKey();
			string text = (string.IsNullOrEmpty(nearMipBodyKey) ? null : instance.GetBodyHandleName(viewName, nearMipBodyKey));
			if (!string.IsNullOrEmpty(text) && !(text == "None"))
			{
				return text;
			}
			return defaultHandleName;
		}
		}
	}

	private void StopNearMipPreload()
	{
		TimerHandle? nearMipPreloadTimer = NearMipPreloadTimer;
		if (nearMipPreloadTimer != null)
		{
			nearMipPreloadTimer.Remove();
		}
		NearMipPreloadTimer = null;
		NearMipPreload?.Clear();
		NearMipPreload = null;
		AllowNearMipBackground = false;
		foreach (FormationRoleItem roleItem in Presenter.RoleItems)
		{
			roleItem.SetNearMipPreloadCallbacks(null, null);
		}
	}

	protected override void OnHandleReleaseScene()
	{
		StopNearMipPreload();
		InitialCameraLocation = null;
		base.OnHandleReleaseScene();
	}
}
