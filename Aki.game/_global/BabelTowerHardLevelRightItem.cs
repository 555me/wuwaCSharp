using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerHardLevelRightItem : UiPanelBase
{
	private class EComponent
	{
		public const int ActivatItem = 0;

		public const int BossInfoItem = 1;

		public const int BossNameText = 2;

		public const int BossSprityBg = 3;

		public const int MechanismItem = 4;

		public const int MechanismDesText = 5;

		public const int EntryOneItem = 6;

		public const int EntryTwoItem = 7;

		public const int BattleTeamItem = 8;

		public const int RedText = 9;

		public const int RoleTagBtn = 10;

		public const int RoleDetailBtn = 11;

		public const int StartBtn = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBuffItems_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerHardLevelRightItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerHardLevelRightItem babelTowerHardLevelRightItem = _003C_003E4__this;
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
						goto IL_011d;
					}
					babelTowerHardLevelRightItem.BuffItem1 = new BabelTowerLevelBuffItem();
					val2 = babelTowerHardLevelRightItem.BuffItem1.CreateThenShowByActorAsync(((UActorComponent)babelTowerHardLevelRightItem.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBuffItems_003Ed__8>(ref val, ref this);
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
				babelTowerHardLevelRightItem.BuffItem1.OnClickBtnCallBack = babelTowerHardLevelRightItem.OnBuffItemClick;
				babelTowerHardLevelRightItem.BuffItem2 = new BabelTowerLevelBuffItem();
				val2 = babelTowerHardLevelRightItem.BuffItem2.CreateThenShowByActorAsync(((UActorComponent)babelTowerHardLevelRightItem.GetItem(7)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBuffItems_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_011d;
				IL_011d:
				val.GetResult();
				babelTowerHardLevelRightItem.BuffItem2.OnClickBtnCallBack = babelTowerHardLevelRightItem.OnBuffItemClick;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTeamItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerHardLevelRightItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerHardLevelRightItem babelTowerHardLevelRightItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerHardLevelRightItem.TeamItem = new BabelTowerTeamItem();
					babelTowerHardLevelRightItem.TeamItem.OnClickBtnCallBack = babelTowerHardLevelRightItem.OnTeamBtnClick;
					BabelTowerTeamItem? teamItem = babelTowerHardLevelRightItem.TeamItem;
					AActor owner = ((UActorComponent)babelTowerHardLevelRightItem.GetItem(8)).GetOwner();
					UniTask val = teamItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTeamItem_003Ed__9>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerHardLevelRightItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerHardLevelRightItem babelTowerHardLevelRightItem = _003C_003E4__this;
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
						goto IL_00ca;
					}
					val2 = babelTowerHardLevelRightItem.InitBuffItems();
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
				val2 = babelTowerHardLevelRightItem.InitTeamItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_00ca;
				IL_00ca:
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

	public Action? OnClickBattleTeamCallBack;

	private BabelTowerLevelBuffItem? BuffItem1;

	private BabelTowerLevelBuffItem? BuffItem2;

	private BabelTowerTeamItem? TeamItem;

	private IBabelTowerLevelInfo? LevelInfo;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnStartBtnClick));
		num++;
		span2[num] = (11, new Action(OnRoleDetailBtnClick));
		num++;
		span2[num] = (10, new Action(OnRoleTagBtnClick));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CInitBuffItems_003Ed__8))]
	private UniTask InitBuffItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBuffItems_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBuffItems_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTeamItem_003Ed__9))]
	private UniTask InitTeamItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTeamItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTeamItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetLevelInfo(IBabelTowerLevelInfo levelInfo)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		LevelInfo = levelInfo;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelInfo.BabelTowerLevelId);
		bool isDifficult = babelTowerLevelConfig.IsDifficult;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(isDifficult);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(!isDifficult);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(isDifficult);
		}
		if (isDifficult && !string.IsNullOrEmpty(babelTowerLevelConfig.BossTitleTexture))
		{
			SetTextureByPath(babelTowerLevelConfig.BossTitleTexture, GetTexture(3));
		}
		if (isDifficult && !string.IsNullOrEmpty(babelTowerLevelConfig.BossNameText) && !StringUtils.IsBlank(babelTowerLevelConfig.BossNameText))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), babelTowerLevelConfig.BossNameText);
		}
		if (!string.IsNullOrEmpty(babelTowerLevelConfig.LevelDesText) && !StringUtils.IsBlank(babelTowerLevelConfig.LevelDesText))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), babelTowerLevelConfig.LevelDesText);
		}
		RefreshBuff();
		RefreshTeamRole();
	}

	public void RefreshTeamRole()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (LevelInfo != null)
		{
			List<int> roleList = LevelInfo.RoleList;
			List<int> list = new List<int>();
			for (int i = 0; i < BabelTowerDefine.BABEL_TOWER_TEAM_ROLE_SLOT_COUNT; i++)
			{
				int item = ((i < roleList.Count) ? roleList[i] : 0);
				list.Add(item);
			}
			TeamItem.RefreshItem(list, LevelInfo.InstanceId);
			RefreshLowLevelTips();
			bool uIActive = BabelTowerController.Instance.BuildSkillBranchListFromRoleList(roleList).Exists((int branchId) => branchId > 0);
			((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void RefreshLowLevelTips()
	{
		if (LevelInfo != null)
		{
			bool ifLevelTooLow = BabelTowerModel.Instance.GetIfLevelTooLow(LevelInfo.InstanceId, LevelInfo.RoleList.ToArray());
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(ifLevelTooLow);
			}
		}
	}

	public void SetRoleDetailBtnVisible(bool visible)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(visible);
		}
	}

	public void RefreshSkillBranchIcon()
	{
		TeamItem?.RefreshSkillBranchIcon();
	}

	private void RefreshBuff()
	{
		List<int> buffList = LevelInfo.BuffList;
		int buffId = ((buffList != null && buffList.Count > 0) ? buffList[0] : 0);
		BuffItem1?.RefreshItem(LevelInfo.BuffCount < 1, buffId);
		int buffId2 = ((buffList != null && buffList.Count > 1) ? buffList[1] : 0);
		BuffItem2?.RefreshItem(LevelInfo.BuffCount < 2, buffId2);
	}

	private void OnBuffItemClick(int buffId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(LevelInfo.BabelTowerLevelId);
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
					if (buffIsUse > 0 && buffIsUse != LevelInfo.BabelTowerLevelId)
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
			BabelTowerBuffInfo item = new BabelTowerBuffInfo
			{
				Id = num,
				State = state,
				LevelId = LevelInfo?.BabelTowerLevelId,
				IsRecommend = isRecommend
			};
			list.Add(item);
		}
		BabelTowerBuffSelectViewInfo param = new BabelTowerBuffSelectViewInfo
		{
			LevelId = LevelInfo.BabelTowerLevelId,
			CurrentSelectBuffList = new List<int>(LevelInfo.BuffList),
			ShowBuffId = buffId,
			MaxSelectBuffCount = babelTowerLevelConfig.OptionalBabelBuffNum,
			AllBuffList = list,
			OnConfirmCallBack = OnBuffSelectConfirm
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerBuffSelectView, param);
	}

	private void OnBuffSelectConfirm(List<int> buffList)
	{
		LevelInfo.BuffList = buffList;
		RefreshBuff();
	}

	private void OnTeamBtnClick()
	{
		OnClickBattleTeamCallBack?.Invoke();
	}

	private void OnStartBtnClick()
	{
		BabelTowerController.Instance.BabelTowerStartRequest(LevelInfo.InstanceId, LevelInfo.RoleList, LevelInfo.BabelTowerLevelId, LevelInfo.BuffList, BabelTowerController.Instance.BuildSkillBranchListFromRoleList(LevelInfo.RoleList));
	}

	private void OnRoleDetailBtnClick()
	{
		List<int> list = new List<int>();
		List<int> list2 = LevelInfo?.RoleList;
		if (list2 != null)
		{
			foreach (int item in list2)
			{
				if (item > 0)
				{
					list.Add(item);
				}
			}
		}
		int num = ((list.Count > 0) ? list[list.Count - 1] : 0);
		List<int> roleDetailRoleIdList = GetRoleDetailRoleIdList(num, list);
		RoleController.Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			SelectRoleId = num,
			RoleIdList = roleDetailRoleIdList,
			TeamPositionType = ETeamPositionType.EditFormation,
			Source = ERoleViewSource.BabelTower
		});
	}

	private void OnRoleTagBtnClick()
	{
		RoleSkillBranchPopViewParams roleSkillBranchPopViewParams = new RoleSkillBranchPopViewParams();
		roleSkillBranchPopViewParams.Load(new int[1][] { LevelInfo?.RoleList.ToArray() ?? Array.Empty<int>() });
		UiManager.Instance.OpenView(EUiViewName.RoleSkillBranchPopView, roleSkillBranchPopViewParams);
	}

	private List<int> GetRoleDetailRoleIdList(int selectRoleId, List<int> currentRoleList)
	{
		if (selectRoleId >= 100000)
		{
			return CollectTrialRoleIds();
		}
		HashSet<int> hashSet = new HashSet<int>(currentRoleList);
		foreach (int roleId in RoleModel.Instance.GetRoleIdList())
		{
			hashSet.Add(roleId);
		}
		return new List<int>(hashSet);
	}

	private List<int> CollectTrialRoleIds()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(LevelInfo.InstanceId).Value;
		int fightFormationId = value.FightFormationId;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		int[] array;
		if (!fightFormationConfig.HasValue)
		{
			array = Array.Empty<int>();
		}
		else
		{
			FightFormation value2 = fightFormationConfig.Value;
			array = value2.GetTrialRoleArray();
		}
		List<int> list = new List<int>();
		int[] array2 = array;
		foreach (int id in array2)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			if (trialRoleConfigByGroupId.HasValue)
			{
				RoleModel instance = RoleModel.Instance;
				TrialRoleInfo value3 = trialRoleConfigByGroupId.Value;
				RoleDataBase roleDataById = instance.GetRoleDataById(value3.Id);
				if (roleDataById != null)
				{
					list.Add(roleDataById.GetDataId());
				}
			}
		}
		return new List<int>(new HashSet<int>(list));
	}
}
