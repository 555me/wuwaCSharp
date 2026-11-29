using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchDataLayersTransitionType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESwitchDataLayersTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESwitchDataLayersTransitionType.Sequence;
			}
			return (ESwitchDataLayersTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchDataLayersTransitionType GetRootAsISwitchDataLayersTransitionType(ByteBuffer _bb)
	{
		return GetRootAsISwitchDataLayersTransitionType(_bb, default);
	}

	public static ISwitchDataLayersTransitionType GetRootAsISwitchDataLayersTransitionType(ByteBuffer _bb, ISwitchDataLayersTransitionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchDataLayersTransitionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISwitchDataLayersTransitionType> CreateISwitchDataLayersTransitionType(FlatBufferBuilder builder, ESwitchDataLayersTransitionType Type = ESwitchDataLayersTransitionType.Sequence)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISwitchDataLayersTransitionType(builder);
	}

	public static void StartISwitchDataLayersTransitionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchDataLayersTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISwitchDataLayersTransitionType> EndISwitchDataLayersTransitionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchDataLayersTransitionType>(builder.EndTable());
	}

	public ISwitchDataLayersTransitionTypeT UnPack()
	{
		ISwitchDataLayersTransitionTypeT switchDataLayersTransitionTypeT = new ISwitchDataLayersTransitionTypeT();
		UnPackTo(switchDataLayersTransitionTypeT);
		return switchDataLayersTransitionTypeT;
	}

	public void UnPackTo(ISwitchDataLayersTransitionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISwitchDataLayersTransitionType> Pack(FlatBufferBuilder builder, ISwitchDataLayersTransitionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISwitchDataLayersTransitionType(builder, _o.Type);
	}
}
