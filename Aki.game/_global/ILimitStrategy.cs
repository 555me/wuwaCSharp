public interface ILimitStrategy
{
	IValidationResult<ELimitReason> CheckLimit(ILimitContext ctx);
}
