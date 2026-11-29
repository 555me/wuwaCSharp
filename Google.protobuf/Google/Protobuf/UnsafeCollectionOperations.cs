using System;
using System.Security;
using Google.Protobuf.Collections;

namespace Google.Protobuf;

[SecuritySafeCritical]
public static class UnsafeCollectionOperations
{
	public static Span<T> AsSpan<T>(RepeatedField<T> field)
	{
		ProtoPreconditions.CheckNotNull(field, "field");
		return field.AsSpan();
	}

	public static void SetCount<T>(RepeatedField<T> field, int count)
	{
		ProtoPreconditions.CheckNotNull(field, "field");
		field.SetCount(count);
	}
}
