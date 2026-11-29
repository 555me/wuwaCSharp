using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoBowTrap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoBowTrap GetRootAsIWuWaGoBowTrap(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoBowTrap(_bb, default);
	}

	public static IWuWaGoBowTrap GetRootAsIWuWaGoBowTrap(ByteBuffer _bb, IWuWaGoBowTrap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoBowTrap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoBowTrap> CreateIWuWaGoBowTrap(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWuWaGoBowTrap(builder);
	}

	public static void StartIWuWaGoBowTrap(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWuWaGoBowTrap> EndIWuWaGoBowTrap(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoBowTrap>(builder.EndTable());
	}

	public IWuWaGoBowTrapT UnPack()
	{
		IWuWaGoBowTrapT wuWaGoBowTrapT = new IWuWaGoBowTrapT();
		UnPackTo(wuWaGoBowTrapT);
		return wuWaGoBowTrapT;
	}

	public void UnPackTo(IWuWaGoBowTrapT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWuWaGoBowTrap> Pack(FlatBufferBuilder builder, IWuWaGoBowTrapT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoBowTrap(builder, _o.Type);
	}
}
