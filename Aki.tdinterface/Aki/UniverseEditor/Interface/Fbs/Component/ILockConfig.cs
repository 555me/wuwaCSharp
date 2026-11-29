using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILockConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsInitLock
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

	public ELockType LockType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELockType.Default;
			}
			return (ELockType)__p.bb.Get(num + __p.bb_pos);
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

	public static ILockConfig GetRootAsILockConfig(ByteBuffer _bb)
	{
		return GetRootAsILockConfig(_bb, default);
	}

	public static ILockConfig GetRootAsILockConfig(ByteBuffer _bb, ILockConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILockConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILockConfig> CreateILockConfig(FlatBufferBuilder builder, bool IsInitLock = false, ELockType LockType = ELockType.Default, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddLockType(builder, LockType);
		AddIsInitLock(builder, IsInitLock);
		return EndILockConfig(builder);
	}

	public static void StartILockConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsInitLock(FlatBufferBuilder builder, bool isInitLock)
	{
		builder.AddBool(0, isInitLock, false);
	}

	public static void AddLockType(FlatBufferBuilder builder, ELockType lockType)
	{
		builder.AddByte(1, (byte)lockType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ILockConfig> EndILockConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILockConfig>(builder.EndTable());
	}

	public ILockConfigT UnPack()
	{
		ILockConfigT lockConfigT = new ILockConfigT();
		UnPackTo(lockConfigT);
		return lockConfigT;
	}

	public void UnPackTo(ILockConfigT _o)
	{
		_o.IsInitLock = IsInitLock;
		_o.LockType = LockType;
		_o.NullMask = NullMask;
	}

	public static Offset<ILockConfig> Pack(FlatBufferBuilder builder, ILockConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILockConfig(builder, _o.IsInitLock, _o.LockType, _o.NullMask);
	}
}
