using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetInteractionLockState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsLock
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetInteractionLockState GetRootAsISetInteractionLockState(ByteBuffer _bb)
	{
		return GetRootAsISetInteractionLockState(_bb, default);
	}

	public static ISetInteractionLockState GetRootAsISetInteractionLockState(ByteBuffer _bb, ISetInteractionLockState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetInteractionLockState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetInteractionLockState> CreateISetInteractionLockState(FlatBufferBuilder builder, bool IsLock = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsLock(builder, IsLock);
		return EndISetInteractionLockState(builder);
	}

	public static void StartISetInteractionLockState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsLock(FlatBufferBuilder builder, bool isLock)
	{
		builder.AddBool(0, isLock, false);
	}

	public static Offset<ISetInteractionLockState> EndISetInteractionLockState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetInteractionLockState>(builder.EndTable());
	}

	public ISetInteractionLockStateT UnPack()
	{
		ISetInteractionLockStateT setInteractionLockStateT = new ISetInteractionLockStateT();
		UnPackTo(setInteractionLockStateT);
		return setInteractionLockStateT;
	}

	public void UnPackTo(ISetInteractionLockStateT _o)
	{
		_o.IsLock = IsLock;
	}

	public static Offset<ISetInteractionLockState> Pack(FlatBufferBuilder builder, ISetInteractionLockStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetInteractionLockState(builder, _o.IsLock);
	}
}
