using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBeamLayoutConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBeamLayoutType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBeamLayoutType.BeamWall;
			}
			return (EBeamLayoutType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBeamLayoutConfig GetRootAsIBeamLayoutConfig(ByteBuffer _bb)
	{
		return GetRootAsIBeamLayoutConfig(_bb, default);
	}

	public static IBeamLayoutConfig GetRootAsIBeamLayoutConfig(ByteBuffer _bb, IBeamLayoutConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBeamLayoutConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBeamLayoutConfig> CreateIBeamLayoutConfig(FlatBufferBuilder builder, EBeamLayoutType Type = EBeamLayoutType.BeamWall)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBeamLayoutConfig(builder);
	}

	public static void StartIBeamLayoutConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBeamLayoutType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBeamLayoutConfig> EndIBeamLayoutConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBeamLayoutConfig>(builder.EndTable());
	}

	public IBeamLayoutConfigT UnPack()
	{
		IBeamLayoutConfigT beamLayoutConfigT = new IBeamLayoutConfigT();
		UnPackTo(beamLayoutConfigT);
		return beamLayoutConfigT;
	}

	public void UnPackTo(IBeamLayoutConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBeamLayoutConfig> Pack(FlatBufferBuilder builder, IBeamLayoutConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBeamLayoutConfig(builder, _o.Type);
	}
}
