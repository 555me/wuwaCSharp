using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionEquipmentRecommendItem : UiPanelBase
{
	private enum EComponent
	{
		SystemRecommendLayout,
		SystemRecommendItem,
		UsageRecommendLayout,
		UsageRecommendItem,
		TogTop,
		PnlFirstVision,
		PnlMainAttr,
		PnlSubAttr,
		TextFirstVisionCost,
		OtherVisionCostLayout,
		OtherVisionCostItem,
		PnlSystemRecommend,
		PnlUsageRecommend,
		Scroll
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentRecommendItem visionEquipmentRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (visionEquipmentRecommendItem.SequencePlayer != null)
				{
					UniTask val2 = visionEquipmentRecommendItem.SequencePlayer.PlaySequenceAsync("Dismiss", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__73>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentRecommendItem visionEquipmentRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionEquipmentRecommendItem.SequencePlayer = new LevelSequencePlayer(visionEquipmentRecommendItem.GetRootItem().GetAttachUIChild(0));
					visionEquipmentRecommendItem.InitAllLayouts();
					UUILayoutBase? layoutBase = visionEquipmentRecommendItem.GetLayoutBase(9);
					Func<CostDistributionItem> gridProxyCreateFunction = visionEquipmentRecommendItem.InitCostDistributionItem;
					UUIItem? item = visionEquipmentRecommendItem.GetItem(10);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					visionEquipmentRecommendItem.OtherCostLayout = new GenericLayout<CostDistributionItem, int>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
					visionEquipmentRecommendItem.TopItem = new VisionEquipmentRecommendItemTop();
					visionEquipmentRecommendItem.MainPhantomRecommendItem = new MainRecommendPhantom();
					visionEquipmentRecommendItem.MainRecommendAttr = new MainRecommendAttr();
					visionEquipmentRecommendItem.SubRecommendAttr = new SubRecommendAttr();
					visionEquipmentRecommendItem.TopItem.OnToggleClickCallback = visionEquipmentRecommendItem.OnSelectAllBtnClick;
					visionEquipmentRecommendItem.MainRecommendAttr.OnToggleAllCallback = visionEquipmentRecommendItem.OnMainAttrSelectAllBtnClick;
					visionEquipmentRecommendItem.SubRecommendAttr.OnToggleAllCallback = visionEquipmentRecommendItem.OnSubAttrSelectAllBtnClick;
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						visionEquipmentRecommendItem.TopItem.CreateThenShowByActorAsync(((UActorComponent)visionEquipmentRecommendItem.GetItem(4)).GetOwner()),
						visionEquipmentRecommendItem.MainPhantomRecommendItem.CreateThenShowByActorAsync(((UActorComponent)visionEquipmentRecommendItem.GetItem(5)).GetOwner()),
						visionEquipmentRecommendItem.MainRecommendAttr.CreateThenShowByActorAsync(((UActorComponent)visionEquipmentRecommendItem.GetItem(6)).GetOwner()),
						visionEquipmentRecommendItem.SubRecommendAttr.CreateThenShowByActorAsync(((UActorComponent)visionEquipmentRecommendItem.GetItem(7)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val2, ref this);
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

	private const int CALABASH_LOW_LEVEL = 2;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> costLabelTextIdMap = new Dictionary<int, string>
	{
		{ 4, "PhantomRecommend_4Cost" },
		{ 3, "PhantomRecommend_3Cost" },
		{ 1, "PhantomRecommend_1Cost" }
	};

	private VisionEquipmentRecommendItemTop? TopItem;

	private GenericLayout<VisionRecommendBranchFetterItem, VisionFetterRecommendInfo>? SystemRecommendLayout;

	private GenericLayout<VisionRecommendBranchFetterItem, VisionFetterRecommendInfo>? UsageRecommendLayout;

	private readonly List<VisionSelectRecommendData> CurrentSelectMainAttrArray = new List<VisionSelectRecommendData>();

	private readonly List<VisionSelectRecommendData> CurrentSelectSubAttrArray = new List<VisionSelectRecommendData>();

	private VisionMainSelectPhantomData? CurrentSelectMainPhantom;

	private readonly List<RecommendItemData> CurrentShowMainAttrArray = new List<RecommendItemData>();

	private readonly List<RecommendItemData> CurrentShowSubAttrArray = new List<RecommendItemData>();

	private readonly List<IMainPhantomItemData> CurrentShowMainPhantomArray = new List<IMainPhantomItemData>();

	private MainRecommendPhantom? MainPhantomRecommendItem;

	private MainRecommendAttr? MainRecommendAttr;

	private SubRecommendAttr? SubRecommendAttr;

	private GenericLayout<CostDistributionItem, int>? OtherCostLayout;

	private int TabCost;

	private int CurrentCost;

	private int CurrentRoleId;

	public VisionFetterRecommendInfo? CurrentPlanInfo;

	private bool IsOfficialPlan;

	private Action? OnChangeAttrCallBack;

	public Action? OnDeselectMainPhantomCallback;

	public Action<IMainPhantomFilterChangedInfo>? OnMainPhantomFilterChanged;

	public Action<VisionFetterRecommendInfo?>? OnPlanChangedCallback;

	public Action<List<int>, bool>? OnSelectAllCallback;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUILayoutBase)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIScrollViewWithScrollbarComponent))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitAllLayouts()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(0);
		Func<VisionRecommendBranchFetterItem> gridProxyCreateFunction = InitSystemRecommendItem;
		UUIItem? item = GetItem(1);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		SystemRecommendLayout = new GenericLayout<VisionRecommendBranchFetterItem, VisionFetterRecommendInfo>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		UUILayoutBase? layoutBase2 = GetLayoutBase(2);
		Func<VisionRecommendBranchFetterItem> gridProxyCreateFunction2 = InitUsageRecommendItem;
		UUIItem? item2 = GetItem(3);
		AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		UsageRecommendLayout = new GenericLayout<VisionRecommendBranchFetterItem, VisionFetterRecommendInfo>(layoutBase2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((obj2 is AUIBaseActor) ? obj2 : null));
	}

	private VisionRecommendBranchFetterItem InitSystemRecommendItem()
	{
		VisionRecommendBranchFetterItem visionRecommendBranchFetterItem = new VisionRecommendBranchFetterItem();
		visionRecommendBranchFetterItem.OnSelectedCallback = OnSystemRecommendItemSelected;
		visionRecommendBranchFetterItem.SetRoldId(CurrentRoleId);
		return visionRecommendBranchFetterItem;
	}

	private VisionRecommendBranchFetterItem InitUsageRecommendItem()
	{
		VisionRecommendBranchFetterItem visionRecommendBranchFetterItem = new VisionRecommendBranchFetterItem();
		visionRecommendBranchFetterItem.OnSelectedCallback = OnUsageRecommendItemSelected;
		visionRecommendBranchFetterItem.SetRoldId(CurrentRoleId);
		return visionRecommendBranchFetterItem;
	}

	private void OnSystemRecommendItemSelected(int index)
	{
		List<VisionFetterRecommendInfo> roleSystemFetterRecommendList = VisionRecommendModel.Instance.GetRoleSystemFetterRecommendList(CurrentRoleId);
		if (roleSystemFetterRecommendList != null && index >= 0 && index < roleSystemFetterRecommendList.Count)
		{
			VisionFetterRecommendInfo info = roleSystemFetterRecommendList[index];
			UsageRecommendLayout?.DeselectCurrentGridProxy();
			SystemRecommendLayout?.SelectGridProxy(index);
			RefreshSelectedRecommendDetail(info);
			SequencePlayer?.StopPlayingSequence();
			SequencePlayer?.PlayOrReplaySequenceByName("Switch");
		}
	}

	private void OnUsageRecommendItemSelected(int index)
	{
		List<VisionFetterRecommendInfo> roleUsageFetterRecommendList = VisionRecommendModel.Instance.GetRoleUsageFetterRecommendList(CurrentRoleId);
		if (roleUsageFetterRecommendList != null && index >= 0 && index < roleUsageFetterRecommendList.Count)
		{
			VisionFetterRecommendInfo info = roleUsageFetterRecommendList[index];
			SystemRecommendLayout?.DeselectCurrentGridProxy();
			UsageRecommendLayout?.SelectGridProxy(index);
			RefreshSelectedRecommendDetail(info);
			SequencePlayer?.StopPlayingSequence();
			SequencePlayer?.PlayOrReplaySequenceByName("Switch");
		}
	}

	private void RefreshSelectedRecommendDetail(VisionFetterRecommendInfo info)
	{
		bool isOfficial = info.GetUsage() == 0;
		SetCurrentPlan(info, isOfficial);
	}

	protected override void OnBeforeDestroy()
	{
		VisionRecommendModel.Instance.CurrentSelectMainAttrArray = new List<VisionSelectRecommendData>();
		VisionRecommendModel.Instance.CurrentSelectSubAttrArray = new List<VisionSelectRecommendData>();
		VisionRecommendModel.Instance.CurrentMainPhantom = null;
	}

	public void BindOnChangeAttrCallBack(Action callback)
	{
		OnChangeAttrCallBack = callback;
	}

	public void ChangeCost(int cost, int roleId)
	{
		CurrentRoleId = roleId;
		TabCost = cost;
		RefreshAttrListData(roleId);
		VisionFetterRecommendInfo visionFetterRecommendInfo = CurrentPlanInfo ?? MatchDefaultPlan(roleId);
		if (visionFetterRecommendInfo != null)
		{
			if (visionFetterRecommendInfo == CurrentPlanInfo)
			{
				OnChangeCurrentSelectAttr();
			}
			else
			{
				RefreshRecommendLayout(visionFetterRecommendInfo);
			}
		}
	}

	private void RefreshRecommendLayout(VisionFetterRecommendInfo info)
	{
		RefreshSelectedRecommendDetail(info);
		List<VisionFetterRecommendInfo> roleSystemFetterRecommendList = VisionRecommendModel.Instance.GetRoleSystemFetterRecommendList(CurrentRoleId);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		SystemRecommendLayout?.RefreshByData(roleSystemFetterRecommendList, () =>
		{
			SystemRecommendLayout?.SelectGridProxyByKey(info);
		});
		List<VisionFetterRecommendInfo> roleUsageFetterRecommendList = VisionRecommendModel.Instance.GetRoleUsageFetterRecommendList(CurrentRoleId);
		if (roleUsageFetterRecommendList != null && roleUsageFetterRecommendList.Count > 0)
		{
			UUIItem? item2 = GetItem(12);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UsageRecommendLayout?.RefreshByData(roleUsageFetterRecommendList, () =>
			{
				UsageRecommendLayout?.SelectGridProxyByKey(info);
			});
		}
		else
		{
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	public void SetCurrentPlan(VisionFetterRecommendInfo? planInfo, bool isOfficial)
	{
		bool flag = CurrentPlanInfo == planInfo;
		CurrentPlanInfo = planInfo;
		IsOfficialPlan = isOfficial;
		if (!flag)
		{
			CurrentSelectMainAttrArray.Clear();
			CurrentSelectSubAttrArray.Clear();
			CurrentSelectMainPhantom = null;
		}
		RefreshTopItemFetterIcons();
		RefreshAttrListData(CurrentRoleId);
		OnChangeCurrentSelectAttr();
		OnPlanChangedCallback?.Invoke(CurrentPlanInfo);
	}

	private void RefreshTopItemFetterIcons()
	{
		TopItem?.Refresh(CurrentPlanInfo.BuildFetterItemDataList());
	}

	public VisionFetterRecommendInfo? MatchDefaultPlan(int roleId)
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(roleId);
		if (roleFetterRecommendInfo == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)88, "recommendList is null", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<VisionFetterRecommendInfo> roleSystemFetterRecommendList = VisionRecommendModel.Instance.GetRoleSystemFetterRecommendList(roleId);
		int num = FindCoreGroupId(roleId);
		VisionFetterRecommendInfo visionFetterRecommendInfo = null;
		if (num == 0)
		{
			visionFetterRecommendInfo = ((roleSystemFetterRecommendList.Count > 0) ? roleSystemFetterRecommendList[0] : null);
		}
		else
		{
			List<VisionFetterRecommendInfo> list = new List<VisionFetterRecommendInfo>();
			foreach (VisionFetterRecommendInfo item in roleFetterRecommendInfo)
			{
				if (item.GetRecommendFetterGroupId() == num)
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				visionFetterRecommendInfo = ((roleSystemFetterRecommendList.Count > 0) ? roleSystemFetterRecommendList[0] : null);
			}
			else
			{
				List<int> activatedGroupIds = GetActivatedFetterGroupIds(roleId);
				visionFetterRecommendInfo = list.Find((VisionFetterRecommendInfo info) =>
				{
					int recommendFetterGroupId = info.GetRecommendFetterGroupId();
					int specialFetterSubGroupId = info.GetSpecialFetterSubGroupId();
					return activatedGroupIds.Contains(recommendFetterGroupId) && (specialFetterSubGroupId == 0 || activatedGroupIds.Contains(specialFetterSubGroupId));
				});
				if (visionFetterRecommendInfo == null)
				{
					visionFetterRecommendInfo = list.Find((VisionFetterRecommendInfo info) => info.GetUsage() == 0);
					if (visionFetterRecommendInfo == null)
					{
						list.Sort((VisionFetterRecommendInfo a, VisionFetterRecommendInfo b) => b.GetUsage() - a.GetUsage());
						visionFetterRecommendInfo = ((list.Count > 0) ? list[0] : null);
					}
				}
			}
		}
		return visionFetterRecommendInfo;
	}

	private int FindCoreGroupId(int roleId)
	{
		List<int> activatedFetterGroupIds = GetActivatedFetterGroupIds(roleId);
		if (activatedFetterGroupIds.Count == 0)
		{
			return 0;
		}
		if (activatedFetterGroupIds.Count == 1)
		{
			return activatedFetterGroupIds[0];
		}
		if (activatedFetterGroupIds.Count == 2)
		{
			int fetterGroupActivateCount = GetFetterGroupActivateCount(roleId, activatedFetterGroupIds[0]);
			int fetterGroupActivateCount2 = GetFetterGroupActivateCount(roleId, activatedFetterGroupIds[1]);
			if (fetterGroupActivateCount != fetterGroupActivateCount2)
			{
				if (fetterGroupActivateCount <= fetterGroupActivateCount2)
				{
					return activatedFetterGroupIds[1];
				}
				return activatedFetterGroupIds[0];
			}
			return 0;
		}
		return 0;
	}

	private List<int> GetActivatedFetterGroupIds(int roleId)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		PhantomRoleEquipmentData battleDataById = PhantomBattleModel.Instance.GetBattleDataById(roleId);
		if (battleDataById == null)
		{
			return new List<int>();
		}
		List<int> incrIdList = battleDataById.GetIncrIdList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in incrIdList)
		{
			if (item != 0)
			{
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item);
				if (phantomBattleData != null)
				{
					int fetterGroupId = phantomBattleData.GetFetterGroupId();
					dictionary[fetterGroupId] = (dictionary.TryGetValue(fetterGroupId, out var value) ? value : 0) + 1;
				}
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			int value2 = item2.Value;
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(key);
			Dictionary<int, int> dictionary2 = fetterGroupById.FetterMap();
			if (dictionary2 == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item3 in dictionary2)
			{
				int key2 = item3.Key;
				if (value2 >= key2)
				{
					list.Add(key);
					break;
				}
			}
		}
		return list;
	}

	private int GetFetterGroupActivateCount(int roleId, int groupId)
	{
		PhantomRoleEquipmentData battleDataById = PhantomBattleModel.Instance.GetBattleDataById(roleId);
		if (battleDataById == null)
		{
			return 0;
		}
		List<int> incrIdList = battleDataById.GetIncrIdList();
		int num = 0;
		foreach (int item in incrIdList)
		{
			if (item != 0)
			{
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item);
				if (phantomBattleData != null && phantomBattleData.GetFetterGroupId() == groupId)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<int> GetCurrentPlanFetterGroupIds()
	{
		return CurrentPlanInfo?.BuildFetterList() ?? new List<int>();
	}

	public void RefreshSelectAllToggleState(List<int> currentFilteredGroupIds)
	{
		if (TopItem == null || CurrentPlanInfo == null)
		{
			TopItem?.SetToggleState((EToggleState)0);
			return;
		}
		List<int> currentPlanFetterGroupIds = GetCurrentPlanFetterGroupIds();
		if (currentPlanFetterGroupIds.Count == 0)
		{
			TopItem.SetToggleState((EToggleState)0);
			return;
		}
		List<int> list = new List<int>(currentFilteredGroupIds);
		list.Sort((int a, int b) => a - b);
		List<int> list2 = new List<int>(currentPlanFetterGroupIds);
		list2.Sort((int a, int b) => a - b);
		bool flag = list.Count == list2.Count;
		if (flag)
		{
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num] != list2[num])
				{
					flag = false;
					break;
				}
			}
		}
		TopItem.SetToggleState((EToggleState)(flag ? 1 : 0));
	}

	public void OnSelectAllBtnClick(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		List<int> currentPlanFetterGroupIds = GetCurrentPlanFetterGroupIds();
		if ((int)state == 0)
		{
			CurrentSelectMainAttrArray.Clear();
			CurrentSelectSubAttrArray.Clear();
			CurrentSelectMainPhantom = null;
			OnSelectAllCallback?.Invoke(currentPlanFetterGroupIds, arg2: false);
		}
		else
		{
			OnSelectAllCallback?.Invoke(currentPlanFetterGroupIds, arg2: true);
		}
		RefreshAttrListData(CurrentRoleId);
		OnChangeCurrentSelectAttr();
	}

	public void OnMainAttrSelectAllBtnClick(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		CurrentSelectMainAttrArray.Clear();
		if ((int)state == 1)
		{
			foreach (RecommendItemData item in CurrentShowMainAttrArray)
			{
				VisionSelectRecommendData visionSelectRecommendData = new VisionSelectRecommendData();
				visionSelectRecommendData.AttrId = item.AttrId;
				visionSelectRecommendData.AddType = item.AddType;
				CurrentSelectMainAttrArray.Add(visionSelectRecommendData);
			}
		}
		OnChangeCurrentSelectAttr();
	}

	private bool IsMainAttrAllSelected()
	{
		if (CurrentShowMainAttrArray.Count > 0)
		{
			return CurrentSelectMainAttrArray.Count == CurrentShowMainAttrArray.Count;
		}
		return false;
	}

	public void OnSubAttrSelectAllBtnClick(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		CurrentSelectSubAttrArray.Clear();
		if ((int)state == 1)
		{
			foreach (RecommendItemData item in CurrentShowSubAttrArray)
			{
				VisionSelectRecommendData visionSelectRecommendData = new VisionSelectRecommendData();
				visionSelectRecommendData.AttrId = item.AttrId;
				visionSelectRecommendData.AddType = item.AddType;
				CurrentSelectSubAttrArray.Add(visionSelectRecommendData);
			}
		}
		OnChangeCurrentSelectAttr();
	}

	private bool IsSubAttrAllSelected()
	{
		if (CurrentShowSubAttrArray.Count > 0)
		{
			return CurrentSelectSubAttrArray.Count == CurrentShowSubAttrArray.Count;
		}
		return false;
	}

	public void CheckAndUpdateMainPhantomByFilter(List<int> currentSuitGroupIds, List<string> currentMonsterNames)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectMainPhantom == null)
		{
			return;
		}
		int fetterGroupId = CurrentSelectMainPhantom.FetterGroupId;
		bool num = currentSuitGroupIds.Count == 0 || currentSuitGroupIds.Contains(fetterGroupId);
		bool flag = true;
		if (currentMonsterNames.Count > 0)
		{
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(CurrentSelectMainPhantom.MonsterId);
			if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count > 0)
			{
				MonsterInfoConfig instance = MonsterInfoConfig.Instance;
				CalabashDevelopReward value = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(CurrentSelectMainPhantom.MonsterId).Value;
				Nullable monsterInfoConfig = instance.GetMonsterInfoConfig(value.MonsterInfoId);
				if (monsterInfoConfig.HasValue)
				{
					MonsterInfo value2 = monsterInfoConfig.Value;
					flag = currentMonsterNames.Contains(value2.Name);
				}
			}
		}
		if (!num || !flag)
		{
			CurrentSelectMainPhantom = null;
			RefreshAttrListData(CurrentRoleId);
			OnChangeCurrentSelectAttr();
		}
	}

	private void RefreshAttrListData(int roleId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		int num = TabCost;
		if (CurrentSelectMainPhantom != null)
		{
			PhantomItem val = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(CurrentSelectMainPhantom.MonsterId)[0];
			int rarity = val.Rarity;
			PhantomRarity value = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
			num = value.Cost;
		}
		CurrentCost = num;
		VisionAttrRecommendInfo roleCostAttrRecommendInfo = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(roleId, num);
		if (roleCostAttrRecommendInfo != null)
		{
			List<AttrRecommendInfo> mainAttrRecommendInfo = roleCostAttrRecommendInfo.GetMainAttrRecommendInfo();
			for (int num2 = CurrentSelectMainAttrArray.Count - 1; num2 >= 0; num2--)
			{
				bool flag = false;
				foreach (AttrRecommendInfo item in mainAttrRecommendInfo)
				{
					if (item.GetAttrId() == CurrentSelectMainAttrArray[num2].AttrId && item.GetAddType() == CurrentSelectMainAttrArray[num2].AddType)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					CurrentSelectMainAttrArray.RemoveAt(num2);
				}
			}
		}
		List<AttrRecommendInfo> subAttrData = GetSubAttrData();
		if (subAttrData == null)
		{
			return;
		}
		for (int num3 = CurrentSelectSubAttrArray.Count - 1; num3 >= 0; num3--)
		{
			bool flag2 = false;
			foreach (AttrRecommendInfo item2 in subAttrData)
			{
				if (item2.GetAttrId() == CurrentSelectSubAttrArray[num3].AttrId && item2.GetAddType() == CurrentSelectSubAttrArray[num3].AddType)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				CurrentSelectSubAttrArray.RemoveAt(num3);
			}
		}
	}

	private void OnChangeCurrentSelectAttr()
	{
		RefreshMainPhantomRecommend();
		RefreshAttrRecommend();
		RefreshCostDistribution();
		if (OnChangeAttrCallBack != null)
		{
			OnChangeAttrCallBack();
		}
	}

	private void RefreshMainPhantomRecommend()
	{
		MainPhantomRecommendItem?.SetUiActive(visibility: true);
		VisionRecommendModel.Instance.CurrentMainPhantom = CurrentSelectMainPhantom;
		int num = 2;
		VisionFetterRecommendInfo currentPlanInfo = CurrentPlanInfo;
		List<MainPhantomRecommendInfo> list = new List<MainPhantomRecommendInfo>();
		if (currentPlanInfo != null)
		{
			foreach (MainPhantomRecommendInfo mainPhantom in currentPlanInfo.GetMainPhantomList())
			{
				if (list.Count >= num)
				{
					break;
				}
				list.Add(mainPhantom);
			}
		}
		CurrentShowMainPhantomArray.Clear();
		foreach (MainPhantomRecommendInfo item2 in list)
		{
			MainPhantomItemData item = new MainPhantomItemData
			{
				Info = item2,
				CurrentSelectMainPhantom = CurrentSelectMainPhantom,
				OnMainPhantomCallBack = OnSelectMainAttr
			};
			CurrentShowMainPhantomArray.Add(item);
		}
		MainPhantomRecommendItem?.Refresh(CurrentShowMainPhantomArray);
	}

	private void RefreshAttrRecommend()
	{
		VisionRecommendModel.Instance.CurrentSelectMainAttrArray = CurrentSelectMainAttrArray;
		VisionRecommendModel.Instance.CurrentSelectSubAttrArray = CurrentSelectSubAttrArray;
		if (CurrentCost == 0)
		{
			RefreshMainAttrForAllCost();
		}
		else
		{
			RefreshMainAttrForSpecificCost(CurrentCost);
		}
		MainRecommendAttr?.SetToggleAllState(IsMainAttrAllSelected());
		RefreshSubAttrRecommend();
		SubRecommendAttr?.SetToggleAllState(IsSubAttrAllSelected());
	}

	private void RefreshMainAttrForAllCost()
	{
		List<int> list = new List<int> { 4, 3, 1 };
		CurrentShowMainAttrArray.Clear();
		List<IMainRecommendAttrItemData> list2 = new List<IMainRecommendAttrItemData>();
		foreach (int item in list)
		{
			list2.Add(BuildMainAttrGroup(item, showUsage: true, 1));
		}
		MainRecommendAttr?.Refresh(list2);
	}

	private void RefreshMainAttrForSpecificCost(int cost)
	{
		CurrentShowMainAttrArray.Clear();
		MainRecommendAttr?.Refresh(new List<IMainRecommendAttrItemData> { BuildMainAttrGroup(cost, showUsage: true) });
	}

	private IMainRecommendAttrItemData BuildMainAttrGroup(int cost, bool showUsage, int? limit = null)
	{
		List<AttrRecommendInfo> roleMainAttrRecommendListByPlan = VisionRecommendModel.Instance.GetRoleMainAttrRecommendListByPlan(CurrentRoleId, cost, IsOfficialPlan);
		List<RecommendItemData> list = new List<RecommendItemData>();
		if (roleMainAttrRecommendListByPlan.Count > 0)
		{
			List<AttrRecommendInfo> list2 = new List<AttrRecommendInfo>(roleMainAttrRecommendListByPlan);
			list2.Sort((AttrRecommendInfo a, AttrRecommendInfo b) => b.GetUsage() - a.GetUsage());
			foreach (AttrRecommendInfo item in limit.HasValue ? list2.GetRange(0, (limit.Value >= 0) ? ((limit.Value > list2.Count) ? list2.Count : limit.Value) : 0) : list2)
			{
				RecommendItemData recommendItemData = new RecommendItemData();
				recommendItemData.AttrId = item.GetAttrId();
				recommendItemData.AddType = item.GetAddType();
				recommendItemData.CurrentSelectArray = CurrentSelectMainAttrArray;
				recommendItemData.UsageText = (showUsage ? item.GetUsageText() : "");
				recommendItemData.Type = 1;
				recommendItemData.OnSelectCallBack = OnSelectAttr;
				list.Add(recommendItemData);
				CurrentShowMainAttrArray.Add(recommendItemData);
			}
		}
		return new MainRecommendAttrItemData
		{
			CostLabel = costLabelTextIdMap.GetValueOrDefault(cost),
			Items = list
		};
	}

	private List<AttrRecommendInfo>? GetSubAttrData()
	{
		if (CurrentCost != 0)
		{
			VisionAttrRecommendInfo roleCostAttrRecommendInfo = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(CurrentRoleId, CurrentCost);
			if (!IsOfficialPlan)
			{
				return roleCostAttrRecommendInfo?.GetUsageSubAttrRecommendInfo();
			}
			return roleCostAttrRecommendInfo?.GetOfficialSubAttrRecommendInfo();
		}
		Dictionary<int, VisionAttrRecommendInfo> roleAllAttrRecommendInfo = VisionRecommendModel.Instance.GetRoleAllAttrRecommendInfo(CurrentRoleId);
		if (roleAllAttrRecommendInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, VisionAttrRecommendInfo> item in roleAllAttrRecommendInfo)
		{
			List<AttrRecommendInfo> list = (IsOfficialPlan ? item.Value.GetOfficialSubAttrRecommendInfo() : item.Value.GetUsageSubAttrRecommendInfo());
			if (list.Count > 0)
			{
				return list;
			}
		}
		return null;
	}

	private void RefreshSubAttrRecommend()
	{
		List<AttrRecommendInfo> subAttrData = GetSubAttrData();
		if (subAttrData == null || subAttrData.Count == 0)
		{
			CurrentShowSubAttrArray.Clear();
			SubRecommendAttr?.Refresh(CurrentShowSubAttrArray);
			return;
		}
		CurrentShowSubAttrArray.Clear();
		foreach (AttrRecommendInfo item in subAttrData)
		{
			RecommendItemData recommendItemData = new RecommendItemData();
			recommendItemData.AttrId = item.GetAttrId();
			recommendItemData.AddType = item.GetAddType();
			recommendItemData.CurrentSelectArray = CurrentSelectSubAttrArray;
			recommendItemData.UsageText = item.GetUsageText();
			recommendItemData.Type = 2;
			recommendItemData.OnSelectCallBack = OnSelectAttr;
			CurrentShowSubAttrArray.Add(recommendItemData);
		}
		SubRecommendAttr?.Refresh(CurrentShowSubAttrArray);
	}

	private void RefreshCostDistribution()
	{
		int firstCost = DetermineFirstVisionCost();
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText(firstCost.ToString(), true);
		}
		List<int> data = DetermineOtherVisionCosts(firstCost);
		OtherCostLayout?.RefreshByData(data);
	}

	private CostDistributionItem InitCostDistributionItem()
	{
		return new CostDistributionItem();
	}

	private int DetermineFirstVisionCost()
	{
		if (CurrentSelectMainPhantom != null)
		{
			return GetCostByMonsterId(CurrentSelectMainPhantom.MonsterId);
		}
		PhantomRoleEquipmentData battleDataById = PhantomBattleModel.Instance.GetBattleDataById(CurrentRoleId);
		if (battleDataById != null)
		{
			List<int> incrIdList = battleDataById.GetIncrIdList();
			if (incrIdList.Count > 0 && incrIdList[0] != 0)
			{
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incrIdList[0]);
				if (phantomBattleData != null)
				{
					int monsterId = phantomBattleData.GetMonsterId();
					int fetterGroupId = phantomBattleData.GetFetterGroupId();
					foreach (IMainPhantomItemData item in CurrentShowMainPhantomArray)
					{
						if (item.Info.GetMonsterId() == monsterId && item.Info.GetFetterGroupId() == fetterGroupId)
						{
							return phantomBattleData.GetCost();
						}
					}
				}
			}
		}
		List<MainPhantomRecommendInfo> list = CurrentPlanInfo?.GetMainPhantomList() ?? new List<MainPhantomRecommendInfo>();
		if (list.Count > 0)
		{
			MainPhantomRecommendInfo mainPhantomRecommendInfo = list[0];
			for (int i = 1; i < list.Count; i++)
			{
				if (list[i].GetUsage() > mainPhantomRecommendInfo.GetUsage())
				{
					mainPhantomRecommendInfo = list[i];
				}
			}
			return GetCostByMonsterId(mainPhantomRecommendInfo.GetMonsterId());
		}
		return 0;
	}

	private List<int> DetermineOtherVisionCosts(int firstCost)
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		int visionRecommendRuleLevel = PhantomBattleConfig.Instance.GetVisionRecommendRuleLevel();
		if (calabashLevel < 2)
		{
			if (firstCost != 1)
			{
				return new List<int> { 1, 1, 1, 1 };
			}
			return new List<int>
			{
				PhantomBattleDefine.costListRecommendLowLevel[0],
				1,
				1,
				1
			};
		}
		if (calabashLevel < visionRecommendRuleLevel)
		{
			List<int> list = new List<int>(PhantomBattleDefine.costListRecommendLowLevel);
			int num = list.IndexOf(firstCost);
			if (num >= 0)
			{
				list.RemoveAt(num);
			}
			else
			{
				list.RemoveAt(list.Count - 1);
			}
			list.Sort((int a, int b) => b - a);
			return list;
		}
		return GetHighLevelOtherCosts(firstCost);
	}

	private List<int> GetHighLevelOtherCosts(int firstCost)
	{
		if (CurrentPlanInfo == null)
		{
			return new List<int>();
		}
		List<ICostCombinationData> costCombinations = CurrentPlanInfo.GetCostCombinations();
		if (costCombinations.Count == 0)
		{
			return new List<int>();
		}
		int num = -1;
		List<int> result = new List<int>();
		foreach (ICostCombinationData item in costCombinations)
		{
			int num2 = item.Costs.IndexOf(firstCost);
			if (num2 >= 0 && item.Usage > num)
			{
				num = item.Usage;
				List<int> list = new List<int>(item.Costs);
				list.RemoveAt(num2);
				result = list;
			}
		}
		return result;
	}

	private int GetCostByMonsterId(int monsterId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId);
		if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count > 0)
		{
			PhantomBattleConfig instance = PhantomBattleConfig.Instance;
			PhantomItem val = phantomItemByMonsterId[0];
			Nullable phantomRareConfig = instance.GetPhantomRareConfig(val.Rarity);
			if (phantomRareConfig.HasValue)
			{
				PhantomRarity value = phantomRareConfig.Value;
				return value.Cost;
			}
		}
		return 0;
	}

	private void OnSelectMainAttr(IMainPhantomItemData data)
	{
		if (CurrentSelectMainPhantom != null && data.Info.GetMonsterId() == CurrentSelectMainPhantom.MonsterId && data.Info.GetFetterGroupId() == CurrentSelectMainPhantom.FetterGroupId)
		{
			NotifyMainPhantomFilterChanged(data, isDeselect: true);
			ClearSelectMainPhantom();
			return;
		}
		VisionMainSelectPhantomData visionMainSelectPhantomData = new VisionMainSelectPhantomData();
		visionMainSelectPhantomData.MonsterId = data.Info.GetMonsterId();
		visionMainSelectPhantomData.FetterGroupId = data.Info.GetFetterGroupId();
		CurrentSelectMainPhantom = visionMainSelectPhantomData;
		RefreshAttrListData(CurrentRoleId);
		OnChangeCurrentSelectAttr();
		NotifyMainPhantomFilterChanged(data, isDeselect: false);
	}

	private void NotifyMainPhantomFilterChanged(IMainPhantomItemData data, bool isDeselect)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (OnMainPhantomFilterChanged == null)
		{
			return;
		}
		int cost = 0;
		IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(data.Info.GetMonsterId());
		if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count > 0)
		{
			PhantomItem val = phantomItemByMonsterId[0];
			int rarity = val.Rarity;
			Nullable phantomRareConfig = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity);
			if (phantomRareConfig.HasValue)
			{
				PhantomRarity value = phantomRareConfig.Value;
				cost = value.Cost;
			}
		}
		OnMainPhantomFilterChanged(new MainPhantomFilterChangedInfo
		{
			MonsterId = data.Info.GetMonsterId(),
			FetterGroupId = data.Info.GetFetterGroupId(),
			Cost = cost,
			IsDeselect = isDeselect
		});
	}

	private void OnSelectAttr(RecommendItemData data)
	{
		if (data.Type == 1)
		{
			bool flag = false;
			int index = -1;
			for (int i = 0; i < CurrentSelectMainAttrArray.Count; i++)
			{
				if (CurrentSelectMainAttrArray[i].AttrId == data.AttrId && CurrentSelectMainAttrArray[i].AddType == data.AddType)
				{
					flag = true;
					index = i;
					break;
				}
			}
			if (flag)
			{
				CurrentSelectMainAttrArray.RemoveAt(index);
			}
			else
			{
				VisionSelectRecommendData visionSelectRecommendData = new VisionSelectRecommendData();
				visionSelectRecommendData.AttrId = data.AttrId;
				visionSelectRecommendData.AddType = data.AddType;
				CurrentSelectMainAttrArray.Add(visionSelectRecommendData);
			}
		}
		else
		{
			bool flag2 = false;
			int index2 = -1;
			for (int j = 0; j < CurrentSelectSubAttrArray.Count; j++)
			{
				if (CurrentSelectSubAttrArray[j].AttrId == data.AttrId && CurrentSelectSubAttrArray[j].AddType == data.AddType)
				{
					flag2 = true;
					index2 = j;
					break;
				}
			}
			if (flag2)
			{
				CurrentSelectSubAttrArray.RemoveAt(index2);
			}
			else
			{
				VisionSelectRecommendData visionSelectRecommendData2 = new VisionSelectRecommendData();
				visionSelectRecommendData2.AttrId = data.AttrId;
				visionSelectRecommendData2.AddType = data.AddType;
				CurrentSelectSubAttrArray.Add(visionSelectRecommendData2);
			}
		}
		OnChangeCurrentSelectAttr();
	}

	public void ClearSelectMainPhantom(bool bTriggerDeselectCallback = true)
	{
		bool flag = false;
		if (CurrentSelectMainPhantom != null)
		{
			CurrentSelectMainPhantom = null;
			flag = true;
		}
		RefreshAttrListData(CurrentRoleId);
		if (flag & bTriggerDeselectCallback)
		{
			OnDeselectMainPhantomCallback?.Invoke();
		}
		else
		{
			OnChangeCurrentSelectAttr();
		}
	}

	protected override void OnAfterShow()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(13);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
		}
		SequencePlayer?.StopPlayingSequence();
		SequencePlayer?.PlayLevelSequenceByName("Open");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__73))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
