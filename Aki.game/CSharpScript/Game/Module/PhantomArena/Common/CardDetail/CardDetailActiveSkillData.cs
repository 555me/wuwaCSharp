using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailActiveSkillData : ICardDetailActiveSkillData
{
	public string Desc { get; set; }

	public List<string> Params { get; set; }
}
