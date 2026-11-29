using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RoleUniqueBuffView : BattleVisibleChildView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRoleTopBuff_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleUiRoleData roleData;

		public RoleUniqueBuffView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleUniqueBuffView roleUniqueBuffView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				}
				int? num2 = roleData.EntityHandle?.Id;
				if (num2.HasValue && !roleUniqueBuffView.RoleBarMap.ContainsKey(num2.Value) && !roleUniqueBuffView.NoRoleBarSet.Contains(num2.Value))
				{
					int creatureRoleId = roleData.CreatureRoleId;
					int baseRoleId = RoleConfig.Instance.GetBaseRoleId(creatureRoleId);
					if (RoleClassMap.TryGetValue(baseRoleId, out Type value))
					{
						TopBuffContainer topBuffContainer = (TopBuffContainer)Activator.CreateInstance(value);
						roleUniqueBuffView.RoleBarMap[num2.Value] = topBuffContainer;
						UniTask val2 = topBuffContainer.InitAsync(roleUniqueBuffView.RootItem, roleData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadRoleTopBuff_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					roleUniqueBuffView.NoRoleBarSet.Add(num2.Value);
				}
				goto end_IL_000e;
				IL_013d:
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

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, Type> RoleClassMap = new Dictionary<int, Type>
	{
		[1106] = typeof(TopBuffYouHu),
		[1307] = typeof(TopBuffBuLing)
	};

	private readonly BuffItemContainer BuffItemContainer = new BuffItemContainer();

	private BuffItem? ExceedTipItem;

	private int? EntityId;

	private TopBuffContainer? CurRoleBar;

	private readonly Dictionary<int, TopBuffContainer> RoleBarMap = new Dictionary<int, TopBuffContainer>();

	private readonly HashSet<int> NoRoleBarSet = new HashSet<int>();

	protected override void OnStart()
	{
		base.OnStart();
		InitChildType(EBattleUiChild.Ignore);
		InitExceedTipItem();
		int value = ConfigCommonParamById.GetIntConfig("RoleUniqueBuffItemCount").Value;
		BuffItemContainer.Init(RootItem, value, isSmallContainer: false, isPlayer: true, isRoleBuff: true, ExceedTipItem.GetRootItem());
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		Refresh(null);
		DestroyExceedTipItem();
		CurRoleBar = null;
		foreach (TopBuffContainer value in RoleBarMap.Values)
		{
			value.Destroy();
		}
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	private void InitExceedTipItem()
	{
		ExceedTipItem = new BuffItem((USceneComponent)(object)RootItem);
		ExceedTipItem.ActivateExceedTip();
	}

	private void DestroyExceedTipItem()
	{
		if (ExceedTipItem != null)
		{
			ExceedTipItem.DestroyCompatible();
			ExceedTipItem = null;
		}
	}

	public void Refresh(BattleUiRoleData? roleData)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		EntityId = (roleData?.EntityHandle?.Id).GetValueOrDefault();
		if (roleData != null)
		{
			BuffItemContainer.RefreshBuff(roleData.EntityHandle);
			UniTaskExtensions.Forget(LoadRoleTopBuff(roleData));
		}
		else
		{
			BuffItemContainer.ClearAll();
		}
		RefreshAllRoleTopBuffVisible();
	}

	public void Tick(float delta)
	{
		BuffItemContainer.Tick(delta);
		foreach (TopBuffContainer value in RoleBarMap.Values)
		{
			value.Tick(delta);
		}
	}

	public void AddBuff(GameplayCue buffCueConfig, int handleId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		BuffItemContainer.AddBuffByCue(buffCueConfig, handleId, playAnim: true);
	}

	public void RemoveBuff(GameplayCue buffCueConfig, int handleId)
	{
		BuffItemContainer.RemoveBuffByCue(in buffCueConfig, handleId, playAnim: true);
	}

	public void OnRemoveEntity(int entityId)
	{
		if (RoleBarMap.Remove(entityId, out TopBuffContainer value))
		{
			value.Destroy();
			if (CurRoleBar == value)
			{
				CurRoleBar = null;
			}
		}
		else
		{
			NoRoleBarSet.Remove(entityId);
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.BattleUiAllRoleDataChanged, (Action)OnFormationLoaded);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiAllRoleDataChanged, (Action)OnFormationLoaded);
	}

	private void OnFormationLoaded()
	{
		LoadAllRoleTopBuff();
		RefreshAllRoleTopBuffVisible();
	}

	private void LoadAllRoleTopBuff()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			int? num = teamItem.EntityHandle?.Id;
			if (num.HasValue)
			{
				BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(num.Value);
				if (roleData != null)
				{
					UniTaskExtensions.Forget(LoadRoleTopBuff(roleData));
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadRoleTopBuff_003Ed__21))]
	private UniTask LoadRoleTopBuff(BattleUiRoleData roleData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRoleTopBuff_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleData = roleData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRoleTopBuff_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllRoleTopBuffVisible()
	{
		foreach (var (num2, topBuffContainer2) in RoleBarMap)
		{
			if (num2 == EntityId)
			{
				topBuffContainer2.SetVisible(visible: true);
				CurRoleBar = topBuffContainer2;
			}
			else
			{
				topBuffContainer2.SetVisible(visible: false);
			}
		}
	}
}
