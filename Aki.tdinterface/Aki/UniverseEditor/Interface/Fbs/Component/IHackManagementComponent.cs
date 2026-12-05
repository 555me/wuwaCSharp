using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHackManagementComponent : IFlatbufferObject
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

	public int MaxHackingCount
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

	public float ValidDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IHackManagementComponent GetRootAsIHackManagementComponent(ByteBuffer _bb)
	{
		return GetRootAsIHackManagementComponent(_bb, default);
	}

	public static IHackManagementComponent GetRootAsIHackManagementComponent(ByteBuffer _bb, IHackManagementComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHackManagementComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHackManagementComponent> CreateIHackManagementComponent(FlatBufferBuilder builder, bool Disabled = false, int MaxHackingCount = 0, float ValidDistance = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddValidDistance(builder, ValidDistance);
		AddMaxHackingCount(builder, MaxHackingCount);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIHackManagementComponent(builder);
	}

	public static void StartIHackManagementComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMaxHackingCount(FlatBufferBuilder builder, int maxHackingCount)
	{
		builder.AddInt(1, maxHackingCount, 0);
	}

	public static void AddValidDistance(FlatBufferBuilder builder, float validDistance)
	{
		builder.AddFloat(2, validDistance, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IHackManagementComponent> EndIHackManagementComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHackManagementComponent>(builder.EndTable());
	}

	public IHackManagementComponentT UnPack()
	{
		IHackManagementComponentT hackManagementComponentT = new IHackManagementComponentT();
		UnPackTo(hackManagementComponentT);
		return hackManagementComponentT;
	}

	public void UnPackTo(IHackManagementComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MaxHackingCount = MaxHackingCount;
		_o.ValidDistance = ValidDistance;
		_o.NullMask = NullMask;
	}

	public static Offset<IHackManagementComponent> Pack(FlatBufferBuilder builder, IHackManagementComponentT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHackManagementComponent(builder, _o.Disabled, _o.MaxHackingCount, _o.ValidDistance, _o.NullMask);
	}
}
