using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentQteConfig_QteSequenceRow
{
	private Aki.TDConfigMgr.Action.Fb.IInstrumentQteConfig_QteSequenceRow FbInstance;

	public virtual List<int> Items => FbInstance.Items;

	public static IInstrumentQteConfig_QteSequenceRow Create(Aki.TDConfigMgr.Action.Fb.IInstrumentQteConfig_QteSequenceRow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentQteConfig_QteSequenceRow
		{
			FbInstance = instance
		};
	}
}
