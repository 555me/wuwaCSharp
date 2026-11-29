using System;
using Aki.Config;

namespace CSharpScript.Game.Module.WorldMap;

public interface IMapNoteParams
{
	EMapNoteId MapNoteId { get; set; }

	Action<int> ClickCallBack { get; set; }

	MapNote MapNoteConfig { get; set; }

	int? MapMarkId { get; set; }

	string? CustomDesc { get; set; }
}
