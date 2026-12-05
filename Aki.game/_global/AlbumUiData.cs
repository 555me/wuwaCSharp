using System.Runtime.CompilerServices;
using Aki.Config;

public class AlbumUiData : IAlbumUiData
{
	public int Id { get; set; }

	public PhonographAlbum Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int UnlockMusicNum { get; set; }

	public int AllMusicNum { get; set; }

	public bool? IsSelected { get; set; }
}
