using System;

public interface IExtraRoomTipsData
{
	int CurScore { get; set; }

	int MaxScore { get; set; }

	Action? CancelFunc { get; set; }

	Action? ConfirmFunc { get; set; }
}
