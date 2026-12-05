using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

		private List<WheelTowerLoadingTeamRoleItem> _003CroleItemList_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerLoadingView wheelTowerLoadingView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				List<int> selectedRoleList;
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
					goto IL_01ca;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ca:
					val.GetResult();
					_003CroleItemList_003E5__4 = wheelTowerLoadingView.TeamRoleLayout.GetLayoutItemList();
					list = new List<UniTask>();
					enumerator = _003CroleItemList_003E5__4.GetEnumerator();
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
					wheelTowerLoadingView.CaptionItem = new PopupCaptionItem(wheelTowerLoadingView.GetItem(0));
					wheelTowerLoadingView.CaptionItem.SetHelpBtnActive(state: false);
					wheelTowerLoadingView.ModeTitleItem = new WheelTowerModeTitleItem();
					wheelTowerLoadingView.BuffInfoPanel = new WheelTowerLoadingBuffInfoPanel();
					wheelTowerLoadingView.TeamRoleLayout = new GenericLayout<WheelTowerLoadingTeamRoleItem, int>((UUILayoutBase)(object)wheelTowerLoadingView.GetHorizontalLayout(3), wheelTowerLoadingView.InitTeamItem);
					_003CselectedBuffId_003E5__2 = WheelTowerModel.Instance.SelectedBuff;
					selectedRoleList = WheelTowerModel.Instance.SelectedRoleList;
					_003CselectedRound_003E5__3 = WheelTowerModel.Instance.SelectedRound;
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerLoadingView.ModeTitleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLoadingView.GetItem(1)).GetOwner()),
						wheelTowerLoadingView.BuffInfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLoadingView.GetItem(2)).GetOwner()),
						wheelTowerLoadingView.TeamRoleLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<int>(selectedRoleList.ToArray()))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_01ca;
				}
				val.GetResult();
				enumerator = _003CroleItemList_003E5__4.GetEnumerator();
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
				wheelTowerLoadingView.ModeTitleItem.Refresh(WheelTowerModel.Instance.EndlessMode);
				wheelTowerLoadingView.BuffInfoPanel.Refresh(_003CselectedBuffId_003E5__2, _003CselectedRound_003E5__3);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleItemList_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleItemList_003E5__4 = null;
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

	private PopupCaptionItem? CaptionItem;

	private WheelTowerModeTitleItem? ModeTitleItem;

	private WheelTowerLoadingBuffInfoPanel? BuffInfoPanel;

	private GenericLayout<WheelTowerLoadingTeamRoleItem, int>? TeamRoleLayout;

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
