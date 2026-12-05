using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICommonEventEntityStateChange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonEventType.VarValueChange;
			}
			return (ECommonEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public static ICommonEventEntityStateChange GetRootAsICommonEventEntityStateChange(ByteBuffer _bb)
	{
		return GetRootAsICommonEventEntityStateChange(_bb, default);
	}

	public static ICommonEventEntityStateChange GetRootAsICommonEventEntityStateChange(ByteBuffer _bb, ICommonEventEntityStateChange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonEventEntityStateChange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonEventEntityStateChange> CreateICommonEventEntityStateChange(FlatBufferBuilder builder, ECommonEventType Type = ECommonEventType.VarValueChange, int EntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndICommonEventEntityStateChange(builder);
	}

	public static void StartICommonEventEntityStateChange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static Offset<ICommonEventEntityStateChange> EndICommonEventEntityStateChange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonEventEntityStateChange>(builder.EndTable());
	}

	public ICommonEventEntityStateChangeT UnPack()
	{
		ICommonEventEntityStateChangeT commonEventEntityStateChangeT = new ICommonEventEntityStateChangeT();
		UnPackTo(commonEventEntityStateChangeT);
		return commonEventEntityStateChangeT;
	}

	public void UnPackTo(ICommonEventEntityStateChangeT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
	}

	public static Offset<ICommonEventEntityStateChange> Pack(FlatBufferBuilder builder, ICommonEventEntityStateChangeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonEventEntityStateChange(builder, _o.Type, _o.EntityId);
	}
}
