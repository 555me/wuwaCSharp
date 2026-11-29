using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IMechCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechConditionType.PlayerInMech;
			}
			return (EMechConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechCondition GetRootAsIMechCondition(ByteBuffer _bb)
	{
		return GetRootAsIMechCondition(_bb, default);
	}

	public static IMechCondition GetRootAsIMechCondition(ByteBuffer _bb, IMechCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechCondition> CreateIMechCondition(FlatBufferBuilder builder, EMechConditionType Type = EMechConditionType.PlayerInMech)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechCondition(builder);
	}

	public static void StartIMechCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMechConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechCondition> EndIMechCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechCondition>(builder.EndTable());
	}

	public IMechConditionT UnPack()
	{
		IMechConditionT mechConditionT = new IMechConditionT();
		UnPackTo(mechConditionT);
		return mechConditionT;
	}

	public void UnPackTo(IMechConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechCondition> Pack(FlatBufferBuilder builder, IMechConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechCondition(builder, _o.Type);
	}
}
