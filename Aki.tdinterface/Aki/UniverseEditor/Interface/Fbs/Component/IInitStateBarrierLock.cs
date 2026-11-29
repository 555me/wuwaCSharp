using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInitStateBarrierLock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInitStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInitStateType.Birth;
			}
			return (EInitStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInitStateBarrierLock GetRootAsIInitStateBarrierLock(ByteBuffer _bb)
	{
		return GetRootAsIInitStateBarrierLock(_bb, default);
	}

	public static IInitStateBarrierLock GetRootAsIInitStateBarrierLock(ByteBuffer _bb, IInitStateBarrierLock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInitStateBarrierLock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInitStateBarrierLock> CreateIInitStateBarrierLock(FlatBufferBuilder builder, EInitStateType Type = EInitStateType.Birth)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInitStateBarrierLock(builder);
	}

	public static void StartIInitStateBarrierLock(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInitStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInitStateBarrierLock> EndIInitStateBarrierLock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInitStateBarrierLock>(builder.EndTable());
	}

	public IInitStateBarrierLockT UnPack()
	{
		IInitStateBarrierLockT initStateBarrierLockT = new IInitStateBarrierLockT();
		UnPackTo(initStateBarrierLockT);
		return initStateBarrierLockT;
	}

	public void UnPackTo(IInitStateBarrierLockT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInitStateBarrierLock> Pack(FlatBufferBuilder builder, IInitStateBarrierLockT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInitStateBarrierLock(builder, _o.Type);
	}
}
