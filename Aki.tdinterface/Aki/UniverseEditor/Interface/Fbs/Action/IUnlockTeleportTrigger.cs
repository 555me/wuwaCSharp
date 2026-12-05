using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockTeleportTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TeleportId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockTeleportTrigger GetRootAsIUnlockTeleportTrigger(ByteBuffer _bb)
	{
		return GetRootAsIUnlockTeleportTrigger(_bb, default);
	}

	public static IUnlockTeleportTrigger GetRootAsIUnlockTeleportTrigger(ByteBuffer _bb, IUnlockTeleportTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockTeleportTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnlockTeleportTrigger> CreateIUnlockTeleportTrigger(FlatBufferBuilder builder, int TeleportId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTeleportId(builder, TeleportId);
		return EndIUnlockTeleportTrigger(builder);
	}

	public static void StartIUnlockTeleportTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTeleportId(FlatBufferBuilder builder, int teleportId)
	{
		builder.AddInt(0, teleportId, 0);
	}

	public static Offset<IUnlockTeleportTrigger> EndIUnlockTeleportTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockTeleportTrigger>(builder.EndTable());
	}

	public IUnlockTeleportTriggerT UnPack()
	{
		IUnlockTeleportTriggerT unlockTeleportTriggerT = new IUnlockTeleportTriggerT();
		UnPackTo(unlockTeleportTriggerT);
		return unlockTeleportTriggerT;
	}

	public void UnPackTo(IUnlockTeleportTriggerT _o)
	{
		_o.TeleportId = TeleportId;
	}

	public static Offset<IUnlockTeleportTrigger> Pack(FlatBufferBuilder builder, IUnlockTeleportTriggerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUnlockTeleportTrigger(builder, _o.TeleportId);
	}
}
