using System;
using System.Collections.Generic;

public class BabelTowerBuffSelectViewInfo : IBabelTowerBuffSelectViewInfo
{
	public int LevelId { get; set; }

	public int MaxSelectBuffCount { get; set; }

	public List<int> CurrentSelectBuffList { get; set; }

	public int ShowBuffId { get; set; }

	public List<IBabelTowerBuffInfo> AllBuffList { get; set; }

	public Action<List<int>> OnConfirmCallBack { get; set; }
}
