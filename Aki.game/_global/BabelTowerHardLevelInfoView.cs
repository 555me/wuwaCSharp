using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerHardLevelInfoView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int LevelDetailBtn = 1;

		public const int BuffItem1 = 2;

		public const int BuffItem2 = 3;

		public const int TeamItem = 4;

		public const int LowLevelItem = 5;

		public const int ConfirmBtn = 6;

		public const int LevelTitleText = 7;

		public const int BossTexture = 8;

		public const int DesText = 9;

		public const int StarText = 10;

		public const int HighestItem = 11;

		public const int NormalItem = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerHardLevelInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerHardLevelInfoView babelTowerHardLevelInfoView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					babelTowerHardLevelInfoView.CaptionItem = new PopupCaptionItem();
					val2 = babelTowerHardLevelInfoView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerHardLevelInfoView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cd;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0145:
					val.GetResult();
					babelTowerHardLevelInfoView.TeamItem.SetActive(visibility: true);
					babelTowerHardLevelInfoView.BabelTowerLevelBuffItem1 = new BabelTowerLevelBuffItem();
					val2 = babelTowerHardLevelInfoView.BabelTowerLevelBuffItem1.CreateThenShowByActorAsync(((UActorComponent)babelTowerHardLevelInfoView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01cd;
					IL_009a:
					val.GetResult();
					babelTowerHardLevelInfoView.CaptionItem.SetCloseCallBack(babelTowerHardLevelInfoView.CloseSelf);
					babelTowerHardLevelInfoView.TeamItem = new BabelTowerTeamItem();
					babelTowerHardLevelInfoView.TeamItem.OnClickBtnCallBack = babelTowerHardLevelInfoView.OnClickButton;
					val2 = babelTowerHardLevelInfoView.TeamItem.CreateByActorAsync(((UActorComponent)babelTowerHardLevelInfoView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0145;
					IL_01cd:
					val.GetResult();
					babelTowerHardLevelInfoView.BabelTowerLevelBuffItem1.OnClickBtnCallBack = babelTowerHardLevelInfoView.OnClickBuffItem;
					babelTowerHardLevelInfoView.BabelTowerLevelBuffItem2 = new BabelTowerLevelBuffItem();
					val2 = babelTowerHardLevelInfoView.BabelTowerLevelBuffItem2.CreateThenShowByActorAsync(((UActorComponent)babelTowerHardLevelInfoView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				babelTowerHardLevelInfoView.BabelTowerLevelBuffItem2.OnClickBtnCallBack = babelTowerHardLevelInfoView.OnClickBuffItem;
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

	private const int ROLE_TEAM_SIZE = 3;

	private IBabelTowerLevelInfo? BabelTowerLevelInfo;

	private PopupCaptionItem? CaptionItem;

	private BabelTowerLevelBuffItem? BabelTowerLevelBuffItem1;

	private BabelTowerLevelBuffItem? BabelTowerLevelBuffItem2;

	private BabelTowerTeamItem? TeamItem;

	public BabelTowerHardLevelInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickConfirmBtn));
		num++;
		span2[num] = (1, new Action(OnClickLevelDetailBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		BabelTowerLevelInfo = OpenParam as IBabelTowerLevelInfo;
		GetItem(12).SetUIActive(true);
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
	}

	protected override void OnBeforeShow()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		for (int i = 0; i < BabelTowerLevelInfo.RoleList.Count; i++)
		{
			int num = BabelTowerLevelInfo.RoleList[i];
			int num2 = RoleModel.Instance.GetRoleDataById(num)?.GetRoleId() ?? 0;
			if (!RoleModel.Instance.IsMainRole(num2))
			{
				continue;
			}
			if (num < 100000 && RoleModel.Instance.GetRoleInstanceById(num2) == null)
			{
				BabelTowerLevelInfo.RoleList[i] = 0;
			}
			Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(num);
			if (num > 100000 && trialRoleConfig.HasValue)
			{
				TrialRoleInfo value = trialRoleConfig.Value;
				if (value.Gender != (int)playerGender)
				{
					BabelTowerLevelInfo.RoleList[i] = 0;
				}
			}
		}
		RefreshView();
	}

	private void OnClickButton()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.MultiTeamRoleSelectView))
		{
			UiManager.Instance.OpenView(EUiViewName.MultiTeamRoleSelectView, GetRoleSelectViewData());
		}
	}

	private void OnRoleChangeEnd()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		RoleModel instance = RoleModel.Instance;
		bool flag = false;
		for (int i = 0; i < BabelTowerLevelInfo.RoleList.Count; i++)
		{
			int num = BabelTowerLevelInfo.RoleList[i];
			int roleId = RoleModel.Instance.GetRoleDataById(num)?.GetRoleId() ?? 0;
			if (!instance.IsMainRole(roleId))
			{
				continue;
			}
			Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(num);
			if (num >= 100000)
			{
				if (!trialRoleConfig.HasValue)
				{
					continue;
				}
				TrialRoleInfo value = trialRoleConfig.Value;
				if (value.Gender == (int)playerGender)
				{
					continue;
				}
			}
			flag = true;
			BabelTowerLevelInfo.RoleList[i] = 0;
		}
		if (!flag)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int j = 0; j < BabelTowerLevelInfo.RoleList.Count; j++)
		{
			int num2 = BabelTowerLevelInfo.RoleList[j];
			if (num2 != 0)
			{
				list.Add(num2);
			}
		}
		while (list.Count < 3)
		{
			list.Add(0);
		}
		BabelTowerLevelInfo.RoleList = list;
	}

	private MultiTeamRoleSelectData GetRoleSelectViewData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = BabelTowerLevelInfo.InstanceId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(BabelTowerLevelInfo.BabelTowerLevelId);
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon value = config.Value;
			num = value.FightFormationId;
		}
		int fightFormationId = num;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		if (!BabelTowerController.Instance.GetBabelTowerData().RoleLockData.TryGetValue(BabelTowerLevelInfo.BabelTowerLevelId, out List<int> value2))
		{
			value2 = new List<int>();
		}
		foreach (RoleInstance roleInstance in roleList)
		{
			if (roleInstance.GetRoleId() == 0)
			{
				continue;
			}
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			int weaponType = roleConfig.WeaponType;
			bool isUnRecommend = false;
			for (int j = 0; j < babelTowerLevelConfig.UnRecommendRoleListLength; j++)
			{
				if (babelTowerLevelConfig.UnRecommendRoleList(j) == roleInstance.GetRoleId())
				{
					isUnRecommend = true;
					break;
				}
			}
			MultiTeamRoleGridData item = MultiTeamRoleGridData.Phrase(roleInstance, isRecommend: false, isHighlight: false, value2.Count > 0 && !value2.Contains(weaponType), isUnRecommend);
			list.Add(item);
		}
		List<MultiTeamRoleGridData> list2 = new List<MultiTeamRoleGridData>();
		int[] array;
		if (!fightFormationConfig.HasValue)
		{
			array = Array.Empty<int>();
		}
		else
		{
			FightFormation value3 = fightFormationConfig.Value;
			array = value3.GetTrialRoleArray();
		}
		int[] array2 = array;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		IReadOnlyList<MainRoleConfig> mainRoleByGender = RoleConfig.Instance.GetMainRoleByGender((playerGender == EPlayerGender.Male) ? LoginDefine.ELoginSex.Boy : LoginDefine.ELoginSex.Girl);
		List<int> list3 = new List<int>();
		if (mainRoleByGender != null)
		{
			for (int k = 0; k < mainRoleByGender.Count; k++)
			{
				MainRoleConfig val = mainRoleByGender[k];
				list3.Add(val.Id);
			}
		}
		foreach (int id in array2)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			if (!trialRoleConfigByGroupId.HasValue)
			{
				continue;
			}
			RoleModel instance = RoleModel.Instance;
			TrialRoleInfo value4 = trialRoleConfigByGroupId.Value;
			if (instance.IsMainRole(value4.ParentId))
			{
				bool flag = false;
				for (int m = 0; m < list3.Count; m++)
				{
					int num2 = list3[m];
					value4 = trialRoleConfigByGroupId.Value;
					if (num2 == value4.ParentId)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			RoleModel instance2 = RoleModel.Instance;
			value4 = trialRoleConfigByGroupId.Value;
			RoleDataBase roleDataById = instance2.GetRoleDataById(value4.Id);
			if (roleDataById != null)
			{
				list2.Add(MultiTeamRoleGridData.Phrase(roleDataById, isRecommend: false, isHighlight: false));
			}
		}
		MultiTeamRoleData item2 = MultiTeamRoleData.Phrase("BossRushNormalRole", list);
		List<MultiTeamRoleData> list4 = new List<MultiTeamRoleData>();
		if (list2.Count > 0)
		{
			MultiTeamRoleData item3 = MultiTeamRoleData.Phrase("BossRushTrailRole", list2);
			list4.Add(item3);
		}
		list4.Add(item2);
		List<int> roleList2 = BabelTowerLevelInfo.RoleList;
		List<int> list5 = new List<int>();
		for (int n = 0; n < roleList2.Count; n++)
		{
			int num3 = roleList2[n];
			if (num3 != 0)
			{
				list5.Add(num3);
			}
		}
		int[] array3 = new int[babelTowerLevelConfig.UnRecommendRoleListLength];
		for (int num4 = 0; num4 < babelTowerLevelConfig.UnRecommendRoleListLength; num4++)
		{
			array3[num4] = babelTowerLevelConfig.UnRecommendRoleList(num4);
		}
		MultiTeamRoleSelectData result = MultiTeamRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 3, list5.ToArray(), null, OnCanChangeRole, OnEnsureFormation, null, list4, array3, "BabelTeamTips_1");
		BattleTeamModel.Instance.Context.SetInstanceDungeonId(instanceId);
		return result;
	}

	private void OnEnsureFormation(int[] roleIdList, int[] tagList)
	{
		for (int i = 0; i < 3; i++)
		{
			BabelTowerLevelInfo.RoleList[i] = 0;
		}
		for (int j = 0; j < roleIdList.Length; j++)
		{
			int value = roleIdList[j];
			BabelTowerLevelInfo.RoleList[j] = value;
		}
		OnSelectTeamRole();
	}

	private bool OnCanChangeRole(int[] roleIdList)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!BabelTowerController.Instance.GetBabelTowerData().RoleLockData.TryGetValue(BabelTowerLevelInfo.BabelTowerLevelId, out List<int> value))
		{
			value = new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int num in roleIdList)
		{
			if (num == 0)
			{
				continue;
			}
			RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(num).Value;
			int weaponType = value2.WeaponType;
			if (value.Count > 0 && !value.Contains(weaponType))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerDebuffRoleSelectionTips");
				return false;
			}
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(num);
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j] == baseRoleId)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_SameRole_Text");
				return false;
			}
			list.Add(baseRoleId);
		}
		return true;
	}

	private void OnSelectTeamRole()
	{
		RefreshLowLevelTips();
		RefreshTeamRole();
	}

	private void RefreshLowLevelTips()
	{
		int instanceId = BabelTowerLevelInfo.InstanceId;
		bool ifLevelTooLow = BabelTowerModel.Instance.GetIfLevelTooLow(instanceId, BabelTowerLevelInfo.RoleList.ToArray());
		GetItem(5).SetUIActive(ifLevelTooLow);
	}

	public void RefreshTeamRole()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!BabelTowerController.Instance.GetBabelTowerData().RoleLockData.TryGetValue(BabelTowerLevelInfo.BabelTowerLevelId, out List<int> value))
		{
			value = new List<int>();
		}
		List<int> roleList = BabelTowerLevelInfo.RoleList;
		for (int i = 0; i < roleList.Count; i++)
		{
			int num = roleList[i];
			if (num != 0)
			{
				RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(num).Value;
				int weaponType = value2.WeaponType;
				if (value.Count > 0 && !value.Contains(weaponType))
				{
					roleList[i] = 0;
				}
			}
		}
		int instanceId = BabelTowerLevelInfo.InstanceId;
		TeamItem.RefreshItem(roleList, instanceId);
	}

	private void RefreshBuff()
	{
		List<int> buffList = BabelTowerLevelInfo.BuffList;
		int buffId = ((buffList != null && buffList.Count > 0) ? buffList[0] : 0);
		BabelTowerLevelBuffItem1?.RefreshItem(BabelTowerLevelInfo.BuffCount < 1, buffId);
		int buffId2 = ((buffList != null && buffList.Count > 1) ? buffList[1] : 0);
		BabelTowerLevelBuffItem2?.RefreshItem(BabelTowerLevelInfo.BuffCount < 2, buffId2);
	}

	private void RefreshStar()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		GetText(10).SetText(((BabelTowerLevelInfo.StarNumber < 10) ? "0" : "") + BabelTowerLevelInfo.StarNumber, true);
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(BabelTowerLevelInfo.BabelTowerLevelId);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), babelTowerLevelConfig.NameText);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), babelTowerLevelConfig.LevelDesText);
		SetTextureByPath(babelTowerLevelConfig.BossTexture, GetTexture(8));
		Nullable val = BabelTowerModel.Instance.CalculateDifficultyConfigByStarNum(babelTowerLevelConfig.ActivityId, BabelTowerLevelInfo.StarNumber);
		if (val.HasValue)
		{
			UUIItem? item = GetItem(11);
			BabelTowerDifficulty value = val.Value;
			item.SetUIActive(value.DifficultyId >= 2);
		}
	}

	private void RefreshView()
	{
		OnSelectTeamRole();
		RefreshBuff();
		RefreshStar();
	}

	private void OnClickConfirmBtn()
	{
		BabelTowerController.Instance.BabelTowerStartRequest(BabelTowerLevelInfo.InstanceId, BabelTowerLevelInfo.RoleList, BabelTowerLevelInfo.BabelTowerLevelId, BabelTowerLevelInfo.BuffList, BabelTowerController.Instance.BuildSkillBranchListFromRoleList(BabelTowerLevelInfo.RoleList));
	}

	private void OnClickLevelDetailBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, BabelTowerLevelInfo.InstanceId);
	}

	private void OnClickBuffItem(int buffId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(BabelTowerLevelInfo.BabelTowerLevelId);
		bool isDifficult = babelTowerLevelConfig.IsDifficult;
		List<IBabelTowerBuffInfo> list = new List<IBabelTowerBuffInfo>();
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		for (int i = 0; i < babelTowerLevelConfig.OptionalBabelBuffLength; i++)
		{
			int num = babelTowerLevelConfig.OptionalBabelBuff(i);
			EBabelTowerBuffState state = EBabelTowerBuffState.Normal;
			if (isDifficult)
			{
				if (babelTowerData.GetBuffIsLock(num))
				{
					state = EBabelTowerBuffState.Lock;
				}
				else
				{
					int buffIsUse = babelTowerData.GetBuffIsUse(num);
					if (buffIsUse > 0 && buffIsUse != BabelTowerLevelInfo.BabelTowerLevelId)
					{
						state = EBabelTowerBuffState.Use;
					}
				}
			}
			bool isRecommend = false;
			for (int j = 0; j < babelTowerLevelConfig.RecommendBuffLength; j++)
			{
				if (babelTowerLevelConfig.RecommendBuff(j) == num)
				{
					isRecommend = true;
					break;
				}
			}
			list.Add(new BabelTowerBuffInfo
			{
				Id = num,
				State = state,
				LevelId = BabelTowerLevelInfo?.BabelTowerLevelId,
				IsRecommend = isRecommend
			});
		}
		List<int> list2 = new List<int>();
		if (BabelTowerLevelInfo.BuffList != null)
		{
			for (int k = 0; k < BabelTowerLevelInfo.BuffList.Count; k++)
			{
				list2.Add(BabelTowerLevelInfo.BuffList[k]);
			}
		}
		BabelTowerBuffSelectViewInfo param = new BabelTowerBuffSelectViewInfo
		{
			LevelId = BabelTowerLevelInfo.BabelTowerLevelId,
			CurrentSelectBuffList = list2,
			ShowBuffId = buffId,
			MaxSelectBuffCount = babelTowerLevelConfig.OptionalBabelBuffNum,
			AllBuffList = list,
			OnConfirmCallBack = OnBuffSelectConfirm
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerBuffSelectView, param);
	}

	private void OnBuffSelectConfirm(List<int> buffList)
	{
		BabelTowerLevelInfo.BuffList = buffList;
		RefreshBuff();
	}
}
