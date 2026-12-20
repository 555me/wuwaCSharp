using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool MatchAny
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int HitBulletsTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HitBulletsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IHitBulletGroup GetRootAsIHitBulletGroup(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletGroup(_bb, default);
	}

	public static IHitBulletGroup GetRootAsIHitBulletGroup(ByteBuffer _bb, IHitBulletGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public THitBulletType HitBulletsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return THitBulletType.NONE;
		}
		return (THitBulletType)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? HitBullets<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
