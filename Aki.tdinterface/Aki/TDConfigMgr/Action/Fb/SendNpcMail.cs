using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SendNpcMail : ActionParams
{
	private ISendNpcMail Instance;

	public virtual int MailId => Instance.MailId;

	public static SendNpcMail Create(ISendNpcMail? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SendNpcMail
		{
			Instance = instance.Value
		};
	}
}
