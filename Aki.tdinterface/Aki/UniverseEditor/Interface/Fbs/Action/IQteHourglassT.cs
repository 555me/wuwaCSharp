using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IQteHourglassT
{
	public ESimpleGameplayType Type { get; set; }

	public List<int> QteIds { get; set; }

	public List<IQteHourglassConfigT> QteConfigs { get; set; }

	public byte NullMask { get; set; }

	public IQteHourglassT()
	{
		Type = ESimpleGameplayType.Cipher;
		QteIds = null;
		QteConfigs = null;
		NullMask = 0;
	}
}
