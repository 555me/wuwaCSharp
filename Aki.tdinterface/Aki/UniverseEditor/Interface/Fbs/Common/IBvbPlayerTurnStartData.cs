using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbPlayerTurnStartData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbEventName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbPlayerTurnStartData GetRootAsIBvbPlayerTurnStartData(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayerTurnStartData(_bb, default);
	}

	public static IBvbPlayerTurnStartData GetRootAsIBvbPlayerTurnStartData(ByteBuffer _bb, IBvbPlayerTurnStartData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayerTurnStartData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbPlayerTurnStartData> CreateIBvbPlayerTurnStartData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbPlayerTurnStartData(builder);
	}

	public static void StartIBvbPlayerTurnStartData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbPlayerTurnStartData> EndIBvbPlayerTurnStartData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbPlayerTurnStartData>(builder.EndTable());
	}

	public IBvbPlayerTurnStartDataT UnPack()
	{
		IBvbPlayerTurnStartDataT bvbPlayerTurnStartDataT = new IBvbPlayerTurnStartDataT();
		UnPackTo(bvbPlayerTurnStartDataT);
		return bvbPlayerTurnStartDataT;
	}

	public void UnPackTo(IBvbPlayerTurnStartDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbPlayerTurnStartData> Pack(FlatBufferBuilder builder, IBvbPlayerTurnStartDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbPlayerTurnStartData(builder, _o.Type);
	}
}
