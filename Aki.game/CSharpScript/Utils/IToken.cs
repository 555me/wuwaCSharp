namespace CSharpScript.Utils;

public interface IToken
{
	ETokenType TokenType { get; set; }

	string TokenString { get; set; }
}
