using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWarningPreformActivateStateRecordEntityT
{
	public EWarningPreformType Type { get; set; }

	public List<int> TargetEntityIds { get; set; }

	public IWarningPreformActivateStateRecordEntityT()
	{
		Type = EWarningPreformType.FadeInScreen;
		TargetEntityIds = null;
	}
}
