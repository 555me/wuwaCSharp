using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrampleTipType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrampleTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrampleTipType.CountDownTextTip;
			}
			return (ETrampleTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrampleTipType GetRootAsITrampleTipType(ByteBuffer _bb)
	{
		return GetRootAsITrampleTipType(_bb, default);
	}

	public static ITrampleTipType GetRootAsITrampleTipType(ByteBuffer _bb, ITrampleTipType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrampleTipType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrampleTipType> CreateITrampleTipType(FlatBufferBuilder builder, ETrampleTipType Type = ETrampleTipType.CountDownTextTip)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrampleTipType(builder);
	}

	public static void StartITrampleTipType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrampleTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrampleTipType> EndITrampleTipType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrampleTipType>(builder.EndTable());
	}

	public ITrampleTipTypeT UnPack()
	{
		ITrampleTipTypeT trampleTipTypeT = new ITrampleTipTypeT();
		UnPackTo(trampleTipTypeT);
		return trampleTipTypeT;
	}

	public void UnPackTo(ITrampleTipTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrampleTipType> Pack(FlatBufferBuilder builder, ITrampleTipTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrampleTipType(builder, _o.Type);
	}
}
