using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallWholeSpawnMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAirWallSpawnMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAirWallSpawnMode.Whole;
			}
			return (EAirWallSpawnMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAirWallSpawnStyle SpawnStyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAirWallSpawnStyle.NONE;
			}
			return (TAirWallSpawnStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Thickness
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Height
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Depth
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static IAirWallWholeSpawnMode GetRootAsIAirWallWholeSpawnMode(ByteBuffer _bb)
	{
		return GetRootAsIAirWallWholeSpawnMode(_bb, default);
	}

	public static IAirWallWholeSpawnMode GetRootAsIAirWallWholeSpawnMode(ByteBuffer _bb, IAirWallWholeSpawnMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallWholeSpawnMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SpawnStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirWallAlongSplineStyle SpawnStyleAsIAirWallAlongSplineStyle()
	{
		return this.SpawnStyle<IAirWallAlongSplineStyle>().Value;
	}

	public IAirWallBothSidesStyle SpawnStyleAsIAirWallBothSidesStyle()
	{
		return this.SpawnStyle<IAirWallBothSidesStyle>().Value;
	}
}
