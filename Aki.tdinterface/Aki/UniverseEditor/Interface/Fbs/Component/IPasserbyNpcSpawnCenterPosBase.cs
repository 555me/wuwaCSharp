using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSpawnCenterPosBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcSpawnCenterPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcSpawnCenterPosType.Self;
			}
			return (EPasserbyNpcSpawnCenterPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcSpawnCenterPosBase GetRootAsIPasserbyNpcSpawnCenterPosBase(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSpawnCenterPosBase(_bb, default);
	}

	public static IPasserbyNpcSpawnCenterPosBase GetRootAsIPasserbyNpcSpawnCenterPosBase(ByteBuffer _bb, IPasserbyNpcSpawnCenterPosBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSpawnCenterPosBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcSpawnCenterPosBase> CreateIPasserbyNpcSpawnCenterPosBase(FlatBufferBuilder builder, EPasserbyNpcSpawnCenterPosType Type = EPasserbyNpcSpawnCenterPosType.Self)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPasserbyNpcSpawnCenterPosBase(builder);
	}

	public static void StartIPasserbyNpcSpawnCenterPosBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcSpawnCenterPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPasserbyNpcSpawnCenterPosBase> EndIPasserbyNpcSpawnCenterPosBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcSpawnCenterPosBase>(builder.EndTable());
	}

	public IPasserbyNpcSpawnCenterPosBaseT UnPack()
	{
		IPasserbyNpcSpawnCenterPosBaseT passerbyNpcSpawnCenterPosBaseT = new IPasserbyNpcSpawnCenterPosBaseT();
		UnPackTo(passerbyNpcSpawnCenterPosBaseT);
		return passerbyNpcSpawnCenterPosBaseT;
	}

	public void UnPackTo(IPasserbyNpcSpawnCenterPosBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPasserbyNpcSpawnCenterPosBase> Pack(FlatBufferBuilder builder, IPasserbyNpcSpawnCenterPosBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcSpawnCenterPosBase(builder, _o.Type);
	}
}
