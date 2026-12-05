using Aki.Config;

public interface IAlbumUiData
{
	int Id { get; set; }

	PhonographAlbum Config { get; set; }

	int UnlockMusicNum { get; set; }

	int AllMusicNum { get; set; }

	bool? IsSelected { get; set; }
}
