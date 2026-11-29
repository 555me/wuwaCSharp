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

public class BabelTowerPreTeamItem : GridProxyAbstract<FormationData>
{
	private class EChildType
	{
		public const int ToggleRoot = 0;

		public const int TxtTeamIndex = 1;

		public const int ItemRole1 = 2;

		public const int ItemRole2 = 3;

		public const int ItemRole3 = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerPreTeamItem _003C_003E4__this;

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
			BabelTowerPreTeamItem babelTowerPreTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)babelTowerPreTeamItem).OnBeforeStartAsync();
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
					mediumItemGrid.Initialize(((UActorComponent)babelTowerPreTeamItem.GetItem(i)).GetOwner());
					mediumItemGrid.SetToggleInteractive(state: false);
					babelTowerPreTeamItem.RoleList.Add(mediumItemGrid);
					babelTowerPreTeamItem.HasCharacter.Add(item: false);
				}
				babelTowerPreTeamItem.GetItemToggle().bLockStateOnSelect = false;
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

	private readonly List<bool> HasCharacter = new List<bool>();

	private FormationData ItemData;

	public Action<FormationData, int>? OnClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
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

	public override void Refresh(FormationData data, bool isSelected, int gridIndex)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		List<int> roleIdListWithTrial = data.GetRoleIdListWithTrial(includeTrial: false);
		for (int i = 0; i < RoleList.Count; i++)
		{
			MediumItemGrid mediumItemGrid = RoleList[i];
			int num = ((i < roleIdListWithTrial.Count) ? roleIdListWithTrial[i] : 0);
			HasCharacter[i] = num != 0;
			if (num != 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
				bool flag = isSelected && HasCharacter[i];
				int roleSkillBranchIndexInGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInGamePlay(num, ESkillBranchCacheType.Normal);
				CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
				characterMediumItemGrid.ItemConfigId = num;
				characterMediumItemGrid.SkinId = data.GetRoleDataById(num)?.RoleSkinId ?? 0;
				characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
				characterMediumItemGrid.BottomTextParameter = new object[1] { roleDataById.GetLevelData().GetLevel() };
				RoleInfo roleConfig = roleDataById.GetRoleConfig();
				characterMediumItemGrid.ElementId = roleConfig.ElementId;
				characterMediumItemGrid.IsTrialRoleVisible = roleDataById.IsTrialRole();
				characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInGamePlay > -1) ? new int?(roleSkillBranchIndexInGamePlay) : ((int?)null));
				CharacterMediumItemGrid parameters = characterMediumItemGrid;
				mediumItemGrid.Apply(parameters);
				mediumItemGrid.GetItemGridExtendToggle().SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
			}
			else
			{
				mediumItemGrid.Apply(new OnlyEmptyItemGrid());
			}
		}
		GetText(1).SetText(data.FormationId.ToString(), true);
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		OnClickCallback?.Invoke(ItemData, GridIndex);
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public void ForceSetSelected(bool selected)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
	}
}
