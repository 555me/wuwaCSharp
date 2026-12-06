namespace System.Reflection.Internal;

internal static class ExceptionUtilities
{
	internal static Exception UnexpectedValue(object value)
	{
		if (value != null && value.GetType().FullName != null)
		{
			return new InvalidOperationException(SR.Format(SR.UnexpectedValue, value, value.GetType().FullName));
		}
		return new InvalidOperationException(SR.Format(SR.UnexpectedValueUnknownType, value));
	}
}
