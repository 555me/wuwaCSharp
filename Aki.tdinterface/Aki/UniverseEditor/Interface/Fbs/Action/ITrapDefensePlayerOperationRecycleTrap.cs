using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrapDefensePlayerOperationRecycleTrap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrapDefensePlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrapDefensePlayerOperationType.SpawnMonster;
			}
			return (ETrapDefensePlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefensePlayerOperationRecycleTrap GetRootAsITrapDefensePlayerOperationRecycleTrap(ByteBuffer _bb)
	{
		return GetRootAsITrapDefensePlayerOperationRecycleTrap(_bb, default);
	}

	public static ITrapDefensePlayerOperationRecycleTrap GetRootAsITrapDefensePlayerOperationRecycleTrap(ByteBuffer _bb, ITrapDefensePlayerOperationRecycleTrap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefensePlayerOperationRecycleTrap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefensePlayerOperationRecycleTrap> CreateITrapDefensePlayerOperationRecycleTrap(FlatBufferBuilder builder, ETrapDefensePlayerOperationType Type = ETrapDefensePlayerOperationType.SpawnMonster)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefensePlayerOperationRecycleTrap(builder);
	}

	public static void StartITrapDefensePlayerOperationRecycleTrap(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefensePlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefensePlayerOperationRecycleTrap> EndITrapDefensePlayerOperationRecycleTrap(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefensePlayerOperationRecycleTrap>(builder.EndTable());
	}

	public ITrapDefensePlayerOperationRecycleTrapT UnPack()
	{
		ITrapDefensePlayerOperationRecycleTrapT trapDefensePlayerOperationRecycleTrapT = new ITrapDefensePlayerOperationRecycleTrapT();
		UnPackTo(trapDefensePlayerOperationRecycleTrapT);
		return trapDefensePlayerOperationRecycleTrapT;
	}

	public void UnPackTo(ITrapDefensePlayerOperationRecycleTrapT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefensePlayerOperationRecycleTrap> Pack(FlatBufferBuilder builder, ITrapDefensePlayerOperationRecycleTrapT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefensePlayerOperationRecycleTrap(builder, _o.Type);
	}
}
