public interface ISkipTeleportStateCondition : ISkipCondition<ESkipConditionType>
{
	int MarkId { get; set; }

	ETeleportState CheckTeleportState { get; set; }
}
