using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushLevelDetailView : UiTabViewBase
{
	private enum EComponent
	{
		MonsterTexture,
		HelpBtn,
		LevelTipsText,
		BuffEntryItem1,
		BuffEntryItem2,
		TeamItem,
		LowLevelTipsText,
		ConfirmButton,
		ScoreText,
		UnFinishItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossRushLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossRushLevelDetailView bossRushLevelDetailView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				BuffEntry? buffEntryItem;
				AActor owner2;
				BuffEntry? buffEntryItem2;
				AActor owner3;
				switch (num)
				{
				default:
				{
					bossRushLevelDetailView.TeamItem = new TeamItem();
					bossRushLevelDetailView.TeamItem.BindOnSelectRoleCall(bossRushLevelDetailView.OnSelectTeamRole);
					TeamItem? teamItem = bossRushLevelDetailView.TeamItem;
					AActor owner = ((UActorComponent)bossRushLevelDetailView.GetItem(5)).GetOwner();
					val2 = teamItem.CreateByActorAsync((owner is AUIBaseActor) ? owner : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_013e:
					val.GetResult();
					bossRushLevelDetailView.BuffEntryItem2 = new BuffEntry();
					buffEntryItem = bossRushLevelDetailView.BuffEntryItem2;
					owner2 = ((UActorComponent)bossRushLevelDetailView.GetItem(4)).GetOwner();
					val2 = buffEntryItem.CreateByActorAsync((owner2 is AUIBaseActor) ? owner2 : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_00b1:
					val.GetResult();
					bossRushLevelDetailView.TeamItem.SetActive(visibility: true);
					bossRushLevelDetailView.BuffEntryItem1 = new BuffEntry();
					buffEntryItem2 = bossRushLevelDetailView.BuffEntryItem1;
					owner3 = ((UActorComponent)bossRushLevelDetailView.GetItem(3)).GetOwner();
					val2 = buffEntryItem2.CreateByActorAsync((owner3 is AUIBaseActor) ? owner3 : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_013e;
				}
				val.GetResult();
				bossRushLevelDetailView.BuffEntryItemArray.Add(bossRushLevelDetailView.BuffEntryItem1);
				bossRushLevelDetailView.BuffEntryItemArray.Add(bossRushLevelDetailView.BuffEntryItem2);
				for (int i = 0; i < bossRushLevelDetailView.BuffEntryItemArray.Count; i++)
				{
					bossRushLevelDetailView.BuffEntryItemArray[i].SlotIndex = i + 1;
					bossRushLevelDetailView.BuffEntryItemArray[i].SetActive(visibility: true);
				}
				bossRushLevelDetailView.LevelSequencePlayer = new LevelSequencePlayer(bossRushLevelDetailView.RootItem);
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

	private BossRushTeamInfo? CurrentTeamInfo;

	private TeamItem? TeamItem;

	private BuffEntry? BuffEntryItem1;

	private BuffEntry? BuffEntryItem2;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly List<BuffEntry> BuffEntryItemArray = new List<BuffEntry>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickHelpBtn)),
			(7, new Action(OnClickConfirmButton))
		};
	}

	private void OnClickHelpBtn()
	{
		if (CurrentTeamInfo != null && CurrentTeamInfo.GetCurrentSelectLevel() != null)
		{
			int instanceDungeonId = CurrentTeamInfo.GetCurrentSelectLevel().GetInstanceDungeonId();
			InstanceDungeonEntranceModel.Instance.SelectInstanceId = instanceDungeonId;
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, new InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam
			{
				InstanceId = instanceDungeonId,
				InfoType = null
			});
		}
	}

	private void OnClickConfirmButton()
	{
		if (CurrentTeamInfo == null || CurrentTeamInfo.LevelInfo == null)
		{
			return;
		}
		int instanceDungeonFormationNumb = CurrentTeamInfo.LevelInfo.GetInstanceDungeonFormationNumb();
		int num = 0;
		if (CurrentTeamInfo != null)
		{
			int[] currentTeamMembers = CurrentTeamInfo.GetCurrentTeamMembers();
			for (int i = 0; i < currentTeamMembers.Length; i++)
			{
				if (currentTeamMembers[i] != 0)
				{
					num++;
				}
			}
		}
		if (num == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushAtlestOneRole");
			return;
		}
		int num2 = 0;
		foreach (BuffEntry item in BuffEntryItemArray)
		{
			if (item.HaveBuff())
			{
				num2++;
			}
		}
		if (num2 < 2)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushBuffCountTips");
		}
		else if (instanceDungeonFormationNumb > num)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BossRushRoleLess);
			Action value = () =>
			{
				if (CurrentTeamInfo != null)
				{
					BossRushController.Instance.RequestStartBossRushByTeamData(CurrentTeamInfo);
				}
			};
			confirmBoxDataNew.FunctionMap.Add(2, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (CurrentTeamInfo != null)
		{
			BossRushController.Instance.RequestStartBossRushByTeamData(CurrentTeamInfo);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryShowAnimation()
	{
		string sequenceName = "Start";
		if (BossRushModel.Instance.PlayBackAnimation)
		{
			sequenceName = "ShowView";
		}
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
		BossRushModel.Instance.PlayBackAnimation = false;
	}

	private void OnSelectBuff()
	{
		RefreshBuffEntry();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnChangeBossRushBuff, (Action)OnSelectBuff);
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeBossRushBuff, (Action)OnSelectBuff);
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	private void OnRoleChangeEnd()
	{
		RoleModel instance = RoleModel.Instance;
		if (CurrentTeamInfo == null)
		{
			return;
		}
		int[] currentTeamMembers = CurrentTeamInfo.GetCurrentTeamMembers();
		for (int i = 0; i < currentTeamMembers.Length; i++)
		{
			int id = currentTeamMembers[i];
			int roleId = RoleModel.Instance.GetRoleDataById(id)?.GetRoleId() ?? 0;
			if (instance.IsMainRole(roleId))
			{
				CurrentTeamInfo.SetIndexTeamMembers(i, 0);
			}
		}
		OnSelectTeamRole();
	}

	protected override void OnBeforeShow()
	{
		CurrentTeamInfo = BossRushModel.Instance.CurrentTeamInfo;
		if (CurrentTeamInfo == null)
		{
			return;
		}
		int[] currentTeamMembers = CurrentTeamInfo.GetCurrentTeamMembers();
		foreach (int num in currentTeamMembers)
		{
			if (RoleModel.Instance.IsMainRole(num) && RoleModel.Instance.GetRoleInstanceById(num) == null)
			{
				CurrentTeamInfo.ClearTeamInfo();
				break;
			}
		}
		TryShowAnimation();
		RefreshMonsterInfo();
		RefreshLevelBossNumText();
		RefreshScore();
		RefreshLowLevelTips();
		RefreshTeamItem();
		RefreshBuffEntry();
	}

	private void OnSelectTeamRole()
	{
		RefreshLowLevelTips();
		RefreshTeamRole();
	}

	private void RefreshLowLevelTips()
	{
		if (CurrentTeamInfo != null)
		{
			bool ifLevelTooLow = CurrentTeamInfo.GetIfLevelTooLow();
			((UUIItem)GetText(6)).SetUIActive(ifLevelTooLow);
		}
	}

	private void RefreshMonsterInfo()
	{
		if (CurrentTeamInfo != null && CurrentTeamInfo.GetCurrentSelectLevel() != null)
		{
			BossRushLevelDetailInfo currentSelectLevel = CurrentTeamInfo.GetCurrentSelectLevel();
			SetTextureByPath(currentSelectLevel.GetBigMonsterTexturePath(), GetTexture(0), EUiViewName.BossRushMainView);
		}
	}

	private void RefreshLevelBossNumText()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		BossRushTeamInfo? currentTeamInfo = CurrentTeamInfo;
		if (currentTeamInfo == null)
		{
			return;
		}
		BossRushLevelDetailInfo? currentSelectLevel = currentTeamInfo.GetCurrentSelectLevel();
		if (currentSelectLevel == null || !currentSelectLevel.GetConfig().HasValue)
		{
			return;
		}
		BossRushTeamInfo? currentTeamInfo2 = CurrentTeamInfo;
		int? num;
		if (currentTeamInfo2 == null)
		{
			num = null;
		}
		else
		{
			BossRushLevelDetailInfo? currentSelectLevel2 = currentTeamInfo2.GetCurrentSelectLevel();
			if (currentSelectLevel2 == null)
			{
				num = null;
			}
			else
			{
				Nullable config = currentSelectLevel2.GetConfig();
				if (!config.HasValue)
				{
					num = null;
				}
				else
				{
					BossRushActivity valueOrDefault = config.GetValueOrDefault();
					num = valueOrDefault.BossCount;
				}
			}
		}
		int? num2 = num;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "BossRushNumTips", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
	}

	private void RefreshScore()
	{
		if (!(ActivityModel.Instance.GetActivityById(BossRushModel.Instance.CurrentSelectActivityId) is BossRushData bossRushData) || CurrentTeamInfo == null || CurrentTeamInfo.GetCurrentSelectLevel() == null)
		{
			return;
		}
		int? num = bossRushData.GetBossRushLevelDetailInfoById(CurrentTeamInfo.GetCurrentSelectLevel().GetInstanceDungeonId())?.GetScore();
		UUIText text = GetText(8);
		if (num.HasValue && num > 0)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (text != null)
			{
				int? num2 = num;
				text.SetText(num2.ToString() ?? "", true);
			}
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
	}

	private void RefreshTeamItem()
	{
		if (TeamItem != null && CurrentTeamInfo != null)
		{
			TeamItem.Refresh(CurrentTeamInfo);
		}
	}

	private void RefreshTeamRole()
	{
		if (TeamItem != null && CurrentTeamInfo != null)
		{
			TeamItem.RefreshTeamRole(CurrentTeamInfo);
		}
	}

	private void RefreshBuffEntry()
	{
		if (CurrentTeamInfo == null)
		{
			return;
		}
		List<BossRushBuffInfo> list = ((BossRushModel.Instance.CurrentSelectBuffTabName == EBuffTabName.Normal) ? CurrentTeamInfo.GetPrepareSelectBuff() : CurrentTeamInfo.GetPrepareSelectScoreBuff());
		for (int i = 0; i < list.Count; i++)
		{
			if (i < BuffEntryItemArray.Count)
			{
				BuffEntryItemArray[i].Refresh(list[i]);
			}
		}
	}
}
