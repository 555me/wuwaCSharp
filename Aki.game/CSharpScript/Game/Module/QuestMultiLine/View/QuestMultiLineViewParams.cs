using System.Collections.Generic;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;

namespace CSharpScript.Game.Module.QuestMultiLine.View;

public class QuestMultiLineViewParams
{
	public List<QuestMultiLineTimePointData> TimePoints;

	public int ShowTimePointId;

	public bool PlayTimePointComponentAnim;
}
