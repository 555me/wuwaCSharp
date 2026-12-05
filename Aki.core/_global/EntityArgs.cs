using System;
using System.Runtime.CompilerServices;

public readonly struct EntityArgs<T1>(T1 p1) : IEntityArgs
{
	public T GetP1<T>()
	{
		T1 val = p1;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p1;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP2<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}

	public T GetP3<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}

	public T GetP4<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}

	public T GetP5<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}
}
public readonly struct EntityArgs<T1, T2>(T1 p1, T2 p2) : IEntityArgs
{
	public T GetP1<T>()
	{
		T1 val = p1;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p1;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP2<T>()
	{
		T2 val = p2;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p2;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP3<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}

	public T GetP4<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}

	public T GetP5<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}
}
public readonly struct EntityArgs<T1, T2, T3>(T1 p1, T2 p2, T3 p3) : IEntityArgs
{
	public T GetP1<T>()
	{
		T1 val = p1;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p1;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP2<T>()
	{
		T2 val = p2;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p2;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP3<T>()
	{
		T3 val = p3;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p3;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP4<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}

	public T GetP5<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}
}
public readonly struct EntityArgs<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4) : IEntityArgs
{
	public T GetP1<T>()
	{
		T1 val = p1;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p1;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP2<T>()
	{
		T2 val = p2;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p2;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP3<T>()
	{
		T3 val = p3;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p3;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP4<T>()
	{
		T4 val = p4;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p4;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP5<T>()
	{
		throw new InvalidCastException("无法获取参数");
	}
}
public readonly struct EntityArgs<T1, T2, T3, T4, T5>(T1 p1, T2 p2, T3 p3, T4 p4, T5 p5) : IEntityArgs
{
	public T GetP1<T>()
	{
		T1 val = p1;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p1;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP2<T>()
	{
		T2 val = p2;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p2;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP3<T>()
	{
		T3 val = p3;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p3;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP4<T>()
	{
		T4 val = p4;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p4;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public T GetP5<T>()
	{
		T5 val = p5;
		if (val is T)
		{
			return (T)((((object)val) is T) ? ((object)val) : null);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral("无法将 ");
		val = p5;
		defaultInterpolatedStringHandler.AppendFormatted((val != null) ? val.GetType() : null);
		defaultInterpolatedStringHandler.AppendLiteral(" 转换为 ");
		defaultInterpolatedStringHandler.AppendFormatted(typeof(T));
		throw new InvalidCastException(defaultInterpolatedStringHandler.ToStringAndClear());
	}
}
