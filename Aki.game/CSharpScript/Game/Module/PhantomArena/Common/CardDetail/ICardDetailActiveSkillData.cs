using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public interface ICardDetailActiveSkillData
{
	string Desc { get; set; }

	List<string> Params { get; set; }
}
