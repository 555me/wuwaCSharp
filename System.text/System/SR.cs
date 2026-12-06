using System.Resources;
using FxResources.System.Text.RegularExpressions;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Text.RegularExpressions.SR)));

	internal static string AlternationHasNamedCapture => GetResourceString("AlternationHasNamedCapture");

	internal static string AlternationHasComment => GetResourceString("AlternationHasComment");

	internal static string Arg_ArrayPlusOffTooSmall => GetResourceString("Arg_ArrayPlusOffTooSmall");

	internal static string ShorthandClassInCharacterRange => GetResourceString("ShorthandClassInCharacterRange");

	internal static string BeginIndexNotNegative => GetResourceString("BeginIndexNotNegative");

	internal static string QuantifierOrCaptureGroupOutOfRange => GetResourceString("QuantifierOrCaptureGroupOutOfRange");

	internal static string CaptureGroupOfZero => GetResourceString("CaptureGroupOfZero");

	internal static string CountTooSmall => GetResourceString("CountTooSmall");

	internal static string EnumNotStarted => GetResourceString("EnumNotStarted");

	internal static string AlternationHasMalformedCondition => GetResourceString("AlternationHasMalformedCondition");

	internal static string IllegalDefaultRegexMatchTimeoutInAppDomain => GetResourceString("IllegalDefaultRegexMatchTimeoutInAppDomain");

	internal static string UnescapedEndingBackslash => GetResourceString("UnescapedEndingBackslash");

	internal static string ReversedQuantifierRange => GetResourceString("ReversedQuantifierRange");

	internal static string InvalidUnicodePropertyEscape => GetResourceString("InvalidUnicodePropertyEscape");

	internal static string CaptureGroupNameInvalid => GetResourceString("CaptureGroupNameInvalid");

	internal static string LengthNotNegative => GetResourceString("LengthNotNegative");

	internal static string MalformedNamedReference => GetResourceString("MalformedNamedReference");

	internal static string AlternationHasMalformedReference => GetResourceString("AlternationHasMalformedReference");

	internal static string MalformedUnicodePropertyEscape => GetResourceString("MalformedUnicodePropertyEscape");

	internal static string MakeException => GetResourceString("MakeException");

	internal static string MissingControlCharacter => GetResourceString("MissingControlCharacter");

	internal static string NestedQuantifiersNotParenthesized => GetResourceString("NestedQuantifiersNotParenthesized");

	internal static string NoResultOnFailed => GetResourceString("NoResultOnFailed");

	internal static string InsufficientClosingParentheses => GetResourceString("InsufficientClosingParentheses");

	internal static string NotSupported_ReadOnlyCollection => GetResourceString("NotSupported_ReadOnlyCollection");

	internal static string PlatformNotSupported_CompileToAssembly => GetResourceString("PlatformNotSupported_CompileToAssembly");

	internal static string QuantifierAfterNothing => GetResourceString("QuantifierAfterNothing");

	internal static string RegexMatchTimeoutException_Occurred => GetResourceString("RegexMatchTimeoutException_Occurred");

	internal static string ReversedCharacterRange => GetResourceString("ReversedCharacterRange");

	internal static string ExclusionGroupNotLast => GetResourceString("ExclusionGroupNotLast");

	internal static string InsufficientOrInvalidHexDigits => GetResourceString("InsufficientOrInvalidHexDigits");

	internal static string AlternationHasTooManyConditions => GetResourceString("AlternationHasTooManyConditions");

	internal static string InsufficientOpeningParentheses => GetResourceString("InsufficientOpeningParentheses");

	internal static string UndefinedNumberedReference => GetResourceString("UndefinedNumberedReference");

	internal static string UndefinedNamedReference => GetResourceString("UndefinedNamedReference");

	internal static string AlternationHasUndefinedReference => GetResourceString("AlternationHasUndefinedReference");

	internal static string UnrecognizedUnicodeProperty => GetResourceString("UnrecognizedUnicodeProperty");

	internal static string UnrecognizedControlCharacter => GetResourceString("UnrecognizedControlCharacter");

	internal static string UnrecognizedEscape => GetResourceString("UnrecognizedEscape");

	internal static string InvalidGroupingConstruct => GetResourceString("InvalidGroupingConstruct");

	internal static string UnterminatedBracket => GetResourceString("UnterminatedBracket");

	internal static string UnterminatedComment => GetResourceString("UnterminatedComment");

	internal static string NotSupported_NonBacktrackingConflictingExpression => GetResourceString("NotSupported_NonBacktrackingConflictingExpression");

	internal static string NotSupported_NonBacktrackingUnsafeSize => GetResourceString("NotSupported_NonBacktrackingUnsafeSize");

	internal static string ExpressionDescription_Backreference => GetResourceString("ExpressionDescription_Backreference");

	internal static string ExpressionDescription_Conditional => GetResourceString("ExpressionDescription_Conditional");

	internal static string ExpressionDescription_PositiveLookaround => GetResourceString("ExpressionDescription_PositiveLookaround");

	internal static string ExpressionDescription_NegativeLookaround => GetResourceString("ExpressionDescription_NegativeLookaround");

	internal static string ExpressionDescription_ContiguousMatches => GetResourceString("ExpressionDescription_ContiguousMatches");

	internal static string ExpressionDescription_AtomicSubexpressions => GetResourceString("ExpressionDescription_AtomicSubexpressions");

	internal static string ExpressionDescription_IfThenElse => GetResourceString("ExpressionDescription_IfThenElse");

	internal static string ExpressionDescription_BalancingGroup => GetResourceString("ExpressionDescription_BalancingGroup");

	internal static string UsingSpanAPIsWithCompiledToAssembly => GetResourceString("UsingSpanAPIsWithCompiledToAssembly");

	internal static bool UsingResourceKeys()
	{
		return s_usingResourceKeys;
	}

	private static string GetResourceString(string resourceKey)
	{
		if (UsingResourceKeys())
		{
			return resourceKey;
		}
		string result = null;
		try
		{
			result = ResourceManager.GetString(resourceKey);
		}
		catch (MissingManifestResourceException)
		{
		}
		return result;
	}

	internal static string Format(string resourceFormat, object p1)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray2<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1);
	}

	internal static string Format(string resourceFormat, object p1, object p2)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray3<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1, p2);
	}

	internal static string Format(string resourceFormat, object p1, object p2, object p3)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray4<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			buffer[3] = p3;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1, p2, p3);
	}
}
