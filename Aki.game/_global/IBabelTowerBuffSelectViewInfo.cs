using System;
using System.Collections.Generic;

public interface IBabelTowerBuffSelectViewInfo
{
	int LevelId { get; set; }

	int MaxSelectBuffCount { get; set; }

	List<int> CurrentSelectBuffList { get; set; }

	int ShowBuffId { get; set; }

	List<IBabelTowerBuffInfo> AllBuffList { get; set; }

	Action<List<int>> OnConfirmCallBack { get; set; }
}
