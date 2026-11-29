using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkBackground : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkBackgroundType.Clean;
			}
			return (ETalkBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkBackground GetRootAsITalkBackground(ByteBuffer _bb)
	{
		return GetRootAsITalkBackground(_bb, default);
	}

	public static ITalkBackground GetRootAsITalkBackground(ByteBuffer _bb, ITalkBackground obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkBackground __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkBackground> CreateITalkBackground(FlatBufferBuilder builder, ETalkBackgroundType Type = ETalkBackgroundType.Clean)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkBackground(builder);
	}

	public static void StartITalkBackground(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkBackground> EndITalkBackground(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkBackground>(builder.EndTable());
	}

	public ITalkBackgroundT UnPack()
	{
		ITalkBackgroundT talkBackgroundT = new ITalkBackgroundT();
		UnPackTo(talkBackgroundT);
		return talkBackgroundT;
	}

	public void UnPackTo(ITalkBackgroundT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkBackground> Pack(FlatBufferBuilder builder, ITalkBackgroundT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkBackground(builder, _o.Type);
	}
}
