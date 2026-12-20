using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPlayerAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetType.Player;
			}
			return (ETargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayerCheckType Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerCheckType.AnyRole;
			}
			return (EPlayerCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AttributeTypesTypeLength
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

	public int AttributeTypesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IPlayerAttribute GetRootAsIPlayerAttribute(ByteBuffer _bb)
	{
		return GetRootAsIPlayerAttribute(_bb, default);
	}

	public static IPlayerAttribute GetRootAsIPlayerAttribute(ByteBuffer _bb, IPlayerAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPlayerAttribute AttributeTypesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TPlayerAttribute.NONE;
		}
		return (TPlayerAttribute)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? AttributeTypes<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
