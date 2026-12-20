using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaScenePopupView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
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
	private struct _003C_003CSwitchScene_003Eb__28_0_003Ed : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CSwitchScene_003Eb__28_0_003Ed>(ref val, ref this);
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
	private struct _003CInitConfirmBtnAsync_003Ed__21 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitConfirmBtnAsync_003Ed__21>(ref val2, ref this);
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
	private struct _003CInitLockPanelAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView mechaScenePopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaScenePopupView.LockPanel = new FunctionalPanelConditionLock();
					mechaScenePopupView.LockPanel.ButtonCallBack = mechaScenePopupView.OnClickLockBtn;
					UniTask val = mechaScenePopupView.LockPanel.CreateByActorAsync(((UActorComponent)mechaScenePopupView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLockPanelAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003CJumpConditionAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		public int accessId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScenePopupView mechaScenePopupView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				bool flag;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0108;
					}
					UiManager instance = UiManager.Instance;
					flag = instance.GetViewByName(EUiViewName.CommonConditionView) != null;
					if (!flag)
					{
						goto IL_009b;
					}
					val = instance.CloseViewAsync(EUiViewName.CommonConditionView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CJumpConditionAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = !val.GetResult();
				goto IL_009b;
				IL_009b:
				if (!flag)
				{
					flag = !mechaScenePopupView.IsDestroyOrDestroying;
					if (flag)
					{
						val = mechaScenePopupView.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CJumpConditionAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_0108;
					}
					goto IL_0113;
				}
				goto end_IL_000e;
				IL_0108:
				flag = !val.GetResult();
				goto IL_0113;
				IL_0113:
				if (!flag)
				{
					SkipTaskManager.RunByConfigId(accessId);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScenePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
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
					mechaScenePopupView.NewUnlockSceneIds.UnionWith(MechaSystemModel.Instance.MarkSceneUnlockViewed());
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshSceneListAsync_003Ed__22 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSceneListAsync_003Ed__22>(ref val, ref this);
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

	private readonly HashSet<int> NewUnlockSceneIds = new HashSet<int>();

	private readonly List<ActivityConditionData> LockConditionDataList = new List<ActivityConditionData>();

	private int LockConditionGroupId;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIInturnAnimController? sceneListAnimController = SceneListAnimController;
		if (sceneListAnimController != null)
		{
			sceneListAnimController.Play("", -1, false);
		}
		PlayNewUnlockAnims();
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		SceneLayout?.ClearChildren();
		SceneLayout = null;
		SceneListAnimController = null;
		NewUnlockSceneIds.Clear();
		LockConditionDataList.Clear();
	}

	private void PlayNewUnlockAnims()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		foreach (int newUnlockSceneId in NewUnlockSceneIds)
		{
			GenericLayout<MechaSceneItem, int>? sceneLayout = SceneLayout;
			if (sceneLayout != null)
			{
				MechaSceneItem? layoutItemByKey = sceneLayout.GetLayoutItemByKey(newUnlockSceneId);
				if (layoutItemByKey != null)
				{
					UniTaskExtensions.Forget(layoutItemByKey.PlayUnlockAsync());
				}
			}
		}
		NewUnlockSceneIds.Clear();
	}

	[AsyncStateMachine(typeof(_003CInitLockPanelAsync_003Ed__16))]
	private UniTask InitLockPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLockPanelAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLockPanelAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLockConditionData(int conditionGroupId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		LockConditionGroupId = conditionGroupId;
		LockConditionDataList.Clear();
		bool buttonVisible = false;
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionGroupId);
		foreach (int conditionId in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			Condition value = conditionConfig.Value;
			if (string.IsNullOrEmpty(value.Description))
			{
				continue;
			}
			int accessType = -1;
			value = conditionConfig.Value;
			if (value.AccessId > 0)
			{
				GetWayConfig instance = GetWayConfig.Instance;
				value = conditionConfig.Value;
				Nullable configById = instance.GetConfigById(value.AccessId);
				int num;
				if (!configById.HasValue)
				{
					num = -1;
				}
				else
				{
					AccessPath valueOrDefault = configById.GetValueOrDefault();
					num = valueOrDefault.SkipName;
				}
				accessType = num;
				buttonVisible = true;
			}
			List<ActivityConditionData> lockConditionDataList = LockConditionDataList;
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			value = conditionConfig.Value;
			activityConditionData.ConditionTextId = value.Description;
			LevelConditionCenter instance2 = LevelConditionCenter.Instance;
			value = conditionConfig.Value;
			activityConditionData.IsFinished = instance2.GetCondition(value.Type) != null && LevelGeneralController.Instance.HandleCondition(conditionConfig.Value, null, conditionGroupId.ToString());
			value = conditionConfig.Value;
			activityConditionData.AccessId = value.AccessId;
			activityConditionData.AccessType = accessType;
			value = conditionConfig.Value;
			object onJump;
			if (value.AccessId <= 0)
			{
				onJump = null;
			}
			else
			{
				value = conditionConfig.Value;
				onJump = CreateConditionJump(value.AccessId);
			}
			activityConditionData.OnJump = (Action?)onJump;
			lockConditionDataList.Add(activityConditionData);
		}
		LockPanel?.SetButtonVisible(buttonVisible);
	}

	private Action CreateConditionJump(int accessId)
	{
		return () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(JumpConditionAsync(accessId));
		};
	}

	[AsyncStateMachine(typeof(_003CJumpConditionAsync_003Ed__19))]
	private UniTask JumpConditionAsync(int accessId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CJumpConditionAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.accessId = accessId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CJumpConditionAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickLockBtn()
	{
		if (LockConditionDataList.Count != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.CommonConditionView, new ConditionGroupData(LockConditionGroupId, new List<IActivityConditionData>(LockConditionDataList)));
		}
	}

	[AsyncStateMachine(typeof(_003CInitConfirmBtnAsync_003Ed__21))]
	private UniTask InitConfirmBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitConfirmBtnAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitConfirmBtnAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSceneListAsync_003Ed__22))]
	private UniTask RefreshSceneListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSceneListAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSceneListAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MechaSceneItem CreateSceneItem()
	{
		return new MechaSceneItem
		{
			OnClickToggleBack = OnClickSceneItem,
			GetCurrentSceneId = () => CurrentSelectedSceneId,
			IsNewUnlockScene = NewUnlockSceneIds.Contains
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
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSceneConfig = MechaSystemConfig.Instance.GetMechaSceneConfig(CurrentSelectedSceneId);
		if (!mechaSceneConfig.HasValue)
		{
			ConfirmBtn?.SetActive(visibility: false);
			LockPanel?.SetUiActive(visibility: false);
		}
		else if (!MechaSystemModel.Instance.GetDiyData().IsSceneUnlocked(CurrentSelectedSceneId))
		{
			MechaScene value = mechaSceneConfig.Value;
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.UnLockCondition);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				LockPanel?.SetTextByTextId(conditionGroupHintText);
			}
			value = mechaSceneConfig.Value;
			RefreshLockConditionData(value.UnLockCondition);
			ConfirmBtn?.SetActive(visibility: false);
			LockPanel?.SetUiActive(visibility: true);
		}
		else
		{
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
	}

	private void OnClickConfirmBtn()
	{
		if (MechaSystemModel.Instance.GetDiyData().IsSceneUnlocked(CurrentSelectedSceneId))
		{
			if (MechaSystemModel.Instance.GetCurrentSceneId() != CurrentSelectedSceneId)
			{
				LogReportController.Instance.LogReport(new MechaSceneChangeLogEvent
				{
					i_skin_id = CurrentSelectedSceneId
				});
			}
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
			UniTaskExtensions.Forget(instance.SwitchUiSceneWithBlackScreen(value.SceneId, [AsyncStateMachine(typeof(_003C_003CSwitchScene_003Eb__28_0_003Ed))] (bool isSuccess) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CSwitchScene_003Eb__28_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj.isSuccess = isSuccess;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CSwitchScene_003Eb__28_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}));
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
