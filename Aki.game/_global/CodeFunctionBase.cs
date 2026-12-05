using System;
using UnrealEngine;

public abstract class CodeFunctionBase : IStaticVariableResetter
{
	private static FKuroCodeFunctionResult? _defaultSuccessResult;

	private static FKuroCodeFunctionResult? _defaultFailureResult;

	protected static FKuroCodeFunctionResult DefaultSuccessResult
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)_defaultSuccessResult == (UnrealScriptStructProxy)null)
			{
				_defaultSuccessResult = CreateCodeFunctionSuccessResult();
			}
			return _defaultSuccessResult;
		}
	}

	protected static FKuroCodeFunctionResult DefaultFailureResult
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)_defaultFailureResult == (UnrealScriptStructProxy)null)
			{
				_defaultFailureResult = CreateCodeFunctionFailureResult("");
			}
			return _defaultFailureResult;
		}
	}

	static CodeFunctionBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_defaultSuccessResult = null;
		_defaultFailureResult = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_defaultSuccessResult = null;
		_defaultFailureResult = null;
	}

	public static FKuroCodeFunctionResult CreateCodeFunctionSuccessResult()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		return new FKuroCodeFunctionResult
		{
			Success = true
		};
	}

	public static FKuroCodeFunctionResult CreateCodeFunctionFailureResult(string errorMessage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		return new FKuroCodeFunctionResult
		{
			Success = false,
			ErrorMessage = errorMessage
		};
	}

	public abstract FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload);
}
public abstract class CodeFunctionBase<TSpecialSkill> : CodeFunctionBase where TSpecialSkill : SpecialSkillBase
{
	protected readonly TSpecialSkill SpecialSkill;

	private FKuroCodeFunctionResult? _cachedResult;

	public CodeFunctionBase(TSpecialSkill specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	protected FKuroCodeFunctionResult GetCachedResult()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		if ((UnrealScriptStructProxy)(object)_cachedResult == (UnrealScriptStructProxy)null)
		{
			_cachedResult = new FKuroCodeFunctionResult();
			_cachedResult.Success = true;
		}
		return _cachedResult;
	}

	protected FKuroCodeFunctionResult CreateSuccessResult()
	{
		return CodeFunctionBase.CreateCodeFunctionSuccessResult();
	}

	protected FKuroCodeFunctionResult CreateFailureResult(string errorMessage)
	{
		return CodeFunctionBase.CreateCodeFunctionFailureResult(errorMessage);
	}

	protected FKuroCodeFunctionResult GetDefaultSuccessResult()
	{
		return CodeFunctionBase.DefaultSuccessResult;
	}

	protected FKuroCodeFunctionResult GetDefaultFailureResult(string errorMessage)
	{
		CodeFunctionBase.DefaultFailureResult.ErrorMessage = errorMessage;
		return CodeFunctionBase.DefaultFailureResult;
	}
}
