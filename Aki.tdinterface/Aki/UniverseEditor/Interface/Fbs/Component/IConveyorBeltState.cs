using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConveyorBeltState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TConveyorBeltFieldType FieldTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TConveyorBeltFieldType.NONE;
			}
			return (TConveyorBeltFieldType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFixSpeed? MoveType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFixSpeed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IConveyorBeltState GetRootAsIConveyorBeltState(ByteBuffer _bb)
	{
		return GetRootAsIConveyorBeltState(_bb, default);
	}

	public static IConveyorBeltState GetRootAsIConveyorBeltState(ByteBuffer _bb, IConveyorBeltState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConveyorBeltState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FieldType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDirectionalField FieldTypeAsIDirectionalField()
	{
		return this.FieldType<IDirectionalField>().Value;
	}

	public IPointField FieldTypeAsIPointField()
	{
		return this.FieldType<IPointField>().Value;
	}
}
