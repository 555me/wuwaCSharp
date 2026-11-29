using System.Collections.Generic;

public interface IChessManager
{
	ChessboardPoint CreateChessboardPoint();

	ChessItem CreateChessItem();

	IChessAgent? GetChessAgent(EChessAgentType type, EntityHandle? entityHandle = null);

	void BatchTeleportItemsToPointSorted(List<IChessTransmitData> transmitDataList);
}
