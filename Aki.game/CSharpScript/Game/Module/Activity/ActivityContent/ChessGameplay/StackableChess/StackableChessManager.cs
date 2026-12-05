using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Common.Component;

namespace CSharpScript.Game.Module.Activity.ActivityContent.ChessGameplay.StackableChess;

public class StackableChessManager : IChessManager
{
	public ChessboardPoint CreateChessboardPoint()
	{
		return new StackableChessboardPoint();
	}

	public ChessItem CreateChessItem()
	{
		return new StackableChessItem();
	}

	public IChessAgent? GetChessAgent(EChessAgentType type, EntityHandle? entityHandle = null)
	{
		if (type == EChessAgentType.EntityComponent)
		{
			WorldEntity worldEntity = entityHandle?.Entity;
			if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
			{
				return ((Entity)worldEntity).GetComponent<StackableChessComponent>();
			}
		}
		return null;
	}

	public void BatchTeleportItemsToPointSorted(List<IChessTransmitData> transmitDataList)
	{
		Dictionary<int, List<IChessTransmitData>> dictionary = new Dictionary<int, List<IChessTransmitData>>();
		foreach (IChessTransmitData transmitData in transmitDataList)
		{
			if (!dictionary.ContainsKey(transmitData.TargetPointId))
			{
				dictionary[transmitData.TargetPointId] = new List<IChessTransmitData>();
			}
			dictionary[transmitData.TargetPointId].Add(transmitData);
		}
		foreach (KeyValuePair<int, List<IChessTransmitData>> item in dictionary)
		{
			int key = item.Key;
			List<IChessTransmitData> value = item.Value;
			value.Sort((IChessTransmitData a, IChessTransmitData b) => a.High - b.High);
			if (!(ChessModel.Instance.GetChessboardPoint(key) is StackableChessboardPoint stackableChessboardPoint))
			{
				continue;
			}
			List<StackableChessItem> list = new List<StackableChessItem>();
			foreach (IChessTransmitData item2 in value)
			{
				if (ChessModel.Instance.GetChessItem(item2.ItemId) is StackableChessItem stackableChessItem)
				{
					ChessboardPoint currentPoint = stackableChessItem.GetCurrentPoint();
					if (currentPoint != null)
					{
						stackableChessItem.DetachSelfFromChain();
						currentPoint.ItemLeave(stackableChessItem);
					}
					list.Add(stackableChessItem);
				}
			}
			foreach (StackableChessItem item3 in list)
			{
				stackableChessboardPoint.ItemEnter(item3);
			}
			StackableChessItem stackableChessItem2 = stackableChessboardPoint.GetHeadItem();
			Vector val = stackableChessboardPoint.GetPointLocation();
			while (stackableChessItem2 != null)
			{
				Rotator pointRotator = stackableChessboardPoint.GetPointRotator(stackableChessItem2.RotationIsForward());
				stackableChessItem2.Teleport(val, pointRotator);
				val = stackableChessItem2.GetStackableLocation() ?? val;
				stackableChessItem2 = stackableChessItem2.GetNextItem();
			}
		}
	}
}
