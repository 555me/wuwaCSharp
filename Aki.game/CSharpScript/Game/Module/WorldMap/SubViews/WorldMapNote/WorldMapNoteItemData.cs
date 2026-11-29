using System;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapNote;

public class WorldMapNoteItemData
{
	public int Id;

	public string IconRes = "";

	public string DescId = "";

	public EMapNoteStyle NoteStyle;

	public Action<int>? ClickCallback;

	public string? CustomDesc;
}
