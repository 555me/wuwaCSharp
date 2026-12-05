using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDollGrabShowcase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ShowcaseEntityId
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

	public static IDollGrabShowcase GetRootAsIDollGrabShowcase(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabShowcase(_bb, default);
	}

	public static IDollGrabShowcase GetRootAsIDollGrabShowcase(ByteBuffer _bb, IDollGrabShowcase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabShowcase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabShowcase> CreateIDollGrabShowcase(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int ShowcaseEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddShowcaseEntityId(builder, ShowcaseEntityId);
		AddType(builder, Type);
		return EndIDollGrabShowcase(builder);
	}

	public static void StartIDollGrabShowcase(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowcaseEntityId(FlatBufferBuilder builder, int showcaseEntityId)
	{
		builder.AddInt(1, showcaseEntityId, 0);
	}

	public static Offset<IDollGrabShowcase> EndIDollGrabShowcase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabShowcase>(builder.EndTable());
	}

	public IDollGrabShowcaseT UnPack()
	{
		IDollGrabShowcaseT dollGrabShowcaseT = new IDollGrabShowcaseT();
		UnPackTo(dollGrabShowcaseT);
		return dollGrabShowcaseT;
	}

	public void UnPackTo(IDollGrabShowcaseT _o)
	{
		_o.Type = Type;
		_o.ShowcaseEntityId = ShowcaseEntityId;
	}

	public static Offset<IDollGrabShowcase> Pack(FlatBufferBuilder builder, IDollGrabShowcaseT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDollGrabShowcase(builder, _o.Type, _o.ShowcaseEntityId);
	}
}
