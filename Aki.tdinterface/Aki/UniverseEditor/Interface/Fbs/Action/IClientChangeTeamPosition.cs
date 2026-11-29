using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientChangeTeamPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PositionId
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

	public static IClientChangeTeamPosition GetRootAsIClientChangeTeamPosition(ByteBuffer _bb)
	{
		return GetRootAsIClientChangeTeamPosition(_bb, default);
	}

	public static IClientChangeTeamPosition GetRootAsIClientChangeTeamPosition(ByteBuffer _bb, IClientChangeTeamPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientChangeTeamPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientChangeTeamPosition> CreateIClientChangeTeamPosition(FlatBufferBuilder builder, int PositionId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPositionId(builder, PositionId);
		return EndIClientChangeTeamPosition(builder);
	}

	public static void StartIClientChangeTeamPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPositionId(FlatBufferBuilder builder, int positionId)
	{
		builder.AddInt(0, positionId, 0);
	}

	public static Offset<IClientChangeTeamPosition> EndIClientChangeTeamPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientChangeTeamPosition>(builder.EndTable());
	}

	public IClientChangeTeamPositionT UnPack()
	{
		IClientChangeTeamPositionT clientChangeTeamPositionT = new IClientChangeTeamPositionT();
		UnPackTo(clientChangeTeamPositionT);
		return clientChangeTeamPositionT;
	}

	public void UnPackTo(IClientChangeTeamPositionT _o)
	{
		_o.PositionId = PositionId;
	}

	public static Offset<IClientChangeTeamPosition> Pack(FlatBufferBuilder builder, IClientChangeTeamPositionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientChangeTeamPosition(builder, _o.PositionId);
	}
}
