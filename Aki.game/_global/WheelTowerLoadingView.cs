using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerLoadingView : LoadingViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerLoadingView _003C_003E4__this;

		private int _003CselectedBuffId_003E5__2;

		private int _003CselectedRound_003E5__3;

		private bool _003CisAssistanceBuff_003E5__4;

		private List<WheelTowerLoadingTeamRoleItem> _003CroleItemList_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerLoadingView wheelTowerLoadingView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				List<int> selectedRoleList;
				WheelTowerAssistanceBurnRecord pendingAssistanceBurn;
				List<WheelTowerLoadingTeamRoleItem>.Enumerator enumerator;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)wheelTowerLoadingView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fb;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fb:
					val.GetResult();
					_003CroleItemList_003E5__5 = wheelTowerLoadingView._teamRoleLayout.GetLayoutItemList();
					list = new List<UniTask>();
					enumerator = _003CroleItemList_003E5__5.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WheelTowerLoadingTeamRoleItem current = enumerator.Current;
							current.SetUiActive(visibility: false);
							list.Add(current.RefreshRoleSkinAsync());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_007b:
					val.GetResult();
					wheelTowerLoadingView._captionItem = new PopupCaptionItem(wheelTowerLoadingView.GetItem(0));
					wheelTowerLoadingView._captionItem.SetHelpBtnActive(state: false);
					wheelTowerLoadingView._modeTitleItem = new WheelTowerModeTitleItem();
					wheelTowerLoadingView._buffInfoPanel = new WheelTowerLoadingBuffInfoPanel();
					wheelTowerLoadingView._teamRoleLayout = new GenericLayout<WheelTowerLoadingTeamRoleItem, int>((UUILayoutBase)(object)wheelTowerLoadingView.GetHorizontalLayout(3), wheelTowerLoadingView.InitTeamItem);
					_003CselectedBuffId_003E5__2 = WheelTowerModel.Instance.SelectedBuff;
					selectedRoleList = WheelTowerModel.Instance.SelectedRoleList;
					_003CselectedRound_003E5__3 = WheelTowerModel.Instance.SelectedRound;
					pendingAssistanceBurn = WheelTowerModel.Instance.GetPendingAssistanceBurn();
					_003CisAssistanceBuff_003E5__4 = _003CselectedBuffId_003E5__2 > 0 && pendingAssistanceBurn != null && pendingAssistanceBurn.BuffId == _003CselectedBuffId_003E5__2;
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerLoadingView._modeTitleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLoadingView.GetItem(1)).GetOwner()),
						wheelTowerLoadingView._buffInfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLoadingView.GetItem(2)).GetOwner()),
						wheelTowerLoadingView._teamRoleLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<int>(selectedRoleList.ToArray()))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_01fb;
				}
				val.GetResult();
				enumerator = _003CroleItemList_003E5__5.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetUiActive(visibility: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				wheelTowerLoadingView._modeTitleItem.Refresh(WheelTowerModel.Instance.EndlessMode);
				wheelTowerLoadingView._buffInfoPanel.Refresh(_003CselectedBuffId_003E5__2, _003CselectedRound_003E5__3, _003CisAssistanceBuff_003E5__4);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleItemList_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleItemList_003E5__5 = null;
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

	private PopupCaptionItem? _captionItem;

	private WheelTowerModeTitleItem? _modeTitleItem;

	private WheelTowerLoadingBuffInfoPanel? _buffInfoPanel;

	private GenericLayout<WheelTowerLoadingTeamRoleItem, int>? _teamRoleLayout;

	public WheelTowerLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private WheelTowerLoadingTeamRoleItem InitTeamItem()
	{
		return new WheelTowerLoadingTeamRoleItem();
	}

	protected override void UpdateProgressRate(float rate)
	{
		GetSprite(5).SetFillAmount(rate);
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(6, value);
	}
}
