using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ShowMessage : ActionParams
{
	private IShowMessage Instance;

	public virtual string Content => Instance.Content;

	public static ShowMessage Create(IShowMessage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ShowMessage
		{
			Instance = instance.Value
		};
	}
}
