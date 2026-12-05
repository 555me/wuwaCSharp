using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingSuitData : IRoverlikeBlessingSuitData
{
	public int SuitId { get; set; }

	public List<int> BlessingIdList { get; set; } = new List<int>();
}
