using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;

namespace CSharpScript.Utils;

public class Formula
{
	private readonly IAstNode Ast;

	private readonly string FormulaRaw = "";

	public Dictionary<string, TFormulaValue>? Params;

	private Dictionary<string, TFormulaValue>? ExtraParams;

	private readonly Dictionary<string, Func<TFormulaValue[], TFormulaValue>> BuiltinFuncs = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>();

	private readonly HashSet<string> contextDependentFunction = new HashSet<string>();

	public ContextParam? context;

	private string? ParamsCacheKey;

	private bool IsDisposed;

	private readonly Dictionary<string, string> DebugValueMap = new Dictionary<string, string>();

	private readonly HashSet<string> DebugRecordedIdentifiers = new HashSet<string>();

	public string FormulaStr => FormulaRaw;

	public Formula(string formula)
	{
		FormulaRaw = formula;
		Ast = FormulaCacheManager.Acquire(formula);
		Params = null;
		ParamsCacheKey = null;
	}

	public void Dispose()
	{
		if (!IsDisposed)
		{
			FormulaCacheManager.Release(FormulaRaw);
			if (!string.IsNullOrEmpty(ParamsCacheKey))
			{
				FormulaParamsCacheManager.Release(ParamsCacheKey);
				ParamsCacheKey = null;
			}
			IsDisposed = true;
		}
	}

	public Formula SetBuiltinFunctions(Dictionary<string, Func<TFormulaValue[], TFormulaValue>> functions)
	{
		BuiltinFuncs.Clear();
		foreach (KeyValuePair<string, Func<TFormulaValue[], TFormulaValue>> function in functions)
		{
			BuiltinFuncs[function.Key] = function.Value;
		}
		return this;
	}

	public Formula SetContextBuiltinFunctions(Dictionary<string, Func<TFormulaValue[], TFormulaValue>> functions)
	{
		foreach (KeyValuePair<string, Func<TFormulaValue[], TFormulaValue>> function in functions)
		{
			BuiltinFuncs[function.Key] = function.Value;
			contextDependentFunction.Add(function.Key);
		}
		return this;
	}

	public Formula AddBuiltinFunction(string name, Func<TFormulaValue[], TFormulaValue> func)
	{
		BuiltinFuncs[name] = func;
		return this;
	}

	public Formula SetDefaultParams(Dictionary<string, TFormulaValue> @params)
	{
		Params = new Dictionary<string, TFormulaValue>(@params);
		return this;
	}

	public Formula SetDefaultParams(string? @params)
	{
		if (Params != null || ParamsCacheKey != null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)20, "Formula重复设置默认参数", new ReadOnlySpan<(string, object)>(("formula", (object)FormulaRaw)));
			return this;
		}
		if (string.IsNullOrEmpty(@params))
		{
			Params = new Dictionary<string, TFormulaValue>();
			return this;
		}
		ParamsCacheKey = @params;
		Params = new Dictionary<string, TFormulaValue>(FormulaParamsCacheManager.Acquire(@params));
		return this;
	}

	public Formula SetDefaultParam(string key, TFormulaValue value)
	{
		if (Params == null)
		{
			Params = new Dictionary<string, TFormulaValue>();
		}
		Params[key] = value;
		return this;
	}

	internal static TFormulaValue FromJsonElement(JsonElement json)
	{
		switch (json.ValueKind)
		{
		case JsonValueKind.String:
			return TFormulaValue.FromString(json.GetString() ?? string.Empty);
		case JsonValueKind.True:
		case JsonValueKind.False:
			return TFormulaValue.FromBool(json.GetBoolean());
		case JsonValueKind.Number:
		{
			if (json.TryGetInt32(out var value3))
			{
				return TFormulaValue.FromInt(value3);
			}
			if (json.TryGetInt64(out var value4))
			{
				return TFormulaValue.FromLong(value4);
			}
			if (json.TryGetDouble(out var value5))
			{
				return TFormulaValue.FromDouble(value5);
			}
			break;
		}
		case JsonValueKind.Array:
		{
			List<TFormulaValue> list = new List<TFormulaValue>();
			foreach (JsonElement item in json.EnumerateArray())
			{
				list.Add(FromJsonElement(item));
			}
			double[] array = new double[list.Count];
			bool flag = true;
			for (int i = 0; i < list.Count; i++)
			{
				if (!list[i].TryGetDouble(out var value))
				{
					flag = false;
					break;
				}
				array[i] = value;
			}
			if (flag)
			{
				return TFormulaValue.FromDoubleArray(array);
			}
			string[] array2 = new string[list.Count];
			for (int j = 0; j < list.Count; j++)
			{
				if (!list[j].TryGetString(out string value2) || value2 == null)
				{
					return default;
				}
				array2[j] = value2;
			}
			return TFormulaValue.FromStringArray(array2);
		}
		}
		return default;
	}

	private TFormulaValue EvaluateNode(IAstNode node)
	{
		if (!(node is NumberNode numberNode))
		{
			if (!(node is BooleanNode booleanNode))
			{
				if (!(node is StringNode stringNode))
				{
					if (!(node is ArrayNode arrayNode))
					{
						if (!(node is IdentifierNode identifierNode))
						{
							if (!(node is IndexNode indexNode))
							{
								if (!(node is UnaryOperatorNode unaryOperatorNode))
								{
									if (!(node is BinaryOperatorNode binaryOperatorNode))
									{
										if (!(node is FunctionCallNode functionCallNode))
										{
											if (node is ParenthesizedExpressionNode parenthesizedExpressionNode)
											{
												return EvaluateNode(parenthesizedExpressionNode.Value);
											}
											throw new Exception($"Invalid node type: {node.GetType()}");
										}
										bool flag = contextDependentFunction.Contains(functionCallNode.Value);
										TFormulaValue[] array = new TFormulaValue[functionCallNode.Args.Length + (flag ? 1 : 0)];
										int num = 0;
										if (flag)
										{
											array[0] = TFormulaValue.FromContext(context);
											num = 1;
										}
										for (int i = 0; i < functionCallNode.Args.Length; i++)
										{
											array[num + i] = EvaluateNode(functionCallNode.Args[i]);
										}
										return BuiltinFuncs.GetValueOrDefault(functionCallNode.Value)?.Invoke(array) ?? default(TFormulaValue);
									}
									TFormulaValue tFormulaValue = EvaluateNode(binaryOperatorNode.Args[0]);
									TFormulaValue tFormulaValue2 = EvaluateNode(binaryOperatorNode.Args[1]);
									try
									{
										return binaryOperatorNode.Operator switch
										{
											"+" => tFormulaValue + tFormulaValue2, 
											"-" => tFormulaValue - tFormulaValue2, 
											"*" => tFormulaValue * tFormulaValue2, 
											"/" => tFormulaValue / tFormulaValue2, 
											"%" => tFormulaValue % tFormulaValue2, 
											">" => TFormulaValue.FromBool(tFormulaValue > tFormulaValue2), 
											">=" => TFormulaValue.FromBool(tFormulaValue >= tFormulaValue2), 
											"<" => TFormulaValue.FromBool(tFormulaValue < tFormulaValue2), 
											"<=" => TFormulaValue.FromBool(tFormulaValue <= tFormulaValue2), 
											"==" => TFormulaValue.FromBool(tFormulaValue == tFormulaValue2), 
											"!=" => TFormulaValue.FromBool(tFormulaValue != tFormulaValue2), 
											"&&" => tFormulaValue & tFormulaValue2, 
											"||" => tFormulaValue | tFormulaValue2, 
											_ => throw new Exception("Invalid binary operator: " + binaryOperatorNode.Operator), 
										};
									}
									catch (Exception)
									{
										throw new Exception($"Invalid operation: {tFormulaValue} {binaryOperatorNode.Operator} {tFormulaValue2}");
									}
								}
								TFormulaValue tFormulaValue3 = EvaluateNode(unaryOperatorNode.Args[0]);
								return unaryOperatorNode.Operator switch
								{
									"+" => +tFormulaValue3, 
									"-" => -tFormulaValue3, 
									"!" => !tFormulaValue3, 
									_ => throw new Exception("Invalid unary operator: " + unaryOperatorNode.Operator), 
								};
							}
							TFormulaValue tFormulaValue4 = EvaluateNode(indexNode.Value);
							TFormulaValue value = EvaluateNode(indexNode.Index);
							if (!value.TryGetIndex(out var index) || index < 0)
							{
								throw new Exception($"Invalid array index: {value}");
							}
							if (tFormulaValue4.TryGetArrayElement(index, out var value2))
							{
								return value2;
							}
							if (tFormulaValue4.Type == EFormulaValueType.DoubleArray || tFormulaValue4.Type == EFormulaValueType.StringArray)
							{
								throw new Exception($"Invalid array index: {value}");
							}
							throw new Exception("Variable is not a valid array");
						}
						TFormulaValue result;
						if (Params != null && Params.TryGetValue(identifierNode.Value, out var value3))
						{
							result = value3;
						}
						else
						{
							if (ExtraParams == null || !ExtraParams.TryGetValue(identifierNode.Value, out var value4))
							{
								throw new Exception("Undefined variable: " + identifierNode.Value);
							}
							result = value4;
						}
						IsIdentifierNotRecorded(identifierNode.Value);
						return result;
					}
					TFormulaValue[] array2 = new TFormulaValue[arrayNode.Value.Length];
					for (int j = 0; j < arrayNode.Value.Length; j++)
					{
						array2[j] = EvaluateNode(arrayNode.Value[j]);
					}
					return TFormulaValue.FromArrayLiteral(array2);
				}
				return TFormulaValue.FromString(stringNode.Value);
			}
			return TFormulaValue.FromBool(booleanNode.Value);
		}
		return numberNode.Value;
	}

	public TFormulaValue Evaluate(Dictionary<string, TFormulaValue>? args = null, ContextParam? context = null)
	{
		ExtraParams = args;
		this.context = context;
		TFormulaValue result = default;
		try
		{
			result = EvaluateNode(Ast);
			return result;
		}
		catch (Exception ex)
		{
			result = default;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("formula", FormulaRaw);
			buffer[1] = ("error", ex.Message);
			instance.Error((ELogModule)10, (ELogAuthor)20, "Trigger条件解析异常", (ReadOnlySpan<(string, object)>)buffer);
		}
		finally
		{
			ExtraParams = null;
			this.context = null;
		}
		return result;
	}

	[Conditional("DEBUG")]
	public void ResetDebugString()
	{
	}

	[Conditional("DEBUG")]
	public void AddDebugString(string key, TFormulaValue value)
	{
	}

	public bool IsIdentifierNotRecorded(string str)
	{
		return false;
	}

	[Conditional("DEBUG")]
	public void ResetDebugIdentifierMap()
	{
	}

	[Conditional("DEBUG")]
	public void RecordIdentifier(string str)
	{
	}

	public string GetFormulaString(IAstNode node)
	{
		return string.Empty;
	}

	public string GetLastResult()
	{
		return string.Empty;
	}

	public IReadOnlyDictionary<string, string> GetLastResultMap()
	{
		return null;
	}

	public string GetTotalFormulaString()
	{
		return string.Empty;
	}
}
