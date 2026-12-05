using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExtraAiAlertT
{
	public int MoveAlert { get; set; }

	public int StopAlert { get; set; }

	public List<IStateAlertT> SelfStateAlert { get; set; }

	public byte NullMask { get; set; }

	public IExtraAiAlertT()
	{
		MoveAlert = 0;
		StopAlert = 0;
		SelfStateAlert = null;
		NullMask = 0;
	}
}
