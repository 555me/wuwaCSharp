using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewPhantomInfoPanel : RoleDevelopProjectOverviewBaseInfoPanel
{
	private enum EComponentType
	{
		JumpButton,
		PhantomSlot0,
		PhantomSlot1,
		PhantomSlot2,
		PhantomSlot3,
		PhantomSlot4,
		BranchRecommendPanel,
		BranchToggle1,
		BranchElementHorizontalLayout1,
		BranchElementItem1,
		BranchToggle2,
		BranchElementHorizontalLayout2,
		BranchElementItem2,
		RecommendPanel,
		ElementHorizontalLayout,
		ElementItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectOverviewPhantomInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectOverviewPhantomInfoPanel roleDevelopProjectOverviewPhantomInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectOverviewPhantomInfoPanel.InitLayouts();
					List<UniTask> list = new List<UniTask>();
					for (int i = 1; i <= 5; i++)
					{
						RoleDevelopProjectPhantomItem roleDevelopProjectPhantomItem = new RoleDevelopProjectPhantomItem();
						list.Add(roleDevelopProjectPhantomItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectOverviewPhantomInfoPanel.GetItem(i)).GetOwner()));
						roleDevelopProjectOverviewPhantomInfoPanel.PhantomItems.Add(roleDevelopProjectPhantomItem);
					}
					int[] array = new int[2] { 7, 10 };
					foreach (int name in array)
					{
						RoleDevelopProjectOverviewSkillBranchItem roleDevelopProjectOverviewSkillBranchItem = new RoleDevelopProjectOverviewSkillBranchItem();
						list.Add(roleDevelopProjectOverviewSkillBranchItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectOverviewPhantomInfoPanel.GetItem(name)).GetOwner()));
						roleDevelopProjectOverviewPhantomInfoPanel.BranchToggleItems.Add(roleDevelopProjectOverviewSkillBranchItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private readonly List<RoleDevelopProjectPhantomItem> PhantomItems = new List<RoleDevelopProjectPhantomItem>();

	private readonly List<RoleDevelopProjectOverviewSkillBranchItem> BranchToggleItems = new List<RoleDevelopProjectOverviewSkillBranchItem>();

	private readonly List<GenericLayout<RoleDevelopProjectOverviewPhantomElementItem, RoleDevelopPhantomElementData>> BranchElementLayouts = new List<GenericLayout<RoleDevelopProjectOverviewPhantomElementItem, RoleDevelopPhantomElementData>>();

	private GenericLayout<RoleDevelopProjectOverviewPhantomElementItem, RoleDevelopPhantomElementData> ElementLayout;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickJumpButton));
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

	private void InitLayouts()
	{
		(int, int)[] array = new (int, int)[2]
		{
			(8, 9),
			(11, 12)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (layoutSlot, itemSlot) = array[i];
			BranchElementLayouts.Add(CreateElementLayout(layoutSlot, itemSlot));
		}
		ElementLayout = CreateElementLayout(14, 15);
	}

	private GenericLayout<RoleDevelopProjectOverviewPhantomElementItem, RoleDevelopPhantomElementData> CreateElementLayout(int layoutSlot, int itemSlot)
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(layoutSlot);
		Func<RoleDevelopProjectOverviewPhantomElementItem> gridProxyCreateFunction = () => new RoleDevelopProjectOverviewPhantomElementItem();
		AActor owner = ((UActorComponent)GetItem(itemSlot)).GetOwner();
		return new GenericLayout<RoleDevelopProjectOverviewPhantomElementItem, RoleDevelopPhantomElementData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnRefreshPanel(bool forceRefresh)
	{
		RefreshPhantomItems();
		RefreshRecommend();
	}

	private void RefreshPhantomItems()
	{
		RoleDevelopData data = Data;
		List<int> phantomIdList = data.GetDevelopRoleData().GetPhantomIdList();
		for (int i = 0; i < PhantomItems.Count; i++)
		{
			int phantomIncId = ((i < phantomIdList.Count) ? phantomIdList[i] : 0);
			PhantomItems[i].Refresh(data, phantomIncId, i, clickEnabled: false);
		}
	}

	private void RefreshRecommend()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		int id = Data.GetId();
		Nullable config = ConfigPhantomRecommendByRoleId.GetConfig(id, true);
		int num;
		if (config.HasValue)
		{
			PhantomRecommend valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.PhantomPlanParamIdLength > 1)
			{
				num = (RoleModel.Instance.IsRoleHasBranch(id) ? 1 : 0);
				goto IL_003e;
			}
		}
		num = 0;
		goto IL_003e;
		IL_003e:
		bool flag = (byte)num != 0;
		GetItem(6).SetUIActive(flag);
		GetItem(13).SetUIActive(!flag);
		if (flag)
		{
			RefreshBranchRecommend(id, config.Value);
			return;
		}
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		List<VisionFetterRecommendInfo>? roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(id);
		int recommendPlanId = developRoleData.GetRecommendPlanId();
		VisionFetterRecommendInfo recommend = FindRecommendByPlanId(roleFetterRecommendInfo, recommendPlanId);
		ElementLayout.RefreshByData(CreateElementDataList(recommend));
	}

	private void RefreshBranchRecommend(int roleId, PhantomRecommend recommendConfig)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(roleId);
		for (int i = 0; i < BranchToggleItems.Count; i++)
		{
			Nullable val = ((i < recommendConfig.PhantomPlanParamIdLength) ? ConfigPhantomPlanParamById.GetConfig(recommendConfig.PhantomPlanParamId(i), true) : ((Nullable)null));
			int num;
			if (val.HasValue)
			{
				RoleModel instance = RoleModel.Instance;
				int roleId2 = roleId;
				PhantomPlanParam value = val.Value;
				num = instance.GetRoleBranchIndexById(roleId2, value.SkillBranchId);
			}
			else
			{
				num = -1;
			}
			int activeBranchIndex = num;
			RoleDevelopProjectOverviewSkillBranchItem roleDevelopProjectOverviewSkillBranchItem = BranchToggleItems[i];
			roleDevelopProjectOverviewSkillBranchItem.SetActiveBranchIndex(activeBranchIndex);
			roleDevelopProjectOverviewSkillBranchItem.RefreshIcon((int iconIndex) => GetSkillBranchIcon(roleId, iconIndex));
			int fetterGroupId = ((i < recommendConfig.RecommendFetterGroupsLength) ? recommendConfig.RecommendFetterGroups(i) : 0);
			VisionFetterRecommendInfo recommend = FindRecommendByFetterGroupId(roleFetterRecommendInfo, fetterGroupId);
			BranchElementLayouts[i].RefreshByData(CreateElementDataList(recommend));
		}
	}

	private static string GetSkillBranchIcon(int roleId, int index)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(roleId, index);
		Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
		object obj;
		if (!skillBranchConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			SkillBranch valueOrDefault = skillBranchConfigById.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	private static VisionFetterRecommendInfo? FindRecommendByPlanId(List<VisionFetterRecommendInfo>? recommendInfoList, int planId)
	{
		if (recommendInfoList == null || recommendInfoList.Count == 0)
		{
			return null;
		}
		return recommendInfoList.Find((VisionFetterRecommendInfo recommend) => recommend.GetPlanId() == planId) ?? recommendInfoList.Find((VisionFetterRecommendInfo recommend) => recommend.GetRecommendFetterGroupId() == planId) ?? recommendInfoList[0];
	}

	private static VisionFetterRecommendInfo? FindRecommendByFetterGroupId(List<VisionFetterRecommendInfo>? recommendInfoList, int fetterGroupId)
	{
		if (recommendInfoList == null || fetterGroupId <= 0)
		{
			return null;
		}
		return recommendInfoList.Find((VisionFetterRecommendInfo recommend) => recommend.GetRecommendFetterGroupId() == fetterGroupId);
	}

	private static List<RoleDevelopPhantomElementData> CreateElementDataList(VisionFetterRecommendInfo? recommend)
	{
		List<RoleDevelopPhantomElementData> list = new List<RoleDevelopPhantomElementData>();
		if (recommend == null)
		{
			return list;
		}
		List<IVisionNewRecommendFetterItemData> list2 = recommend.BuildFetterItemDataList();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(new RoleDevelopPhantomElementData
			{
				FetterGroupId = list2[i].GroupId,
				Count = list2[i].Count,
				ShowAdd = (i < list2.Count - 1)
			});
		}
		return list;
	}

	private void OnClickJumpButton()
	{
		SwitchCategory(ERoleDevelopCategoryType.Phantom);
		RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Overview, ERoleDevelopLogSubPage.OverviewPhantomPageJump);
	}
}
