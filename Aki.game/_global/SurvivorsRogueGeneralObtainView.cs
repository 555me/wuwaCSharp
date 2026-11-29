using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueGeneralObtainView : UiViewBase, ISurvivorsRogueCommandView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefresh_003Eb__28_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueGeneralObtainView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueGeneralObtainView survivorsRogueGeneralObtainView = _003C_003E4__this;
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
						goto IL_00dc;
					}
					if (survivorsRogueGeneralObtainView.OpenPromise == null)
					{
						goto IL_0084;
					}
					val2 = survivorsRogueGeneralObtainView.OpenPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CRefresh_003Eb__28_0_003Ed>(ref val2, ref this);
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
				goto IL_0084;
				IL_00dc:
				val.GetResult();
				goto end_IL_000e;
				IL_0084:
				UniTask val3 = survivorsRogueGeneralObtainView.RefreshAsync();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__28_0_003Ed>(ref val, ref this);
					return;
				}
				goto IL_00dc;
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueGeneralObtainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueGeneralObtainView survivorsRogueGeneralObtainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019a;
				}
				survivorsRogueGeneralObtainView.CommandIncId = (survivorsRogueGeneralObtainView.OpenParam as SurvivorsRogueCommandViewData).CommandIncId;
				UniTask val2;
				if (survivorsRogueGeneralObtainView.CommandIncId == 0)
				{
					Log.Instance.Error((ELogModule)293, (ELogAuthor)38, "[SurvivorsRogue] 界面打开时缺少CommandIncId", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					SurvivorsRogueCommandBase commandByIncId = SurvivorsRogueModel.Instance.CommandQueue.GetCommandByIncId(survivorsRogueGeneralObtainView.CommandIncId);
					if (commandByIncId != null)
					{
						survivorsRogueGeneralObtainView.Command = (SurvivorsRogueCommandBaseObtain)commandByIncId;
						List<UniTask> list = new List<UniTask>();
						survivorsRogueGeneralObtainView.CardList = new GenericLayout<SurvivorsRogueCardObtainItem, GoodsDetail>((UUILayoutBase)(object)survivorsRogueGeneralObtainView.GetHorizontalLayout(1), survivorsRogueGeneralObtainView.CreateCardItem, null, isRefreshAsync: true);
						survivorsRogueGeneralObtainView.BaseItem = new SurvivorsRogueViewBase();
						list.Add(survivorsRogueGeneralObtainView.BaseItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueGeneralObtainView.GetItem(0)).GetOwner()));
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0138;
					}
					survivorsRogueGeneralObtainView.CloseMe();
				}
				goto end_IL_000e;
				IL_019a:
				val.GetResult();
				if (survivorsRogueGeneralObtainView.Command.AfterDelete)
				{
					survivorsRogueGeneralObtainView.CloseMe();
				}
				else
				{
					survivorsRogueGeneralObtainView.Command.BindView(survivorsRogueGeneralObtainView);
					survivorsRogueGeneralObtainView.UiViewSequence.AddSequenceFinishEvent("Start", survivorsRogueGeneralObtainView.SeqStartFinished);
				}
				goto end_IL_000e;
				IL_0138:
				val.GetResult();
				val2 = survivorsRogueGeneralObtainView.RefreshAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_019a;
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
	private struct _003CRefreshAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueGeneralObtainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueGeneralObtainView survivorsRogueGeneralObtainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				}
				ISurvivorsObtainViewInfo viewInfo = survivorsRogueGeneralObtainView.Command.GetViewInfo();
				if (viewInfo != null)
				{
					survivorsRogueGeneralObtainView.ViewInfo = viewInfo;
					survivorsRogueGeneralObtainView.BaseItem.CaptionItem?.SetTitleByTextIdAndArgNew(viewInfo.CaptionId);
					survivorsRogueGeneralObtainView.BaseItem.SetMainTitle(viewInfo.TitleId);
					LguiUtil.Instance.SetLocalTextNew(survivorsRogueGeneralObtainView.GetText(4), viewInfo.ButtonId);
					UniTask val2 = survivorsRogueGeneralObtainView.CardList.RefreshByDataAsync(new List<GoodsDetail>(viewInfo.GoodsList));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00f5;
				}
				goto end_IL_000e;
				IL_00f5:
				val.GetResult();
				switch (survivorsRogueGeneralObtainView.ViewInfo.ChooseData.ObtainMode)
				{
				case ESurvivorsObtainMode.SingleSelect:
					survivorsRogueGeneralObtainView.SetConfirmButtonInteract(bInteractive: false);
					break;
				case ESurvivorsObtainMode.All:
					survivorsRogueGeneralObtainView.SetConfirmButtonInteract(bInteractive: true);
					break;
				}
				EventSystem.Instance.Emit(EEventName.SurvivorsRoguePopViewRefresh, (int)survivorsRogueGeneralObtainView.Command.Type);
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

	public int CommandIncId;

	public SurvivorsRogueCommandBaseObtain Command;

	protected GenericLayout<SurvivorsRogueCardObtainItem, GoodsDetail>? CardList;

	private SurvivorsRogueViewBase? BaseItem;

	private new ISurvivorsObtainViewInfo? ViewInfo;

	private int SelectIncId;

	public Action<int, bool>? OnGoodsSelected;

	public Action? OnSeqStartFinished;

	SurvivorsRogueCommandBase ISurvivorsRogueCommandView.Command => Command;

	int ISurvivorsRogueCommandView.CommandIncId => CommandIncId;

	public SurvivorsRogueGeneralObtainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickBtnConfirm)) };
	}

	public void CloseView()
	{
		CloseMe();
	}

	private void OnClickBtnConfirm()
	{
		if (ViewInfo == null)
		{
			return;
		}
		switch (ViewInfo.ChooseData.ObtainMode)
		{
		case ESurvivorsObtainMode.SingleSelect:
			Command.SelectIds = new List<int> { SelectIncId };
			break;
		case ESurvivorsObtainMode.All:
		{
			List<int> list = new List<int>();
			for (int i = 0; i < ViewInfo.GoodsList.Count; i++)
			{
				GoodsDetail val = ViewInfo.GoodsList[i];
				if (val.SurvivorsGainData != null)
				{
					list.Add(val.SurvivorsGainData.IncId);
				}
			}
			Command.SelectIds = list;
			break;
		}
		}
		Command.Execute();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreate()
	{
		EventSystem.Instance.Add(EEventName.SurvivorsRebindCommandView, (Delegate)new Action<int>(OnSurvivorsRebindCommandView));
	}

	protected override void OnAddEventListener()
	{
		if (!EventSystem.Instance.Has(EEventName.SurvivorsRebindCommandView, (Delegate)new Action<int>(OnSurvivorsRebindCommandView)))
		{
			EventSystem.Instance.Add(EEventName.SurvivorsRebindCommandView, (Delegate)new Action<int>(OnSurvivorsRebindCommandView));
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SurvivorsRebindCommandView, (Delegate)new Action<int>(OnSurvivorsRebindCommandView));
	}

	protected override void OnBeforeDestroy()
	{
		Command?.BindView(null);
	}

	private void SeqStartFinished(string s)
	{
		OnSeqStartFinished?.Invoke();
	}

	private SurvivorsRogueCardObtainItem CreateCardItem()
	{
		SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = new SurvivorsRogueCardObtainItem();
		survivorsRogueCardObtainItem.BindOnStateChangeCallback(OnStateChangeCallback);
		survivorsRogueCardObtainItem.BindOnCanExecuteChangeCallback(OnCanExecuteChangeCallback);
		return survivorsRogueCardObtainItem;
	}

	private void OnStateChangeCallback(ISurvivorsRogueCardBase data, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SetConfirmButtonInteract(bInteractive: true);
		}
		DeselectLast();
		if (ViewInfo.ChooseData.ObtainMode != ESurvivorsObtainMode.SingleSelect)
		{
			_ = 1;
			return;
		}
		SelectIncId = data.IncId.GetValueOrDefault();
		OnGoodsSelected?.Invoke(SelectIncId, arg2: true);
	}

	private void DeselectLast()
	{
		if (SelectIncId != 0)
		{
			CardList.GetLayoutItemByKey(SelectIncId)?.SetSelected(bSelected: false, bFireEvent: false, bForce: true);
			OnGoodsSelected?.Invoke(SelectIncId, arg2: false);
		}
		SelectIncId = 0;
	}

	private bool OnCanExecuteChangeCallback(ISurvivorsRogueCardBase data, EToggleState state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (ViewInfo == null)
		{
			return false;
		}
		return ViewInfo.ChooseData.ObtainMode switch
		{
			ESurvivorsObtainMode.SingleSelect => (int)state != 1, 
			ESurvivorsObtainMode.All => false, 
			_ => false, 
		};
	}

	private void SetConfirmButtonInteract(bool bInteractive)
	{
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(bInteractive);
	}

	private void OnSurvivorsRebindCommandView(int commandId)
	{
		SurvivorsRogueCommandBase commandByIncId = SurvivorsRogueModel.Instance.CommandQueue.GetCommandByIncId(commandId);
		if (commandByIncId == null)
		{
			return;
		}
		ESurvivorsRogueCommandType type = commandByIncId.Type;
		if ((uint)type <= 2u || type == ESurvivorsRogueCommandType.AdditionRewardGot)
		{
			Command.BindView(null);
			OnGoodsSelected = null;
			OnSeqStartFinished = null;
			CommandIncId = commandId;
			Command = (SurvivorsRogueCommandBaseObtain)commandByIncId;
			Refresh();
			Command.BindView(this);
			if (UiViewSequence.HasSequenceNameInPlaying("Switch"))
			{
				UiViewSequence.ReplaySequence("Switch");
			}
			else
			{
				UiViewSequence.PlaySequence("Switch");
			}
		}
	}

	public void Refresh()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("SurvivorsRogueGeneralObtainView.Refresh", [AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__28_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__28_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__28_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	public SurvivorsRogueRoleStatePanel? GetRoleStatePanel()
	{
		return BaseItem.RoleStatePanel;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__30))]
	private UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "WeaponEvolve")
		{
			List<SurvivorsRogueCardObtainItem> list = CardList?.GetLayoutItemList() ?? new List<SurvivorsRogueCardObtainItem>();
			for (int i = 0; i < list.Count; i++)
			{
				SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = list[i];
				if (survivorsRogueCardObtainItem.HasBondInfo())
				{
					return survivorsRogueCardObtainItem.GetGuideUiItemAndUiItemForShowEx(configParams);
				}
			}
		}
		return null;
	}
}
