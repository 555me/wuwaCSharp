using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbPlayerBattleWinData : IFlatbufferObject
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

	public static IBvbPlayerBattleWinData GetRootAsIBvbPlayerBattleWinData(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayerBattleWinData(_bb, default);
	}

	public static IBvbPlayerBattleWinData GetRootAsIBvbPlayerBattleWinData(ByteBuffer _bb, IBvbPlayerBattleWinData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayerBattleWinData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbPlayerBattleWinData> CreateIBvbPlayerBattleWinData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbPlayerBattleWinData(builder);
	}

	public static void StartIBvbPlayerBattleWinData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbPlayerBattleWinData> EndIBvbPlayerBattleWinData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbPlayerBattleWinData>(builder.EndTable());
	}

	public IBvbPlayerBattleWinDataT UnPack()
	{
		IBvbPlayerBattleWinDataT bvbPlayerBattleWinDataT = new IBvbPlayerBattleWinDataT();
		UnPackTo(bvbPlayerBattleWinDataT);
		return bvbPlayerBattleWinDataT;
	}

	public void UnPackTo(IBvbPlayerBattleWinDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbPlayerBattleWinData> Pack(FlatBufferBuilder builder, IBvbPlayerBattleWinDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbPlayerBattleWinData(builder, _o.Type);
	}
}
