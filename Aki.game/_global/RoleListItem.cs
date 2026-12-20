using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleListItem : GridProxyAbstract<RoleListItemData>
{
	private enum ERoleListItemDefine
	{
		Toggle,
		RoleIconItem,
		PositionItem,
		PositionText,
		TrialItem,
		TeamItem,
		RedDotItem,
		IsNewItem,
		TrialSprite,
		ItemWarning,
		DevelopItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleListItem roleListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = roleListItem.GetItem(1);
					roleListItem.RoleIconItem = new RoleIconItem();
					UniTask val = roleListItem.RoleIconItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private const int ROLE_MAX_POSITION = 4;

	protected int DataId;

	public RoleIconItem? RoleIconItem;

	public Action<int>? ToggleCallBack;

	public Func<int, bool>? CanToggleExecuteChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleCallBackInternal)) };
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

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChangeInternal);
		}
	}

	private void ToggleCallBackInternal(EToggleState toggleState)
	{
		if (ToggleCallBack != null)
		{
			ToggleCallBack(GridIndex);
		}
	}

	public bool CanToggleExecuteChangeInternal()
	{
		if (CanToggleExecuteChange == null)
		{
			return true;
		}
		return CanToggleExecuteChange(GridIndex);
	}

	private void UpdateRoleItem(RoleDataBase roleInstance, bool needTrial = true)
	{
		RoleIconItem.Refresh(roleInstance);
		UUISprite sprite = GetSprite(8);
		GetItem(4).SetUIActive(false);
		if (needTrial && roleInstance.IsTrialRole())
		{
			string trailRoleLabelIconById = RoleUtils.GetTrailRoleLabelIconById(DataId);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(trailRoleLabelIconById);
			SetSpriteByPath(resourcePath, sprite, setSize: false);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
		}
		else if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	private void UpdateRoleTeamItem(RoleListItemData data)
	{
		int dataId = DataId;
		switch (data.TeamPositionType)
		{
		case ETeamPositionType.EditFormation:
			UpdateRoleTeamEditFormation(dataId);
			break;
		case ETeamPositionType.RoleSelect:
			UpdateRoleTeamRoleSelect(dataId);
			break;
		default:
			UpdateRoleTeamNormal(dataId);
			break;
		}
	}

	private void UpdateRoleTeamNormal(int roleId)
	{
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		SceneTeamItem sceneTeamItem = null;
		int val = 1;
		for (int i = 0; i < teamNormalRoleItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem2 = teamNormalRoleItems[i];
			if (sceneTeamItem2.GetConfigId == roleId)
			{
				sceneTeamItem = sceneTeamItem2;
				val = i + 1;
			}
		}
		if (sceneTeamItem == null)
		{
			SetRoleTeamItemRes();
			return;
		}
		int pos = Math.Min(val, 4);
		SetRoleTeamItemRes(pos);
	}

	private void UpdateRoleTeamEditFormation(int roleId)
	{
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(roleId);
		if (roleIndex <= 0)
		{
			SetRoleTeamItemRes();
			return;
		}
		int pos = (int)Math.Ceiling((double)roleIndex / 3.0);
		SetRoleTeamItemRes(pos, setSize: true);
	}

	private void UpdateRoleTeamRoleSelect(int roleId)
	{
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(roleId);
		if (roleIndex <= 0)
		{
			SetRoleTeamItemRes();
		}
		else
		{
			SetRoleTeamItemRes(roleIndex, setSize: true);
		}
	}

	private void UpdateIsNewRole()
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(DataId);
		GetItem(7).SetUIActive(roleDataById.GetIsNew() && !IsDevelopTarget());
	}

	private bool IsDevelopTarget()
	{
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (devTargetRoleId > 0)
		{
			return DataId == devTargetRoleId;
		}
		return false;
	}

	private void UpdateDevelopItem()
	{
		GetItem(10).SetUIActive(IsDevelopTarget());
	}

	private void UpdateWarningItem(RoleListItemData data)
	{
		if (data.Source == ERoleViewSource.WheelTower)
		{
			IConflictInfo conflictInfo = WheelTowerModel.Instance.CheckConflict(data.RoleDataId);
			GetItem(9).SetUIActive(conflictInfo != null);
		}
		else
		{
			GetItem(9).SetUIActive(false);
		}
	}

	private void SetRoleTeamItemRes(int pos = 0, bool setSize = false)
	{
		bool flag = pos > 0;
		GetItem(2).SetUIActive(flag);
		GetItem(5).SetUIActive(flag);
		if (flag)
		{
			GetText(3).text = $"0{pos}";
		}
	}

	public UUIItem? GetRedDotItem()
	{
		return GetItem(6);
	}

	public void SetToggleState(EToggleState state, bool force = false)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (force)
		{
			extendToggle.SetToggleStateForce(state, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState(state, false, false, false);
		}
	}

	public override void Refresh(RoleListItemData data, bool isSelected, int gridIndex)
	{
		DataId = data.RoleDataId;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(DataId);
		UpdateRoleItem(roleDataById, data.NeedShowTrial);
		UpdateRoleTeamItem(data);
		UpdateIsNewRole();
		UpdateDevelopItem();
		UpdateWarningItem(data);
		if (data.NeedRedDot)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RoleSystemRoleList, GetRedDotItem(), null, DataId);
		}
		else
		{
			GetRedDotItem().SetUIActive(false);
		}
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState((EToggleState)1, force: true);
		TryRemoveRoleNewFlag(DataId);
		UpdateIsNewRole();
		RoleIconItem?.PlaySelectSequence();
	}

	private void TryRemoveRoleNewFlag(int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById != null && roleDataById.TryRemoveNewFlag())
		{
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RoleDataItem);
			EventSystem.Instance.Emit(EEventName.RoleSelectionListUpdate);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState((EToggleState)0, force: true);
		RoleIconItem?.StopSelectSequence();
	}

	public UUIExtendToggle GetToggleForGuide()
	{
		return GetExtendToggle(0);
	}
}
