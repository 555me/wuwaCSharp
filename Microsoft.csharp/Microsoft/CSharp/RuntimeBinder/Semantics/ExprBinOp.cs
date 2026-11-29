namespace Microsoft.CSharp.RuntimeBinder.Semantics;

internal sealed class ExprBinOp : ExprOperator
{
	public Expr OptionalLeftChild { get; set; }

	public Expr OptionalRightChild { get; set; }

	public bool IsLifted { set; }

	public ExprBinOp(ExpressionKind kind, CType type, Expr left, Expr right)
		: base(kind, type)
	{
		Flags = EXPRFLAG.EXF_BINOP;
		OptionalLeftChild = left;
		OptionalRightChild = right;
	}

	public ExprBinOp(ExpressionKind kind, CType type, Expr left, Expr right, Expr call, MethPropWithInst userMethod)
		: base(kind, type, call, userMethod)
	{
		Flags = EXPRFLAG.EXF_BINOP;
		OptionalLeftChild = left;
		OptionalRightChild = right;
	}

	public void SetAssignment()
	{
		Flags |= EXPRFLAG.EXF_ASSGOP;
	}
}
