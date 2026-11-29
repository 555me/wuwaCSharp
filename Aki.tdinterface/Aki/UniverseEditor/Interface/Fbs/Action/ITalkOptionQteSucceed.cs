using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionQteSucceed : IFlatbufferObject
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

	public static ITalkOptionQteSucceed GetRootAsITalkOptionQteSucceed(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionQteSucceed(_bb, default);
	}

	public static ITalkOptionQteSucceed GetRootAsITalkOptionQteSucceed(ByteBuffer _bb, ITalkOptionQteSucceed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionQteSucceed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionQteSucceed> CreateITalkOptionQteSucceed(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkOptionQteSucceed(builder);
	}

	public static void StartITalkOptionQteSucceed(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkOptionQteSucceed> EndITalkOptionQteSucceed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionQteSucceed>(builder.EndTable());
	}

	public ITalkOptionQteSucceedT UnPack()
	{
		ITalkOptionQteSucceedT talkOptionQteSucceedT = new ITalkOptionQteSucceedT();
		UnPackTo(talkOptionQteSucceedT);
		return talkOptionQteSucceedT;
	}

	public void UnPackTo(ITalkOptionQteSucceedT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkOptionQteSucceed> Pack(FlatBufferBuilder builder, ITalkOptionQteSucceedT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionQteSucceed(builder, _o.Type);
	}
}
