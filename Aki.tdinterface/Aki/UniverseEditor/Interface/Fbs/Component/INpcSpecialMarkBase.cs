using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcSpecialMarkBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialNpcMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return (ESpecialNpcMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcSpecialMarkBase GetRootAsINpcSpecialMarkBase(ByteBuffer _bb)
	{
		return GetRootAsINpcSpecialMarkBase(_bb, default);
	}

	public static INpcSpecialMarkBase GetRootAsINpcSpecialMarkBase(ByteBuffer _bb, INpcSpecialMarkBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSpecialMarkBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcSpecialMarkBase> CreateINpcSpecialMarkBase(FlatBufferBuilder builder, ESpecialNpcMarkType Type = ESpecialNpcMarkType.TrafficLight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcSpecialMarkBase(builder);
	}

	public static void StartINpcSpecialMarkBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialNpcMarkType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcSpecialMarkBase> EndINpcSpecialMarkBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSpecialMarkBase>(builder.EndTable());
	}

	public INpcSpecialMarkBaseT UnPack()
	{
		INpcSpecialMarkBaseT npcSpecialMarkBaseT = new INpcSpecialMarkBaseT();
		UnPackTo(npcSpecialMarkBaseT);
		return npcSpecialMarkBaseT;
	}

	public void UnPackTo(INpcSpecialMarkBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcSpecialMarkBase> Pack(FlatBufferBuilder builder, INpcSpecialMarkBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcSpecialMarkBase(builder, _o.Type);
	}
}
