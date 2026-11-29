using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct INewHandInItemsProjectionMachine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewHandInItemsType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewHandInItemsType.ProjectionMachine;
			}
			return (ENewHandInItemsType)__p.bb.Get(num + __p.bb_pos);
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

	public int ItemId
	{
		get
		{
			int num = __p.__offset(8);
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

	public static INewHandInItemsProjectionMachine GetRootAsINewHandInItemsProjectionMachine(ByteBuffer _bb)
	{
		return GetRootAsINewHandInItemsProjectionMachine(_bb, default);
	}

	public static INewHandInItemsProjectionMachine GetRootAsINewHandInItemsProjectionMachine(ByteBuffer _bb, INewHandInItemsProjectionMachine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INewHandInItemsProjectionMachine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INewHandInItemsProjectionMachine> CreateINewHandInItemsProjectionMachine(FlatBufferBuilder builder, ENewHandInItemsType Type = ENewHandInItemsType.ProjectionMachine, int EntityId = 0, int ItemId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddItemId(builder, ItemId);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndINewHandInItemsProjectionMachine(builder);
	}

	public static void StartINewHandInItemsProjectionMachine(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENewHandInItemsType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(2, itemId, 0);
	}

	public static Offset<INewHandInItemsProjectionMachine> EndINewHandInItemsProjectionMachine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INewHandInItemsProjectionMachine>(builder.EndTable());
	}

	public INewHandInItemsProjectionMachineT UnPack()
	{
		INewHandInItemsProjectionMachineT newHandInItemsProjectionMachineT = new INewHandInItemsProjectionMachineT();
		UnPackTo(newHandInItemsProjectionMachineT);
		return newHandInItemsProjectionMachineT;
	}

	public void UnPackTo(INewHandInItemsProjectionMachineT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.ItemId = ItemId;
	}

	public static Offset<INewHandInItemsProjectionMachine> Pack(FlatBufferBuilder builder, INewHandInItemsProjectionMachineT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINewHandInItemsProjectionMachine(builder, _o.Type, _o.EntityId, _o.ItemId);
	}
}
