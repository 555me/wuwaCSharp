using System;

namespace CSharpScript.Utils;

public class ReplaceDamageContext : BaseContext, IExpressionContext
{
	public Action<long> DamageCb;

	public EContextType ContextType { get; set; }
}
