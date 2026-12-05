using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionQteFailedDelayExec : IFlatbufferObject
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

	public static ITalkOptionQteFailedDelayExec GetRootAsITalkOptionQteFailedDelayExec(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionQteFailedDelayExec(_bb, default);
	}

	public static ITalkOptionQteFailedDelayExec GetRootAsITalkOptionQteFailedDelayExec(ByteBuffer _bb, ITalkOptionQteFailedDelayExec obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionQteFailedDelayExec __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionQteFailedDelayExec> CreateITalkOptionQteFailedDelayExec(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkOptionQteFailedDelayExec(builder);
	}

	public static void StartITalkOptionQteFailedDelayExec(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkOptionQteFailedDelayExec> EndITalkOptionQteFailedDelayExec(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionQteFailedDelayExec>(builder.EndTable());
	}

	public ITalkOptionQteFailedDelayExecT UnPack()
	{
		ITalkOptionQteFailedDelayExecT talkOptionQteFailedDelayExecT = new ITalkOptionQteFailedDelayExecT();
		UnPackTo(talkOptionQteFailedDelayExecT);
		return talkOptionQteFailedDelayExecT;
	}

	public void UnPackTo(ITalkOptionQteFailedDelayExecT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkOptionQteFailedDelayExec> Pack(FlatBufferBuilder builder, ITalkOptionQteFailedDelayExecT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionQteFailedDelayExec(builder, _o.Type);
	}
}
