using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.GamePlay.DollGrab;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMobileJoystick_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineView dollGrabMachineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabMachineView.MobileJoystick = new DollGrabMachineJoystick();
					UUIItem item = dollGrabMachineView.GetItem(6);
					UniTask val = dollGrabMachineView.MobileJoystick.CreateByActorAsync(((UActorComponent)item).GetOwner(), dollGrabMachineView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMobileJoystick_003Ed__36>(ref val2, ref this);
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
				dollGrabMachineView.MobileJoystick.ShowBattleVisibleChildView();
				dollGrabMachineView.MobileJoystick?.RegisterOnAxisInput(dollGrabMachineView.OnAxis);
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
	private struct _003CLoadTexture_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<EClawButtonState, UTexture> container;

		public EClawButtonState key;

		public string path;

		public DollGrabMachineView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineView dollGrabMachineView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				Dictionary<EClawButtonState, UTexture> container = this.container;
				EClawButtonState key = this.key;
				if (!string.IsNullOrEmpty(path))
				{
					UniTaskCompletionSource<bool> promise = new UniTaskCompletionSource<bool>();
					ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? texture, string _) =>
					{
						if (texture != null)
						{
							container[key] = texture;
						}
						promise.TrySetResult(true);
					}), (EResourceLoadPriority)100, dollGrabMachineView.MemoryTag);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadTexture_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				goto end_IL_000e;
				IL_00ce:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineView _003C_003E4__this;

		private DollGrabMachineController _003Ccontroller_003E5__2;

		private int _003CentryId_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineView dollGrabMachineView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					dollGrabMachineView.AddEventListener();
					dollGrabMachineView.ClawBtnText = dollGrabMachineView.GetText(2);
					dollGrabMachineView.ClawBtn = dollGrabMachineView.GetButton(1);
					UUIButtonComponent? clawBtn = dollGrabMachineView.ClawBtn;
					if (clawBtn != null)
					{
						((UUISelectableComponent)clawBtn).SetSelfInteractive(false);
					}
					_003Ccontroller_003E5__2 = DollGrabMachineController.Instance;
					_003CentryId_003E5__3 = _003Ccontroller_003E5__2.BeginDollGrabMachineEntry(dollGrabMachineView.GetViewId());
					dollGrabMachineView.DollGrabMachineEntryId = _003CentryId_003E5__3;
					dollGrabMachineView.DollGrabMachineEntryPrepared = false;
					UniTask<bool> val = _003Ccontroller_003E5__2.PrepareDollGrabMachineEntryAsync(_003CentryId_003E5__3);
					dollGrabMachineView.TexClaw = dollGrabMachineView.GetTexture(18);
					dollGrabMachineView.PnlCost = dollGrabMachineView.GetItem(3);
					UActorComponent componentByClass = ((UActorComponent)dollGrabMachineView.TexClaw).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
					dollGrabMachineView.ClawTextureTransitionComp = (UUITextureTransitionComponent?)(object)((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
					if (!DollGrabMachineController.Instance.IsEndlessMode)
					{
						dollGrabMachineView.GetItem(9).SetUIActive(false);
						dollGrabMachineView.CostText = dollGrabMachineView.GetText(4);
						UUIText? costText = dollGrabMachineView.CostText;
						if (costText != null)
						{
							costText.SetText(DollGrabMachineController.Instance.PlayCost.ToString(), true);
						}
						UUIItem? pnlCost = dollGrabMachineView.PnlCost;
						if (pnlCost != null)
						{
							pnlCost.SetUIActive(true);
						}
						UUIText? clawBtnText = dollGrabMachineView.ClawBtnText;
						if (clawBtnText != null)
						{
							((UUIItem)clawBtnText).SetUIActive(false);
						}
						dollGrabMachineView.SwitchClawButtonState(EClawButtonState.InsertCoin);
					}
					else
					{
						dollGrabMachineView.GetItem(9).SetUIActive(true);
						dollGrabMachineView.EndlessScoreText = dollGrabMachineView.GetArtText(10);
						dollGrabMachineView.EndlessScoreAddText = dollGrabMachineView.GetArtText(11);
						UUIArtText? endlessScoreAddText = dollGrabMachineView.EndlessScoreAddText;
						object obj;
						if (endlessScoreAddText == null)
						{
							obj = null;
						}
						else
						{
							AActor owner = ((UActorComponent)endlessScoreAddText).GetOwner();
							obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
						}
						dollGrabMachineView.EndlessScoreAddItem = (UUIItem?)((obj is UUIItem) ? obj : null);
						dollGrabMachineView.RefreshEndlessView();
						LguiUtil.Instance.SetLocalTextNew(dollGrabMachineView.ClawBtnText, "Btn_GrabDoll_Text");
						UUIText? clawBtnText2 = dollGrabMachineView.ClawBtnText;
						if (clawBtnText2 != null)
						{
							((UUIItem)clawBtnText2).SetUIActive(true);
						}
						dollGrabMachineView.SwitchClawButtonState(EClawButtonState.Grab);
						UUIButtonComponent? clawBtn2 = dollGrabMachineView.ClawBtn;
						if (clawBtn2 != null)
						{
							((UUISelectableComponent)clawBtn2).SetSelfInteractive(false);
						}
						dollGrabMachineView.SwitchClawButtonState(EClawButtonState.Grab);
						UUIItem? pnlCost2 = dollGrabMachineView.PnlCost;
						if (pnlCost2 != null)
						{
							pnlCost2.SetUIActive(false);
						}
					}
					dollGrabMachineView.SequencePlayer = new LevelSequencePlayer(dollGrabMachineView.RootItem);
					dollGrabMachineView.SequencePlayer?.BindSequenceCloseEvent(dollGrabMachineView.OnSequenceClose);
					dollGrabMachineView.InitTimeBar();
					dollGrabMachineView.CurrentInputMode = EBoundInputMode.None;
					dollGrabMachineView.OnInputControllerChange((EInputControllerType)0, (EInputControllerType)0);
					if (dollGrabMachineView.MobileJoystick != null)
					{
						dollGrabMachineView.MobileJoystick.HideBattleVisibleChildView();
					}
					else
					{
						UUIItem? item = dollGrabMachineView.GetItem(6);
						if (item != null)
						{
							item.SetUIActive(false);
						}
					}
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplementImplement_003Ed__31>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val2.GetResult();
				bool flag = _003Ccontroller_003E5__2.IsDollGrabMachineEntryPrepared(_003CentryId_003E5__3);
				if (((dollGrabMachineView.DollGrabMachineEntryId == _003CentryId_003E5__3) & result & flag) && !dollGrabMachineView.WaitToDestroy && dollGrabMachineView.ClosePromise == null)
				{
					dollGrabMachineView.MissionPanel?.RefreshPanel();
					dollGrabMachineView.DollGrabMachineEntryPrepared = true;
					if (_003Ccontroller_003E5__2.IsEndlessMode)
					{
						UiManager.Instance.OpenView(EUiViewName.DollGrabEndlessStartView);
					}
					else
					{
						UUIButtonComponent? clawBtn3 = dollGrabMachineView.ClawBtn;
						if (clawBtn3 != null)
						{
							((UUISelectableComponent)clawBtn3).SetSelfInteractive(true);
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontroller_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontroller_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineView dollGrabMachineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabMachineView.CaptionPanel = new DollGrabMachineCaptionPanel();
					dollGrabMachineView.MissionPanel = new DollGrabMachineMissionPanel();
					dollGrabMachineView.PnlAddTimeTxt = dollGrabMachineView.GetItem(12);
					dollGrabMachineView.AddTimeTxt = dollGrabMachineView.GetArtText(13);
					List<UniTask> list = new List<UniTask>();
					BP_DollGrabMachineGlobalConfig_C? dollGrabMachineGlobalConfig = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
					list.Add(dollGrabMachineView.LoadTexture((dollGrabMachineGlobalConfig != null) ? ((FSoftObjectPtr)dollGrabMachineGlobalConfig.投币按钮图标).ToAssetPathName() : null, dollGrabMachineView.ClawIconTextureMap, EClawButtonState.InsertCoin));
					BP_DollGrabMachineGlobalConfig_C? dollGrabMachineGlobalConfig2 = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
					list.Add(dollGrabMachineView.LoadTexture((dollGrabMachineGlobalConfig2 != null) ? ((FSoftObjectPtr)dollGrabMachineGlobalConfig2.钩爪松开按钮图标).ToAssetPathName() : null, dollGrabMachineView.ClawIconTextureMap, EClawButtonState.Release));
					BP_DollGrabMachineGlobalConfig_C? dollGrabMachineGlobalConfig3 = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
					list.Add(dollGrabMachineView.LoadTexture((dollGrabMachineGlobalConfig3 != null) ? ((FSoftObjectPtr)dollGrabMachineGlobalConfig3.钩爪抓取按钮图标).ToAssetPathName() : null, dollGrabMachineView.ClawIconTextureMap, EClawButtonState.Grab));
					BP_DollGrabMachineGlobalConfig_C? dollGrabMachineGlobalConfig4 = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
					list.Add(dollGrabMachineView.LoadTexture((dollGrabMachineGlobalConfig4 != null) ? ((FSoftObjectPtr)dollGrabMachineGlobalConfig4.钩爪常态按钮图标).ToAssetPathName() : null, dollGrabMachineView.ClawIconTextureMap, EClawButtonState.Idle));
					list.Add(dollGrabMachineView.CaptionPanel.CreateByActorAsync(((UActorComponent)dollGrabMachineView.GetItem(0)).GetOwner()));
					list.Add(dollGrabMachineView.MissionPanel.CreateByActorAsync(((UActorComponent)dollGrabMachineView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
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

	private UUIButtonComponent? ClawBtn;

	private UUIText? ClawBtnText;

	private DollGrabMachineCaptionPanel? CaptionPanel;

	private DollGrabMachineMissionPanel? MissionPanel;

	private UUIArtText? EndlessScoreText;

	private UUIArtText? EndlessScoreAddText;

	private UUIItem? EndlessScoreAddItem;

	private UUISliderComponent? SldBar;

	private UUISliderComponent? SldBarAdd;

	private UUIItem? PnlBar;

	private UUIText? CostText;

	private UUIItem? PnlCost;

	private UUIItem? PnlAddTimeTxt;

	private UUIArtText? AddTimeTxt;

	private UUITexture? TexClaw;

	private Action? CountDownCallback;

	private readonly List<IGrabItemData> ReceiveItemList = new List<IGrabItemData>();

	private readonly Dictionary<EClawButtonState, UTexture> ClawIconTextureMap = new Dictionary<EClawButtonState, UTexture>();

	private UUISprite? SprPoint;

	private UUISprite? SprFill;

	private UUITextureTransitionComponent? ClawTextureTransitionComp;

	private Nullable SprPointOriginalColor;

	private Nullable SprPointChangeColor;

	private DollGrabMachineJoystick? MobileJoystick;

	private EBoundInputMode CurrentInputMode;

	private LevelSequencePlayer? SequencePlayer;

	private int DollGrabMachineEntryId;

	private bool DollGrabMachineEntryPrepared;

	protected override void OnRegisterComponent()
	{
		int num = 19;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISliderComponent));
		num2++;
		span[num2] = (8, typeof(UUISliderComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIArtText));
		num2++;
		span[num2] = (11, typeof(UUIArtText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIArtText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClawButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__31))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		bool canContinue = DollGrabMachineEntryPrepared && !WaitToDestroy && ClosePromise == null;
		if (!DollGrabMachineController.Instance.CompleteDollGrabMachineEntry(DollGrabMachineEntryId, canContinue) && !WaitToDestroy && ClosePromise == null)
		{
			CloseMe();
		}
	}

	private void InitTimeBar()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		SldBar = GetSlider(7);
		SldBarAdd = GetSlider(8);
		UUISliderComponent? sldBar = SldBar;
		if (sldBar != null)
		{
			sldBar.SetValue(1f, true);
		}
		UUISliderComponent? sldBarAdd = SldBarAdd;
		if (sldBarAdd != null)
		{
			sldBarAdd.SetValue(0f, true);
		}
		PnlBar = GetItem(14);
		UUIItem? pnlBar = PnlBar;
		if (pnlBar != null)
		{
			pnlBar.SetUIActive(false);
		}
		UUIItem? pnlAddTimeTxt = PnlAddTimeTxt;
		if (pnlAddTimeTxt != null)
		{
			pnlAddTimeTxt.SetUIActive(false);
		}
		SprPoint = GetSprite(17);
		SprFill = GetSprite(16);
		SprPointOriginalColor = ((UUIItem)SprPoint).Color;
		SprPointChangeColor = ((UUIItem)SprPoint).changeColor;
	}

	protected override void OnBeforeHide()
	{
		int dollGrabMachineEntryId = DollGrabMachineEntryId;
		DollGrabMachineEntryId = 0;
		DollGrabMachineEntryPrepared = false;
		DollGrabMachineController.Instance.CancelDollGrabMachineEntry(dollGrabMachineEntryId);
		RemoveEventListener();
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabFloatCountDownView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabFloatCountDownView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabMachineSeltView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabMachineSeltView);
		}
		UnbindAllInput();
		if (MobileJoystick != null)
		{
			MobileJoystick.Reset();
			MobileJoystick.HideBattleVisibleChildView();
			MobileJoystick = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		int dollGrabMachineEntryId = DollGrabMachineEntryId;
		DollGrabMachineEntryId = 0;
		DollGrabMachineEntryPrepared = false;
		DollGrabMachineController.Instance.CancelDollGrabMachineEntry(dollGrabMachineEntryId);
	}

	[AsyncStateMachine(typeof(_003CInitMobileJoystick_003Ed__36))]
	private UniTask InitMobileJoystick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMobileJoystick_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMobileJoystick_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowTypeChange(EOperationType last, EOperationType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)now == 1)
		{
			BindTouchInput();
		}
		else
		{
			UnbindTouchInput();
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		EBoundInputMode eBoundInputMode = EBoundInputMode.None;
		if (Info.Instance.IsInTouch())
		{
			eBoundInputMode = EBoundInputMode.Touch;
		}
		else if (Info.Instance.IsInGamepad())
		{
			eBoundInputMode = EBoundInputMode.Gamepad;
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			eBoundInputMode = EBoundInputMode.MouseKeyboard;
		}
		if (eBoundInputMode != CurrentInputMode)
		{
			UnbindAllInput();
			CurrentInputMode = eBoundInputMode;
			switch (eBoundInputMode)
			{
			case EBoundInputMode.MouseKeyboard:
				BindKeyBoardInput();
				break;
			case EBoundInputMode.Touch:
				BindTouchInput();
				break;
			case EBoundInputMode.Gamepad:
				BindGamepadInput();
				break;
			}
		}
	}

	private void BindKeyBoardInput()
	{
		InputDistributeController.Instance.BindAction("UI方向上", OnInput);
		InputDistributeController.Instance.BindAction("UI方向下", OnInput);
		InputDistributeController.Instance.BindAction("UI方向左", OnInput);
		InputDistributeController.Instance.BindAction("UI方向右", OnInput);
	}

	private void UnbindKeyBoardInput()
	{
		InputDistributeController.Instance.UnBindAction("UI方向上", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向下", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向左", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向右", OnInput);
	}

	private void BindTouchInput()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (MobileJoystick == null)
		{
			InitMobileJoystick();
		}
		else
		{
			MobileJoystick.ShowBattleVisibleChildView();
		}
	}

	private void UnbindTouchInput()
	{
		if (MobileJoystick != null)
		{
			MobileJoystick.HideBattleVisibleChildView();
			return;
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void BindGamepadInput()
	{
		InputDistributeController.Instance.BindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.BindAxis("NavigationLeftRight", OnAxis);
	}

	private void UnbindGamepadInput()
	{
		InputDistributeController.Instance.UnBindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.UnBindAxis("NavigationLeftRight", OnAxis);
	}

	private void UnbindAllInput()
	{
		switch (CurrentInputMode)
		{
		case EBoundInputMode.MouseKeyboard:
			UnbindKeyBoardInput();
			break;
		case EBoundInputMode.Touch:
			UnbindTouchInput();
			break;
		case EBoundInputMode.Gamepad:
			UnbindGamepadInput();
			break;
		}
	}

	protected override void OnTick(float delta)
	{
		if (!TickSystem.Instance.IsPaused && SldBar != null && SldBarAdd != null && DollGrabMachineController.Instance.IsGameplayReady)
		{
			MobileJoystick?.Tick(delta);
			float num = DollGrabMachineController.Instance.RemainingTime / DollGrabMachineController.Instance.RemainingTimeLimit;
			UUISliderComponent? sldBar = SldBar;
			if (sldBar != null)
			{
				sldBar.SetValue(num, true);
			}
			UUISliderComponent? sldBarAdd = SldBarAdd;
			if (sldBarAdd != null)
			{
				sldBarAdd.SetValue(num - DollGrabMachineController.Instance.AddRemainingTime / DollGrabMachineController.Instance.RemainingTimeLimit, true);
			}
		}
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<Action>(EEventName.OnDollGrabMachineStartCoolDown, OnDollGrabMachineStartCoolDown);
		EventSystem.Instance.Add<EDollGrabMachineEndReason>(EEventName.OnDollGrabMachineEnd, OnDollGrabMachineEnd);
		EventSystem.Instance.Add(EEventName.OnDollGrabMachineRestart, (Action)OnDollGrabMachineRestart);
		EventSystem.Instance.Add<EDollGrabMachineClawState>(EEventName.OnDollGrabMachineClawStateStart, OnDollGrabMachineClawStateStart);
		EventSystem.Instance.Add<bool>(EEventName.OnDollGrabMachineGrabbingActorChanged, OnDollGrabMachineGrabbingActorChanged);
		EventSystem.Instance.Add<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnDollGrabMachineRemainingTimeAdd);
		EventSystem.Instance.Add<bool>(EEventName.OnDollGrabMachineDangerousCountdown, OnDollGrabMachineDangerousCountdown);
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnShowTypeChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		if (DollGrabMachineController.Instance.IsEndlessMode)
		{
			EventSystem.Instance.Add<int, int>(EEventName.OnDollGrabMachineEndlessScoreChanged, OnDollGrabMachineEndlessScoreChanged);
		}
		else
		{
			EventSystem.Instance.Add<int, List<IGrabItemData>>(EEventName.OnDollGrabMachineGrabDoll, OnDollGrabMachineGrabDoll);
		}
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove<Action>(EEventName.OnDollGrabMachineStartCoolDown, OnDollGrabMachineStartCoolDown);
		EventSystem.Instance.Remove<EDollGrabMachineEndReason>(EEventName.OnDollGrabMachineEnd, OnDollGrabMachineEnd);
		EventSystem.Instance.Remove(EEventName.OnDollGrabMachineRestart, (Action)OnDollGrabMachineRestart);
		EventSystem.Instance.Remove<bool>(EEventName.OnDollGrabMachineGrabbingActorChanged, OnDollGrabMachineGrabbingActorChanged);
		EventSystem.Instance.Remove<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnDollGrabMachineRemainingTimeAdd);
		EventSystem.Instance.Remove<bool>(EEventName.OnDollGrabMachineDangerousCountdown, OnDollGrabMachineDangerousCountdown);
		EventSystem.Instance.Remove<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnShowTypeChange);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		if (DollGrabMachineController.Instance.IsEndlessMode)
		{
			EventSystem.Instance.Remove<int, int>(EEventName.OnDollGrabMachineEndlessScoreChanged, OnDollGrabMachineEndlessScoreChanged);
		}
		else
		{
			EventSystem.Instance.Remove<int, List<IGrabItemData>>(EEventName.OnDollGrabMachineGrabDoll, OnDollGrabMachineGrabDoll);
		}
		if (EventSystem.Instance.Has<EDollGrabMachineClawState>(EEventName.OnDollGrabMachineClawStateStart, OnDollGrabMachineClawStateStart))
		{
			EventSystem.Instance.Remove<EDollGrabMachineClawState>(EEventName.OnDollGrabMachineClawStateStart, OnDollGrabMachineClawStateStart);
		}
		if (EventSystem.Instance.Has(EEventName.OnDollGrabMachineEndCoolDown, OnDollGrabMachineCountDownEnd))
		{
			EventSystem.Instance.Remove(EEventName.OnDollGrabMachineEndCoolDown, (Action)OnDollGrabMachineCountDownEnd);
		}
	}

	private void OnDollGrabMachineStartCoolDown(Action? callback)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabMachineSeltView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabMachineSeltView);
		}
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("Btn_GrabDoll_Text");
		UUIText? clawBtnText = ClawBtnText;
		if (clawBtnText != null)
		{
			clawBtnText.SetText(multiTextByKey ?? "抓取", true);
		}
		UUIText? clawBtnText2 = ClawBtnText;
		if (clawBtnText2 != null)
		{
			((UUIItem)clawBtnText2).SetUIActive(true);
		}
		SwitchClawButtonState(EClawButtonState.Grab);
		UUIButtonComponent? clawBtn = ClawBtn;
		if (clawBtn != null)
		{
			((UUISelectableComponent)clawBtn).SetSelfInteractive(false);
		}
		UUIItem? pnlCost = PnlCost;
		if (pnlCost != null)
		{
			pnlCost.SetUIActive(false);
		}
		TsInteractionUtils.RegisterOpenViewName(EUiViewName.DollGrabMachineCountDownView);
		UiManager.Instance.OpenView(EUiViewName.DollGrabMachineCountDownView);
		CountDownCallback = callback;
		EventSystem.Instance.Once(EEventName.OnDollGrabMachineEndCoolDown, OnDollGrabMachineCountDownEnd);
	}

	private void OnDollGrabMachineCountDownEnd()
	{
		CountDownCallback?.Invoke();
		CountDownCallback = null;
		UUIButtonComponent? clawBtn = ClawBtn;
		if (clawBtn != null)
		{
			((UUISelectableComponent)clawBtn).SetSelfInteractive(true);
		}
		UUISliderComponent? sldBar = SldBar;
		if (sldBar != null)
		{
			sldBar.SetValue(1f, true);
		}
		UUISliderComponent? sldBarAdd = SldBarAdd;
		if (sldBarAdd != null)
		{
			sldBarAdd.SetValue(0f, true);
		}
		UUIItem? pnlBar = PnlBar;
		if (pnlBar != null)
		{
			pnlBar.SetUIActive(true);
		}
		if (!EventSystem.Instance.Has<EDollGrabMachineClawState>(EEventName.OnDollGrabMachineClawStateStart, OnDollGrabMachineClawStateStart))
		{
			EventSystem.Instance.Add<EDollGrabMachineClawState>(EEventName.OnDollGrabMachineClawStateStart, OnDollGrabMachineClawStateStart);
		}
		if (CurrentInputMode == EBoundInputMode.Touch)
		{
			MobileJoystick?.ShowBattleVisibleChildView();
		}
	}

	private void OnAxis(string axisName, float value)
	{
		DollGrabMachineController.Instance.OnAxisMoveInput(axisName, value);
	}

	private void OnAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		OnAxis(axisName, value);
	}

	private void OnInput(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		switch (actionName)
		{
		case "UI方向上":
			DollGrabMachineController.Instance.OnClickMoveInput("向前移动", actionType);
			break;
		case "UI方向下":
			DollGrabMachineController.Instance.OnClickMoveInput("向后移动", actionType);
			break;
		case "UI方向左":
			DollGrabMachineController.Instance.OnClickMoveInput("向左移动", actionType);
			break;
		case "UI方向右":
			DollGrabMachineController.Instance.OnClickMoveInput("向右移动", actionType);
			break;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActionName", actionName);
		buffer[1] = ("ActionType", actionType.ToString());
		instance.Info((ELogModule)341, (ELogAuthor)94, "[input] OnInput", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void OnClawButtonClick()
	{
		if (!DollGrabMachineController.Instance.IsGameplayReady)
		{
			DollGrabMachineController.Instance.OnClickStart();
		}
		else
		{
			DollGrabMachineController.Instance.OnClickGrab();
		}
	}

	private void OnDollGrabMachineEnd(EDollGrabMachineEndReason endReason)
	{
		switch (endReason)
		{
		case EDollGrabMachineEndReason.TimeUp:
			UiManager.Instance.OpenView(EUiViewName.DollGrabMachineTimeUpView);
			break;
		case EDollGrabMachineEndReason.GetAll:
			UiManager.Instance.OpenView(EUiViewName.DollGrabMachineGetAllView);
			break;
		case EDollGrabMachineEndReason.Exit:
			UiManager.Instance.OpenView(EUiViewName.DollGrabMachineSeltView);
			break;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabFloatCountDownView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabFloatCountDownView);
		}
		UUIItem? pnlBar = PnlBar;
		if (pnlBar != null)
		{
			pnlBar.SetUIActive(false);
		}
		UUIButtonComponent? clawBtn = ClawBtn;
		if (clawBtn != null)
		{
			((UUISelectableComponent)clawBtn).SetSelfInteractive(false);
		}
		if (CurrentInputMode == EBoundInputMode.Touch)
		{
			MobileJoystick?.HideBattleVisibleChildView();
		}
		if (DollGrabMachineController.Instance.IsEndlessMode)
		{
			RefreshEndlessView();
		}
	}

	private void OnDollGrabMachineRestart()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabMachineSeltView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabMachineSeltView);
		}
		if (DollGrabMachineController.Instance.IsEndlessMode)
		{
			LguiUtil.Instance.SetLocalTextNew(ClawBtnText, "Btn_GrabDoll_Text");
			UUIText? clawBtnText = ClawBtnText;
			if (clawBtnText != null)
			{
				((UUIItem)clawBtnText).SetUIActive(true);
			}
			SwitchClawButtonState(EClawButtonState.Grab);
			UUIButtonComponent? clawBtn = ClawBtn;
			if (clawBtn != null)
			{
				((UUISelectableComponent)clawBtn).SetSelfInteractive(false);
			}
			UiManager.Instance.OpenView(EUiViewName.DollGrabEndlessStartView);
		}
		else
		{
			UUIText? clawBtnText2 = ClawBtnText;
			if (clawBtnText2 != null)
			{
				((UUIItem)clawBtnText2).SetUIActive(false);
			}
			SwitchClawButtonState(EClawButtonState.InsertCoin);
			UUIItem? pnlCost = PnlCost;
			if (pnlCost != null)
			{
				pnlCost.SetUIActive(true);
			}
			UUIButtonComponent? clawBtn2 = ClawBtn;
			if (clawBtn2 != null)
			{
				((UUISelectableComponent)clawBtn2).SetSelfInteractive(true);
			}
		}
		OnDollGrabMachineDangerousCountdown(isEnterDangerous: false);
	}

	private void OnDollGrabMachineClawStateStart(EDollGrabMachineClawState state)
	{
		if (!DollGrabMachineController.Instance.IsGameplayReady)
		{
			return;
		}
		switch (state)
		{
		case EDollGrabMachineClawState.MovingDown:
		case EDollGrabMachineClawState.Release:
		{
			UUIButtonComponent? clawBtn2 = ClawBtn;
			if (clawBtn2 != null)
			{
				((UUISelectableComponent)clawBtn2).SetSelfInteractive(false);
			}
			break;
		}
		case EDollGrabMachineClawState.Idle:
		{
			UUIButtonComponent? clawBtn = ClawBtn;
			if (clawBtn != null)
			{
				((UUISelectableComponent)clawBtn).SetSelfInteractive(true);
			}
			if (DollGrabMachineController.Instance.HasGrabbingActor)
			{
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("Btn_ReleaseClaw_Text");
				UUIText? clawBtnText = ClawBtnText;
				if (clawBtnText != null)
				{
					clawBtnText.SetText(multiTextByKey ?? "松开", true);
				}
				SwitchClawButtonState(EClawButtonState.Release);
			}
			else
			{
				string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey("Btn_GrabDoll_Text");
				UUIText? clawBtnText2 = ClawBtnText;
				if (clawBtnText2 != null)
				{
					clawBtnText2.SetText(multiTextByKey2 ?? "抓取", true);
				}
				SwitchClawButtonState(EClawButtonState.Grab);
			}
			break;
		}
		case EDollGrabMachineClawState.MovingUp:
		case EDollGrabMachineClawState.Grabbing:
			break;
		}
	}

	private void OnDollGrabMachineGrabbingActorChanged(bool hasGrabbingActor)
	{
		if (hasGrabbingActor && DollGrabMachineController.Instance.ClawState == EDollGrabMachineClawState.Idle)
		{
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("Btn_ReleaseClaw_Text");
			UUIText? clawBtnText = ClawBtnText;
			if (clawBtnText != null)
			{
				clawBtnText.SetText(multiTextByKey ?? "松开", true);
			}
			SwitchClawButtonState(EClawButtonState.Release);
		}
		else if (!hasGrabbingActor && DollGrabMachineController.Instance.ClawState == EDollGrabMachineClawState.Idle)
		{
			string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey("Btn_GrabDoll_Text");
			UUIText? clawBtnText2 = ClawBtnText;
			if (clawBtnText2 != null)
			{
				clawBtnText2.SetText(multiTextByKey2 ?? "抓取", true);
			}
			SwitchClawButtonState(EClawButtonState.Grab);
		}
	}

	private void OnDollGrabMachineRemainingTimeAdd(float remainingTime)
	{
		UUIItem? pnlAddTimeTxt = PnlAddTimeTxt;
		if (pnlAddTimeTxt != null)
		{
			pnlAddTimeTxt.SetUIActive(true);
		}
		UUIArtText? addTimeTxt = AddTimeTxt;
		if (addTimeTxt != null)
		{
			addTimeTxt.SetText("+" + remainingTime / 1000f + "s");
		}
		SequencePlayer?.PlayLevelSequenceByName("Time_Up");
	}

	private void OnDollGrabMachineGrabDoll(int leaveDollCount, List<IGrabItemData> grabItemDataList)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		ItemHintViewNewData itemHintViewNewData = new ItemHintViewNewData();
		ReceiveItemList.AddRange(grabItemDataList);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.ItemHintViewNew))
		{
			itemHintViewNewData.CheckPriorNext = () => ReceiveItemList.Count > 0;
			itemHintViewNewData.ShiftPriorItem = () =>
			{
				IGrabItemData grabItemData = ReceiveItemList[0];
				ReceiveItemList.RemoveAt(0);
				ItemRewardInfo itemRewardInfo = new ItemRewardInfo
				{
					ItemId = grabItemData.ItemId,
					ItemCount = grabItemData.Count
				};
				ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(grabItemData.ItemId);
				itemRewardInfo.Quality = itemConfigData.QualityId;
				return itemRewardInfo;
			};
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<int?>(UiManager.Instance.OpenViewAsync(EUiViewName.ItemHintViewNew, itemHintViewNewData), (Action<int?>)((int? viewId) =>
			{
				_ = viewId.HasValue;
			})));
		}
	}

	private void OnDollGrabMachineEndlessScoreChanged(int newScore, int addScore)
	{
		UUIArtText? endlessScoreText = EndlessScoreText;
		if (endlessScoreText != null)
		{
			endlessScoreText.SetText($"{newScore}");
		}
		UUIArtText? endlessScoreAddText = EndlessScoreAddText;
		if (endlessScoreAddText != null)
		{
			endlessScoreAddText.SetText($"+{addScore}");
		}
		UUIItem? endlessScoreAddItem = EndlessScoreAddItem;
		if (endlessScoreAddItem != null)
		{
			endlessScoreAddItem.SetUIActive(true);
		}
		SequencePlayer?.PlayLevelSequenceByName("Score_Up");
	}

	private void RefreshEndlessView()
	{
		UUIArtText? endlessScoreText = EndlessScoreText;
		if (endlessScoreText != null)
		{
			endlessScoreText.SetText("0");
		}
		UUIItem? endlessScoreAddItem = EndlessScoreAddItem;
		if (endlessScoreAddItem != null)
		{
			endlessScoreAddItem.SetUIActive(false);
		}
	}

	private void SwitchClawButtonState(EClawButtonState state)
	{
		if (TexClaw != null && ClawIconTextureMap.ContainsKey(state))
		{
			UTexture val = ClawIconTextureMap[state];
			((UUITextureBase)TexClaw).SetTexture(val);
			ClawTextureTransitionComp.SetAllStateTexture(val);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadTexture_003Ed__64))]
	private UniTask LoadTexture(string? path, Dictionary<EClawButtonState, UTexture> container, EClawButtonState key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTexture_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.container = container;
		obj.key = key;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTexture_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDollGrabMachineDangerousCountdown(bool isEnterDangerous)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (isEnterDangerous)
		{
			((UUIItem)SprPoint).SetColor(SprPointChangeColor.Value);
			BP_DollGrabMachineGlobalConfig_C? dollGrabMachineGlobalConfig = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
			SetSpriteByPath(((dollGrabMachineGlobalConfig != null) ? ((FSoftObjectPtr)dollGrabMachineGlobalConfig.进度条危险).ToAssetPathName() : null) ?? "", SprFill, setSize: false);
		}
		else
		{
			((UUIItem)SprPoint).SetColor(SprPointOriginalColor.Value);
			BP_DollGrabMachineGlobalConfig_C? dollGrabMachineGlobalConfig2 = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
			SetSpriteByPath(((dollGrabMachineGlobalConfig2 != null) ? ((FSoftObjectPtr)dollGrabMachineGlobalConfig2.进度条安全).ToAssetPathName() : null) ?? "", SprFill, setSize: false);
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Score_Up")
		{
			UUIItem? endlessScoreAddItem = EndlessScoreAddItem;
			if (endlessScoreAddItem != null)
			{
				endlessScoreAddItem.SetUIActive(false);
			}
		}
		if (sequenceName == "Time_Up")
		{
			UUIItem? pnlAddTimeTxt = PnlAddTimeTxt;
			if (pnlAddTimeTxt != null)
			{
				pnlAddTimeTxt.SetUIActive(false);
			}
		}
	}
}
