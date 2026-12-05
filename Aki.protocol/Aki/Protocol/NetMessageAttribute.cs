using System;

namespace Aki.Protocol;

public class NetMessageAttribute : Attribute
{
	private EMessageId MessageIdInternal;

	public EMessageId MessageId => MessageIdInternal;

	public NetMessageAttribute(EMessageId messageId)
	{
		MessageIdInternal = messageId;
	}
}
