namespace CSharpScript.Utils;

public class Token : IToken
{
	public ETokenType TokenType { get; set; }

	public string TokenString { get; set; }
}
