using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetForceLock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsLocked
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetForceLock GetRootAsISetForceLock(ByteBuffer _bb)
	{
		return GetRootAsISetForceLock(_bb, default);
	}

	public static ISetForceLock GetRootAsISetForceLock(ByteBuffer _bb, ISetForceLock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetForceLock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetForceLock> CreateISetForceLock(FlatBufferBuilder builder, int EntityId = 0, bool IsLocked = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddIsLocked(builder, IsLocked);
		return EndISetForceLock(builder);
	}

	public static void StartISetForceLock(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddIsLocked(FlatBufferBuilder builder, bool isLocked)
	{
		builder.AddBool(1, isLocked, false);
	}

	public static Offset<ISetForceLock> EndISetForceLock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetForceLock>(builder.EndTable());
	}

	public ISetForceLockT UnPack()
	{
		ISetForceLockT setForceLockT = new ISetForceLockT();
		UnPackTo(setForceLockT);
		return setForceLockT;
	}

	public void UnPackTo(ISetForceLockT _o)
	{
		_o.EntityId = EntityId;
		_o.IsLocked = IsLocked;
	}

	public static Offset<ISetForceLock> Pack(FlatBufferBuilder builder, ISetForceLockT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetForceLock(builder, _o.EntityId, _o.IsLocked);
	}
}
