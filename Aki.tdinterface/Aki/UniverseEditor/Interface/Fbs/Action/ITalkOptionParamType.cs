using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionParamType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return (ETalkOptionParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkOptionParamType GetRootAsITalkOptionParamType(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionParamType(_bb, default);
	}

	public static ITalkOptionParamType GetRootAsITalkOptionParamType(ByteBuffer _bb, ITalkOptionParamType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionParamType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionParamType> CreateITalkOptionParamType(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkOptionParamType(builder);
	}

	public static void StartITalkOptionParamType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkOptionParamType> EndITalkOptionParamType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionParamType>(builder.EndTable());
	}

	public ITalkOptionParamTypeT UnPack()
	{
		ITalkOptionParamTypeT talkOptionParamTypeT = new ITalkOptionParamTypeT();
		UnPackTo(talkOptionParamTypeT);
		return talkOptionParamTypeT;
	}

	public void UnPackTo(ITalkOptionParamTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkOptionParamType> Pack(FlatBufferBuilder builder, ITalkOptionParamTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionParamType(builder, _o.Type);
	}
}
