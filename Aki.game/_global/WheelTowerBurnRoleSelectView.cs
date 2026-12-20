using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerBurnRoleSelectView(UiViewInfo info) : UiViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBurnRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBurnRoleSelectView wheelTowerBurnRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				}
				wheelTowerBurnRoleSelectView.Data = wheelTowerBurnRoleSelectView.OpenParam as WheelTowerBurnRoleSelectData;
				if (wheelTowerBurnRoleSelectView.Data != null)
				{
					for (int i = 0; i < wheelTowerBurnRoleSelectView.Data.TeamLength; i++)
					{
						wheelTowerBurnRoleSelectView.CurrentSelectRoleList.Add((i < wheelTowerBurnRoleSelectView.Data.InitSelectRoleList.Count) ? wheelTowerBurnRoleSelectView.Data.InitSelectRoleList[i] : 0);
					}
					wheelTowerBurnRoleSelectView.Caption = new PopupCaptionItem();
					wheelTowerBurnRoleSelectView.MainPanel = new WheelTowerBurnRoleMainPanel();
					wheelTowerBurnRoleSelectView.MainPanel.ListPanel.GetSelectOrder = wheelTowerBurnRoleSelectView.GetSelectOrder;
					wheelTowerBurnRoleSelectView.MainPanel.ListPanel.OnClickRole = wheelTowerBurnRoleSelectView.OnClickRole;
					wheelTowerBurnRoleSelectView.InfoPanel = new WheelTowerRoleInfoPanel
					{
						IsBurnMode = true,
						OnClickConfirm = wheelTowerBurnRoleSelectView.OnClickConfirm
					};
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerBurnRoleSelectView.Caption.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBurnRoleSelectView.GetItem(0)).GetOwner()),
						wheelTowerBurnRoleSelectView.InfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBurnRoleSelectView.GetItem(3)).GetOwner()),
						wheelTowerBurnRoleSelectView.MainPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBurnRoleSelectView.GetItem(2)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01aa;
				}
				goto end_IL_000e;
				IL_01aa:
				val.GetResult();
				UUIItem? item = wheelTowerBurnRoleSelectView.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UiModel.Instance.NormalStack.Peek()?.AddChild(wheelTowerBurnRoleSelectView);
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

	private readonly List<int> CurrentSelectRoleList = new List<int>();

	private WheelTowerBurnRoleSelectData? Data;

	private PopupCaptionItem? Caption;

	private WheelTowerBurnRoleMainPanel? MainPanel;

	private WheelTowerRoleInfoPanel? InfoPanel;

	private LevelSequencePlayer? SequencePlayer;

	private int InfoRoleId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		Caption?.SetCloseCallBack(OnClickBack);
		Caption?.SetTitleIcon(UiResourceConfig.Instance.GetResourcePath("WheelTower_ActivityIcon"));
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		if (Data != null && MainPanel != null)
		{
			MainPanel.ListPanel.Refresh(Data);
			int num = CurrentSelectRoleList.Find((int roleId) => roleId != 0);
			RefreshInfoPanel((num != 0) ? num : MainPanel.ListPanel.FirstRoleId, isForce: true);
		}
	}

	private int GetSelectOrder(int roleId)
	{
		int num = CurrentSelectRoleList.IndexOf(roleId);
		if (num < 0)
		{
			return 0;
		}
		return num + 1;
	}

	private void OnClickRole(WheelTowerBurnRoleGridData gridData)
	{
		RoleDataBase role = gridData.GetRole();
		if (Data == null || role == null)
		{
			return;
		}
		int dataId = role.GetDataId();
		int num = CurrentSelectRoleList.IndexOf(dataId);
		if (num >= 0)
		{
			CurrentSelectRoleList[num] = 0;
		}
		else
		{
			if (Data.IfCanSelectCheck != null && !Data.IfCanSelectCheck(dataId, CurrentSelectRoleList.ToArray()))
			{
				return;
			}
			int num2 = CurrentSelectRoleList.IndexOf(0);
			if (num2 < 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("BossRushMaxLength");
				return;
			}
			CurrentSelectRoleList[num2] = dataId;
		}
		MainPanel?.ListPanel.OnlyRefreshScroll();
		RefreshInfoPanel(dataId);
	}

	private void RefreshInfoPanel(int roleId, bool isForce = false)
	{
		if (roleId != 0 && (roleId != InfoRoleId || isForce))
		{
			InfoRoleId = roleId;
			SequencePlayer?.PlayOrReplaySequenceByName("Switch");
			InfoPanel?.Refresh(roleId);
		}
	}

	private void OnClickConfirm()
	{
		if (Data == null)
		{
			return;
		}
		int[] array = CurrentSelectRoleList.ToArray();
		if (Data.CanConfirmFunc == null || Data.CanConfirmFunc(array))
		{
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int roleId = array[i];
				array2[i] = (RoleModel.Instance.IsRoleHasBranch(roleId) ? RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId) : 0);
			}
			Data.ConfirmCallBack?.Invoke(array, array2);
			CloseMe();
		}
	}

	private void OnClickBack()
	{
		Data?.BackCallBack?.Invoke();
		CloseMe();
	}
}
