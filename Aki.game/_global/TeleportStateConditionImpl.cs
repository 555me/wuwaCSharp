public class TeleportStateConditionImpl : ISkipTeleportStateCondition, ISkipCondition<ESkipConditionType>
{
	public ESkipConditionType ConditionType { get; set; }

	public int MarkId { get; set; }

	public ETeleportState CheckTeleportState { get; set; }
}
