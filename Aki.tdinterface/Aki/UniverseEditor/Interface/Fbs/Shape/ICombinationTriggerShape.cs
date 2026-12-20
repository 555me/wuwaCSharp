using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ICombinationTriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CombinationShapesTypeLength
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

	public int CombinationShapesLength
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

	public static ICombinationTriggerShape GetRootAsICombinationTriggerShape(ByteBuffer _bb)
	{
		return GetRootAsICombinationTriggerShape(_bb, default);
	}

	public static ICombinationTriggerShape GetRootAsICombinationTriggerShape(ByteBuffer _bb, ICombinationTriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICombinationTriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TCombinationTriggerShape CombinationShapesType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TCombinationTriggerShape.NONE;
		}
		return (TCombinationTriggerShape)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? CombinationShapes<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
