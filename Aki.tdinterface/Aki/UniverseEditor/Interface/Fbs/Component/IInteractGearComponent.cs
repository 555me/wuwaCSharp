using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractGearComponent : IFlatbufferObject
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

	public float NormalPrepareTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ActivePrepareTime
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

	public static IInteractGearComponent GetRootAsIInteractGearComponent(ByteBuffer _bb)
	{
		return GetRootAsIInteractGearComponent(_bb, default);
	}

	public static IInteractGearComponent GetRootAsIInteractGearComponent(ByteBuffer _bb, IInteractGearComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractGearComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractGearComponent> CreateIInteractGearComponent(FlatBufferBuilder builder, bool Disabled = false, float NormalPrepareTime = 0f, float ActivePrepareTime = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddActivePrepareTime(builder, ActivePrepareTime);
		AddNormalPrepareTime(builder, NormalPrepareTime);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIInteractGearComponent(builder);
	}

	public static void StartIInteractGearComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddNormalPrepareTime(FlatBufferBuilder builder, float normalPrepareTime)
	{
		builder.AddFloat(1, normalPrepareTime, 0.0);
	}

	public static void AddActivePrepareTime(FlatBufferBuilder builder, float activePrepareTime)
	{
		builder.AddFloat(2, activePrepareTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IInteractGearComponent> EndIInteractGearComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractGearComponent>(builder.EndTable());
	}

	public IInteractGearComponentT UnPack()
	{
		IInteractGearComponentT interactGearComponentT = new IInteractGearComponentT();
		UnPackTo(interactGearComponentT);
		return interactGearComponentT;
	}

	public void UnPackTo(IInteractGearComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.NormalPrepareTime = NormalPrepareTime;
		_o.ActivePrepareTime = ActivePrepareTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractGearComponent> Pack(FlatBufferBuilder builder, IInteractGearComponentT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractGearComponent(builder, _o.Disabled, _o.NormalPrepareTime, _o.ActivePrepareTime, _o.NullMask);
	}
}
