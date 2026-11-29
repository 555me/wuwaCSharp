using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaScenePopupView : UiViewBase
{
	private enum EComponent
	{
		CloseBtn,
		MaskBtn,
		SceneLayout,
		SceneItem,
		ConfirmBtn,
		LockPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CSwitchScene_003Eb__20_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSuccess;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView mechaScenePopupView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006d;
				}
				if (isSuccess)
				{
					val = mechaScenePopupView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CSwitchScene_003Eb__20_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_006d;
				}
				goto end_IL_000e;
				IL_006d:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.MechaSceneChanged);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitConfirmBtnAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.ConfirmBtn = new ButtonItem();
					CS_0024_003C_003E8__locals7.ConfirmBtn.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals7.OnClickConfirmBtn();
					});
					UniTask val = CS_0024_003C_003E8__locals7.ConfirmBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitConfirmBtnAsync_003Ed__13>(ref val2, ref this);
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
				UActorComponent componentByClass = ((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(4)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
				CS_0024_003C_003E8__locals7.ConfirmInteractionGroup = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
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
	private struct _003CInitLockPanelAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView mechaScenePopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaScenePopupView.LockPanel = new FunctionalPanelConditionLock();
					UniTask val = mechaScenePopupView.LockPanel.CreateByActorAsync(((UActorComponent)mechaScenePopupView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLockPanelAsync_003Ed__12>(ref val2, ref this);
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
				mechaScenePopupView.LockPanel.SetButtonVisible(bVisible: false);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView mechaScenePopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = mechaScenePopupView.GetLayoutBase(2);
					Func<MechaSceneItem> gridProxyCreateFunction = mechaScenePopupView.CreateSceneItem;
					AActor owner = ((UActorComponent)mechaScenePopupView.GetItem(3)).GetOwner();
					mechaScenePopupView.SceneLayout = new GenericLayout<MechaSceneItem, int>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UActorComponent componentByClass = ((UActorComponent)mechaScenePopupView.GetLayoutBase(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
					mechaScenePopupView.SceneListAnimController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						mechaScenePopupView.InitLockPanelAsync(),
						mechaScenePopupView.InitConfirmBtnAsync(),
						mechaScenePopupView.RefreshSceneListAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				mechaScenePopupView.SelectCurrentScene();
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
	private struct _003CRefreshSceneListAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView mechaScenePopupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				IReadOnlyList<MechaScene> mechaSceneConfigList = MechaSystemConfig.Instance.GetMechaSceneConfigList();
				if (mechaSceneConfigList != null)
				{
					List<int> list = new List<int>();
					IEnumerator<MechaScene> enumerator = mechaSceneConfigList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MechaScene current = enumerator.Current;
							list.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val2 = mechaScenePopupView.SceneLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSceneListAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				goto end_IL_000e;
				IL_00d1:
				val.GetResult();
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

	private GenericLayout<MechaSceneItem, int>? SceneLayout;

	private UUIInturnAnimController? SceneListAnimController;

	private FunctionalPanelConditionLock? LockPanel;

	private ButtonItem? ConfirmBtn;

	private UUIInteractionGroup? ConfirmInteractionGroup;

	private int CurrentSelectedSceneId;

	public MechaScenePopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickCloseBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIInturnAnimController? sceneListAnimController = SceneListAnimController;
		if (sceneListAnimController != null)
		{
			sceneListAnimController.Play("", -1, false);
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		SceneLayout?.ClearChildren();
		SceneLayout = null;
		SceneListAnimController = null;
	}

	[AsyncStateMachine(typeof(_003CInitLockPanelAsync_003Ed__12))]
	private UniTask InitLockPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLockPanelAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLockPanelAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitConfirmBtnAsync_003Ed__13))]
	private UniTask InitConfirmBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitConfirmBtnAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitConfirmBtnAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSceneListAsync_003Ed__14))]
	private UniTask RefreshSceneListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSceneListAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSceneListAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MechaSceneItem CreateSceneItem()
	{
		return new MechaSceneItem
		{
			OnClickToggleBack = OnClickSceneItem,
			GetCurrentSceneId = () => CurrentSelectedSceneId
		};
	}

	private void SelectCurrentScene()
	{
		int currentSceneId = MechaSystemModel.Instance.GetCurrentSceneId();
		if (currentSceneId > 0)
		{
			SceneLayout?.SelectGridProxyByKey(currentSceneId);
			SceneLayout?.GetLayoutItemByKey(currentSceneId)?.SetToggleState(isSelected: true, fireEvent: true);
		}
	}

	private void OnClickSceneItem(int sceneId)
	{
		if (CurrentSelectedSceneId > 0 && CurrentSelectedSceneId != sceneId)
		{
			SceneLayout?.DeselectCurrentGridProxy();
		}
		CurrentSelectedSceneId = sceneId;
		SceneLayout?.SelectGridProxyByKey(sceneId, fireEvent: true);
		RefreshBottomBar();
	}

	private void RefreshBottomBar()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSceneConfig = MechaSystemConfig.Instance.GetMechaSceneConfig(CurrentSelectedSceneId);
		if (!mechaSceneConfig.HasValue)
		{
			ConfirmBtn?.SetActive(visibility: false);
			LockPanel?.SetUiActive(visibility: false);
			return;
		}
		if (!MechaSystemModel.Instance.GetDiyData().IsSceneUnlocked(CurrentSelectedSceneId))
		{
			MechaScene value = mechaSceneConfig.Value;
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.UnLockCondition);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				LockPanel?.SetTextByTextId(conditionGroupHintText);
			}
			ConfirmBtn?.SetActive(visibility: false);
			LockPanel?.SetUiActive(visibility: true);
			return;
		}
		bool flag = CurrentSelectedSceneId == MechaSystemModel.Instance.GetCurrentSceneId();
		LockPanel?.SetUiActive(visibility: false);
		ConfirmBtn?.SetActive(visibility: true);
		ConfirmBtn?.SetEnableClick(!flag);
		UUIInteractionGroup? confirmInteractionGroup = ConfirmInteractionGroup;
		if (confirmInteractionGroup != null)
		{
			confirmInteractionGroup.SetInteractable(!flag);
		}
		ConfirmBtn?.SetLocalTextNew(flag ? "MotorUILevel_Onuse" : "MotorUILevel_useButton");
	}

	private void OnClickConfirmBtn()
	{
		if (MechaSystemModel.Instance.GetDiyData().IsSceneUnlocked(CurrentSelectedSceneId))
		{
			MechaSystemModel.Instance.SetCurrentSceneId(CurrentSelectedSceneId);
			SwitchScene();
		}
	}

	private void SwitchScene()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSceneConfig = MechaSystemConfig.Instance.GetMechaSceneConfig(MechaSystemModel.Instance.GetCurrentSceneId());
		if (!mechaSceneConfig.HasValue)
		{
			return;
		}
		MechaScene value = mechaSceneConfig.Value;
		if (!string.IsNullOrEmpty(value.SceneId))
		{
			UiSceneManager instance = UiSceneManager.Instance;
			value = mechaSceneConfig.Value;
			UniTaskExtensions.Forget(instance.SwitchUiSceneWithBlackScreen(value.SceneId, [AsyncStateMachine(typeof(_003C_003CSwitchScene_003Eb__20_0_003Ed))] (bool isSuccess) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CSwitchScene_003Eb__20_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj.isSuccess = isSuccess;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CSwitchScene_003Eb__20_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}));
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
