using System.Collections.Generic;

public class VersionPreheatVoteData
{
	public required string TitleTextId;

	public required string ContentTextId;

	public int CrestIndex;

	public required VersionPreheatVoteToggleData LeftToggleData;

	public required VersionPreheatVoteToggleData RightToggleData;

	public required List<TItem> ItemListData;

	public bool? IsLeftChosen;
}
