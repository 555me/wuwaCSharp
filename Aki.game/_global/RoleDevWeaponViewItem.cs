using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevWeaponViewItem : UiPanelBase
{
	private enum EComponent
	{
		PlanWeaponDevelop,
		PlanWeaponRecommend
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevWeaponViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevWeaponViewItem CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.WeaponDevItem = new RoleDevWeaponDevItem();
					CS_0024_003C_003E8__locals10.WeaponRecommendItem = new RoleDevWeaponRecommendItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals10.WeaponDevItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals10.WeaponRecommendItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals10.WeaponDevItem.OnClickBtnSwitch = () =>
				{
					CS_0024_003C_003E8__locals10.SetType(ERoleDevWeaponTabType.WeaponRecommend);
				};
				CS_0024_003C_003E8__locals10.WeaponRecommendItem.OnClickBtnSwitch = () =>
				{
					CS_0024_003C_003E8__locals10.SetType(ERoleDevWeaponTabType.WeaponDev);
				};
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

	public UiBehaviorLevelSequence? UiViewSequence;

	private RoleDevWeaponDevItem? WeaponDevItem;

	private RoleDevWeaponRecommendItem? WeaponRecommendItem;

	private RoleDevWeaponViewItemDataBase? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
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

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	public void RefreshByData(RoleDevWeaponViewItemDataBase data)
	{
		Data = data;
		Refresh();
	}

	public void Refresh()
	{
		ERoleDevWeaponTabType tabType = Data.TabType;
		if (tabType == ERoleDevWeaponTabType.WeaponDev)
		{
			WeaponDevItem.Refresh(Data.DevItemData);
			GetItem(0).SetUIActive(true);
			GetItem(1).SetUIActive(false);
		}
		if (tabType == ERoleDevWeaponTabType.WeaponRecommend)
		{
			WeaponRecommendItem.Refresh(Data.RecommendItemData);
			GetItem(0).SetUIActive(false);
			GetItem(1).SetUIActive(true);
		}
	}

	public void SetType(ERoleDevWeaponTabType type)
	{
		Data.TabType = type;
		if (type == ERoleDevWeaponTabType.WeaponRecommend)
		{
			RoleDevController.Instance.LogRoleDevSubPageClick(Data.RoleId, ERoleDevMainPage.Weapon, ERoleDevSubPageButton.ViewRecommendedWeapons);
		}
		Refresh();
	}
}
