using System.Resources;
using FxResources.Microsoft.CSharp;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.Microsoft.CSharp.SR)));

	internal static string InternalCompilerError => GetResourceString("InternalCompilerError");

	internal static string BindPropertyFailedMethodGroup => GetResourceString("BindPropertyFailedMethodGroup");

	internal static string BindPropertyFailedEvent => GetResourceString("BindPropertyFailedEvent");

	internal static string BindInvokeFailedNonDelegate => GetResourceString("BindInvokeFailedNonDelegate");

	internal static string NullReferenceOnMemberException => GetResourceString("NullReferenceOnMemberException");

	internal static string BindCallToConditionalMethod => GetResourceString("BindCallToConditionalMethod");

	internal static string BindToVoidMethodButExpectResult => GetResourceString("BindToVoidMethodButExpectResult");

	internal static string EmptyDynamicView => GetResourceString("EmptyDynamicView");

	internal static string GetValueonWriteOnlyProperty => GetResourceString("GetValueonWriteOnlyProperty");

	internal static string BadBinaryOps => GetResourceString("BadBinaryOps");

	internal static string BadIndexLHS => GetResourceString("BadIndexLHS");

	internal static string BadIndexCount => GetResourceString("BadIndexCount");

	internal static string BadUnaryOp => GetResourceString("BadUnaryOp");

	internal static string NoImplicitConv => GetResourceString("NoImplicitConv");

	internal static string NoExplicitConv => GetResourceString("NoExplicitConv");

	internal static string ConstOutOfRange => GetResourceString("ConstOutOfRange");

	internal static string AmbigBinaryOps => GetResourceString("AmbigBinaryOps");

	internal static string AmbigUnaryOp => GetResourceString("AmbigUnaryOp");

	internal static string ValueCantBeNull => GetResourceString("ValueCantBeNull");

	internal static string NoSuchMember => GetResourceString("NoSuchMember");

	internal static string ObjectRequired => GetResourceString("ObjectRequired");

	internal static string AmbigCall => GetResourceString("AmbigCall");

	internal static string BadAccess => GetResourceString("BadAccess");

	internal static string AssgLvalueExpected => GetResourceString("AssgLvalueExpected");

	internal static string NoConstructors => GetResourceString("NoConstructors");

	internal static string PropertyLacksGet => GetResourceString("PropertyLacksGet");

	internal static string ObjectProhibited => GetResourceString("ObjectProhibited");

	internal static string AssgReadonly => GetResourceString("AssgReadonly");

	internal static string AssgReadonlyStatic => GetResourceString("AssgReadonlyStatic");

	internal static string AssgReadonlyProp => GetResourceString("AssgReadonlyProp");

	internal static string UnsafeNeeded => GetResourceString("UnsafeNeeded");

	internal static string BadBoolOp => GetResourceString("BadBoolOp");

	internal static string MustHaveOpTF => GetResourceString("MustHaveOpTF");

	internal static string ConstOutOfRangeChecked => GetResourceString("ConstOutOfRangeChecked");

	internal static string AmbigMember => GetResourceString("AmbigMember");

	internal static string NoImplicitConvCast => GetResourceString("NoImplicitConvCast");

	internal static string InaccessibleGetter => GetResourceString("InaccessibleGetter");

	internal static string InaccessibleSetter => GetResourceString("InaccessibleSetter");

	internal static string BadArity => GetResourceString("BadArity");

	internal static string TypeArgsNotAllowed => GetResourceString("TypeArgsNotAllowed");

	internal static string HasNoTypeVars => GetResourceString("HasNoTypeVars");

	internal static string NewConstraintNotSatisfied => GetResourceString("NewConstraintNotSatisfied");

	internal static string GenericConstraintNotSatisfiedRefType => GetResourceString("GenericConstraintNotSatisfiedRefType");

	internal static string GenericConstraintNotSatisfiedNullableEnum => GetResourceString("GenericConstraintNotSatisfiedNullableEnum");

	internal static string GenericConstraintNotSatisfiedNullableInterface => GetResourceString("GenericConstraintNotSatisfiedNullableInterface");

	internal static string GenericConstraintNotSatisfiedValType => GetResourceString("GenericConstraintNotSatisfiedValType");

	internal static string CantInferMethTypeArgs => GetResourceString("CantInferMethTypeArgs");

	internal static string RefConstraintNotSatisfied => GetResourceString("RefConstraintNotSatisfied");

	internal static string ValConstraintNotSatisfied => GetResourceString("ValConstraintNotSatisfied");

	internal static string AmbigUDConv => GetResourceString("AmbigUDConv");

	internal static string BindToBogus => GetResourceString("BindToBogus");

	internal static string CantCallSpecialMethod => GetResourceString("CantCallSpecialMethod");

	internal static string ConvertToStaticClass => GetResourceString("ConvertToStaticClass");

	internal static string IncrementLvalueExpected => GetResourceString("IncrementLvalueExpected");

	internal static string BadArgCount => GetResourceString("BadArgCount");

	internal static string BadArgTypes => GetResourceString("BadArgTypes");

	internal static string BadProtectedAccess => GetResourceString("BadProtectedAccess");

	internal static string BindToBogusProp2 => GetResourceString("BindToBogusProp2");

	internal static string BindToBogusProp1 => GetResourceString("BindToBogusProp1");

	internal static string BadDelArgCount => GetResourceString("BadDelArgCount");

	internal static string BadDelArgTypes => GetResourceString("BadDelArgTypes");

	internal static string BadCtorArgCount => GetResourceString("BadCtorArgCount");

	internal static string NonInvocableMemberCalled => GetResourceString("NonInvocableMemberCalled");

	internal static string BadNamedArgument => GetResourceString("BadNamedArgument");

	internal static string BadNamedArgumentForDelegateInvoke => GetResourceString("BadNamedArgumentForDelegateInvoke");

	internal static string DuplicateNamedArgument => GetResourceString("DuplicateNamedArgument");

	internal static string NamedArgumentUsedInPositional => GetResourceString("NamedArgumentUsedInPositional");

	internal static string TypeArgumentRequiredForStaticCall => GetResourceString("TypeArgumentRequiredForStaticCall");

	internal static string DynamicArgumentNeedsValue => GetResourceString("DynamicArgumentNeedsValue");

	internal static string BadNonTrailingNamedArgument => GetResourceString("BadNonTrailingNamedArgument");

	internal static string DynamicBindingComUnsupported => GetResourceString("DynamicBindingComUnsupported");

	internal static string COMAmbiguousConversion => GetResourceString("COMAmbiguousConversion");

	internal static string COMCannotPerformCall => GetResourceString("COMCannotPerformCall");

	internal static string COMCannotRetrieveTypeInfo => GetResourceString("COMCannotRetrieveTypeInfo");

	internal static string COMDispatchInvokeError => GetResourceString("COMDispatchInvokeError");

	internal static string COMDispatchInvokeErrorNoNamedArgs => GetResourceString("COMDispatchInvokeErrorNoNamedArgs");

	internal static string COMDispatchInvokeErrorParamNotOptional => GetResourceString("COMDispatchInvokeErrorParamNotOptional");

	internal static string COMDispatchInvokeErrorTypeMismatch => GetResourceString("COMDispatchInvokeErrorTypeMismatch");

	internal static string COMGetDispatchIdFailed => GetResourceString("COMGetDispatchIdFailed");

	internal static string COMGetIDsOfNamesInvalid => GetResourceString("COMGetIDsOfNamesInvalid");

	internal static string COMSetComObjectDataFailed => GetResourceString("COMSetComObjectDataFailed");

	internal static string COMUnexpectedVarEnum => GetResourceString("COMUnexpectedVarEnum");

	internal static string COMUnsupportedEventHandlerType => GetResourceString("COMUnsupportedEventHandlerType");

	internal static string UnsupportedEnum => GetResourceString("UnsupportedEnum");

	internal static bool UsingResourceKeys()
	{
		return s_usingResourceKeys;
	}

	internal static string GetResourceString(string resourceKey)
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

	internal static string GetResourceString(string resourceKey, string defaultString)
	{
		string resourceString = GetResourceString(resourceKey);
		if (!(resourceKey == resourceString) && resourceString != null)
		{
			return resourceString;
		}
		return defaultString;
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
}
