using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ActionParamsConverter))]
public class ActionParams
{
	protected Aki.TDConfigMgr.Action.Fb.ActionParams? FbInstance;

	public static ActionParams Create(Aki.TDConfigMgr.Action.Fb.ActionParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ActionParams
		{
			FbInstance = instance
		};
	}
}
