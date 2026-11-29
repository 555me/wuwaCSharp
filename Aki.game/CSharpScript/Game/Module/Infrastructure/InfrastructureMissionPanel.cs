using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureMissionPanel : GridProxyAbstract<IInfrastructureMissionPanelData>
{
	private class EChildType
	{
		public const int TextName = 0;

		public const int BtnGoto = 1;

		public const int PanelVertical = 2;

		public const int TextMission = 3;

		public const int PanelVerticalMissions = 4;

		public const int Mission = 5;

		public const int RedDot = 6;

		public const int SpriteIcon = 7;

		public const int SpriteTitleIcon = 8;

		public const int TextDes = 9;

		public const int PanelColorMask = 10;

		public const int PanelAnim = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMissionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureMissionPanel infrastructureMissionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					infrastructureMissionPanel.MissionItemLayout = new GenericLayout<InfrastructureMissionItem, InfrastructureMissionItemData>((UUILayoutBase)(object)infrastructureMissionPanel.GetVerticalLayout(4), () => new InfrastructureMissionItem());
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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

	private IInfrastructureMissionPanelData Data;

	private GenericLayout<InfrastructureMissionItem, InfrastructureMissionItemData> MissionItemLayout;

	protected LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnGotoClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(11).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.QuestViewItem, GetItem(6));
	}

	public override void Refresh(IInfrastructureMissionPanelData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RedDotController.Instance.UnBindGivenUi(ERedDotName.QuestViewItem, GetItem(6));
		if (data.Index == InfrastructureDefine.EMainMissionIndex.Quest)
		{
			RefreshQuestPanel();
		}
		else
		{
			RefreshBuildPanel();
		}
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private void RefreshQuestPanel()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		GetText(0).ShowTextNew("BuildRoadNet_CoreTask");
		GetItem(6).SetUIActive(true);
		InfrastructureModel instance = InfrastructureModel.Instance;
		InfrastructureConfig instance2 = InfrastructureConfig.Instance;
		int currentQuestId = instance.GetCurrentQuestId();
		int fireLevel = instance.FireLevel;
		Nullable levelConfigById = instance2.GetLevelConfigById(fireLevel);
		InfrLevel value = levelConfigById.Value;
		int num = ListExtensions.IndexOf<int>((IReadOnlyList<int>)value.QuestIds(), currentQuestId);
		RedDotController.Instance.BindRedDot(ERedDotName.QuestViewItem, GetItem(6), null, currentQuestId);
		UUIText? text = GetText(3);
		value = levelConfigById.Value;
		text.ShowTextNew(value.QuestDescriptions(num));
		if (fireLevel < instance2.GetMaxLevel())
		{
			Nullable levelConfigById2 = instance2.GetLevelConfigById(fireLevel + 1);
			UUIText? text2 = GetText(9);
			long fireExp = instance.FireExp;
			value = levelConfigById2.Value;
			((UUIItem)text2).SetUIActive(fireExp >= value.Exp);
		}
		SetSpriteByPath("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity30/ActivityInfrastructure/Main/SP_IconActivityInfrastructure8.SP_IconActivityInfrastructure8", GetSprite(8), setSize: true);
	}

	private void RefreshBuildPanel()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureModel instance = InfrastructureModel.Instance;
		InfrastructureConfig instance2 = InfrastructureConfig.Instance;
		GetItem(6).SetUIActive(false);
		int num = instance.TracedRoadId;
		if (num == 0)
		{
			num = instance.RecommendRoadId;
		}
		Nullable roadConfigById = instance2.GetRoadConfigById(num);
		List<InfrastructureMissionItemData> list = new List<InfrastructureMissionItemData>();
		List<KeyValuePair<int, int>> list2 = new List<KeyValuePair<int, int>>();
		InfrRoadBuild value = roadConfigById.Value;
		foreach (DicIntInt item in value.RequirementIter())
		{
			DicIntInt current = item;
			list2.Add(new KeyValuePair<int, int>(current.Key, current.Value));
		}
		list2.Sort((KeyValuePair<int, int> a, KeyValuePair<int, int> b) => a.Key.CompareTo(b.Key));
		foreach (var (num4, maxCount) in list2)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num4);
			list.Add(new InfrastructureMissionItemData
			{
				DesText = (itemConfigData?.Name ?? ""),
				MaxCount = maxCount,
				CurrentCount = InventoryModel.Instance.GetItemCountByConfigId(num4)
			});
		}
		MissionItemLayout?.RefreshByData(list);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "BuildRoadNet_RoadTask", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			instance.GetCompleteRoadIds().Count,
			instance2.GetRoadConfigList().Count
		}));
		GetText(0).ShowTextNew("BuildRoadNet_RoadTask");
		UUIText? text = GetText(3);
		value = roadConfigById.Value;
		text.ShowTextNew(value.QuestDescription);
	}

	private void OnGotoClick()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		IInfrastructureMissionPanelData data = Data;
		if (data != null && data.Index == InfrastructureDefine.EMainMissionIndex.Quest)
		{
			int fireLevel = InfrastructureModel.Instance.FireLevel;
			InfrLevel value = InfrastructureConfig.Instance.GetLevelConfigById(fireLevel).Value;
			{
				foreach (int item in value.QuestIdsIter())
				{
					Quest quest = QuestNewModel.Instance.GetQuest(item);
					if (quest == null || !quest.CanShowInUiPanel())
					{
						continue;
					}
					UiManager.Instance.OpenView(EUiViewName.QuestView, item, (bool _, int _) =>
					{
						InfrastructureActivityData activityData = InfrastructureModel.Instance.GetActivityData();
						if (activityData != null)
						{
							EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
						}
					});
					break;
				}
				return;
			}
		}
		int num = InfrastructureModel.Instance.TracedRoadId;
		if (num == 0)
		{
			num = InfrastructureModel.Instance.RecommendRoadId;
		}
		Nullable roadConfigById = InfrastructureConfig.Instance.GetRoadConfigById(num);
		QuestNewModel instance = QuestNewModel.Instance;
		InfrRoadBuild value2 = roadConfigById.Value;
		if ((int)instance.GetQuestState(value2.BuildConditionQuestId) == 3)
		{
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
			{
				MarkType = EMarkType.InfrRoad
			};
			value2 = roadConfigById.Value;
			worldMapViewOpenParams.MarkId = value2.MarkId;
			WorldMapViewOpenParams data2 = worldMapViewOpenParams;
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
		}
		else
		{
			value2 = roadConfigById.Value;
			SkipTaskManager.RunByConfigId(value2.JumpId);
		}
	}

	public void PlayFocusSequence()
	{
		GetItem(11).SetUIActive(true);
		LevelSequencePlayer.PlayLevelSequenceByName("Update");
	}
}
