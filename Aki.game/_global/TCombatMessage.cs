using System.Runtime.CompilerServices;
using Aki.Protocol;
using Google.Protobuf;

public class TCombatMessage
{
	public CombatCommon CombatCommon { get; set; }

	public ENotifyMessageId MessageId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public IMessage Message { get; set; }

	public double ExecuteTime { get; set; }

	public TCombatMessage(CombatCommon combatCommon, ENotifyMessageId messageId, IMessage message, double executeTime)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		CombatCommon = combatCommon;
		MessageId = messageId;
		Message = message;
		ExecuteTime = executeTime;
	}
}
