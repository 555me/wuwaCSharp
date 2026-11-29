using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionQteFailed : IFlatbufferObject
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

	public static ITalkOptionQteFailed GetRootAsITalkOptionQteFailed(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionQteFailed(_bb, default);
	}

	public static ITalkOptionQteFailed GetRootAsITalkOptionQteFailed(ByteBuffer _bb, ITalkOptionQteFailed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionQteFailed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionQteFailed> CreateITalkOptionQteFailed(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkOptionQteFailed(builder);
	}

	public static void StartITalkOptionQteFailed(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkOptionQteFailed> EndITalkOptionQteFailed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionQteFailed>(builder.EndTable());
	}

	public ITalkOptionQteFailedT UnPack()
	{
		ITalkOptionQteFailedT talkOptionQteFailedT = new ITalkOptionQteFailedT();
		UnPackTo(talkOptionQteFailedT);
		return talkOptionQteFailedT;
	}

	public void UnPackTo(ITalkOptionQteFailedT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkOptionQteFailed> Pack(FlatBufferBuilder builder, ITalkOptionQteFailedT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionQteFailed(builder, _o.Type);
	}
}
