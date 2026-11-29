using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CSharpScript.Utils;

public class ExpressionTree : IStaticVariableResetter
{
	private const int RELATION_OPERATOR_MAX_LENGTH = 2;

	private static Dictionary<string, ENodeType>? OperatorMap;

	private static Dictionary<string, ENodeType>? RelationOperatorMap;

	private static readonly bool IsDebug;

	private string Formula = string.Empty;

	private CustomVariable? CustomVariable;

	private readonly List<string> LogInfo = new List<string>();

	private int Position;

	private INode? RootNode;

	private IExpressionContext? Context;

	private Dictionary<string, TFormulaValue>? ExtraParams;

	private bool IsRunning;

	private string Reason = string.Empty;

	private bool IsEnd => Position >= Formula.Length;

	static ExpressionTree()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		OperatorMap = new Dictionary<string, ENodeType>
		{
			["OR"] = ENodeType.OR,
			["AND"] = ENodeType.AND,
			["NOT"] = ENodeType.NOT,
			["SequenceTrue"] = ENodeType.SequenceTrue
		};
		RelationOperatorMap = new Dictionary<string, ENodeType>
		{
			["=="] = ENodeType.Equal,
			["!="] = ENodeType.NotEqual,
			["<="] = ENodeType.LessEqual,
			["<"] = ENodeType.Less,
			[">="] = ENodeType.GreaterEqual,
			[">"] = ENodeType.Greater
		};
	}

	public static void ResetStaticDefaultValue()
	{
		OperatorMap = null;
		RelationOperatorMap = null;
	}

	public void ResetData()
	{
		Formula = string.Empty;
		CustomVariable = null;
		Position = 0;
		Reason = string.Empty;
		LogInfo.Clear();
		Context = null;
		RootNode = null;
		IsRunning = false;
	}

	public bool Parse(string reason, string formula, Dictionary<string, string>? customVariableStr)
	{
		ResetData();
		Formula = formula;
		Reason = reason;
		if (customVariableStr != null)
		{
			CustomVariable = CSharpScript.Utils.CustomVariable.Create(customVariableStr, reason);
		}
		bool result = true;
		try
		{
			RootNode = ParseStatement();
			PassEmpty();
			if (!IsEnd)
			{
				throw new Exception($"有未解析的字符,position{Position}");
			}
		}
		catch (Exception ex)
		{
			result = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("formula", Formula);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)10, (ELogAuthor)86, "解析表达式异常", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	private INode? ParseStatement()
	{
		PassEmpty();
		if (IsEnd)
		{
			return null;
		}
		if (Formula[Position] == '(')
		{
			Position++;
			INode result = ParseArguments();
			PassEmpty();
			if (!IsEnd && Formula[Position] == ')')
			{
				Position++;
				return result;
			}
			ThrowError($"解析表达式格式错误:位置{Position}期望一个)");
			return null;
		}
		ThrowError($"解析表达式格式错误:位置{Position}期望一个(");
		return null;
	}

	private INode? ParseArguments()
	{
		List<INode> list = new List<INode>();
		INode node = null;
		while (!IsEnd)
		{
			PassEmpty();
			if (IsEnd)
			{
				break;
			}
			char c = Formula[Position];
			INode node2 = null;
			bool flag = false;
			if (char.IsDigit(c))
			{
				node2 = ParseNumber();
			}
			else if (char.IsLetter(c))
			{
				node2 = ParseIdentifier();
			}
			else if (IsRelationOperatorStart(c))
			{
				node2 = ParseRelationOperator();
			}
			else
			{
				if (c != '(')
				{
					break;
				}
				node2 = ParseStatement();
				flag = true;
			}
			if (node2 == null)
			{
				break;
			}
			if (!flag && node2.NodeType <= ENodeType.FunctionCall)
			{
				if (node != null)
				{
					ThrowError($"解析表达式格式错误:括号内有多个操作符 {node.Value} 和 {node2.Value}");
				}
				node = node2;
			}
			else
			{
				list.Add(node2);
			}
		}
		if (node == null)
		{
			ThrowError("解析表达式格式错误:括号内没有操作符");
			return null;
		}
		node.Children = list;
		return node;
	}

	private INode ParseNumber()
	{
		int position = Position;
		while (Position < Formula.Length && char.IsDigit(Formula[Position]))
		{
			Position++;
		}
		if (Position < Formula.Length && Formula[Position] == '.')
		{
			Position++;
			while (Position < Formula.Length && char.IsDigit(Formula[Position]))
			{
				Position++;
			}
		}
		double value = double.Parse(Formula.Substring(position, Position - position));
		return new Node
		{
			NodeType = ENodeType.Number,
			Value = TFormulaValue.FromDouble(value)
		};
	}

	private INode ParseRelationOperator()
	{
		int length = Math.Min(2, Formula.Length - Position);
		string text = Formula.Substring(Position, length);
		string text2 = ((RelationOperatorMap != null && RelationOperatorMap.ContainsKey(text)) ? text : Formula[Position].ToString());
		if (RelationOperatorMap == null || !RelationOperatorMap.TryGetValue(text2, out var value))
		{
			ThrowError("解析表达式格式错误:关系操作符不合法" + text2);
			value = ENodeType.Equal;
		}
		Position += text2.Length;
		return new Node
		{
			NodeType = value,
			Value = text2
		};
	}

	private INode ParseIdentifier()
	{
		int position = Position;
		while (Position < Formula.Length && char.IsLetterOrDigit(Formula[Position]))
		{
			Position++;
		}
		string text = Formula.Substring(position, Position - position);
		INode node;
		if (OperatorMap != null && OperatorMap.TryGetValue(text, out var value))
		{
			node = new Node
			{
				NodeType = value,
				Name = text
			};
		}
		else
		{
			node = ((ExpressionTreeModel.Instance.GetBuiltinFunc(text) == null) ? new Node
			{
				NodeType = ENodeType.Variable,
				Name = text
			} : new Node
			{
				NodeType = ENodeType.FunctionCall,
				Name = text
			});
		}
		if (Position < Formula.Length && Formula[Position] == '.')
		{
			Position++;
			List<INode> children = new List<INode> { node };
			node = ParseIdentifier();
			if (node.NodeType != ENodeType.FunctionCall)
			{
				ThrowError($"解析表达式格式错误:.号操作符后接符号不合法{node.Name}节点类型{node.NodeType}");
			}
			node.NodeType = ENodeType.MemberAccess;
			node.Children = children;
		}
		return node;
	}

	private bool IsRelationOperatorStart(char ch)
	{
		if (ch != '=' && ch != '!' && ch != '<')
		{
			return ch == '>';
		}
		return true;
	}

	private void PassEmpty()
	{
		while (Position < Formula.Length)
		{
			char c = Formula[Position];
			if (char.IsWhiteSpace(c) || c == ',')
			{
				Position++;
				continue;
			}
			break;
		}
	}

	private void ThrowError(string errorInfo)
	{
		throw new Exception(errorInfo);
	}

	private TFormulaValue EvaluateNode(INode node)
	{
		switch (node.NodeType)
		{
		case ENodeType.Bool:
		case ENodeType.String:
		case ENodeType.Number:
			return node.Value;
		case ENodeType.Variable:
		{
			string name2 = node.Name;
			TFormulaValue value = CustomVariable?.GetVariable(name2) ?? default(TFormulaValue);
			if (value.IsNull && ExtraParams != null)
			{
				ExtraParams.TryGetValue(name2, out value);
			}
			return value;
		}
		case ENodeType.AND:
			if (node.Children != null)
			{
				foreach (INode child in node.Children)
				{
					if (!ToBool(EvaluateNode(child)))
					{
						return TFormulaValue.FromBool(value: false);
					}
				}
			}
			return TFormulaValue.FromBool(value: true);
		case ENodeType.OR:
			if (node.Children != null)
			{
				foreach (INode child2 in node.Children)
				{
					if (ToBool(EvaluateNode(child2)))
					{
						return TFormulaValue.FromBool(value: true);
					}
				}
			}
			return TFormulaValue.FromBool(value: false);
		case ENodeType.NOT:
			if (node.Children == null || node.Children.Count == 0)
			{
				return TFormulaValue.FromBool(value: false);
			}
			return TFormulaValue.FromBool(!ToBool(EvaluateNode(node.Children[0])));
		case ENodeType.SequenceTrue:
			if (node.Children != null)
			{
				foreach (INode child3 in node.Children)
				{
					EvaluateNode(child3);
				}
			}
			return TFormulaValue.FromBool(value: true);
		case ENodeType.Equal:
		case ENodeType.NotEqual:
		case ENodeType.LessEqual:
		case ENodeType.Less:
		case ENodeType.GreaterEqual:
		case ENodeType.Greater:
			return EvaluateRelationNode(node);
		case ENodeType.FunctionCall:
		case ENodeType.MemberAccess:
		{
			List<TFormulaValue> list = new List<TFormulaValue>();
			if (node.Children != null)
			{
				foreach (INode child4 in node.Children)
				{
					list.Add(EvaluateNode(child4));
				}
			}
			string name = node.Name;
			Func<IExpressionContext, TFormulaValue[], TFormulaValue> builtinFunc = ExpressionTreeModel.Instance.GetBuiltinFunc(name);
			TFormulaValue tFormulaValue = default;
			return builtinFunc?.Invoke(Context, list.ToArray()) ?? tFormulaValue;
		}
		default:
			return default;
		}
	}

	private TFormulaValue EvaluateRelationNode(INode node)
	{
		TFormulaValue tFormulaValue = EvaluateNode(node.Children[0]);
		TFormulaValue tFormulaValue2 = EvaluateNode(node.Children[1]);
		return node.NodeType switch
		{
			ENodeType.Equal => TFormulaValue.FromBool(tFormulaValue == tFormulaValue2), 
			ENodeType.NotEqual => TFormulaValue.FromBool(tFormulaValue != tFormulaValue2), 
			ENodeType.LessEqual => TFormulaValue.FromBool(tFormulaValue <= tFormulaValue2), 
			ENodeType.Less => TFormulaValue.FromBool(tFormulaValue < tFormulaValue2), 
			ENodeType.GreaterEqual => TFormulaValue.FromBool(tFormulaValue >= tFormulaValue2), 
			ENodeType.Greater => TFormulaValue.FromBool(tFormulaValue > tFormulaValue2), 
			_ => TFormulaValue.FromBool(value: false), 
		};
	}

	public TFormulaValue Evaluate(IExpressionContext context, Dictionary<string, TFormulaValue>? args = null)
	{
		TFormulaValue result = default;
		if (RootNode == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("formula", Formula);
			buffer[1] = ("reason", Reason);
			instance.Error((ELogModule)10, (ELogAuthor)86, "解析表达式节点为空", (ReadOnlySpan<(string, object)>)buffer);
			return result;
		}
		if (IsRunning)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("formula", Formula);
			buffer2[1] = ("reason", Reason);
			instance2.Error((ELogModule)10, (ELogAuthor)86, "解析表达式重复进入", (ReadOnlySpan<(string, object)>)buffer2);
			return result;
		}
		Context = context;
		ExtraParams = args;
		IsRunning = true;
		try
		{
			result = EvaluateNode(RootNode);
			return result;
		}
		catch (Exception ex)
		{
			result = default;
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("formula", Formula);
			buffer3[1] = ("reason", Reason);
			buffer3[2] = ("error", ex.Message);
			instance3.ErrorWithStack((ELogModule)10, (ELogAuthor)86, "解析表达式异常", ex, (ReadOnlySpan<(string, object)>)buffer3);
		}
		finally
		{
			Context = null;
			ExtraParams = null;
			IsRunning = false;
		}
		return result;
	}

	[Conditional("DEBUG")]
	private void PrintRunTimeLogInfo()
	{
	}

	[Conditional("DEBUG")]
	private void AddRunTimeLogInfo(string info)
	{
	}

	private static bool ToBool(TFormulaValue value)
	{
		if (value.TryGetBool(out var value2))
		{
			return value2;
		}
		if (value.TryGetDouble(out var value3))
		{
			return Math.Abs(value3) > double.Epsilon;
		}
		if (value.TryGetString(out string value4))
		{
			return !string.IsNullOrEmpty(value4);
		}
		if (value.TryGetEntity(out Entity value5))
		{
			return value5 != null;
		}
		if (value.TryGetTagContainer(out TagContainer value6))
		{
			return value6 != null;
		}
		return !value.IsNull;
	}
}
