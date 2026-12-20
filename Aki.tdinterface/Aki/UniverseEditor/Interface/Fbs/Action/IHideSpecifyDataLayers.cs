using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideSpecifyDataLayers : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHideType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return (EHideType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DataLayersLength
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

	public static IHideSpecifyDataLayers GetRootAsIHideSpecifyDataLayers(ByteBuffer _bb)
	{
		return GetRootAsIHideSpecifyDataLayers(_bb, default);
	}

	public static IHideSpecifyDataLayers GetRootAsIHideSpecifyDataLayers(ByteBuffer _bb, IHideSpecifyDataLayers obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideSpecifyDataLayers __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DataLayers(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
