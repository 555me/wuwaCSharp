using System;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq.Expressions;

namespace Microsoft.CSharp.RuntimeBinder.ComInterop;

internal sealed class ComInvokeAction : InvokeBinder
{
	[RequiresUnreferencedCode("Using dynamic types might cause types or members to be removed by trimmer.")]
	internal ComInvokeAction(CallInfo callInfo)
		: base(callInfo)
	{
	}

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "This whole class is unsafe. Constructors are marked as such.")]
	public override DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion)
	{
		if (ComBinder.TryBindInvoke(this, target, args, out var result))
		{
			return result;
		}
		return errorSuggestion ?? new DynamicMetaObject(Expression.Throw(Expression.New(typeof(NotSupportedException).GetConstructor(new Type[1] { typeof(string) }), Expression.Constant(SR.COMCannotPerformCall)), typeof(object)), target.Restrictions.Merge(BindingRestrictions.Combine(args)));
	}
}
