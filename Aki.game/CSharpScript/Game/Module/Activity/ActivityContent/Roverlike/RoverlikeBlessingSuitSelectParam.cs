using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingSuitSelectParam : IRoverlikeBlessingSuitSelectParam
{
	public List<IRoverlikeBlessingSuitData> SuitDataList { get; set; } = new List<IRoverlikeBlessingSuitData>();

	public int SelectedIndex { get; set; }
}
