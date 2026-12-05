using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISpecialGamePlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialGamePlayConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return (ESpecialGamePlayConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpecialGamePlayConfig GetRootAsISpecialGamePlayConfig(ByteBuffer _bb)
	{
		return GetRootAsISpecialGamePlayConfig(_bb, default);
	}

	public static ISpecialGamePlayConfig GetRootAsISpecialGamePlayConfig(ByteBuffer _bb, ISpecialGamePlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecialGamePlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpecialGamePlayConfig> CreateISpecialGamePlayConfig(FlatBufferBuilder builder, ESpecialGamePlayConfigType Type = ESpecialGamePlayConfigType.Stalking)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpecialGamePlayConfig(builder);
	}

	public static void StartISpecialGamePlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialGamePlayConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpecialGamePlayConfig> EndISpecialGamePlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecialGamePlayConfig>(builder.EndTable());
	}

	public ISpecialGamePlayConfigT UnPack()
	{
		ISpecialGamePlayConfigT specialGamePlayConfigT = new ISpecialGamePlayConfigT();
		UnPackTo(specialGamePlayConfigT);
		return specialGamePlayConfigT;
	}

	public void UnPackTo(ISpecialGamePlayConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpecialGamePlayConfig> Pack(FlatBufferBuilder builder, ISpecialGamePlayConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpecialGamePlayConfig(builder, _o.Type);
	}
}
