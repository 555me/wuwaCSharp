using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeEventOpenParam
{
	int EventIncId { get; set; }

	List<int> ChoiceList { get; set; }
}
