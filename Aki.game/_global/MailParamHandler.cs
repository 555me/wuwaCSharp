using System;

public class MailParamHandler : IMailParamHandler
{
	private readonly Action<MailData, string> _handler;

	public MailParamHandler(Action<MailData, string> handler)
	{
		_handler = handler;
	}

	public void Handler(MailData instance, string value)
	{
		_handler(instance, value);
	}
}
