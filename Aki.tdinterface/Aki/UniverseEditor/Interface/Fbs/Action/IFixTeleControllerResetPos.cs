using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFixTeleControllerResetPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PositionEntityId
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

	public static IFixTeleControllerResetPos GetRootAsIFixTeleControllerResetPos(ByteBuffer _bb)
	{
		return GetRootAsIFixTeleControllerResetPos(_bb, default);
	}

	public static IFixTeleControllerResetPos GetRootAsIFixTeleControllerResetPos(ByteBuffer _bb, IFixTeleControllerResetPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixTeleControllerResetPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixTeleControllerResetPos> CreateIFixTeleControllerResetPos(FlatBufferBuilder builder, int PositionEntityId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPositionEntityId(builder, PositionEntityId);
		return EndIFixTeleControllerResetPos(builder);
	}

	public static void StartIFixTeleControllerResetPos(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPositionEntityId(FlatBufferBuilder builder, int positionEntityId)
	{
		builder.AddInt(0, positionEntityId, 0);
	}

	public static Offset<IFixTeleControllerResetPos> EndIFixTeleControllerResetPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixTeleControllerResetPos>(builder.EndTable());
	}

	public IFixTeleControllerResetPosT UnPack()
	{
		IFixTeleControllerResetPosT fixTeleControllerResetPosT = new IFixTeleControllerResetPosT();
		UnPackTo(fixTeleControllerResetPosT);
		return fixTeleControllerResetPosT;
	}

	public void UnPackTo(IFixTeleControllerResetPosT _o)
	{
		_o.PositionEntityId = PositionEntityId;
	}

	public static Offset<IFixTeleControllerResetPos> Pack(FlatBufferBuilder builder, IFixTeleControllerResetPosT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFixTeleControllerResetPos(builder, _o.PositionEntityId);
	}
}
