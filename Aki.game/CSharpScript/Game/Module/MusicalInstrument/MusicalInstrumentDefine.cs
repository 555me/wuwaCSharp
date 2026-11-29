using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.MusicalInstrument;

public static class MusicalInstrumentDefine
{
	public const int GUQIN_ITEM_ID = 80700051;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<EInstrumentType, Func<MusicalInstrumentSubController>> MusicalInstrumentSubControllerCreators = new Dictionary<EInstrumentType, Func<MusicalInstrumentSubController>> { 
	{
		(EInstrumentType)0,
		() => new GuqinSubController()
	} };
}
