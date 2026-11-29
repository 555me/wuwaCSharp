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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLevelTipsItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTips = 0;

		public const int LineLayout = 1;

		public const int ItemLevelLine = 2;

		public const int ItemLastLine = 3;

		public const int TxtLevelProgress = 4;

		public const int PanelEffect = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeLevelTipsItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeLevelTipsItem roverlikeLevelTipsItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeLevelTipsItem.LastNode = new RoverlikeRogueLevelLineItem();
					UniTask val = roverlikeLevelTipsItem.LastNode.CreateThenShowByActorAsync(((UActorComponent)roverlikeLevelTipsItem.GetItem(3)).GetOwner());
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

	private GenericLayout<RoverlikeRogueLevelLineItem, IRoverlikeRogueLevelLineData>? LineLayout;

	private RoverlikeRogueLevelLineItem? LastNode;

	private int CurrentLevelIndex = -1;

	public bool ShowCurrentNode = true;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<RoverlikeRogueLevelLineItem> gridProxyCreateFunction = CreateLevelLineItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LineLayout = new GenericLayout<RoverlikeRogueLevelLineItem, IRoverlikeRogueLevelLineData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		GetItem(5).SetUIActive(false);
		((UUIItem)GetText(4)).SetUIActive(true);
	}

	private RoverlikeRogueLevelLineItem CreateLevelLineItem()
	{
		return new RoverlikeRogueLevelLineItem();
	}

	public void Refresh(RoverlikeInstanceData instanceData, bool combinationText, Action? callback = null)
	{
		List<IRoverlikeRogueLevelLineData> dataList = BuildLevelLineDataList(instanceData);
		RefreshTips(instanceData, combinationText);
		RefreshLines(dataList, callback);
	}

	public void PlayCurrentLevelSequence(string sequenceName)
	{
		GetLevelLineItem(CurrentLevelIndex)?.PlayCurrentNodeSequence(sequenceName);
	}

	public void SetEffectPanelVisible(bool bVisible)
	{
		GetItem(5).SetUIActive(bVisible);
	}

	private void RefreshTips(RoverlikeInstanceData instanceData, bool combinationText)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roomTypeConfig = RoverlikeConfig.Instance.GetRoomTypeConfig(instanceData.CurRoomTypeId);
		string text;
		if (!roomTypeConfig.HasValue)
		{
			text = "";
		}
		else
		{
			RoverRogueRoomType value = roomTypeConfig.Value;
			text = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
		}
		string text2 = text;
		IReadOnlyList<RoverRogueRoad> roadByRoadType = RoverlikeConfig.Instance.GetRoadByRoadType(instanceData.RoadTypeId);
		int count = roadByRoadType.Count;
		int num = instanceData.CurLayer - 1;
		(int, int) currentFloorRange = GetCurrentFloorRange(instanceData, num, count);
		int item = currentFloorRange.Item1;
		int item2 = currentFloorRange.Item2;
		int num2 = num - item + 1;
		int num3 = item2 - item;
		int currentFloorNumber = GetCurrentFloorNumber(instanceData, num);
		if (combinationText)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoverRogue_ProcessingFloor", new _003C_003Ez__ReadOnlyArray<object>(new object[4] { num2, num3, currentFloorNumber, text2 }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoverRogue_RoomTypeTitle", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentFloorNumber, text2 }));
		}
		int? num4;
		if (num < 0 || num >= roadByRoadType.Count)
		{
			num4 = null;
		}
		else
		{
			RoverRogueRoad val = roadByRoadType[num];
			num4 = val.LayerType;
		}
		int? num5 = num4;
		if (num5 == 2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoverRogue_RoomProcessTitleLittleBoss");
		}
		else if (num5 == 3)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoverRogue_RoomProcessTitleBigBoss");
		}
	}

	private void RefreshLines(List<IRoverlikeRogueLevelLineData> dataList, Action? callback = null)
	{
		if (dataList.Count == 0)
		{
			CurrentLevelIndex = -1;
			callback?.Invoke();
			return;
		}
		int num = dataList.Count - 1;
		CurrentLevelIndex = dataList.FindIndex((IRoverlikeRogueLevelLineData data) => data.IsCurrent);
		LineLayout?.RefreshByData(dataList.GetRange(0, num), callback);
		LastNode?.Refresh(dataList[num], isSelected: false, num);
		LastNode?.SetActive(visibility: true);
	}

	private RoverlikeRogueLevelLineItem? GetLevelLineItem(int index)
	{
		if (index < 0)
		{
			return null;
		}
		IReadOnlyList<IRoverlikeRogueLevelLineData> readOnlyList = LineLayout?.GetDatas();
		if (readOnlyList != null && index < readOnlyList.Count)
		{
			return LineLayout?.GetLayoutItemByIndex(index);
		}
		return LastNode;
	}

	private List<IRoverlikeRogueLevelLineData> BuildLevelLineDataList(RoverlikeInstanceData instanceData)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		List<IRoverlikeRogueLevelLineData> list = new List<IRoverlikeRogueLevelLineData>();
		IReadOnlyList<RoverRogueRoad> roadByRoadType = RoverlikeConfig.Instance.GetRoadByRoadType(instanceData.RoadTypeId);
		int count = roadByRoadType.Count;
		if (roadByRoadType.Count == 0 || count == 0)
		{
			return list;
		}
		int num = instanceData.CurLayer - 1;
		(int, int) currentFloorRange = GetCurrentFloorRange(instanceData, num, count);
		int item = currentFloorRange.Item1;
		int item2 = currentFloorRange.Item2;
		for (int i = item; i < item2; i++)
		{
			if (i < roadByRoadType.Count)
			{
				RoverRogueRoad val = roadByRoadType[i];
				RoverlikeRogueLevelLineData item3 = new RoverlikeRogueLevelLineData
				{
					LayerType = (ERoverlikeRoadLayerType)val.LayerType,
					IsCurrent = (i == num),
					IsPassed = (i < num),
					ShowCurrent = ShowCurrentNode
				};
				list.Add(item3);
			}
		}
		return list;
	}

	private (int, int) GetCurrentFloorRange(RoverlikeInstanceData instanceData, int curIndex, int total)
	{
		List<int> roadLayerIndexList = instanceData.RoadLayerIndexList;
		for (int num = roadLayerIndexList.Count - 1; num >= 0; num--)
		{
			if (curIndex >= roadLayerIndexList[num])
			{
				int item = roadLayerIndexList[num];
				int item2 = ((num + 1 < roadLayerIndexList.Count) ? roadLayerIndexList[num + 1] : total);
				return (item, item2);
			}
		}
		return (0, total);
	}

	private int GetCurrentFloorNumber(RoverlikeInstanceData instanceData, int curIndex)
	{
		List<int> roadLayerIndexList = instanceData.RoadLayerIndexList;
		for (int num = roadLayerIndexList.Count - 1; num >= 0; num--)
		{
			if (curIndex >= roadLayerIndexList[num])
			{
				return num + 1;
			}
		}
		return 1;
	}
}
