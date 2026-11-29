using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAiAlertNotifyComponentT
{
	public bool Disabled { get; set; }

	public IExtraAiAlertT ExtraAiAlert { get; set; }

	public List<int> ExcludeEntities { get; set; }

	public string AlertSound { get; set; }

	public byte NullMask { get; set; }

	public IAiAlertNotifyComponentT()
	{
		Disabled = false;
		ExtraAiAlert = null;
		ExcludeEntities = null;
		AlertSound = null;
		NullMask = 0;
	}
}
