using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueSelectTokenView : UiViewBase
{
	private enum EWeeklyRogueSelectTokenDefine
	{
		Layout,
		BtnConfirm,
		BtnBack,
		BtnInfo,
		ToggleDesc,
		TxtToggleDesc,
		CaptionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueSelectTokenView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueSelectTokenView weeklyRogueSelectTokenView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0163;
					}
					weeklyRogueSelectTokenView.TokenLayout = new GenericLayout<WeeklyRogueTokenItem, RogueWeeklyEntry>((UUILayoutBase)(object)weeklyRogueSelectTokenView.GetHorizontalLayout(0), weeklyRogueSelectTokenView.CreateTokenItem);
					RogueWeeklyOption val2 = (RogueWeeklyOption)weeklyRogueSelectTokenView.OpenParam;
					weeklyRogueSelectTokenView.CaptionItem = new PopupCaptionItem();
					val3 = UniTask.WhenAll(new UniTask[2]
					{
						weeklyRogueSelectTokenView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)weeklyRogueSelectTokenView.GetItem(6)).GetOwner()),
						weeklyRogueSelectTokenView.TokenLayout.RefreshByDataAsync((IReadOnlyList<RogueWeeklyEntry>)val2.RogueWeeklyEntrys)
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				val3 = weeklyRogueSelectTokenView.CaptionItem.SetCurrencyItemList(new int[1] { 80100000 });
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0163;
				IL_0163:
				val.GetResult();
				((UUISelectableComponent)weeklyRogueSelectTokenView.GetButton(1)).SetSelfInteractive(false);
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

	private GenericLayout<WeeklyRogueTokenItem, RogueWeeklyEntry>? TokenLayout;

	private PopupCaptionItem? CaptionItem;

	public WeeklyRogueSelectTokenView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnBtnConfirm)),
			(2, new Action(OnBtnBack)),
			(3, new Action(OnBtnInfo)),
			(4, new Action<EToggleState>(OnToggleDesc))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(WeeklyRogueModel.Instance.DescMode == EDescModel.SIMPLE);
		GetExtendToggle(4).SetToggleState(val, false, false, false);
	}

	private WeeklyRogueTokenItem CreateTokenItem()
	{
		return new WeeklyRogueTokenItem
		{
			OnSelectedChange = OnSelectChange
		};
	}

	private void OnSelectChange(int? selectIndex)
	{
		if (!selectIndex.HasValue)
		{
			TokenLayout?.DeselectCurrentGridProxy();
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(false);
		}
		else
		{
			TokenLayout?.SelectGridProxy(selectIndex.Value);
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(true);
		}
	}

	private void OnBtnConfirm()
	{
		WeeklyRogueController.Instance.SelectOptionRequest();
		CloseMe();
	}

	private void OnBtnBack()
	{
		CloseMe();
	}

	private void OnBtnInfo()
	{
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueInfo);
	}

	private void OnToggleDesc(EToggleState toggleState)
	{
		WeeklyRogueModel.Instance.ChangeDescMode();
	}
}
