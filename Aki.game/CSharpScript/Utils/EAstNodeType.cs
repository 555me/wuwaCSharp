namespace CSharpScript.Utils;

public enum EAstNodeType
{
	Number,
	Boolean,
	String,
	Array,
	Identifier,
	BinaryOperator,
	UnaryOperator,
	FunctionCall,
	ParenthesizedExpression,
	Index
}
