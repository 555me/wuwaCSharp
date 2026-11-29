using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SundialControl;

public class SundialControlView : UiViewBase
{
	public enum ESundialControlView
	{
		BtnReset,
		BtnSwitch,
		BtnRotate,
		BtnBack,
		TextTip,
		TextReset,
		TextSwitch,
		TextRotate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAfterModelLoad_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SundialControlView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SundialControlView sundialControlView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e2;
					}
					UniTask val2 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.SundialControlViewOnBtnResetClicked, "SundialControlView_AfterModelLoad");
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAfterModelLoad_003Ed__17>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = sundialControlView.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAfterModelLoad_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_00e2;
				IL_00e2:
				val.GetResult();
				sundialControlView.SetAllBtnInteractive(interactiveEnable: true);
				SundialControlController.Instance.UpdateViewTips();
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
	private struct _003COnBtnResetClickedImp_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SundialControlView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SundialControlView sundialControlView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val3;
				switch (num)
				{
				default:
					sundialControlView.SetAllBtnInteractive(interactiveEnable: false);
					val = sundialControlView.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBtnResetClickedImp_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0082;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f5:
					val2.GetResult();
					SundialControlController.Instance.ResetAll();
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.SundialControlViewOnBtnResetClicked, "SundialControlView_OnBtnResetClicked");
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBtnResetClickedImp_003Ed__20>(ref val2, ref this);
						return;
					}
					goto IL_0175;
					IL_0082:
					val.GetResult();
					val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.SundialControlViewOnBtnResetClicked, ELoadingPerform.CameraFade, "SundialControlView_OnBtnResetClicked");
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBtnResetClickedImp_003Ed__20>(ref val2, ref this);
						return;
					}
					goto IL_00f5;
					IL_0175:
					val2.GetResult();
					val = sundialControlView.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBtnResetClickedImp_003Ed__20>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				SundialControlController.Instance.UpdateViewTips();
				sundialControlView.SetAllBtnInteractive(interactiveEnable: true);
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
	private struct _003CWaitModelLoad_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SundialControlView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SundialControlView sundialControlView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e6;
					}
					sundialControlView.SetAllBtnInteractive(interactiveEnable: false);
					val2 = sundialControlView.HideAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitModelLoad_003Ed__16>(ref val2, ref this);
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
				UniTask val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.SundialControlViewOnBtnResetClicked, ELoadingPerform.CameraFade, "SundialControlView_WaitModelLoad");
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitModelLoad_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_00e6;
				IL_00e6:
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

	public const string TIPS_TEXT = "PrefabTextItem_2335089801_Text";

	public const string RESET_TEXT = "PrefabTextItem_2335089802_Text";

	public const string SWITCH_TEXT = "PrefabTextItem_2335089799_Text";

	public const string ROTATE_TEXT = "PrefabTextItem_2335089800_Text";

	[StaticVariableRuleIgnore]
	public static readonly string[] ringOneTips = new string[12]
	{
		"PrefabTextItem_2335089803_Text", "PrefabTextItem_2335089814_Text", "PrefabTextItem_2335089813_Text", "PrefabTextItem_2335089812_Text", "PrefabTextItem_2335089811_Text", "PrefabTextItem_2335089810_Text", "PrefabTextItem_2335089809_Text", "PrefabTextItem_2335089808_Text", "PrefabTextItem_2335089807_Text", "PrefabTextItem_2335089806_Text",
		"PrefabTextItem_2335089805_Text", "PrefabTextItem_2335089804_Text"
	};

	[StaticVariableRuleIgnore]
	public static readonly string[] ringTwoTips = new string[4] { "PrefabTextItem_2335089818_Text", "PrefabTextItem_2335089817_Text", "PrefabTextItem_2335089815_Text", "PrefabTextItem_2335089816_Text" };

	private UUIButtonComponent? BtnReset;

	private UUIButtonComponent? BtnSwitch;

	private UUIButtonComponent? BtnRotate;

	private UUIButtonComponent? BtnBack;

	public SundialControlView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnResetClicked));
		num++;
		span2[num] = (1, new Action(OnBtnSwitchClicked));
		num++;
		span2[num] = (3, new Action(OnBtnBackClicked));
		num++;
		span2[num] = (2, new Action(OnBtnRotateClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		BtnReset = GetButton(0);
		BtnSwitch = GetButton(1);
		BtnRotate = GetButton(2);
		BtnBack = GetButton(3);
		((ULGUIBehaviour)BtnBack).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)BtnReset).RootUIComp.Get().SetUIActive(false);
		UUIText text = GetText(4);
		LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_2335089801_Text");
		UUIText text2 = GetText(5);
		LguiUtil.Instance.SetLocalTextNew(text2, "PrefabTextItem_2335089802_Text");
		UUIText text3 = GetText(6);
		LguiUtil.Instance.SetLocalTextNew(text3, "PrefabTextItem_2335089799_Text");
		UUIText text4 = GetText(7);
		LguiUtil.Instance.SetLocalTextNew(text4, "PrefabTextItem_2335089800_Text");
		SundialControlController.Instance.SetOnFinishCallback(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			((ULGUIBehaviour)BtnReset).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)BtnSwitch).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)BtnRotate).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)BtnBack).RootUIComp.Get().SetUIActive(false);
		});
		WaitModelLoad();
		TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
		{
			SundialControlController.Instance.GenerateModel(() =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				AfterModelLoad();
			});
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnNeedUpdateSundialTips, (Delegate)new Action<int, int>(OnNeedUpdateSundialTips));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnNeedUpdateSundialTips, (Delegate)new Action<int, int>(OnNeedUpdateSundialTips));
	}

	[AsyncStateMachine(typeof(_003CWaitModelLoad_003Ed__16))]
	private UniTask WaitModelLoad()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitModelLoad_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitModelLoad_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAfterModelLoad_003Ed__17))]
	private UniTask AfterModelLoad()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAfterModelLoad_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAfterModelLoad_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SundialControlController.Instance.SetOnFinishCallback(null);
		SundialControlController.Instance.DestroyModel();
	}

	private void OnBtnResetClicked()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnBtnResetClickedImp();
	}

	[AsyncStateMachine(typeof(_003COnBtnResetClickedImp_003Ed__20))]
	private UniTask OnBtnResetClickedImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBtnResetClickedImp_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBtnResetClickedImp_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnSwitchClicked()
	{
		SundialControlController.Instance.SwitchCurrentRing();
	}

	private void OnBtnRotateClicked()
	{
		SetAllBtnInteractive(interactiveEnable: false);
		SundialControlController.Instance.StartRotate(() =>
		{
			SetAllBtnInteractive(interactiveEnable: true);
		});
	}

	private void OnBtnBackClicked()
	{
		CloseMe();
	}

	private void SetAllBtnInteractive(bool interactiveEnable)
	{
		((UUISelectableComponent)BtnReset).SetSelfInteractive(interactiveEnable);
		((UUISelectableComponent)BtnSwitch).SetSelfInteractive(interactiveEnable);
		((UUISelectableComponent)BtnRotate).SetSelfInteractive(interactiveEnable);
		((UUISelectableComponent)BtnBack).SetSelfInteractive(interactiveEnable);
	}

	private void OnNeedUpdateSundialTips(int ring, int socket)
	{
		string[] array = ((ring == 0) ? ringOneTips : ringTwoTips);
		string textStringId = array[socket % array.Length];
		UUIText text = GetText(4);
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}
}
