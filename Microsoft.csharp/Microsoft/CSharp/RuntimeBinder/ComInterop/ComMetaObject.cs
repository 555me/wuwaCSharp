using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection;

namespace Microsoft.CSharp.RuntimeBinder.ComInterop;

internal sealed class ComMetaObject : DynamicMetaObject
{
	[RequiresUnreferencedCode("Using dynamic types might cause types or members to be removed by trimmer.")]
	internal ComMetaObject(Expression expression, BindingRestrictions restrictions, object arg)
		: base(expression, restrictions, arg)
	{
	}

	public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args)
	{
		return binder.Defer(args.AddFirst(WrapSelf()));
	}

	public override DynamicMetaObject BindInvoke(InvokeBinder binder, DynamicMetaObject[] args)
	{
		return binder.Defer(args.AddFirst(WrapSelf()));
	}

	public override DynamicMetaObject BindGetMember(GetMemberBinder binder)
	{
		return binder.Defer(WrapSelf());
	}

	public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
	{
		return binder.Defer(WrapSelf(), value);
	}

	public override DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes)
	{
		return binder.Defer(WrapSelf(), indexes);
	}

	public override DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value)
	{
		return binder.Defer(WrapSelf(), indexes.AddLast(value));
	}

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "This whole class is unsafe. Constructors are marked as such.")]
	private DynamicMetaObject WrapSelf()
	{
		return new DynamicMetaObject(ComObject.RcwToComObject(Expression), BindingRestrictions.GetExpressionRestriction(System.Linq.Expressions.Expression.Call(typeof(ComBinder).GetMethod("IsComObject", BindingFlags.Static | BindingFlags.Public), Helpers.Convert(Expression, typeof(object)))));
	}
}
