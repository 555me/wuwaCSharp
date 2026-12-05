using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITreasureBoxComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TypeId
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

	public bool IsSupportDiscoverDevice
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITreasureBoxComponent GetRootAsITreasureBoxComponent(ByteBuffer _bb)
	{
		return GetRootAsITreasureBoxComponent(_bb, default);
	}

	public static ITreasureBoxComponent GetRootAsITreasureBoxComponent(ByteBuffer _bb, ITreasureBoxComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITreasureBoxComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITreasureBoxComponent> CreateITreasureBoxComponent(FlatBufferBuilder builder, bool Disabled = false, int TypeId = 0, bool IsSupportDiscoverDevice = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTypeId(builder, TypeId);
		AddNullMask(builder, NullMask);
		AddIsSupportDiscoverDevice(builder, IsSupportDiscoverDevice);
		AddDisabled(builder, Disabled);
		return EndITreasureBoxComponent(builder);
	}

	public static void StartITreasureBoxComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTypeId(FlatBufferBuilder builder, int typeId)
	{
		builder.AddInt(1, typeId, 0);
	}

	public static void AddIsSupportDiscoverDevice(FlatBufferBuilder builder, bool isSupportDiscoverDevice)
	{
		builder.AddBool(2, isSupportDiscoverDevice, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITreasureBoxComponent> EndITreasureBoxComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITreasureBoxComponent>(builder.EndTable());
	}

	public ITreasureBoxComponentT UnPack()
	{
		ITreasureBoxComponentT treasureBoxComponentT = new ITreasureBoxComponentT();
		UnPackTo(treasureBoxComponentT);
		return treasureBoxComponentT;
	}

	public void UnPackTo(ITreasureBoxComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TypeId = TypeId;
		_o.IsSupportDiscoverDevice = IsSupportDiscoverDevice;
		_o.NullMask = NullMask;
	}

	public static Offset<ITreasureBoxComponent> Pack(FlatBufferBuilder builder, ITreasureBoxComponentT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITreasureBoxComponent(builder, _o.Disabled, _o.TypeId, _o.IsSupportDiscoverDevice, _o.NullMask);
	}
}
