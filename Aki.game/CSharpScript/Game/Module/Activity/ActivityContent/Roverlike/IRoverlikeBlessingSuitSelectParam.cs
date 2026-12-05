using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeBlessingSuitSelectParam
{
	List<IRoverlikeBlessingSuitData> SuitDataList { get; set; }

	int SelectedIndex { get; set; }
}
