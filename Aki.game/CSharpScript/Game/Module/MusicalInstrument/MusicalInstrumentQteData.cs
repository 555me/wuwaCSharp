using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class MusicalInstrumentQteData
{
	public EInstrumentType InstrumentType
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

	public int QteId { get; set; }

	public List<MusicalInstrumentQteItemData> ItemDataList { get; set; }

	public string? AudioEvent { get; set; }

	public Action<bool>? FinishCallback { get; set; }
}
