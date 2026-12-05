using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailPassiveSkillData : ICardDetailPassiveSkillData
{
	public string Desc { get; set; }

	public List<string> Params { get; set; }

	public ICardDetailEffectCountData EffectCountData { get; set; }

	public ICardDetailPassiveSkillFieldData FieldData { get; set; }
}
