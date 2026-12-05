using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeBlessingSuitData
{
	int SuitId { get; set; }

	List<int> BlessingIdList { get; set; }
}
