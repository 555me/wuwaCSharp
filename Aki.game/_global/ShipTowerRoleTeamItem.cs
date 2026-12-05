using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerRoleTeamItem : GridProxyAbstract<FormationData>
{
	private static class EChildType
	{
		public const int ToggleRoot = 0;

		public const int TxtTeamIndex = 1;

		public const int ItemRole1 = 2;

		public const int ItemRole2 = 3;

		public const int ItemRole3 = 4;

		public const int SpriteApplyAll = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerRoleTeamItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerRoleTeamItem shipTowerRoleTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)shipTowerRoleTeamItem).OnBeforeStartAsync();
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
				for (int i = 2; i <= 4; i++)
				{
					MediumItemGrid mediumItemGrid = new MediumItemGrid();
					mediumItemGrid.Initialize(((UActorComponent)shipTowerRoleTeamItem.GetItem(i)).GetOwner());
					mediumItemGrid.SetToggleInteractive(state: false);
					shipTowerRoleTeamItem.RoleList.Add(mediumItemGrid);
				}
				shipTowerRoleTeamItem.GetItemToggle().bLockStateOnSelect = false;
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

	private readonly List<MediumItemGrid> RoleList = new List<MediumItemGrid>();

	private FormationData ItemData;

	public Action<FormationData>? OnClickCallback;

	public ShipTowerStageData StageData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggleRoot)) };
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

	private UUIExtendToggle? GetItemToggle()
	{
		return GetExtendToggle(0);
	}

	private void OnClickToggleRoot(EToggleState state)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
	}

	public override void Refresh(FormationData data, bool isSelected, int gridIndex)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		bool flag = true;
		List<int> roleIdListWithTrial = data.GetRoleIdListWithTrial(includeTrial: false);
		for (int i = 0; i < RoleList.Count; i++)
		{
			int num = ((i < roleIdListWithTrial.Count) ? roleIdListWithTrial[i] : 0);
			MediumItemGrid mediumItemGrid = RoleList[i];
			if (num != 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
				ShipTowerRoleData allTeamRoleData = ShipTowerModel.Instance.GetAllTeamRoleData(num);
				FormationRoleData roleDataById2 = data.GetRoleDataById(num);
				int roleCurrentBranchIndex = RoleModel.Instance.GetRoleCurrentBranchIndex(num);
				CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
				characterMediumItemGrid.ItemConfigId = num;
				characterMediumItemGrid.SkinId = roleDataById2?.RoleSkinId ?? 0;
				characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
				characterMediumItemGrid.BottomTextParameter = new object[1] { roleDataById.GetLevelData().GetLevel() };
				RoleInfo roleConfig = roleDataById.GetRoleConfig();
				characterMediumItemGrid.ElementId = roleConfig.ElementId;
				characterMediumItemGrid.HalfAreaInfo = allTeamRoleData;
				characterMediumItemGrid.IsTrialRoleVisible = roleDataById.IsTrialRole();
				characterMediumItemGrid.SkillBranchIndex = ((roleCurrentBranchIndex > -1) ? new int?(roleCurrentBranchIndex) : ((int?)null));
				CharacterMediumItemGrid parameters = characterMediumItemGrid;
				mediumItemGrid.Apply(parameters);
				if (allTeamRoleData == null)
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
				mediumItemGrid.Apply(new OnlyEmptyItemGrid());
			}
		}
		GetText(1).SetText(data.FormationId.ToString(), true);
		if (flag)
		{
			List<int> roleIdList = data.RoleIdList;
			flag = false;
			for (int j = 0; j < StageData.TeamDataList.Count; j++)
			{
				List<int> roleIdListEdit = StageData.TeamDataList[j].GetRoleIdListEdit();
				if (roleIdListEdit.Count != roleIdList.Count)
				{
					continue;
				}
				bool flag2 = true;
				for (int k = 0; k < roleIdList.Count; k++)
				{
					if (roleIdListEdit[k] != roleIdList[k])
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					flag = true;
					break;
				}
			}
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		OnClickCallback?.Invoke(ItemData);
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}
}
