using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritLauncherComponent : IFlatbufferObject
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

	public int AreaId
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

	public int NeedsCount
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

	public int SunSpiritGearId
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static ISunSpiritLauncherComponent GetRootAsISunSpiritLauncherComponent(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritLauncherComponent(_bb, default);
	}

	public static ISunSpiritLauncherComponent GetRootAsISunSpiritLauncherComponent(ByteBuffer _bb, ISunSpiritLauncherComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritLauncherComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritLauncherComponent> CreateISunSpiritLauncherComponent(FlatBufferBuilder builder, bool Disabled = false, int AreaId = 0, int NeedsCount = 0, int SunSpiritGearId = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSunSpiritGearId(builder, SunSpiritGearId);
		AddNeedsCount(builder, NeedsCount);
		AddAreaId(builder, AreaId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISunSpiritLauncherComponent(builder);
	}

	public static void StartISunSpiritLauncherComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddNeedsCount(FlatBufferBuilder builder, int needsCount)
	{
		builder.AddInt(2, needsCount, 0);
	}

	public static void AddSunSpiritGearId(FlatBufferBuilder builder, int sunSpiritGearId)
	{
		builder.AddInt(3, sunSpiritGearId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISunSpiritLauncherComponent> EndISunSpiritLauncherComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritLauncherComponent>(builder.EndTable());
	}

	public ISunSpiritLauncherComponentT UnPack()
	{
		ISunSpiritLauncherComponentT sunSpiritLauncherComponentT = new ISunSpiritLauncherComponentT();
		UnPackTo(sunSpiritLauncherComponentT);
		return sunSpiritLauncherComponentT;
	}

	public void UnPackTo(ISunSpiritLauncherComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AreaId = AreaId;
		_o.NeedsCount = NeedsCount;
		_o.SunSpiritGearId = SunSpiritGearId;
		_o.NullMask = NullMask;
	}

	public static Offset<ISunSpiritLauncherComponent> Pack(FlatBufferBuilder builder, ISunSpiritLauncherComponentT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISunSpiritLauncherComponent(builder, _o.Disabled, _o.AreaId, _o.NeedsCount, _o.SunSpiritGearId, _o.NullMask);
	}
}
