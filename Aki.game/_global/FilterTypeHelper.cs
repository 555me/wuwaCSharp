using System;
using System.Collections.Generic;

public static class FilterTypeHelper
{
	[StaticVariableRuleIgnore]
	public static readonly EFilterType[] FilterTypePriority = new EFilterType[3]
	{
		EFilterType.Top,
		EFilterType.BindGroup,
		EFilterType.Black
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EFilterType, bool> FilterResult = new Dictionary<EFilterType, bool>
	{
		{
			EFilterType.Top,
			true
		},
		{
			EFilterType.BindGroup,
			true
		},
		{
			EFilterType.Black,
			false
		}
	};

	public static T? TryCatchWrapper<T>(Func<T?> func, string errorMessage, string debugValue)
	{
		try
		{
			return func();
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("debugValue", debugValue);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)257, (ELogAuthor)73, errorMessage, ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		return default;
	}
}
