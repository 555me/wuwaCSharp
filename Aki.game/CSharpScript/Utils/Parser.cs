using System;
using System.Collections.Generic;

namespace CSharpScript.Utils;

public class Parser
{
	private string Formula = "";

	private int Position;

	private readonly List<IToken> Tokens;

	public Parser(List<IToken> tokens)
	{
		Tokens = tokens;
	}

	public IAstNode Parse(string formula)
	{
		Formula = formula;
		IAstNode result = ParseExpression();
		if (Position != Tokens.Count - 1)
		{
			throw new Exception("Unexpected token when parsing expression " + formula);
		}
		return result;
	}

	private IAstNode ParseExpression()
	{
		return ParseLogicalOr();
	}

	private IAstNode ParseLogicalOr()
	{
		IAstNode astNode = ParseLogicalAnd();
		while (MatchOperator("||"))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode2 = ParseLogicalAnd();
			BinaryOperatorNode binaryOperatorNode = new BinaryOperatorNode();
			binaryOperatorNode.NodeType = EAstNodeType.BinaryOperator;
			binaryOperatorNode.Operator = tokenString;
			binaryOperatorNode.Args = new IAstNode[2] { astNode, astNode2 };
			astNode = binaryOperatorNode;
		}
		return astNode;
	}

	private IAstNode ParseLogicalAnd()
	{
		IAstNode astNode = ParseEquality();
		while (MatchOperator("&&"))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode2 = ParseEquality();
			BinaryOperatorNode binaryOperatorNode = new BinaryOperatorNode();
			binaryOperatorNode.NodeType = EAstNodeType.BinaryOperator;
			binaryOperatorNode.Operator = tokenString;
			binaryOperatorNode.Args = new IAstNode[2] { astNode, astNode2 };
			astNode = binaryOperatorNode;
		}
		return astNode;
	}

	private IAstNode ParseEquality()
	{
		IAstNode astNode = ParseComparison();
		while (MatchOperator("==", "!="))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode2 = ParseComparison();
			BinaryOperatorNode binaryOperatorNode = new BinaryOperatorNode();
			binaryOperatorNode.NodeType = EAstNodeType.BinaryOperator;
			binaryOperatorNode.Operator = tokenString;
			binaryOperatorNode.Args = new IAstNode[2] { astNode, astNode2 };
			astNode = binaryOperatorNode;
		}
		return astNode;
	}

	private IAstNode ParseComparison()
	{
		IAstNode astNode = ParseAddition();
		while (MatchOperator(">", ">=", "<", "<="))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode2 = ParseAddition();
			BinaryOperatorNode binaryOperatorNode = new BinaryOperatorNode();
			binaryOperatorNode.NodeType = EAstNodeType.BinaryOperator;
			binaryOperatorNode.Operator = tokenString;
			binaryOperatorNode.Args = new IAstNode[2] { astNode, astNode2 };
			astNode = binaryOperatorNode;
		}
		return astNode;
	}

	private IAstNode ParseAddition()
	{
		IAstNode astNode = ParseMultiplication();
		while (MatchOperator("+", "-"))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode2 = ParseMultiplication();
			BinaryOperatorNode binaryOperatorNode = new BinaryOperatorNode();
			binaryOperatorNode.NodeType = EAstNodeType.BinaryOperator;
			binaryOperatorNode.Operator = tokenString;
			binaryOperatorNode.Args = new IAstNode[2] { astNode, astNode2 };
			astNode = binaryOperatorNode;
		}
		return astNode;
	}

	private IAstNode ParseMultiplication()
	{
		IAstNode astNode = ParseUnary();
		while (MatchOperator("*", "/", "%"))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode2 = ParseUnary();
			BinaryOperatorNode binaryOperatorNode = new BinaryOperatorNode();
			binaryOperatorNode.NodeType = EAstNodeType.BinaryOperator;
			binaryOperatorNode.Operator = tokenString;
			binaryOperatorNode.Args = new IAstNode[2] { astNode, astNode2 };
			astNode = binaryOperatorNode;
		}
		return astNode;
	}

	private IAstNode ParseUnary()
	{
		if (MatchOperator("+", "-", "!"))
		{
			string tokenString = PreviousToken().TokenString;
			IAstNode astNode = ParseUnary();
			UnaryOperatorNode unaryOperatorNode = new UnaryOperatorNode();
			unaryOperatorNode.NodeType = EAstNodeType.UnaryOperator;
			unaryOperatorNode.Operator = tokenString;
			unaryOperatorNode.Args = new IAstNode[1] { astNode };
			return unaryOperatorNode;
		}
		return ParsePrimary();
	}

	private IAstNode ParsePrimary()
	{
		IToken token = CurrentToken();
		if (token.TokenType == ETokenType.Number)
		{
			Advance();
			return new NumberNode
			{
				NodeType = EAstNodeType.Number,
				Value = TFormulaValue.FromDouble(double.Parse(token.TokenString))
			};
		}
		if (token.TokenType == ETokenType.Boolean)
		{
			Advance();
			return new BooleanNode
			{
				NodeType = EAstNodeType.Boolean,
				Value = (token.TokenString == "true")
			};
		}
		if (token.TokenType == ETokenType.String)
		{
			Advance();
			return new StringNode
			{
				NodeType = EAstNodeType.String,
				Value = token.TokenString
			};
		}
		if (token.TokenType == ETokenType.Identifier)
		{
			string tokenString = token.TokenString;
			Advance();
			if (Match(ETokenType.LParen))
			{
				return ParseFunctionCall(tokenString);
			}
			IAstNode astNode = new IdentifierNode
			{
				NodeType = EAstNodeType.Identifier,
				Value = tokenString
			};
			while (Match(ETokenType.LBracket))
			{
				IAstNode index = ParseExpression();
				Consume(ETokenType.RBracket, "Expected ']' after array when parsing expression " + Formula);
				astNode = new IndexNode
				{
					NodeType = EAstNodeType.Index,
					Value = astNode,
					Index = index
				};
			}
			return astNode;
		}
		if (Match(ETokenType.LParen))
		{
			IAstNode value = ParseExpression();
			Consume(ETokenType.RParen, "Expected ')' after expression when parsing " + Formula);
			return new ParenthesizedExpressionNode
			{
				NodeType = EAstNodeType.ParenthesizedExpression,
				Value = value
			};
		}
		if (Match(ETokenType.LBracket))
		{
			return ParseArray();
		}
		throw new Exception(token.TokenString + " when parsing expression " + Formula);
	}

	private IAstNode ParseFunctionCall(string name)
	{
		List<IAstNode> list = new List<IAstNode>();
		if (!Check(ETokenType.RParen))
		{
			do
			{
				list.Add(ParseExpression());
			}
			while (Match(ETokenType.Comma));
		}
		Consume(ETokenType.RParen, "Expected ')' after arguments when parsing expression " + Formula);
		return new FunctionCallNode
		{
			NodeType = EAstNodeType.FunctionCall,
			Value = name,
			Args = list.ToArray()
		};
	}

	private IAstNode ParseArray()
	{
		List<IAstNode> list = new List<IAstNode>();
		if (!Check(ETokenType.RBracket))
		{
			do
			{
				list.Add(ParseExpression());
			}
			while (Match(ETokenType.Comma));
		}
		Consume(ETokenType.RBracket, "Expected ']' after array when parsing expression " + Formula);
		IAstNode astNode = new ArrayNode
		{
			NodeType = EAstNodeType.Array,
			Value = list.ToArray()
		};
		while (Match(ETokenType.LBracket))
		{
			IAstNode index = ParseExpression();
			Consume(ETokenType.RBracket, "Expected ']' after array when parsing expression " + Formula);
			astNode = new IndexNode
			{
				NodeType = EAstNodeType.Index,
				Value = astNode,
				Index = index
			};
		}
		return astNode;
	}

	private bool Match(params ETokenType[] types)
	{
		foreach (ETokenType type in types)
		{
			if (Check(type))
			{
				Advance();
				return true;
			}
		}
		return false;
	}

	private bool MatchOperator(params string[] operators)
	{
		foreach (string text in operators)
		{
			if (Check(ETokenType.Operator) && CurrentToken().TokenString == text)
			{
				Advance();
				return true;
			}
		}
		return false;
	}

	private void Consume(ETokenType type, string message)
	{
		if (Check(type))
		{
			Advance();
			return;
		}
		throw new Exception(message);
	}

	private bool Check(ETokenType type)
	{
		if (IsAtEnd())
		{
			return false;
		}
		return CurrentToken().TokenType == type;
	}

	private IToken Advance()
	{
		if (!IsAtEnd())
		{
			Position++;
		}
		return PreviousToken();
	}

	private bool IsAtEnd()
	{
		return CurrentToken().TokenType == ETokenType.EndOfInput;
	}

	private IToken CurrentToken()
	{
		return Tokens[Position];
	}

	private IToken PreviousToken()
	{
		return Tokens[Position - 1];
	}
}
