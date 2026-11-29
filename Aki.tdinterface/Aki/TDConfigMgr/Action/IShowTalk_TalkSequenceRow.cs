using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalk_TalkSequenceRow
{
	private Aki.TDConfigMgr.Action.Fb.IShowTalk_TalkSequenceRow FbInstance;

	public virtual List<int> Items => FbInstance.Items;

	public static IShowTalk_TalkSequenceRow Create(Aki.TDConfigMgr.Action.Fb.IShowTalk_TalkSequenceRow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalk_TalkSequenceRow
		{
			FbInstance = instance
		};
	}
}
