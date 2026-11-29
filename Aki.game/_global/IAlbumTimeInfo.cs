using System.Collections.Generic;

public interface IAlbumTimeInfo
{
	int AlbumId { get; set; }

	long BeginTime { get; set; }

	long EndTime { get; set; }

	HashSet<int> MusicIds { get; set; }
}
