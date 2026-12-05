using System;
using System.Reflection;

namespace Microsoft.CSharp.RuntimeBinder.ComInterop;

internal static class Error
{
	internal static Exception SetComObjectDataFailed()
	{
		return new InvalidOperationException(SR.COMSetComObjectDataFailed);
	}

	internal static Exception UnexpectedVarEnum(object p0)
	{
		return new InvalidOperationException(SR.Format(SR.COMUnexpectedVarEnum, p0));
	}

	internal static Exception DispBadParamCount(object p0)
	{
		return new TargetParameterCountException(SR.Format(SR.COMDispatchInvokeError, p0));
	}

	internal static Exception DispMemberNotFound(object p0)
	{
		return new MissingMemberException(SR.Format(SR.COMDispatchInvokeError, p0));
	}

	internal static Exception DispNoNamedArgs(object p0)
	{
		return new ArgumentException(SR.Format(SR.COMDispatchInvokeErrorNoNamedArgs, p0));
	}

	internal static Exception DispOverflow(object p0)
	{
		return new OverflowException(SR.Format(SR.COMDispatchInvokeError, p0));
	}

	internal static Exception DispTypeMismatch(object p0, object p1)
	{
		return new ArgumentException(SR.Format(SR.COMDispatchInvokeErrorTypeMismatch, p0, p1));
	}

	internal static Exception DispParamNotOptional(object p0)
	{
		return new ArgumentException(SR.Format(SR.COMDispatchInvokeErrorParamNotOptional, p0));
	}

	internal static Exception CannotRetrieveTypeInformation()
	{
		return new InvalidOperationException(SR.COMCannotRetrieveTypeInfo);
	}

	internal static Exception GetIDsOfNamesInvalid(object p0)
	{
		return new ArgumentException(SR.Format(SR.COMGetIDsOfNamesInvalid, p0));
	}

	internal static Exception UnsupportedHandlerType()
	{
		return new InvalidOperationException(SR.COMUnsupportedEventHandlerType);
	}

	internal static Exception CouldNotGetDispId(object p0, object p1)
	{
		return new MissingMemberException(SR.Format(SR.COMGetDispatchIdFailed, p0, p1));
	}

	internal static Exception AmbiguousConversion(object p0, object p1)
	{
		return new AmbiguousMatchException(SR.Format(SR.COMAmbiguousConversion, p0, p1));
	}
}
