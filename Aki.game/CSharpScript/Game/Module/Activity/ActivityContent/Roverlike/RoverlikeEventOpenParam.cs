using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEventOpenParam : IRoverlikeEventOpenParam
{
	public int EventIncId { get; set; }

	public List<int> ChoiceList { get; set; } = new List<int>();
}
