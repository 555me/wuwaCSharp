using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPetalGrabConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESportStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESportStateType.Slide;
			}
			return (ESportStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FirstGrabEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPetalGrabConfig GetRootAsIPetalGrabConfig(ByteBuffer _bb)
	{
		return GetRootAsIPetalGrabConfig(_bb, default);
	}

	public static IPetalGrabConfig GetRootAsIPetalGrabConfig(ByteBuffer _bb, IPetalGrabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPetalGrabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPetalGrabConfig> CreateIPetalGrabConfig(FlatBufferBuilder builder, ESportStateType Type = ESportStateType.Slide, int FirstGrabEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFirstGrabEntityId(builder, FirstGrabEntityId);
		AddType(builder, Type);
		return EndIPetalGrabConfig(builder);
	}

	public static void StartIPetalGrabConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESportStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFirstGrabEntityId(FlatBufferBuilder builder, int firstGrabEntityId)
	{
		builder.AddInt(1, firstGrabEntityId, 0);
	}

	public static Offset<IPetalGrabConfig> EndIPetalGrabConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPetalGrabConfig>(builder.EndTable());
	}

	public IPetalGrabConfigT UnPack()
	{
		IPetalGrabConfigT petalGrabConfigT = new IPetalGrabConfigT();
		UnPackTo(petalGrabConfigT);
		return petalGrabConfigT;
	}

	public void UnPackTo(IPetalGrabConfigT _o)
	{
		_o.Type = Type;
		_o.FirstGrabEntityId = FirstGrabEntityId;
	}

	public static Offset<IPetalGrabConfig> Pack(FlatBufferBuilder builder, IPetalGrabConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPetalGrabConfig(builder, _o.Type, _o.FirstGrabEntityId);
	}
}
