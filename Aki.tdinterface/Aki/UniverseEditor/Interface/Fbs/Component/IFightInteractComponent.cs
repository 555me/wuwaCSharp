using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFightInteractComponent : IFlatbufferObject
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

	public int LockRange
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

	public IVectorInfo? LockOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableLock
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

	public IAutoLockControl? LockControl
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IAutoLockControl).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IFightInteractComponent GetRootAsIFightInteractComponent(ByteBuffer _bb)
	{
		return GetRootAsIFightInteractComponent(_bb, default);
	}

	public static IFightInteractComponent GetRootAsIFightInteractComponent(ByteBuffer _bb, IFightInteractComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFightInteractComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFightInteractComponent> CreateIFightInteractComponent(FlatBufferBuilder builder, bool Disabled = false, int LockRange = 0, Offset<IVectorInfo> LockOffsetOffset = default(Offset<IVectorInfo>), bool DisableLock = false, Offset<IAutoLockControl> LockControlOffset = default(Offset<IAutoLockControl>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLockControl(builder, LockControlOffset);
		AddLockOffset(builder, LockOffsetOffset);
		AddLockRange(builder, LockRange);
		AddNullMask(builder, NullMask);
		AddDisableLock(builder, DisableLock);
		AddDisabled(builder, Disabled);
		return EndIFightInteractComponent(builder);
	}

	public static void StartIFightInteractComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddLockRange(FlatBufferBuilder builder, int lockRange)
	{
		builder.AddInt(1, lockRange, 0);
	}

	public static void AddLockOffset(FlatBufferBuilder builder, Offset<IVectorInfo> lockOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, lockOffsetOffset.Value, 0);
	}

	public static void AddDisableLock(FlatBufferBuilder builder, bool disableLock)
	{
		builder.AddBool(3, disableLock, false);
	}

	public static void AddLockControl(FlatBufferBuilder builder, Offset<IAutoLockControl> lockControlOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, lockControlOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IFightInteractComponent> EndIFightInteractComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFightInteractComponent>(builder.EndTable());
	}

	public IFightInteractComponentT UnPack()
	{
		IFightInteractComponentT fightInteractComponentT = new IFightInteractComponentT();
		UnPackTo(fightInteractComponentT);
		return fightInteractComponentT;
	}

	public void UnPackTo(IFightInteractComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.LockRange = LockRange;
		_o.LockOffset = (LockOffset.HasValue ? LockOffset.Value.UnPack() : null);
		_o.DisableLock = DisableLock;
		_o.LockControl = (LockControl.HasValue ? LockControl.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IFightInteractComponent> Pack(FlatBufferBuilder builder, IFightInteractComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> lockOffsetOffset = ((_o.LockOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LockOffset));
		Offset<IAutoLockControl> lockControlOffset = ((_o.LockControl == null) ? default(Offset<IAutoLockControl>) : IAutoLockControl.Pack(builder, _o.LockControl));
		return CreateIFightInteractComponent(builder, _o.Disabled, _o.LockRange, lockOffsetOffset, _o.DisableLock, lockControlOffset, _o.NullMask);
	}
}
