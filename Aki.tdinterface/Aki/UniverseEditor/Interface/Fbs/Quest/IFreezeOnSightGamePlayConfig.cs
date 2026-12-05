using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFreezeOnSightGamePlayConfig : IFlatbufferObject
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

	public static IFreezeOnSightGamePlayConfig GetRootAsIFreezeOnSightGamePlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIFreezeOnSightGamePlayConfig(_bb, default);
	}

	public static IFreezeOnSightGamePlayConfig GetRootAsIFreezeOnSightGamePlayConfig(ByteBuffer _bb, IFreezeOnSightGamePlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFreezeOnSightGamePlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFreezeOnSightGamePlayConfig> CreateIFreezeOnSightGamePlayConfig(FlatBufferBuilder builder, ESpecialGamePlayConfigType Type = ESpecialGamePlayConfigType.Stalking)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFreezeOnSightGamePlayConfig(builder);
	}

	public static void StartIFreezeOnSightGamePlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialGamePlayConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFreezeOnSightGamePlayConfig> EndIFreezeOnSightGamePlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFreezeOnSightGamePlayConfig>(builder.EndTable());
	}

	public IFreezeOnSightGamePlayConfigT UnPack()
	{
		IFreezeOnSightGamePlayConfigT freezeOnSightGamePlayConfigT = new IFreezeOnSightGamePlayConfigT();
		UnPackTo(freezeOnSightGamePlayConfigT);
		return freezeOnSightGamePlayConfigT;
	}

	public void UnPackTo(IFreezeOnSightGamePlayConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFreezeOnSightGamePlayConfig> Pack(FlatBufferBuilder builder, IFreezeOnSightGamePlayConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFreezeOnSightGamePlayConfig(builder, _o.Type);
	}
}
