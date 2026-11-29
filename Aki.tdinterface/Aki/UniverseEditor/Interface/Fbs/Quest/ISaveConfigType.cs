using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISaveConfigType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESaveConfig Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESaveConfig.SaveNew;
			}
			return (ESaveConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISaveConfigType GetRootAsISaveConfigType(ByteBuffer _bb)
	{
		return GetRootAsISaveConfigType(_bb, default);
	}

	public static ISaveConfigType GetRootAsISaveConfigType(ByteBuffer _bb, ISaveConfigType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISaveConfigType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISaveConfigType> CreateISaveConfigType(FlatBufferBuilder builder, ESaveConfig Type = ESaveConfig.SaveNew)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISaveConfigType(builder);
	}

	public static void StartISaveConfigType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESaveConfig type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISaveConfigType> EndISaveConfigType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISaveConfigType>(builder.EndTable());
	}

	public ISaveConfigTypeT UnPack()
	{
		ISaveConfigTypeT saveConfigTypeT = new ISaveConfigTypeT();
		UnPackTo(saveConfigTypeT);
		return saveConfigTypeT;
	}

	public void UnPackTo(ISaveConfigTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISaveConfigType> Pack(FlatBufferBuilder builder, ISaveConfigTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISaveConfigType(builder, _o.Type);
	}
}
