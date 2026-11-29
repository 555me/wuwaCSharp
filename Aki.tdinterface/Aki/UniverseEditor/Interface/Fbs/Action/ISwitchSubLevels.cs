using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchSubLevels : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESwitchSubLevelsType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESwitchSubLevelsType.Directly;
			}
			return (ESwitchSubLevelsType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchSubLevels GetRootAsISwitchSubLevels(ByteBuffer _bb)
	{
		return GetRootAsISwitchSubLevels(_bb, default);
	}

	public static ISwitchSubLevels GetRootAsISwitchSubLevels(ByteBuffer _bb, ISwitchSubLevels obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchSubLevels __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISwitchSubLevels> CreateISwitchSubLevels(FlatBufferBuilder builder, ESwitchSubLevelsType Type = ESwitchSubLevelsType.Directly)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISwitchSubLevels(builder);
	}

	public static void StartISwitchSubLevels(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchSubLevelsType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISwitchSubLevels> EndISwitchSubLevels(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchSubLevels>(builder.EndTable());
	}

	public ISwitchSubLevelsT UnPack()
	{
		ISwitchSubLevelsT switchSubLevelsT = new ISwitchSubLevelsT();
		UnPackTo(switchSubLevelsT);
		return switchSubLevelsT;
	}

	public void UnPackTo(ISwitchSubLevelsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISwitchSubLevels> Pack(FlatBufferBuilder builder, ISwitchSubLevelsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISwitchSubLevels(builder, _o.Type);
	}
}
