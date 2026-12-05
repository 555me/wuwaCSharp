using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingTeamPanel : UiPanelBase
{
	private enum EDefine
	{
		Btn,
		TxtLevel,
		TxtFetter,
		ElementItem1,
		ElementItem2,
		PanelRole,
		RoleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingTeamPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingTeamPanel bossPilingTeamPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					bossPilingTeamPanel.Element1 = new BossPilingFetterItem();
					list.Add(bossPilingTeamPanel.Element1.CreateThenShowByActorAsync(((UActorComponent)bossPilingTeamPanel.GetItem(3)).GetOwner()));
					bossPilingTeamPanel.Element2 = new BossPilingFetterItem();
					list.Add(bossPilingTeamPanel.Element2.CreateThenShowByActorAsync(((UActorComponent)bossPilingTeamPanel.GetItem(4)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				bossPilingTeamPanel.Layout = new GenericLayout<BossPilingRoleItem, BossPilingTeamRoleInfo>((UUILayoutBase)(object)bossPilingTeamPanel.GetHorizontalLayout(5), bossPilingTeamPanel.CreateItem);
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

	protected GenericLayout<BossPilingRoleItem, BossPilingTeamRoleInfo> Layout;

	protected BossPilingFetterItem Element1;

	protected BossPilingFetterItem Element2;

	protected List<int> RoleData = new List<int>();

	protected HashSet<int> TagChangeRoleSet = new HashSet<int>();

	protected List<int> TagData = new List<int>();

	protected int LevelId;

	public BossPilingTeamPanel(int levelId)
	{
		LevelId = levelId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedBtn));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BossPilingLevels value = BossPilingConfig.Instance.GetLevelInfo(LevelId).Value;
		if (value.RecommendFetter().Length != 0)
		{
			Element1?.SetUiActive(visibility: true);
			Element1?.Refresh(value.RecommendFetter()[0]);
		}
		else
		{
			Element1?.SetUiActive(visibility: false);
		}
		if (value.RecommendFetter().Length > 1)
		{
			Element2?.SetUiActive(visibility: true);
			Element2?.Refresh(value.RecommendFetter()[1]);
		}
		else
		{
			Element2?.SetUiActive(visibility: false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BossPilingActivity_DungeonDetail13", new _003C_003Ez__ReadOnlySingleElementList<object>(value.RecommendLevel));
		BossPilingLevelInfo levelInfo = BossPilingModel.Instance.GetActivityData().GetLevelInfo(LevelId);
		RoleData = new List<int>(levelInfo.SelectedRoleIds);
		for (int i = RoleData.Count; i < 3; i++)
		{
			RoleData.Add(0);
		}
		TagData = new List<int>(levelInfo.SelectedTagBranchIds);
		for (int j = TagData.Count; j < 3; j++)
		{
			TagData.Add(0);
		}
		RefreshRoleList();
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleTagChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleTagChange);
	}

	public (List<int>, List<int>) GetTeamListResult()
	{
		return (RoleData, TagData);
	}

	protected void RefreshRoleList()
	{
		List<BossPilingTeamRoleInfo> list = new List<BossPilingTeamRoleInfo>();
		for (int i = 0; i < RoleData.Count; i++)
		{
			BossPilingTeamRoleInfo item = new BossPilingTeamRoleInfo
			{
				RoleId = RoleData[i],
				TagId = TagData[i]
			};
			list.Add(item);
		}
		Layout.RefreshByData(list);
	}

	private BossPilingRoleItem CreateItem()
	{
		return new BossPilingRoleItem
		{
			OnClickedCb = OnClickedCb
		};
	}

	private MultiTeamRoleSelectData GetSelectViewData()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		BossPilingLevels value = BossPilingConfig.Instance.GetLevelInfo(LevelId).Value;
		InstanceDungeon value2 = InstanceDungeonConfig.Instance.GetConfig(value.InstIds()[0]).Value;
		int fightFormationId = value2.FightFormationId;
		FightFormation value3 = FormationConfig.Instance.GetFightFormationConfig(fightFormationId).Value;
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (roleInstance.GetRoleId() != 0)
			{
				MultiTeamRoleGridData item = MultiTeamRoleGridData.Phrase(roleInstance, isRecommend: false, Array.IndexOf(value3.RecommendFormation(), roleInstance.GetRoleId()) >= 0);
				list.Add(item);
			}
		}
		List<MultiTeamRoleGridData> list2 = new List<MultiTeamRoleGridData>();
		foreach (int item4 in value3.TrialRoleIter())
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(item4);
			RoleModel instance = RoleModel.Instance;
			TrialRoleInfo value4 = trialRoleConfigByGroupId.Value;
			RoleDataBase roleDataById = instance.GetRoleDataById(value4.Id);
			if (roleDataById != null)
			{
				list2.Add(MultiTeamRoleGridData.Phrase(roleDataById, isRecommend: false, isHighlight: false));
			}
		}
		MultiTeamRoleData item2 = MultiTeamRoleData.Phrase("BossRushNormalRole", list);
		List<MultiTeamRoleData> list3 = new List<MultiTeamRoleData>();
		if (list2.Count > 0)
		{
			MultiTeamRoleData item3 = MultiTeamRoleData.Phrase("BossRushTrailRole", list2);
			list3.Add(item3);
		}
		list3.Add(item2);
		MultiTeamRoleSelectData multiTeamRoleSelectData = MultiTeamRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 3, RoleData.ToArray(), () =>
		{
			for (int j = 0; j < RoleData.Count; j++)
			{
				int num = RoleData[j];
				if (TagChangeRoleSet.Contains(num))
				{
					TagData[j] = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(num);
				}
				if (RoleModel.Instance.IsMainRole(num))
				{
					int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
					if (curSelectMainRoleId != num && curSelectMainRoleId != 0)
					{
						RoleData[j] = curSelectMainRoleId.Value;
					}
				}
			}
			RefreshRoleList();
		}, null, (int[] idList, int[] tagConfigId) =>
		{
			for (int j = 0; j < idList.Length; j++)
			{
				RoleData[j] = idList[j];
				TagData[j] = tagConfigId[j];
			}
			RefreshRoleList();
		}, null, list3);
		multiTeamRoleSelectData.IfCanSelectCheck = IfCanSelectCheck;
		MultiTeamTagDataItem multiTeamTagData = MultiTeamTagDataItem.Phrase(TagData.ToArray(), ESkillBranchCacheType.BossPiling);
		multiTeamRoleSelectData.SetMultiTeamTagData(multiTeamTagData);
		TagChangeRoleSet.Clear();
		return multiTeamRoleSelectData;
	}

	private bool IfCanSelectCheck(int roleConfigId, int[] selectedRoleList)
	{
		int? num = RoleConfig.Instance?.GetBaseRoleId(roleConfigId);
		foreach (int num2 in selectedRoleList)
		{
			if (num2 != 0 && RoleConfig.Instance?.GetBaseRoleId(num2) == num && roleConfigId != num2)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("BossRushSameFormation");
				return false;
			}
		}
		return true;
	}

	private void OnClickedCb(int roleId, int index)
	{
		UiManager.Instance.OpenView(EUiViewName.MultiTeamRoleSelectView, GetSelectViewData());
	}

	private void OnClickedBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.MultiTeamRoleSelectView, GetSelectViewData());
	}

	private void OnRoleChangeEnd()
	{
		for (int i = 0; i < RoleData.Count; i++)
		{
			int num = RoleData[i];
			if (RoleModel.Instance.IsMainRole(num))
			{
				int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
				if (curSelectMainRoleId != num && curSelectMainRoleId != 0)
				{
					RoleData[i] = curSelectMainRoleId.Value;
				}
			}
		}
		RefreshRoleList();
	}

	private void OnRoleTagChange(int roleId)
	{
		TagChangeRoleSet.Add(roleId);
	}
}
