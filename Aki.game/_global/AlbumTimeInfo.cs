using System.Collections.Generic;

public class AlbumTimeInfo : IAlbumTimeInfo
{
	public int AlbumId { get; set; }

	public long BeginTime { get; set; }

	public long EndTime { get; set; }

	public HashSet<int> MusicIds { get; set; } = new HashSet<int>();
}
