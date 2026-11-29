using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupFinishConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupFinishConfig Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupFinishConfig.Silence;
			}
			return (EGroupFinishConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGroupFinishConfig GetRootAsIGroupFinishConfig(ByteBuffer _bb)
	{
		return GetRootAsIGroupFinishConfig(_bb, default);
	}

	public static IGroupFinishConfig GetRootAsIGroupFinishConfig(ByteBuffer _bb, IGroupFinishConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupFinishConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGroupFinishConfig> CreateIGroupFinishConfig(FlatBufferBuilder builder, EGroupFinishConfig Type = EGroupFinishConfig.Silence)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGroupFinishConfig(builder);
	}

	public static void StartIGroupFinishConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGroupFinishConfig type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGroupFinishConfig> EndIGroupFinishConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupFinishConfig>(builder.EndTable());
	}

	public IGroupFinishConfigT UnPack()
	{
		IGroupFinishConfigT groupFinishConfigT = new IGroupFinishConfigT();
		UnPackTo(groupFinishConfigT);
		return groupFinishConfigT;
	}

	public void UnPackTo(IGroupFinishConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGroupFinishConfig> Pack(FlatBufferBuilder builder, IGroupFinishConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGroupFinishConfig(builder, _o.Type);
	}
}
