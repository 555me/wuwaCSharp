using System;
using System.Collections.Generic;

public interface IMusicSortViewOpenParams
{
	IReadOnlyList<int> MusicList { get; set; }

	Action<List<int>> OnCallback { get; set; }
}
