using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDescriptionData : ICardDescriptionData
{
	public string Description { get; set; }

	public List<string> DescriptionParams { get; set; }
}
