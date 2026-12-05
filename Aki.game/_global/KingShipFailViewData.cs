using System;

public class KingShipFailViewData : IKingShipFailViewData
{
	public int CardId { get; set; }

	public Action OnCloseCallBack { get; set; }
}
