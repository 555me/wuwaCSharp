using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFishIdleState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFishState.Idle;
			}
			return (EFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool EnableFlee
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float FleeRadius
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

	public bool UseRangeComponent
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IFishIdleState GetRootAsIFishIdleState(ByteBuffer _bb)
	{
		return GetRootAsIFishIdleState(_bb, default);
	}

	public static IFishIdleState GetRootAsIFishIdleState(ByteBuffer _bb, IFishIdleState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishIdleState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFishIdleState> CreateIFishIdleState(FlatBufferBuilder builder, EFishState Type = EFishState.Idle, bool EnableFlee = false, float FleeRadius = 0f, bool UseRangeComponent = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFleeRadius(builder, FleeRadius);
		AddNullMask(builder, NullMask);
		AddUseRangeComponent(builder, UseRangeComponent);
		AddEnableFlee(builder, EnableFlee);
		AddType(builder, Type);
		return EndIFishIdleState(builder);
	}

	public static void StartIFishIdleState(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EFishState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnableFlee(FlatBufferBuilder builder, bool enableFlee)
	{
		builder.AddBool(1, enableFlee, false);
	}

	public static void AddFleeRadius(FlatBufferBuilder builder, float fleeRadius)
	{
		builder.AddFloat(2, fleeRadius, 0.0);
	}

	public static void AddUseRangeComponent(FlatBufferBuilder builder, bool useRangeComponent)
	{
		builder.AddBool(3, useRangeComponent, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFishIdleState> EndIFishIdleState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFishIdleState>(builder.EndTable());
	}

	public IFishIdleStateT UnPack()
	{
		IFishIdleStateT fishIdleStateT = new IFishIdleStateT();
		UnPackTo(fishIdleStateT);
		return fishIdleStateT;
	}

	public void UnPackTo(IFishIdleStateT _o)
	{
		_o.Type = Type;
		_o.EnableFlee = EnableFlee;
		_o.FleeRadius = FleeRadius;
		_o.UseRangeComponent = UseRangeComponent;
		_o.NullMask = NullMask;
	}

	public static Offset<IFishIdleState> Pack(FlatBufferBuilder builder, IFishIdleStateT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFishIdleState(builder, _o.Type, _o.EnableFlee, _o.FleeRadius, _o.UseRangeComponent, _o.NullMask);
	}
}
