using System;
using System.Collections.Generic;

public class MusicSortViewOpenParams : IMusicSortViewOpenParams
{
	public IReadOnlyList<int> MusicList { get; set; } = new List<int>();

	public Action<List<int>> OnCallback { get; set; }
}
