using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDoubleViewBossStateViewStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBossStateViewStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBossStateViewStyle.DoubleView;
			}
			return (EBossStateViewStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDoubleViewSlot Slot
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDoubleViewSlot.Left;
			}
			return (EDoubleViewSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMarkMainStateTextTarget? MainStateTextTarget
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMarkMainStateTextTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BindMonsterEntityId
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

	public static IDoubleViewBossStateViewStyle GetRootAsIDoubleViewBossStateViewStyle(ByteBuffer _bb)
	{
		return GetRootAsIDoubleViewBossStateViewStyle(_bb, default);
	}

	public static IDoubleViewBossStateViewStyle GetRootAsIDoubleViewBossStateViewStyle(ByteBuffer _bb, IDoubleViewBossStateViewStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDoubleViewBossStateViewStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDoubleViewBossStateViewStyle> CreateIDoubleViewBossStateViewStyle(FlatBufferBuilder builder, EBossStateViewStyle Type = EBossStateViewStyle.DoubleView, EDoubleViewSlot Slot = EDoubleViewSlot.Left, Offset<IMarkMainStateTextTarget> MainStateTextTargetOffset = default(Offset<IMarkMainStateTextTarget>), int BindMonsterEntityId = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBindMonsterEntityId(builder, BindMonsterEntityId);
		AddMainStateTextTarget(builder, MainStateTextTargetOffset);
		AddNullMask(builder, NullMask);
		AddSlot(builder, Slot);
		AddType(builder, Type);
		return EndIDoubleViewBossStateViewStyle(builder);
	}

	public static void StartIDoubleViewBossStateViewStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBossStateViewStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSlot(FlatBufferBuilder builder, EDoubleViewSlot slot)
	{
		builder.AddByte(1, (byte)slot, (byte)0);
	}

	public static void AddMainStateTextTarget(FlatBufferBuilder builder, Offset<IMarkMainStateTextTarget> mainStateTextTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, mainStateTextTargetOffset.Value, 0);
	}

	public static void AddBindMonsterEntityId(FlatBufferBuilder builder, int bindMonsterEntityId)
	{
		builder.AddInt(3, bindMonsterEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IDoubleViewBossStateViewStyle> EndIDoubleViewBossStateViewStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDoubleViewBossStateViewStyle>(builder.EndTable());
	}

	public IDoubleViewBossStateViewStyleT UnPack()
	{
		IDoubleViewBossStateViewStyleT doubleViewBossStateViewStyleT = new IDoubleViewBossStateViewStyleT();
		UnPackTo(doubleViewBossStateViewStyleT);
		return doubleViewBossStateViewStyleT;
	}

	public void UnPackTo(IDoubleViewBossStateViewStyleT _o)
	{
		_o.Type = Type;
		_o.Slot = Slot;
		_o.MainStateTextTarget = (MainStateTextTarget.HasValue ? MainStateTextTarget.Value.UnPack() : null);
		_o.BindMonsterEntityId = BindMonsterEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDoubleViewBossStateViewStyle> Pack(FlatBufferBuilder builder, IDoubleViewBossStateViewStyleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMarkMainStateTextTarget> mainStateTextTargetOffset = ((_o.MainStateTextTarget == null) ? default(Offset<IMarkMainStateTextTarget>) : IMarkMainStateTextTarget.Pack(builder, _o.MainStateTextTarget));
		return CreateIDoubleViewBossStateViewStyle(builder, _o.Type, _o.Slot, mainStateTextTargetOffset, _o.BindMonsterEntityId, _o.NullMask);
	}
}
