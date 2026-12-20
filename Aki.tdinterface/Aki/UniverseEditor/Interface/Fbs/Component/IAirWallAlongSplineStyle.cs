using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallAlongSplineStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAirWallSpawnStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAirWallSpawnStyle.AlongSpline;
			}
			return (EAirWallSpawnStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAirWallAlignType AlignType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAirWallAlignType.Center;
			}
			return (EAirWallAlignType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IAirWallCover? Cover
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAirWallCover).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IAirWallAlongSplineStyle GetRootAsIAirWallAlongSplineStyle(ByteBuffer _bb)
	{
		return GetRootAsIAirWallAlongSplineStyle(_bb, default);
	}

	public static IAirWallAlongSplineStyle GetRootAsIAirWallAlongSplineStyle(ByteBuffer _bb, IAirWallAlongSplineStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallAlongSplineStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
