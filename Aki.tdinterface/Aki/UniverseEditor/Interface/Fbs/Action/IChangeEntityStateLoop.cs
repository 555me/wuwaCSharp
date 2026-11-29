using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeEntityStateLoop : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeEntityState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeEntityState.Directly;
			}
			return (EChangeEntityState)__p.bb.Get(num + __p.bb_pos);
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

	public ELoopStateType Circulation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ELoopStateType.Prev;
			}
			return (ELoopStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeEntityStateLoop GetRootAsIChangeEntityStateLoop(ByteBuffer _bb)
	{
		return GetRootAsIChangeEntityStateLoop(_bb, default);
	}

	public static IChangeEntityStateLoop GetRootAsIChangeEntityStateLoop(ByteBuffer _bb, IChangeEntityStateLoop obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeEntityStateLoop __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeEntityStateLoop> CreateIChangeEntityStateLoop(FlatBufferBuilder builder, EChangeEntityState Type = EChangeEntityState.Directly, int EntityId = 0, ELoopStateType Circulation = ELoopStateType.Prev)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddCirculation(builder, Circulation);
		AddType(builder, Type);
		return EndIChangeEntityStateLoop(builder);
	}

	public static void StartIChangeEntityStateLoop(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeEntityState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddCirculation(FlatBufferBuilder builder, ELoopStateType circulation)
	{
		builder.AddByte(2, (byte)circulation, (byte)0);
	}

	public static Offset<IChangeEntityStateLoop> EndIChangeEntityStateLoop(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeEntityStateLoop>(builder.EndTable());
	}

	public IChangeEntityStateLoopT UnPack()
	{
		IChangeEntityStateLoopT changeEntityStateLoopT = new IChangeEntityStateLoopT();
		UnPackTo(changeEntityStateLoopT);
		return changeEntityStateLoopT;
	}

	public void UnPackTo(IChangeEntityStateLoopT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.Circulation = Circulation;
	}

	public static Offset<IChangeEntityStateLoop> Pack(FlatBufferBuilder builder, IChangeEntityStateLoopT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeEntityStateLoop(builder, _o.Type, _o.EntityId, _o.Circulation);
	}
}
