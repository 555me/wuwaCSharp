using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TLevelPlayRefreshUnion
{
	public TLevelPlayRefresh Type { get; set; }

	public object Value { get; set; }

	public TLevelPlayRefreshUnion()
	{
		Type = TLevelPlayRefresh.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChildDestroyOrAwardedRefreshT AsIChildDestroyOrAwardedRefresh()
	{
		return As<IChildDestroyOrAwardedRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromIChildDestroyOrAwardedRefresh(IChildDestroyOrAwardedRefreshT _ichilddestroyorawardedrefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.IChildDestroyOrAwardedRefresh,
			Value = _ichilddestroyorawardedrefresh
		};
	}

	public IChildDestroyRefreshT AsIChildDestroyRefresh()
	{
		return As<IChildDestroyRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromIChildDestroyRefresh(IChildDestroyRefreshT _ichilddestroyrefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.IChildDestroyRefresh,
			Value = _ichilddestroyrefresh
		};
	}

	public ICompletedRefreshT AsICompletedRefresh()
	{
		return As<ICompletedRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromICompletedRefresh(ICompletedRefreshT _icompletedrefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.ICompletedRefresh,
			Value = _icompletedrefresh
		};
	}

	public ICustomOnlineRefreshT AsICustomOnlineRefresh()
	{
		return As<ICustomOnlineRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromICustomOnlineRefresh(ICustomOnlineRefreshT _icustomonlinerefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.ICustomOnlineRefresh,
			Value = _icustomonlinerefresh
		};
	}

	public ICustomRefreshT AsICustomRefresh()
	{
		return As<ICustomRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromICustomRefresh(ICustomRefreshT _icustomrefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.ICustomRefresh,
			Value = _icustomrefresh
		};
	}

	public IFixedDateTimeRefreshT AsIFixedDateTimeRefresh()
	{
		return As<IFixedDateTimeRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromIFixedDateTimeRefresh(IFixedDateTimeRefreshT _ifixeddatetimerefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.IFixedDateTimeRefresh,
			Value = _ifixeddatetimerefresh
		};
	}

	public INoneRefreshT AsINoneRefresh()
	{
		return As<INoneRefreshT>();
	}

	public static TLevelPlayRefreshUnion FromINoneRefresh(INoneRefreshT _inonerefresh)
	{
		return new TLevelPlayRefreshUnion
		{
			Type = TLevelPlayRefresh.INoneRefresh,
			Value = _inonerefresh
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLevelPlayRefreshUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLevelPlayRefresh.IChildDestroyOrAwardedRefresh => IChildDestroyOrAwardedRefresh.Pack(builder, _o.AsIChildDestroyOrAwardedRefresh()).Value, 
			TLevelPlayRefresh.IChildDestroyRefresh => IChildDestroyRefresh.Pack(builder, _o.AsIChildDestroyRefresh()).Value, 
			TLevelPlayRefresh.ICompletedRefresh => ICompletedRefresh.Pack(builder, _o.AsICompletedRefresh()).Value, 
			TLevelPlayRefresh.ICustomOnlineRefresh => ICustomOnlineRefresh.Pack(builder, _o.AsICustomOnlineRefresh()).Value, 
			TLevelPlayRefresh.ICustomRefresh => ICustomRefresh.Pack(builder, _o.AsICustomRefresh()).Value, 
			TLevelPlayRefresh.IFixedDateTimeRefresh => IFixedDateTimeRefresh.Pack(builder, _o.AsIFixedDateTimeRefresh()).Value, 
			TLevelPlayRefresh.INoneRefresh => INoneRefresh.Pack(builder, _o.AsINoneRefresh()).Value, 
			_ => 0, 
		};
	}
}
