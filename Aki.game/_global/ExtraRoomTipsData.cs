using System;

public class ExtraRoomTipsData : IExtraRoomTipsData
{
	public int CurScore { get; set; }

	public int MaxScore { get; set; }

	public Action? CancelFunc { get; set; }

	public Action? ConfirmFunc { get; set; }
}
