using System;
using System.Collections.Generic;

public class Parser
{
	private readonly List<IToken> Tokens = new List<IToken>();

	private int Index;

	private readonly string Expression;

	public Parser(string expression)
	{
		Expression = expression;
		Tokenize();
	}

	public void Tokenize()
	{
		string text = "";
		for (int i = 0; i < Expression.Length; i++)
		{
			char c = Expression[i];
			if (c == ' ')
			{
				continue;
			}
			if ("|&!".Contains(c))
			{
				if (text != "")
				{
					Tokens.Add(new IToken
					{
						Type = "number",
						Value = text
					});
					text = "";
				}
				if (i + 1 < Expression.Length && Expression[i + 1] == c)
				{
					Tokens.Add(new IToken
					{
						Type = "operator",
						Value = string.Concat(new ReadOnlySpan<char>((char)c), new ReadOnlySpan<char>((char)c))
					});
					i++;
				}
				else
				{
					Tokens.Add(new IToken
					{
						Type = "operator",
						Value = c.ToString()
					});
				}
			}
			else if ("()".Contains(c))
			{
				if (text != "")
				{
					Tokens.Add(new IToken
					{
						Type = "number",
						Value = text
					});
					text = "";
				}
				Tokens.Add(new IToken
				{
					Type = "parenthesis",
					Value = c.ToString()
				});
			}
			else
			{
				text += c;
			}
		}
		if (text != "")
		{
			Tokens.Add(new IToken
			{
				Type = "number",
				Value = text
			});
		}
	}

	public ILogicalStructure Parse()
	{
		if (Tokens.Count == 0)
		{
			throw new Exception("No tokens to parse");
		}
		ILogicalStructure result = ParseExpression();
		if (Index != Tokens.Count)
		{
			throw new Exception("Unexpected tokens after parsing");
		}
		return result;
	}

	private ILogicalStructure ParseExpression()
	{
		return ParseOr();
	}

	private ILogicalStructure ParseOr()
	{
		ILogicalStructure logicalStructure = ParseAnd();
		while (Index < Tokens.Count && Tokens[Index].Value == "||")
		{
			Index++;
			ILogicalStructure logicalStructure2 = new ILogicalStructure();
			logicalStructure2.Or = new ILogicalStructure[2]
			{
				logicalStructure,
				ParseAnd()
			};
			logicalStructure = logicalStructure2;
		}
		return logicalStructure;
	}

	private ILogicalStructure ParseAnd()
	{
		ILogicalStructure logicalStructure = ParseNot();
		while (Index < Tokens.Count && Tokens[Index].Value == "&&")
		{
			Index++;
			ILogicalStructure logicalStructure2 = new ILogicalStructure();
			logicalStructure2.And = new ILogicalStructure[2]
			{
				logicalStructure,
				ParseNot()
			};
			logicalStructure = logicalStructure2;
		}
		return logicalStructure;
	}

	private ILogicalStructure ParseNot()
	{
		if (Index < Tokens.Count && Tokens[Index].Value == "!")
		{
			Index++;
			return new ILogicalStructure
			{
				Not = ParseNot()
			};
		}
		return ParseFactor();
	}

	private ILogicalStructure ParseFactor()
	{
		if (Index >= Tokens.Count)
		{
			throw new Exception("Unexpected end of input");
		}
		if (Tokens[Index].Value == "(")
		{
			Index++;
			ILogicalStructure result = ParseExpression();
			if (Index >= Tokens.Count || Tokens[Index].Value != ")")
			{
				throw new Exception("Missing closing parenthesis");
			}
			Index++;
			return result;
		}
		IToken token = Tokens[Index];
		if (token.Type == "number")
		{
			Index++;
			return new ILogicalStructure
			{
				Index = int.Parse(token.Value)
			};
		}
		throw new Exception("Unexpected token type");
	}
}
