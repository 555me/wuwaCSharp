using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayRefresh_UnionUnion
{
	public ILevelPlayRefresh_Union Type { get; set; }

	public object Value { get; set; }

	public ILevelPlayRefresh_UnionUnion()
	{
		Type = ILevelPlayRefresh_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelPlayRefreshT AsILevelPlayRefresh()
	{
		return As<ILevelPlayRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromILevelPlayRefresh(ILevelPlayRefreshT _ilevelplayrefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.ILevelPlayRefresh,
			Value = _ilevelplayrefresh
		};
	}

	public INoneRefreshT AsINoneRefresh()
	{
		return As<INoneRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromINoneRefresh(INoneRefreshT _inonerefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.INoneRefresh,
			Value = _inonerefresh
		};
	}

	public ICompletedRefreshT AsICompletedRefresh()
	{
		return As<ICompletedRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromICompletedRefresh(ICompletedRefreshT _icompletedrefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.ICompletedRefresh,
			Value = _icompletedrefresh
		};
	}

	public IChildDestroyRefreshT AsIChildDestroyRefresh()
	{
		return As<IChildDestroyRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromIChildDestroyRefresh(IChildDestroyRefreshT _ichilddestroyrefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.IChildDestroyRefresh,
			Value = _ichilddestroyrefresh
		};
	}

	public IChildDestroyOrAwardedRefreshT AsIChildDestroyOrAwardedRefresh()
	{
		return As<IChildDestroyOrAwardedRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromIChildDestroyOrAwardedRefresh(IChildDestroyOrAwardedRefreshT _ichilddestroyorawardedrefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.IChildDestroyOrAwardedRefresh,
			Value = _ichilddestroyorawardedrefresh
		};
	}

	public IFixedDateTimeRefreshT AsIFixedDateTimeRefresh()
	{
		return As<IFixedDateTimeRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromIFixedDateTimeRefresh(IFixedDateTimeRefreshT _ifixeddatetimerefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.IFixedDateTimeRefresh,
			Value = _ifixeddatetimerefresh
		};
	}

	public ICustomRefreshT AsICustomRefresh()
	{
		return As<ICustomRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromICustomRefresh(ICustomRefreshT _icustomrefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.ICustomRefresh,
			Value = _icustomrefresh
		};
	}

	public ICustomOnlineRefreshT AsICustomOnlineRefresh()
	{
		return As<ICustomOnlineRefreshT>();
	}

	public static ILevelPlayRefresh_UnionUnion FromICustomOnlineRefresh(ICustomOnlineRefreshT _icustomonlinerefresh)
	{
		return new ILevelPlayRefresh_UnionUnion
		{
			Type = ILevelPlayRefresh_Union.ICustomOnlineRefresh,
			Value = _icustomonlinerefresh
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILevelPlayRefresh_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILevelPlayRefresh_Union.ILevelPlayRefresh => ILevelPlayRefresh.Pack(builder, _o.AsILevelPlayRefresh()).Value, 
			ILevelPlayRefresh_Union.INoneRefresh => INoneRefresh.Pack(builder, _o.AsINoneRefresh()).Value, 
			ILevelPlayRefresh_Union.ICompletedRefresh => ICompletedRefresh.Pack(builder, _o.AsICompletedRefresh()).Value, 
			ILevelPlayRefresh_Union.IChildDestroyRefresh => IChildDestroyRefresh.Pack(builder, _o.AsIChildDestroyRefresh()).Value, 
			ILevelPlayRefresh_Union.IChildDestroyOrAwardedRefresh => IChildDestroyOrAwardedRefresh.Pack(builder, _o.AsIChildDestroyOrAwardedRefresh()).Value, 
			ILevelPlayRefresh_Union.IFixedDateTimeRefresh => IFixedDateTimeRefresh.Pack(builder, _o.AsIFixedDateTimeRefresh()).Value, 
			ILevelPlayRefresh_Union.ICustomRefresh => ICustomRefresh.Pack(builder, _o.AsICustomRefresh()).Value, 
			ILevelPlayRefresh_Union.ICustomOnlineRefresh => ICustomOnlineRefresh.Pack(builder, _o.AsICustomOnlineRefresh()).Value, 
			_ => 0, 
		};
	}
}
