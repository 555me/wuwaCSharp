using System;

public interface IKingShipFailViewData
{
	int CardId { get; set; }

	Action OnCloseCallBack { get; set; }
}
