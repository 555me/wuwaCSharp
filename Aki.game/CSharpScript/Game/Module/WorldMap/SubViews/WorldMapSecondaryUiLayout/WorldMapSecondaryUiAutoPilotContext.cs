using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.Track;
using CSharpScript.Game.Module.WorldMap.SubViews.AutoPilot;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;

public class WorldMapSecondaryUiAutoPilotContext
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleTrackAndUiPerform_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiAutoPilotContext _003C_003E4__this;

		public MarkItem markItem;

		public bool isAutoPilotTrack;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiAutoPilotContext worldMapSecondaryUiAutoPilotContext = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					WorldMapSecondaryUiAutoPilotContext worldMapSecondaryUiAutoPilotContext2 = _003C_003E4__this;
					MarkItem markItem = this.markItem;
					if (!isAutoPilotTrack)
					{
						AutoPilotModel.Instance.SetTrackingMarkItem(null);
						goto IL_00d0;
					}
					CustomPromise promise = new CustomPromise();
					TrackHelper.SetMarkItemTrack(markItem, () =>
					{
						worldMapSecondaryUiAutoPilotContext2.RefreshPanelCallback?.Invoke(markItem);
						AutoPilotModel.Instance.SetTrackingMarkItem(markItem);
						promise.SetResult();
					});
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleTrackAndUiPerform_003Ed__29>(ref val, ref this);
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
				goto IL_00d0;
				IL_00d0:
				worldMapSecondaryUiAutoPilotContext.SetDownStateBtnRootActive(!isAutoPilotTrack);
				worldMapSecondaryUiAutoPilotContext.RefreshAutoPilotTrackBtnGroup(isAutoPilotTrack);
				worldMapSecondaryUiAutoPilotContext.AutoPilotNavBtnView?.RefreshUi(isAutoPilotTrack);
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
	private struct _003CInitAutoPilotUi_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiAutoPilotContext _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiAutoPilotContext worldMapSecondaryUiAutoPilotContext = _003C_003E4__this;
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
						goto IL_014a;
					}
					worldMapSecondaryUiAutoPilotContext.AutoPilotNavBtnView = new AutoPilotNavBtnView(worldMapSecondaryUiAutoPilotContext);
					worldMapSecondaryUiAutoPilotContext.AutoPilotNavBtnView.OnBtnClickCallback = worldMapSecondaryUiAutoPilotContext.OnAutoPilotNavBtnClick;
					val2 = worldMapSecondaryUiAutoPilotContext.AutoPilotNavBtnView.CreateThenShowByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn.ToEnumString(), worldMapSecondaryUiAutoPilotContext.UiParent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAutoPilotUi_003Ed__24>(ref val, ref this);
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
				worldMapSecondaryUiAutoPilotContext.AutoPilotTrackBtnGroup = new AutoPilotTrackBtnGroup();
				worldMapSecondaryUiAutoPilotContext.AutoPilotTrackBtnGroup.BtnGoQuickCallback = worldMapSecondaryUiAutoPilotContext.OnQuickGoBtnClick;
				worldMapSecondaryUiAutoPilotContext.AutoPilotTrackBtnGroup.BtnCancelCallback = worldMapSecondaryUiAutoPilotContext.OnCancelAutoPilotTrackBtnClick;
				val2 = worldMapSecondaryUiAutoPilotContext.AutoPilotTrackBtnGroup.CreateThenShowByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotGoBtnGroup.ToEnumString(), worldMapSecondaryUiAutoPilotContext.UiParent);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAutoPilotUi_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_014a;
				IL_014a:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandleTrackAutoPilot_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiAutoPilotContext _003C_003E4__this;

		public bool isAutoPilotTrack;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiAutoPilotContext worldMapSecondaryUiAutoPilotContext = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0127;
				}
				Awaiter val3;
				if (num != 1)
				{
					MarkItem markItem = worldMapSecondaryUiAutoPilotContext.LayoutContext.MarkItem;
					if (markItem.MarkType == EMarkType.Custom)
					{
						CustomMarkItem customMarkItem = markItem as CustomMarkItem;
						if (!customMarkItem.IsCreated & isAutoPilotTrack)
						{
							worldMapSecondaryUiAutoPilotContext.LayoutContext.TakeAction = true;
							EventSystem.Instance.Once<DynamicMarkCreateInfo>(EEventName.CreateMapMark, worldMapSecondaryUiAutoPilotContext.OnCreateMarkItem);
							CustomPromise<bool> promise = new CustomPromise<bool>();
							MapController.Instance.RequestCreateCustomMark(customMarkItem.TrackPosition, customMarkItem.ConfigId, (bool success) =>
							{
								promise.SetResult(success);
							});
							EventSystem.Instance.Emit(EEventName.RemoveMapMark, EMarkType.Custom, customMarkItem.MarkId);
							val = promise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleTrackAutoPilot_003Ed__28>(ref val, ref this);
								return;
							}
							goto IL_0127;
						}
					}
					UniTask val2 = worldMapSecondaryUiAutoPilotContext.HandleTrackAndUiPerform(markItem, isAutoPilotTrack);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandleTrackAutoPilot_003Ed__28>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto end_IL_000e;
				IL_0127:
				bool result = val.GetResult();
				worldMapSecondaryUiAutoPilotContext.LayoutContext.TakeAction = false;
				if (!result)
				{
					EventSystem.Instance.Remove(EEventName.CreateMapMark, (Delegate)new Action<DynamicMarkCreateInfo>(worldMapSecondaryUiAutoPilotContext.OnCreateMarkItem));
					worldMapSecondaryUiAutoPilotContext.CloseSecondaryUiFunction?.Invoke();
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

	private UUIItem? UiParent;

	private UUIItem? DownStateBtnRoot;

	private AutoPilotNavBtnView? AutoPilotNavBtnView;

	private AutoPilotTrackBtnGroup? AutoPilotTrackBtnGroup;

	private Action? CloseSecondaryUiFunction;

	private BaseMap? Map;

	public WorldMapSecondaryUiContext LayoutContext { get; private set; }

	public Action<MarkItem?>? RefreshPanelCallback { get; set; }

	public WorldMapSecondaryUiAutoPilotContext(WorldMapSecondaryUiContext layoutContext)
	{
		LayoutContext = layoutContext;
	}

	public void SetUiParent(UUIItem uiParent)
	{
		UiParent = uiParent;
	}

	public void SetDownStateBtnRoot(UUIItem downStateBtnRoot)
	{
		DownStateBtnRoot = downStateBtnRoot;
	}

	public void SetDownStateBtnRootActive(bool isActive)
	{
		UUIItem? downStateBtnRoot = DownStateBtnRoot;
		if (downStateBtnRoot != null)
		{
			downStateBtnRoot.SetUIActive(isActive);
		}
	}

	public void SetAutoPilotNavBtnActive(bool isActive)
	{
		AutoPilotNavBtnView? autoPilotNavBtnView = AutoPilotNavBtnView;
		if (autoPilotNavBtnView != null)
		{
			UUIItem? originalItem = autoPilotNavBtnView.GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIActive(isActive);
			}
		}
	}

	public void UpdateAutoPilotNavBtn(bool isAutoPilotTracked, bool isInteractive)
	{
		AutoPilotNavBtnView?.RefreshUi(isAutoPilotTracked, isInteractive);
	}

	public void RefreshAutoPilotTrackBtnGroup(bool isAutoPilotTrack)
	{
		AutoPilotTrackBtnGroup? autoPilotTrackBtnGroup = AutoPilotTrackBtnGroup;
		if (autoPilotTrackBtnGroup != null)
		{
			UUIItem? originalItem = autoPilotTrackBtnGroup.GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIActive(isAutoPilotTrack);
			}
		}
		if (isAutoPilotTrack)
		{
			AutoPilotFindPathResult findPathResult = AutoPilotModel.Instance.GetFindPathResult();
			SetBtnGoQuickEnable(TeleportModel.Instance.AllowTeleportByUi && (findPathResult == null || !findPathResult.GetIsShowPlayerToTargetLine()));
		}
	}

	public void SetBtnGoQuickEnable(bool isEnable)
	{
		AutoPilotTrackBtnGroup?.SetBtnGoQuickEnable(isEnable);
	}

	public void SetCloseSecondaryUiFunction(Action func)
	{
		CloseSecondaryUiFunction = func;
	}

	public void SetMap(BaseMap? map)
	{
		Map = map;
	}

	[AsyncStateMachine(typeof(_003CInitAutoPilotUi_003Ed__24))]
	public UniTask InitAutoPilotUi()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAutoPilotUi_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAutoPilotUi_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAutoPilotNavBtnClick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OnHandleTrackAutoPilot(isAutoPilotTrack: true));
	}

	private void OnCancelAutoPilotTrackBtnClick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OnHandleTrackAutoPilot(isAutoPilotTrack: false));
	}

	private void OnQuickGoBtnClick()
	{
		if (AutoPilotModel.Instance.HideQuickTransferConfirmBox)
		{
			HandleQuickGotoAutoPilot();
		}
		else
		{
			ShowAutoPilotQuickGoToTeleportConfirmBox(HandleQuickGotoAutoPilot);
		}
	}

	[AsyncStateMachine(typeof(_003COnHandleTrackAutoPilot_003Ed__28))]
	protected UniTask OnHandleTrackAutoPilot(bool isAutoPilotTrack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleTrackAutoPilot_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isAutoPilotTrack = isAutoPilotTrack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleTrackAutoPilot_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleTrackAndUiPerform_003Ed__29))]
	private UniTask HandleTrackAndUiPerform(MarkItem markItem, bool isAutoPilotTrack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleTrackAndUiPerform_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.markItem = markItem;
		obj.isAutoPilotTrack = isAutoPilotTrack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleTrackAndUiPerform_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCreateMarkItem(DynamicMarkCreateInfo info)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (info.MarkType == EMarkType.Custom)
		{
			MarkItem markItem = Map?.GetMarkItem(EMarkType.Custom, info.MarkId.Value);
			if (markItem == null)
			{
				Log.Instance.Error((ELogModule)305, (ELogAuthor)88, "获取不到创建的自定义标记", new ReadOnlySpan<(string, object)>(("MarkId", (object)info.MarkId)));
				return;
			}
			CustomMarkItem customMarkItem = markItem as CustomMarkItem;
			customMarkItem.IsCreated = true;
			UniTaskExtensions.Forget(HandleTrackAndUiPerform(customMarkItem, isAutoPilotTrack: true));
		}
	}

	protected void HandleQuickGotoAutoPilot()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotFindPathResult findPathResult = AutoPilotModel.Instance.GetFindPathResult();
		if (findPathResult == null)
		{
			Log.Instance.Error((ELogModule)305, (ELogAuthor)88, "快速前往寻路起点失败，寻路结果为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null && ((Entity)worldEntity).GetComponent<CharacterDriveVehicleComponent>()?.IsDriver == true)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(TeleportController.Instance.TeleportPlayerInVehicle(new ITeleportContextParam
			{
				ClientReason = "QuickGotoAutoPilot",
				TargetPosition = findPathResult.StartPoint.ToUeVector(false),
				TargetRotation = (IRotator?)(object)findPathResult.GetStartRotator(),
				TeleportMode = ETeleportMode.Loading
			}), (Action<bool>)((bool _) =>
			{
				CloseSecondaryUiFunction?.Invoke();
			})));
		}
		else
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
			{
				ClientReason = "QuickGotoAutoPilot",
				TargetPosition = findPathResult.StartPoint.ToUeVector(false),
				TargetRotation = (IRotator?)(object)findPathResult.GetStartRotator(),
				TeleportMode = ETeleportMode.Loading
			}), (Action<bool>)((bool _) =>
			{
				CloseSecondaryUiFunction?.Invoke();
			})));
		}
	}

	private void ShowAutoPilotQuickGoToTeleportConfirmBox(Action callback)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AutoPilotQuickGoToTeleportConfirm);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "Text_FastTravelConfirmToggle_text";
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			AutoPilotModel.Instance.HideQuickTransferConfirmBox = isSelectOn;
		});
		Action value = () =>
		{
			AutoPilotModel.Instance.HideQuickTransferConfirmBox = false;
		};
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[2] = callback;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void UpdateAutoPilotState()
	{
		WorldMapSecondaryUiLayoutHelper.UpdateAutoPilotState(this);
	}

	public bool IsNeedCustomMarkCreate()
	{
		MarkItem markItem = LayoutContext.MarkItem;
		if (markItem.MarkType == EMarkType.Custom && !(markItem as CustomMarkItem).IsCreated)
		{
			return true;
		}
		return false;
	}
}
