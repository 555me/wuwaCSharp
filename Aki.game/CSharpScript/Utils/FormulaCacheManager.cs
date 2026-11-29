using System;
using System.Collections.Generic;

namespace CSharpScript.Utils;

public class FormulaCacheManager : IStaticVariableResetter
{
	private static Dictionary<string, CachedAstEntry>? Cache;

	static FormulaCacheManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Cache = new Dictionary<string, CachedAstEntry>();
	}

	public static void ResetStaticDefaultValue()
	{
		Cache = null;
	}

	public static IAstNode Acquire(string formulaStr)
	{
		if (Cache.TryGetValue(formulaStr, out CachedAstEntry value))
		{
			value.RefCount++;
			return value.Ast;
		}
		IAstNode astNode = new Parser(new Lexer(formulaStr).Tokenize()).Parse(formulaStr);
		Cache[formulaStr] = new CachedAstEntry
		{
			Ast = astNode,
			RefCount = 1
		};
		return astNode;
	}

	public static void Release(string formulaStr)
	{
		if (Cache.TryGetValue(formulaStr, out CachedAstEntry value))
		{
			value.RefCount--;
			if (value.RefCount <= 0)
			{
				Cache.Remove(formulaStr);
			}
		}
	}

	public static int GetCacheSize()
	{
		return 0;
	}

	public static int GetRefCount(string formulaStr)
	{
		return 0;
	}
}
