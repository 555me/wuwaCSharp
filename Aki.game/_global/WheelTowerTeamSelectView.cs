using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerTeamSelectView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerTeamSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerTeamSelectView wheelTowerTeamSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ef;
					}
					wheelTowerTeamSelectView._caption = new PopupCaptionItem();
					wheelTowerTeamSelectView._selectPanel = new WheelTowerTeamSelectMainPanel();
					wheelTowerTeamSelectView._infoPanel = new WheelTowerRoleInfoPanel();
					wheelTowerTeamSelectView._strPanel = new WheelTowerStrShowPanel();
					wheelTowerTeamSelectView._selectPanel.OnRoleSelect = wheelTowerTeamSelectView.OnRoleSelect;
					wheelTowerTeamSelectView._selectPanel.OnTeamSelect = wheelTowerTeamSelectView.OnTeamSelect;
					wheelTowerTeamSelectView._selectPanel.OnSelectModeChange = wheelTowerTeamSelectView.OnSelectModeChange;
					wheelTowerTeamSelectView._infoPanel.OnClickConfirm = wheelTowerTeamSelectView.OnClickConfirm;
					wheelTowerTeamSelectView._strPanel.OnClickConfirm = wheelTowerTeamSelectView.OnClickConfirm;
					WheelTowerModel.Instance.SelectToTmp();
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerTeamSelectView._caption.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectView.GetItem(0)).GetOwner()),
						wheelTowerTeamSelectView._infoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectView.GetItem(3)).GetOwner()),
						wheelTowerTeamSelectView._strPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectView.GetItem(4)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = wheelTowerTeamSelectView._selectPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectView.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_01ef;
				IL_01ef:
				val.GetResult();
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

	private PopupCaptionItem? _caption;

	private WheelTowerTeamSelectMainPanel? _selectPanel;

	private WheelTowerRoleInfoPanel? _infoPanel;

	private WheelTowerStrShowPanel? _strPanel;

	private LevelSequencePlayer? _seqPlayer;

	public WheelTowerTeamSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		ComponentRegisterInfos = list;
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
		_caption?.SetCloseCallBack(CloseSelf);
		_caption?.SetTitleIcon(UiResourceConfig.Instance.GetResourcePath("WheelTower_ActivityIcon"));
		_seqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		_selectPanel?.RefreshPanel();
		RefreshInfoPanel(WheelTowerModel.Instance.TmpSelectRoleId, force: true);
	}

	protected override void OnBeforeDestroy()
	{
		_seqPlayer?.Clear();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "RoleTab")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = _selectPanel?.GetTabItem(index);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	private void OnRoleSelect(int roleId)
	{
		if (WheelTowerModel.Instance.IsRoleUsedBySpecialBuff(roleId))
		{
			RefreshInfoPanel(roleId);
			return;
		}
		bool force = WheelTowerModel.Instance.SelectedRoleList.Count == 0;
		int realRoleId = WheelTowerModel.Instance.GetRealRoleId(roleId);
		if (realRoleId != 0 && WheelTowerModel.Instance.IsSelectRole(realRoleId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerTemplateReplaceConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				WheelTowerModel.Instance.TryAddOrDeleteRole(realRoleId);
				WheelTowerModel.Instance.TryAddOrDeleteRole(roleId);
				_selectPanel?.RefreshPanel();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			RefreshInfoPanel(roleId, force);
		}
		else
		{
			int templateRoleId = WheelTowerModel.Instance.GetTemplateRoleId(roleId);
			if (templateRoleId != 0 && WheelTowerModel.Instance.IsSelectRole(templateRoleId))
			{
				WheelTowerModel.Instance.TryAddOrDeleteRole(templateRoleId);
			}
			WheelTowerModel.Instance.TryAddOrDeleteRole(roleId);
			RefreshInfoPanel(roleId, force);
		}
	}

	private void OnTeamSelect(int teamId)
	{
		int teamMaxRoleCount = WheelTowerModel.Instance.GetTeamMaxRoleCount();
		List<int> list = new List<int>(teamMaxRoleCount);
		for (int i = 0; i < teamMaxRoleCount; i++)
		{
			list.Add(0);
		}
		FormationData? formationData = FormationModel.Instance.GetFormationData(teamId);
		int num = 0;
		foreach (KeyValuePair<int, FormationRoleData> item in formationData?.GetRoleDataMapWithTrial(includeTrial: false) ?? new Dictionary<int, FormationRoleData>())
		{
			list[num] = item.Value.ConfigId;
			num++;
		}
		foreach (int value in WheelTowerModel.Instance.TmpSelectedRoleMap.Values)
		{
			int roleCurrentBranchId = RoleModel.Instance.GetRoleCurrentBranchId(value);
			if (roleCurrentBranchId > 0)
			{
				RoleModel.Instance.SetRoleSkillBranchGamePlayCache(value, roleCurrentBranchId, ESkillBranchCacheType.WheelTower);
			}
		}
		List<int> list2 = new List<int>();
		foreach (int item2 in list)
		{
			if (item2 > 0)
			{
				list2.Add(item2);
			}
		}
		WheelTowerModel.Instance.SetTmpSelectRoleList(list2);
		_strPanel?.Refresh();
	}

	private void OnSelectModeChange(ESelectMode selectMode, int roleId)
	{
		RefreshInfoPanel(roleId, force: true);
		_strPanel?.Refresh();
		_strPanel?.SetUiActive(selectMode == ESelectMode.Team);
		_infoPanel?.SetUiActive(selectMode != ESelectMode.Team);
	}

	private void RefreshInfoPanel(int roleId, bool force = false)
	{
		_infoPanel?.RefreshLeftBtn();
		if ((roleId != WheelTowerModel.Instance.TmpSelectRoleId && roleId > 0) || force)
		{
			_seqPlayer?.PlayOrReplaySequenceByName("Switch");
			_infoPanel?.Refresh(roleId);
		}
	}

	private void OnClickConfirm()
	{
		WheelTowerModel.Instance.TmpToSelect();
		CloseMe();
	}
}
