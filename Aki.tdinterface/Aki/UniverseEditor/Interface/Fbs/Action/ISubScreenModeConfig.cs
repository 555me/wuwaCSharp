using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenModeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubScreenOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubScreenOperationType.Init;
			}
			return (ESubScreenOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubScreenModeConfig GetRootAsISubScreenModeConfig(ByteBuffer _bb)
	{
		return GetRootAsISubScreenModeConfig(_bb, default);
	}

	public static ISubScreenModeConfig GetRootAsISubScreenModeConfig(ByteBuffer _bb, ISubScreenModeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenModeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISubScreenModeConfig> CreateISubScreenModeConfig(FlatBufferBuilder builder, ESubScreenOperationType Type = ESubScreenOperationType.Init)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISubScreenModeConfig(builder);
	}

	public static void StartISubScreenModeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESubScreenOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISubScreenModeConfig> EndISubScreenModeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenModeConfig>(builder.EndTable());
	}

	public ISubScreenModeConfigT UnPack()
	{
		ISubScreenModeConfigT subScreenModeConfigT = new ISubScreenModeConfigT();
		UnPackTo(subScreenModeConfigT);
		return subScreenModeConfigT;
	}

	public void UnPackTo(ISubScreenModeConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISubScreenModeConfig> Pack(FlatBufferBuilder builder, ISubScreenModeConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISubScreenModeConfig(builder, _o.Type);
	}
}
