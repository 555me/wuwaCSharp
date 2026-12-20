using System.Resources;
using FxResources.System.Reflection.Emit;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Reflection.Emit.SR)));

	internal static string InvalidOperation_CannotPopulateMultipleTimes => GetResourceString("InvalidOperation_CannotPopulateMultipleTimes");

	internal static string Argument_CannotSetParentToInterface => GetResourceString("Argument_CannotSetParentToInterface");

	internal static string InvalidOperation_BadInterfaceNotAbstract => GetResourceString("InvalidOperation_BadInterfaceNotAbstract");

	internal static string InvalidOperation_AModuleRequired => GetResourceString("InvalidOperation_AModuleRequired");

	internal static string InvalidOperation_NoMultiModuleAssembly => GetResourceString("InvalidOperation_NoMultiModuleAssembly");

	internal static string NotSupported_DynamicModule => GetResourceString("NotSupported_DynamicModule");

	internal static string Argument_InvalidTypeCodeForTypeArgument => GetResourceString("Argument_InvalidTypeCodeForTypeArgument");

	internal static string NotSupported_UnmanagedTypeOnlyForFields => GetResourceString("NotSupported_UnmanagedTypeOnlyForFields");

	internal static string Argument_InvalidCustomAttributeLength => GetResourceString("Argument_InvalidCustomAttributeLength");

	internal static string Argument_InvalidProlog => GetResourceString("Argument_InvalidProlog");

	internal static string Argument_UnknownNamedType => GetResourceString("Argument_UnknownNamedType");

	internal static string NotImplemented_TypeForValue => GetResourceString("NotImplemented_TypeForValue");

	internal static string Argument_DllNameCannotBeEmpty => GetResourceString("Argument_DllNameCannotBeEmpty");

	internal static string ArgumentOutOfRange_ParamSequence => GetResourceString("ArgumentOutOfRange_ParamSequence");

	internal static string Argument_InvalidArgumentForAttribute => GetResourceString("Argument_InvalidArgumentForAttribute");

	internal static string Argument_InvalidParameterForUnmanagedType => GetResourceString("Argument_InvalidParameterForUnmanagedType");

	internal static string Argument_SizeConstMustBeSpecified => GetResourceString("Argument_SizeConstMustBeSpecified");

	internal static string InvalidOperation_GenericParametersAlreadySet => GetResourceString("InvalidOperation_GenericParametersAlreadySet");

	internal static string Argument_ShouldOnlySetVisibilityFlags => GetResourceString("Argument_ShouldOnlySetVisibilityFlags");

	internal static string InvalidOperation_NoUnderlyingTypeOnEnum => GetResourceString("InvalidOperation_NoUnderlyingTypeOnEnum");

	internal static string InvalidOperation_ShouldNotHaveMethodBody => GetResourceString("InvalidOperation_ShouldNotHaveMethodBody");

	internal static string InvalidOperation_ConstructorNotAllowedOnInterface => GetResourceString("InvalidOperation_ConstructorNotAllowedOnInterface");

	internal static string Argument_UnmatchedMethodForLocal => GetResourceString("Argument_UnmatchedMethodForLocal");

	internal static string Argument_InvalidLabel => GetResourceString("Argument_InvalidLabel");

	internal static string Argument_MustBeSwitchOpCode => GetResourceString("Argument_MustBeSwitchOpCode");

	internal static string Argument_NotMethodCallOpcode => GetResourceString("Argument_NotMethodCallOpcode");

	internal static string InvalidOperation_DefaultConstructorILGen => GetResourceString("InvalidOperation_DefaultConstructorILGen");

	internal static string NotSupported_NoParentDefaultConstructor => GetResourceString("NotSupported_NoParentDefaultConstructor");

	internal static string InvalidOperation_TypeHasBeenCreated => GetResourceString("InvalidOperation_TypeHasBeenCreated");

	internal static string NotSupported_TypeNotYetCreated => GetResourceString("NotSupported_TypeNotYetCreated");

	internal static string Argument_NoStaticVirtual => GetResourceString("Argument_NoStaticVirtual");

	internal static string Argument_BadExceptionCodeGen => GetResourceString("Argument_BadExceptionCodeGen");

	internal static string Argument_NotInExceptionBlock => GetResourceString("Argument_NotInExceptionBlock");

	internal static string Argument_ShouldNotSpecifyExceptionType => GetResourceString("Argument_ShouldNotSpecifyExceptionType");

	internal static string Arg_NotGenericMethodDefinition => GetResourceString("Arg_NotGenericMethodDefinition");

	internal static string InvalidOperation_NotAVarArgCallingConvention => GetResourceString("InvalidOperation_NotAVarArgCallingConvention");

	internal static string ArgumentException_BadMethodImplBody => GetResourceString("ArgumentException_BadMethodImplBody");

	internal static string Argument_GenericParameter => GetResourceString("Argument_GenericParameter");

	internal static string Argument_InterfaceNotFound => GetResourceString("Argument_InterfaceNotFound");

	internal static string Argument_MethodOverriden => GetResourceString("Argument_MethodOverriden");

	internal static string Argument_MustBeInterface => GetResourceString("Argument_MustBeInterface");

	internal static string InvalidOperation_BadMethodBody => GetResourceString("InvalidOperation_BadMethodBody");

	internal static string InvalidOperation_BadTypeAttributesNotAbstract => GetResourceString("InvalidOperation_BadTypeAttributesNotAbstract");

	internal static string AmbiguousMatch_MemberInfo => GetResourceString("AmbiguousMatch_MemberInfo");

	internal static string InvalidOperation_BadEmptyMethodBody => GetResourceString("InvalidOperation_BadEmptyMethodBody");

	internal static string Argument_RedefinedLabel => GetResourceString("Argument_RedefinedLabel");

	internal static string Argument_BadPInvokeMethod => GetResourceString("Argument_BadPInvokeMethod");

	internal static string Argument_BadPInvokeOnInterface => GetResourceString("Argument_BadPInvokeOnInterface");

	internal static string Argument_MethodRedefined => GetResourceString("Argument_MethodRedefined");

	internal static string Argument_GlobalMembersMustBeStatic => GetResourceString("Argument_GlobalMembersMustBeStatic");

	internal static string InvalidOperation_GlobalsHaveBeenCreated => GetResourceString("InvalidOperation_GlobalsHaveBeenCreated");

	internal static string Argument_BadSizeForData => GetResourceString("Argument_BadSizeForData");

	internal static string InvalidOperation_TokenNotPopulated => GetResourceString("InvalidOperation_TokenNotPopulated");

	internal static string Argument_BadSigFormat => GetResourceString("Argument_BadSigFormat");

	internal static string Argument_HasToBeArrayClass => GetResourceString("Argument_HasToBeArrayClass");

	internal static string NotSupported_NonReflectedType => GetResourceString("NotSupported_NonReflectedType");

	internal static string NotSupported_SymbolMethod => GetResourceString("NotSupported_SymbolMethod");

	internal static string InvalidOperation_InvalidDocument => GetResourceString("InvalidOperation_InvalidDocument");

	internal static string InvalidOperation_UnmatchingSymScope => GetResourceString("InvalidOperation_UnmatchingSymScope");

	internal static string Argument_MustBeEnum => GetResourceString("Argument_MustBeEnum");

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
}
