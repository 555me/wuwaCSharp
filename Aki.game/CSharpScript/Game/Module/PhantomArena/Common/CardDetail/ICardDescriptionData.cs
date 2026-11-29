using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public interface ICardDescriptionData
{
	string Description { get; set; }

	List<string> DescriptionParams { get; set; }
}
