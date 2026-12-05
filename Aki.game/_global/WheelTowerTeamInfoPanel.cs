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

public class WheelTowerTeamInfoPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerTeamInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerTeamInfoPanel wheelTowerTeamInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					bool endlessMode = WheelTowerModel.Instance.EndlessMode;
					UUITexture texture = wheelTowerTeamInfoPanel.GetTexture(8);
					if (texture != null)
					{
						bool flag = endlessMode;
						Nullable val = ((UUIItem)texture).changeColor;
						((UUIItem)texture).SetChangeColor(flag, ref val);
					}
					UUITexture texture2 = wheelTowerTeamInfoPanel.GetTexture(9);
					if (texture2 != null)
					{
						bool flag2 = endlessMode;
						Nullable val = ((UUIItem)texture2).changeColor;
						((UUIItem)texture2).SetChangeColor(flag2, ref val);
					}
					wheelTowerTeamInfoPanel.RoleIconLayout = new GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>((UUILayoutBase)(object)wheelTowerTeamInfoPanel.GetHorizontalLayout(4), () => new WheelTowerRoleItem());
					wheelTowerTeamInfoPanel.BuffItem = new WheelTowerSmallBuffItem();
					UniTask val2 = wheelTowerTeamInfoPanel.BuffItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamInfoPanel.GetItem(6)).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val3, ref this);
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

	private WheelTowerSmallBuffItem? BuffItem;

	private GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>? RoleIconLayout;

	public Action? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnRecommendBtnClick));
		num++;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRoleList(List<RoleDataWithBranch> roleDataList)
	{
		RoleIconLayout?.RefreshByData(roleDataList);
		List<IConflictInfo> list = WheelTowerModel.Instance.CheckCurrentSelectConflict();
		bool uIActive = false;
		foreach (IConflictInfo item2 in list)
		{
			if (WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(item2.RoleId) > 0)
			{
				uIActive = true;
				break;
			}
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public void RefreshBuff(int buffId)
	{
		BuffItem?.Refresh(buffId);
	}

	protected override void OnBeforeShow()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		int num = WheelTowerModel.Instance.SelectedRound + 1;
		string text = ((num / 10 > 0) ? $"{num}" : $"0{num}");
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}

	private void OnRecommendBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerRecommendView);
	}
}
