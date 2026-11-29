namespace CSharpScript.Utils;

public enum ENodeType
{
	OR,
	AND,
	NOT,
	SequenceTrue,
	Equal,
	NotEqual,
	LessEqual,
	Less,
	GreaterEqual,
	Greater,
	FunctionCall,
	MemberAccess,
	Variable,
	Bool,
	String,
	Number
}
