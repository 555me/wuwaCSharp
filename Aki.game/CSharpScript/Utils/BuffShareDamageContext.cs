namespace CSharpScript.Utils;

public class BuffShareDamageContext : BaseContext, IExpressionContext
{
	public IBuffDamageParam DamageParam;

	public Partial_RequirementPayload Payload;

	public float ExtraRate;

	public long ContextId;

	public BaseDamageComponent Victim;

	public EContextType ContextType { get; set; }
}
