using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarContainer : BattleVisibleChildView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSpecialEnergyBar_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleUiRoleData roleData;

		public SpecialEnergyBarContainer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarContainer specialEnergyBarContainer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f7;
				}
				int? num2 = roleData.EntityHandle?.Id;
				if (num2.HasValue && !specialEnergyBarContainer.RoleBarMap.ContainsKey(num2.Value))
				{
					RoleSpecialEnergyBar roleSpecialEnergyBar = new RoleSpecialEnergyBar();
					specialEnergyBarContainer.RoleBarMap[num2.Value] = roleSpecialEnergyBar;
					UUIItem parentItem = specialEnergyBarContainer.RootItem;
					if (roleData.IsPhantom())
					{
						parentItem = specialEnergyBarContainer.PhantomContainer;
					}
					UniTask val2 = roleSpecialEnergyBar.InitAsync(parentItem, roleData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSpecialEnergyBar_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00f7;
				}
				goto end_IL_000e;
				IL_00f7:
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

	private UUIItem? PhantomContainer;

	private int EntityId;

	private RoleSpecialEnergyBar? CurRoleBar;

	private readonly Dictionary<int, RoleSpecialEnergyBar> RoleBarMap = new Dictionary<int, RoleSpecialEnergyBar>();

	private readonly MotorcycleSpecialEnergyBar MotorcycleSpecialEnergyBar = new MotorcycleSpecialEnergyBar();

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.Ignore);
		PhantomContainer = (UUIItem?)((param is UUIItem) ? param : null);
		EntityId = SceneTeamModel.Instance.GetCurrentEntity?.Id ?? 0;
		LoadAllSpecialEnergyBar();
		MotorcycleSpecialEnergyBar.Init(RootItem, OnEnergyBarEnableChange);
		RefreshAllSpecialEnergyBarVisible();
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		CurRoleBar = null;
		foreach (RoleSpecialEnergyBar value in RoleBarMap.Values)
		{
			value.Destroy();
		}
		MotorcycleSpecialEnergyBar.Destroy();
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	public void Tick(float delta)
	{
		foreach (RoleSpecialEnergyBar value in RoleBarMap.Values)
		{
			value.Tick(delta);
		}
		MotorcycleSpecialEnergyBar.Tick(delta);
	}

	public void OnChangeRole(BattleUiRoleData? roleData)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		EntityId = (roleData?.EntityHandle?.Id).GetValueOrDefault();
		if (EntityId != 0)
		{
			if (BattleUiModel.Instance.SpecialEnergyBarData.IsSpecialEnergyBarEditorModeOpen && RoleBarMap.TryGetValue(EntityId, out RoleSpecialEnergyBar value))
			{
				value.Destroy();
				RoleBarMap.Remove(EntityId);
			}
			UniTaskExtensions.Forget(LoadSpecialEnergyBar(roleData));
		}
		RefreshAllSpecialEnergyBarVisible();
	}

	public void OnRemoveEntity(int entityId)
	{
		if (RoleBarMap.Remove(entityId, out RoleSpecialEnergyBar value))
		{
			value.Destroy();
			if (CurRoleBar == value)
			{
				CurRoleBar = null;
			}
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.BattleUiAllRoleDataChanged, (Action)OnFormationLoaded);
		MotorcycleSpecialEnergyBar.AddEvents();
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiAllRoleDataChanged, (Action)OnFormationLoaded);
		MotorcycleSpecialEnergyBar.RemoveEvents();
	}

	private void OnFormationLoaded()
	{
		LoadAllSpecialEnergyBar();
		RefreshAllSpecialEnergyBarVisible();
	}

	private void LoadAllSpecialEnergyBar()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			int? num = teamItem.EntityHandle?.Id;
			if (num.HasValue)
			{
				BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(num.Value);
				if (roleData != null)
				{
					UniTaskExtensions.Forget(LoadSpecialEnergyBar(roleData));
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSpecialEnergyBar_003Ed__15))]
	private UniTask LoadSpecialEnergyBar(BattleUiRoleData roleData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpecialEnergyBar_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleData = roleData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpecialEnergyBar_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllSpecialEnergyBarVisible()
	{
		foreach (var (num2, roleSpecialEnergyBar2) in RoleBarMap)
		{
			if (num2 == EntityId && !MotorcycleSpecialEnergyBar.IsEnable())
			{
				roleSpecialEnergyBar2.SetVisible(visible: true);
				CurRoleBar = roleSpecialEnergyBar2;
			}
			else
			{
				roleSpecialEnergyBar2.SetVisible(visible: false);
			}
		}
	}

	private void OnEnergyBarEnableChange()
	{
		RefreshAllSpecialEnergyBarVisible();
	}
}
