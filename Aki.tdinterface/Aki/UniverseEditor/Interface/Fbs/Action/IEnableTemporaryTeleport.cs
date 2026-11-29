using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableTemporaryTeleport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Enable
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

	public int RangeEntity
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableTemporaryTeleport GetRootAsIEnableTemporaryTeleport(ByteBuffer _bb)
	{
		return GetRootAsIEnableTemporaryTeleport(_bb, default);
	}

	public static IEnableTemporaryTeleport GetRootAsIEnableTemporaryTeleport(ByteBuffer _bb, IEnableTemporaryTeleport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableTemporaryTeleport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableTemporaryTeleport> CreateIEnableTemporaryTeleport(FlatBufferBuilder builder, bool Enable = false, int RangeEntity = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRangeEntity(builder, RangeEntity);
		AddEnable(builder, Enable);
		return EndIEnableTemporaryTeleport(builder);
	}

	public static void StartIEnableTemporaryTeleport(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(0, enable, false);
	}

	public static void AddRangeEntity(FlatBufferBuilder builder, int rangeEntity)
	{
		builder.AddInt(1, rangeEntity, 0);
	}

	public static Offset<IEnableTemporaryTeleport> EndIEnableTemporaryTeleport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableTemporaryTeleport>(builder.EndTable());
	}

	public IEnableTemporaryTeleportT UnPack()
	{
		IEnableTemporaryTeleportT enableTemporaryTeleportT = new IEnableTemporaryTeleportT();
		UnPackTo(enableTemporaryTeleportT);
		return enableTemporaryTeleportT;
	}

	public void UnPackTo(IEnableTemporaryTeleportT _o)
	{
		_o.Enable = Enable;
		_o.RangeEntity = RangeEntity;
	}

	public static Offset<IEnableTemporaryTeleport> Pack(FlatBufferBuilder builder, IEnableTemporaryTeleportT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableTemporaryTeleport(builder, _o.Enable, _o.RangeEntity);
	}
}
