using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct TCsvGiantAnimData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IGiantAnimDataType_Union DataType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IGiantAnimDataType_Union.NONE;
			}
			return (IGiantAnimDataType_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static TCsvGiantAnimData GetRootAsTCsvGiantAnimData(ByteBuffer _bb)
	{
		return GetRootAsTCsvGiantAnimData(_bb, default);
	}

	public static TCsvGiantAnimData GetRootAsTCsvGiantAnimData(ByteBuffer _bb, TCsvGiantAnimData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvGiantAnimData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Data<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGiantAnimDataType DataAsIGiantAnimDataType()
	{
		return this.Data<IGiantAnimDataType>().Value;
	}

	public IGiantIdleAnimData DataAsIGiantIdleAnimData()
	{
		return this.Data<IGiantIdleAnimData>().Value;
	}

	public IGiantSpecialAnimData DataAsIGiantSpecialAnimData()
	{
		return this.Data<IGiantSpecialAnimData>().Value;
	}
}
