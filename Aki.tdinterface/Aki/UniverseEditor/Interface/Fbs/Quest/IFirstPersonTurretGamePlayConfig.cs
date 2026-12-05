using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFirstPersonTurretGamePlayConfig : IFlatbufferObject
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

	public static IFirstPersonTurretGamePlayConfig GetRootAsIFirstPersonTurretGamePlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIFirstPersonTurretGamePlayConfig(_bb, default);
	}

	public static IFirstPersonTurretGamePlayConfig GetRootAsIFirstPersonTurretGamePlayConfig(ByteBuffer _bb, IFirstPersonTurretGamePlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFirstPersonTurretGamePlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFirstPersonTurretGamePlayConfig> CreateIFirstPersonTurretGamePlayConfig(FlatBufferBuilder builder, ESpecialGamePlayConfigType Type = ESpecialGamePlayConfigType.Stalking)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFirstPersonTurretGamePlayConfig(builder);
	}

	public static void StartIFirstPersonTurretGamePlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialGamePlayConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFirstPersonTurretGamePlayConfig> EndIFirstPersonTurretGamePlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFirstPersonTurretGamePlayConfig>(builder.EndTable());
	}

	public IFirstPersonTurretGamePlayConfigT UnPack()
	{
		IFirstPersonTurretGamePlayConfigT firstPersonTurretGamePlayConfigT = new IFirstPersonTurretGamePlayConfigT();
		UnPackTo(firstPersonTurretGamePlayConfigT);
		return firstPersonTurretGamePlayConfigT;
	}

	public void UnPackTo(IFirstPersonTurretGamePlayConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFirstPersonTurretGamePlayConfig> Pack(FlatBufferBuilder builder, IFirstPersonTurretGamePlayConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFirstPersonTurretGamePlayConfig(builder, _o.Type);
	}
}
