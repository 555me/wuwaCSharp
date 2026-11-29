namespace CSharpScript.Utils;

public class BuffDamageContext : BaseContext, IExpressionContext
{
	public IBuffDamageParam DamageParam;

	public Partial_RequirementPayload Payload;

	public long ContextId;

	public BaseDamageComponent Victim;

	public EContextType ContextType { get; set; }
}
