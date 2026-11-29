using System;
using System.Security;
using Google.Protobuf.Collections;

namespace Google.Protobuf;

public static class RepeatedFieldExtensions
{
	[SecuritySafeCritical]
	public static void AddRange<T>(this RepeatedField<T> repeatedField, ReadOnlySpan<T> source)
	{
		ProtoPreconditions.CheckNotNull(repeatedField, "repeatedField");
		repeatedField.AddRangeSpan(source);
	}
}
