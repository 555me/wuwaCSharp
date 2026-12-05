using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbRecycleBoardCardData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGoalActType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGoalActType.Deploy;
			}
			return (EGoalActType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbRecycleBoardCardData GetRootAsIBvbRecycleBoardCardData(ByteBuffer _bb)
	{
		return GetRootAsIBvbRecycleBoardCardData(_bb, default);
	}

	public static IBvbRecycleBoardCardData GetRootAsIBvbRecycleBoardCardData(ByteBuffer _bb, IBvbRecycleBoardCardData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbRecycleBoardCardData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbRecycleBoardCardData> CreateIBvbRecycleBoardCardData(FlatBufferBuilder builder, EGoalActType Type = EGoalActType.Deploy)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbRecycleBoardCardData(builder);
	}

	public static void StartIBvbRecycleBoardCardData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGoalActType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbRecycleBoardCardData> EndIBvbRecycleBoardCardData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbRecycleBoardCardData>(builder.EndTable());
	}

	public IBvbRecycleBoardCardDataT UnPack()
	{
		IBvbRecycleBoardCardDataT bvbRecycleBoardCardDataT = new IBvbRecycleBoardCardDataT();
		UnPackTo(bvbRecycleBoardCardDataT);
		return bvbRecycleBoardCardDataT;
	}

	public void UnPackTo(IBvbRecycleBoardCardDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbRecycleBoardCardData> Pack(FlatBufferBuilder builder, IBvbRecycleBoardCardDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbRecycleBoardCardData(builder, _o.Type);
	}
}
