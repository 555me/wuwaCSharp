using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.Download;

public static class CdnScoreFormula
{
	public const string Ok = "ok";

	public const string ClientBuiltinFormulaName = "client_builtin";

	public static CdnScoreSelectionResult Select(ICdnScoreCfg? cfg)
	{
		if (cfg == null || cfg.Candidates == null)
		{
			return new CdnScoreSelectionResult
			{
				Reason = "no_config"
			};
		}
		if (cfg.Candidates.Count == 0)
		{
			return new CdnScoreSelectionResult
			{
				Reason = "empty_candidates"
			};
		}
		if (string.IsNullOrEmpty(cfg.UsedCandidate))
		{
			return new CdnScoreSelectionResult
			{
				Reason = "no_config"
			};
		}
		ICdnScoreFormula cdnScoreFormula = null;
		for (int i = 0; i < cfg.Candidates.Count; i++)
		{
			ICdnScoreFormula cdnScoreFormula2 = cfg.Candidates[i];
			if (cdnScoreFormula2 != null && cdnScoreFormula2.Name == cfg.UsedCandidate)
			{
				cdnScoreFormula = cdnScoreFormula2;
				break;
			}
		}
		if (cdnScoreFormula == null)
		{
			return new CdnScoreSelectionResult
			{
				Reason = "used_not_found:" + cfg.UsedCandidate
			};
		}
		string text = Validate(cdnScoreFormula);
		if (!(text == "ok"))
		{
			return new CdnScoreSelectionResult
			{
				Reason = text
			};
		}
		return new CdnScoreSelectionResult
		{
			Formula = cdnScoreFormula,
			Reason = "ok"
		};
	}

	public static string Validate(ICdnScoreFormula formula)
	{
		if (string.IsNullOrEmpty(formula.Name) || string.IsNullOrEmpty(formula.Output))
		{
			return "bad_shape";
		}
		if (formula.Order != "asc" && formula.Order != "desc")
		{
			return "bad_order";
		}
		if (formula.Steps == null)
		{
			return "bad_steps";
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ICdnScoreStep step in formula.Steps)
		{
			if (step == null)
			{
				return "bad_step";
			}
			if (string.IsNullOrEmpty(step.Let) || !hashSet.Add(step.Let))
			{
				return "bad_let:" + step.Let;
			}
			if (!IsSupportedOp(step.Op))
			{
				return "bad_op:" + step.Op;
			}
			if (step.Op != "neg" && !step.B.HasValue)
			{
				return "missing_b:" + step.Let;
			}
		}
		return "ok";
	}

	public static CdnScoreEvalResult Evaluate(ICdnScoreFormula formula, IReadOnlyDictionary<string, double> vars)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		foreach (ICdnScoreStep step in formula.Steps)
		{
			if (vars.ContainsKey(step.Let))
			{
				return Error("duplicate_let:" + step.Let);
			}
			CdnScoreEvalResult cdnScoreEvalResult = ResolveOperand(step.A, dictionary, vars);
			if (cdnScoreEvalResult.Error != null)
			{
				return cdnScoreEvalResult;
			}
			CdnScoreEvalResult cdnScoreEvalResult2 = (step.B.HasValue ? ResolveOperand(step.B.Value, dictionary, vars) : new CdnScoreEvalResult
			{
				Value = 0.0
			});
			if (cdnScoreEvalResult2.Error != null)
			{
				return cdnScoreEvalResult2;
			}
			CdnScoreEvalResult cdnScoreEvalResult3 = ApplyOp(step.Op, cdnScoreEvalResult.Value.Value, cdnScoreEvalResult2.Value.Value);
			if (cdnScoreEvalResult3.Error != null)
			{
				return cdnScoreEvalResult3;
			}
			if (!double.IsFinite(cdnScoreEvalResult3.Value.Value))
			{
				return Error("non_finite");
			}
			dictionary[step.Let] = cdnScoreEvalResult3.Value.Value;
		}
		if (!dictionary.TryGetValue(formula.Output, out var value) && !vars.TryGetValue(formula.Output, out value))
		{
			return Error("missing_output:" + formula.Output);
		}
		if (!double.IsFinite(value))
		{
			return Error("non_finite");
		}
		return new CdnScoreEvalResult
		{
			Value = value
		};
	}

	private static CdnScoreEvalResult ResolveOperand(JsonElement operand, IReadOnlyDictionary<string, double> env, IReadOnlyDictionary<string, double> vars)
	{
		if (operand.ValueKind == JsonValueKind.Number && operand.TryGetDouble(out var value))
		{
			return new CdnScoreEvalResult
			{
				Value = value
			};
		}
		if (operand.ValueKind == JsonValueKind.String)
		{
			string text = operand.GetString() ?? string.Empty;
			if (env.TryGetValue(text, out var value2))
			{
				return new CdnScoreEvalResult
				{
					Value = value2
				};
			}
			if (vars.TryGetValue(text, out var value3))
			{
				return new CdnScoreEvalResult
				{
					Value = value3
				};
			}
			return Error("missing_operand:" + text);
		}
		return Error("bad_operand");
	}

	private static CdnScoreEvalResult ApplyOp(string op, double a, double b)
	{
		if (op == "div" && b == 0.0)
		{
			return Error("divide_by_zero");
		}
		double num;
		if (op != null)
		{
			int length = op.Length;
			if (length == 2)
			{
				char c = op[0];
				if (c != 'g')
				{
					if (c != 'l' || !(op == "lt"))
					{
						goto IL_01c6;
					}
					num = ((a < b) ? 1 : 0);
				}
				else
				{
					if (!(op == "gt"))
					{
						goto IL_01c6;
					}
					num = ((a > b) ? 1 : 0);
				}
				goto IL_01d0;
			}
			if (length == 3)
			{
				switch (op[2])
				{
				case 'd':
					break;
				case 'b':
					goto IL_00c0;
				case 'l':
					goto IL_00d5;
				case 'v':
					goto IL_00ea;
				case 'n':
					goto IL_00ff;
				case 'x':
					goto IL_0111;
				case 'g':
					goto IL_0123;
				case 'e':
					goto IL_0135;
				default:
					goto IL_01c6;
				}
				if (op == "add")
				{
					num = a + b;
					goto IL_01d0;
				}
			}
		}
		goto IL_01c6;
		IL_0111:
		if (!(op == "max"))
		{
			goto IL_01c6;
		}
		num = Math.Max(a, b);
		goto IL_01d0;
		IL_00ea:
		if (!(op == "div"))
		{
			goto IL_01c6;
		}
		num = a / b;
		goto IL_01d0;
		IL_0135:
		if (!(op == "gte"))
		{
			if (!(op == "lte"))
			{
				goto IL_01c6;
			}
			num = ((a <= b) ? 1 : 0);
		}
		else
		{
			num = ((a >= b) ? 1 : 0);
		}
		goto IL_01d0;
		IL_00c0:
		if (!(op == "sub"))
		{
			goto IL_01c6;
		}
		num = a - b;
		goto IL_01d0;
		IL_0123:
		if (!(op == "neg"))
		{
			goto IL_01c6;
		}
		num = 0.0 - a;
		goto IL_01d0;
		IL_00ff:
		if (!(op == "min"))
		{
			goto IL_01c6;
		}
		num = Math.Min(a, b);
		goto IL_01d0;
		IL_00d5:
		if (!(op == "mul"))
		{
			goto IL_01c6;
		}
		num = a * b;
		goto IL_01d0;
		IL_01c6:
		num = double.NaN;
		goto IL_01d0;
		IL_01d0:
		double value = num;
		return new CdnScoreEvalResult
		{
			Value = value
		};
	}

	private static CdnScoreEvalResult Error(string error)
	{
		return new CdnScoreEvalResult
		{
			Error = error
		};
	}

	private static bool IsSupportedOp(string op)
	{
		if (op != null)
		{
			int length = op.Length;
			if (length != 2)
			{
				if (length == 3)
				{
					switch (op[2])
					{
					case 'd':
						break;
					case 'v':
						goto IL_009c;
					case 'e':
						goto IL_00b1;
					case 'x':
						goto IL_00cd;
					case 'n':
						goto IL_00dc;
					case 'l':
						goto IL_00eb;
					case 'g':
						goto IL_00fa;
					case 'b':
						goto IL_0109;
					default:
						goto IL_0138;
					}
					if (op == "add")
					{
						goto IL_0134;
					}
				}
			}
			else
			{
				char c = op[0];
				if (c != 'g')
				{
					if (c == 'l' && op == "lt")
					{
						goto IL_0134;
					}
				}
				else if (op == "gt")
				{
					goto IL_0134;
				}
			}
		}
		goto IL_0138;
		IL_00cd:
		if (op == "max")
		{
			goto IL_0134;
		}
		goto IL_0138;
		IL_00fa:
		if (op == "neg")
		{
			goto IL_0134;
		}
		goto IL_0138;
		IL_0134:
		return true;
		IL_00eb:
		if (op == "mul")
		{
			goto IL_0134;
		}
		goto IL_0138;
		IL_0138:
		return false;
		IL_0109:
		if (op == "sub")
		{
			goto IL_0134;
		}
		goto IL_0138;
		IL_00b1:
		if (op == "gte" || op == "lte")
		{
			goto IL_0134;
		}
		goto IL_0138;
		IL_00dc:
		if (op == "min")
		{
			goto IL_0134;
		}
		goto IL_0138;
		IL_009c:
		if (op == "div")
		{
			goto IL_0134;
		}
		goto IL_0138;
	}
}
