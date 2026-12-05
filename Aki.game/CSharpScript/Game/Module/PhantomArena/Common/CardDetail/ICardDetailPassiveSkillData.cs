using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public interface ICardDetailPassiveSkillData
{
	string Desc { get; set; }

	List<string> Params { get; set; }

	ICardDetailEffectCountData EffectCountData { get; set; }

	ICardDetailPassiveSkillFieldData FieldData { get; set; }
}
