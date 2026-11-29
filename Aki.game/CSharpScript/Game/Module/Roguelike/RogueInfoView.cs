using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoView : UiViewBase
{
	private class ERogueInfoViewDefine
	{
		public const int TitleItem = 0;

		public const int ItemContentItem = 1;

		public const int ElementInfoItem = 2;

		public const int TabItem = 3;

		public const int ToggleOverview = 4;

		public const int ToggleToken = 5;

		public const int TokenItem = 6;

		public const int OverviewItem = 7;

		public const int EmptyItem = 8;

		public const int ToggleSpecial = 9;

		public const int SpecialItem = 10;

		public const int EmptyText = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueInfoView rogueInfoView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					rogueInfoView.RefreshViewModel();
					rogueInfoView.ElementPanel = new ElementPanel();
					rogueInfoView.TokenDetailPage = new RogueInfoViewTokenDetail();
					rogueInfoView.OverviewPage = new RogueInfoOverview();
					rogueInfoView.SpecialPage = new RogueInfoSpecialView();
					rogueInfoView.TopPanel = new TopPanel();
					val2 = rogueInfoView.ElementPanel.CreateThenShowByActorAsync(((UActorComponent)rogueInfoView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b6;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0227;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0298;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01b6:
					val.GetResult();
					val2 = rogueInfoView.TokenDetailPage.CreateByActorAsync(((UActorComponent)rogueInfoView.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0227;
					IL_00d3:
					val.GetResult();
					val2 = rogueInfoView.OverviewPage.CreateThenShowByActorAsync(((UActorComponent)rogueInfoView.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0144;
					IL_0298:
					val.GetResult();
					if (rogueInfoView.Vm.ShowCurrency)
					{
						val2 = rogueInfoView.TopPanel.RefreshCurrency(new List<int> { 80100000 });
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0144:
					val.GetResult();
					val2 = rogueInfoView.SpecialPage.CreateThenShowByActorAsync(((UActorComponent)rogueInfoView.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_01b6;
					IL_0227:
					val.GetResult();
					val2 = rogueInfoView.TopPanel.CreateThenShowByActorAsync(((UActorComponent)rogueInfoView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0298;
				}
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

	public TopPanel? TopPanel;

	public ElementPanel? ElementPanel;

	public RogueInfoViewTokenDetail? TokenDetailPage;

	public RogueInfoOverview? OverviewPage;

	private RogueInfoSpecialView? SpecialPage;

	private RogueInfoViewModel Vm;

	private int? CurSelectPageType;

	public RogueInfoView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnToggleOverview));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnToggleToken));
		num++;
		span2[num] = (9, new Action<EToggleState>(OnToggleSpecial));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RogueGainEntry, int>(EEventName.RoguelikeInfoSelectedToken, OnSelectedToken);
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)OnRoguelikeDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<RogueGainEntry, int>(EEventName.RoguelikeInfoSelectedToken, OnSelectedToken);
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)OnRoguelikeDataUpdate);
	}

	private void OnRoguelikeDataUpdate()
	{
		OverviewPage?.SetViewModel(Vm);
		TokenDetailPage?.SetViewModel(Vm);
		TokenDetailPage?.RefreshSelectedDetail();
		SpecialPage?.Refresh(Vm.SpecialEntryList);
	}

	private void OnSelectedToken(RogueGainEntry token, int index)
	{
		TokenDetailPage.OnSelected(token, index);
	}

	private void OnToggleOverview(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ChangePage(0);
		}
	}

	private void OnToggleToken(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ChangePage(1);
		}
	}

	private void OnToggleSpecial(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ChangePage(2);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		TopPanel.CloseCallback = () =>
		{
			CloseMe();
		};
		ElementPanel.Refresh(Vm.GetElementInfoList());
		OverviewPage.SetViewModel(Vm);
		TokenDetailPage.SetViewModel(Vm);
		SpecialPage.Refresh(Vm.SpecialEntryList);
		ERogueInfoViewPage defaultPage = Vm.DefaultPage;
		int toggleIdByPage = GetToggleIdByPage(defaultPage);
		GetExtendToggle(toggleIdByPage).SetToggleState((EToggleState)1, false, false, false);
		ChangePage((int)defaultPage);
	}

	private int GetToggleIdByPage(ERogueInfoViewPage page)
	{
		return page switch
		{
			ERogueInfoViewPage.Token => 5, 
			ERogueInfoViewPage.Special => 9, 
			_ => 4, 
		};
	}

	public void ChangePage(int page)
	{
		if (CurSelectPageType.HasValue)
		{
			if (CurSelectPageType == 0)
			{
				OverviewPage.UiViewSequence.PlaySequence("Close");
			}
			else if (CurSelectPageType == 1)
			{
				TokenDetailPage.UiViewSequence.PlaySequence("Close");
			}
			else
			{
				SpecialPage.UiViewSequence.PlaySequence("Close");
			}
		}
		TokenDetailPage.SetActive(page == 1);
		OverviewPage.SetActive(page == 0);
		SpecialPage.SetActive(page == 2);
		TokenDetailPage.Update(Vm.BuffEntryList);
		switch (page)
		{
		case 0:
			GetItem(8).SetUIActive(false);
			OverviewPage.UiViewSequence.PlaySequence("Start");
			break;
		case 1:
		{
			TokenDetailPage.UiViewSequence.PlaySequence("Start");
			bool flag = Vm.IsBuffEntryEmpty();
			GetItem(8).SetUIActive(flag);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "RogueNoTokenTips");
			if (!flag)
			{
				TokenDetailPage.SelectFirstGrid();
			}
			break;
		}
		default:
			SpecialPage.UiViewSequence.PlaySequence("Start");
			GetItem(8).SetUIActive(Vm.IsSpecialEntryEmpty());
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "RogueNoSpecialTips");
			break;
		}
	}

	private void RefreshViewModel()
	{
		if (OpenParam is RogueInfoViewModel vm)
		{
			Vm = vm;
		}
	}
}
