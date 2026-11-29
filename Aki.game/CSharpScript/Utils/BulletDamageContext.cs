namespace CSharpScript.Utils;

public class BulletDamageContext : BaseContext, IExpressionContext
{
	public IBulletDamageParam DamageParam;

	public int BulletEntityId;

	public long ContextId;

	public BulletDamageResult Result;

	public BaseDamageComponent Victim;

	public EContextType ContextType { get; set; }
}
