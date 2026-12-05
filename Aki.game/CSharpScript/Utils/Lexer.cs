using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CSharpScript.Utils;

public class Lexer
{
	private int Position;

	private readonly string InputString;

	public Lexer(string inputString)
	{
		InputString = inputString;
	}

	public List<IToken> Tokenize()
	{
		List<IToken> list = new List<IToken>();
		while (Position < InputString.Length)
		{
			char c = InputString[Position];
			if (Regex.IsMatch(c.ToString(), "\\d"))
			{
				list.Add(ReadNumber());
				continue;
			}
			if (Regex.IsMatch(c.ToString(), "[a-zA-Z]"))
			{
				list.Add(ReadIdentifier());
				continue;
			}
			if (Regex.IsMatch(c.ToString(), "['`\"]"))
			{
				list.Add(ReadString());
				continue;
			}
			if (Regex.IsMatch(c.ToString(), "[\\+\\-\\*\\/\\%\\>\\<\\=\\!\\&\\|]"))
			{
				list.Add(ReadOperator());
				continue;
			}
			switch (c)
			{
			case ',':
				list.Add(new Token
				{
					TokenType = ETokenType.Comma,
					TokenString = ","
				});
				Position++;
				continue;
			case '(':
				list.Add(new Token
				{
					TokenType = ETokenType.LParen,
					TokenString = "("
				});
				Position++;
				continue;
			case ')':
				list.Add(new Token
				{
					TokenType = ETokenType.RParen,
					TokenString = ")"
				});
				Position++;
				continue;
			case '[':
				list.Add(new Token
				{
					TokenType = ETokenType.LBracket,
					TokenString = "["
				});
				Position++;
				continue;
			case ']':
				list.Add(new Token
				{
					TokenType = ETokenType.RBracket,
					TokenString = "]"
				});
				Position++;
				continue;
			}
			if (Regex.IsMatch(c.ToString(), "\\s"))
			{
				Position++;
				continue;
			}
			throw new Exception($"Invalid character: {c}");
		}
		list.Add(new Token
		{
			TokenType = ETokenType.EndOfInput,
			TokenString = ""
		});
		return list;
	}

	private IToken ReadNumber()
	{
		string text = "";
		while (Position < InputString.Length && Regex.IsMatch(InputString[Position].ToString(), "\\d"))
		{
			text += InputString[Position];
			Position++;
		}
		if (Position < InputString.Length && InputString[Position] == '.')
		{
			text += ".";
			Position++;
			while (Position < InputString.Length && Regex.IsMatch(InputString[Position].ToString(), "\\d"))
			{
				text += InputString[Position];
				Position++;
			}
		}
		return new Token
		{
			TokenType = ETokenType.Number,
			TokenString = text
		};
	}

	private IToken ReadIdentifier()
	{
		string text = "";
		while (Position < InputString.Length && Regex.IsMatch(InputString[Position].ToString(), "[a-zA-Z0-9]"))
		{
			text += InputString[Position++];
		}
		switch (text)
		{
		case "TRUE":
		case "FALSE":
			return new Token
			{
				TokenType = ETokenType.Boolean,
				TokenString = text.ToLower()
			};
		case "AND":
			return new Token
			{
				TokenType = ETokenType.Operator,
				TokenString = "&&"
			};
		case "OR":
			return new Token
			{
				TokenType = ETokenType.Operator,
				TokenString = "||"
			};
		case "XOR":
			return new Token
			{
				TokenType = ETokenType.Operator,
				TokenString = "!="
			};
		case "NOT":
			return new Token
			{
				TokenType = ETokenType.Operator,
				TokenString = "!"
			};
		default:
			return new Token
			{
				TokenType = ETokenType.Identifier,
				TokenString = text
			};
		}
	}

	private IToken ReadString()
	{
		char c = InputString[Position++];
		string text = "";
		while (Position < InputString.Length)
		{
			char c2 = InputString[Position++];
			if (c2 == c)
			{
				return new Token
				{
					TokenType = ETokenType.String,
					TokenString = text
				};
			}
			text += c2;
		}
		throw new Exception("Invalid string: " + text);
	}

	private IToken ReadOperator()
	{
		string text = "";
		while (Position < InputString.Length && Regex.IsMatch(InputString[Position].ToString(), "[\\+\\-\\*\\/\\%\\>\\<\\=\\!\\&\\|]"))
		{
			text += InputString[Position];
			Position++;
		}
		return new Token
		{
			TokenType = ETokenType.Operator,
			TokenString = text
		};
	}
}
