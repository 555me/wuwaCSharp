using System;
using System.Runtime.CompilerServices;
using Aki.Config;

namespace CSharpScript.Game.Module.WorldMap;

public class MapNoteParams : IMapNoteParams
{
	public EMapNoteId MapNoteId { get; set; }

	public Action<int> ClickCallBack { get; set; }

	public MapNote MapNoteConfig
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

	public int? MapMarkId { get; set; }

	public string? CustomDesc { get; set; }
}
