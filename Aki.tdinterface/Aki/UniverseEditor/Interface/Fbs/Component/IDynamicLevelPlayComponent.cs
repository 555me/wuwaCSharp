using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicLevelPlayComponent : IFlatbufferObject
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

	public int DynamicLevelPlayId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDynamicLevelPlayComponent GetRootAsIDynamicLevelPlayComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicLevelPlayComponent(_bb, default);
	}

	public static IDynamicLevelPlayComponent GetRootAsIDynamicLevelPlayComponent(ByteBuffer _bb, IDynamicLevelPlayComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicLevelPlayComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicLevelPlayComponent> CreateIDynamicLevelPlayComponent(FlatBufferBuilder builder, bool Disabled = false, int DynamicLevelPlayId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDynamicLevelPlayId(builder, DynamicLevelPlayId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicLevelPlayComponent(builder);
	}

	public static void StartIDynamicLevelPlayComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDynamicLevelPlayId(FlatBufferBuilder builder, int dynamicLevelPlayId)
	{
		builder.AddInt(1, dynamicLevelPlayId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDynamicLevelPlayComponent> EndIDynamicLevelPlayComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicLevelPlayComponent>(builder.EndTable());
	}

	public IDynamicLevelPlayComponentT UnPack()
	{
		IDynamicLevelPlayComponentT dynamicLevelPlayComponentT = new IDynamicLevelPlayComponentT();
		UnPackTo(dynamicLevelPlayComponentT);
		return dynamicLevelPlayComponentT;
	}

	public void UnPackTo(IDynamicLevelPlayComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DynamicLevelPlayId = DynamicLevelPlayId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicLevelPlayComponent> Pack(FlatBufferBuilder builder, IDynamicLevelPlayComponentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDynamicLevelPlayComponent(builder, _o.Disabled, _o.DynamicLevelPlayId, _o.NullMask);
	}
}
