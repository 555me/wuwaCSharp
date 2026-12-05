using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrapDefenseChangeMiniMap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MiniMapId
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

	public static ITrapDefenseChangeMiniMap GetRootAsITrapDefenseChangeMiniMap(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseChangeMiniMap(_bb, default);
	}

	public static ITrapDefenseChangeMiniMap GetRootAsITrapDefenseChangeMiniMap(ByteBuffer _bb, ITrapDefenseChangeMiniMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseChangeMiniMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseChangeMiniMap> CreateITrapDefenseChangeMiniMap(FlatBufferBuilder builder, int MiniMapId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMiniMapId(builder, MiniMapId);
		return EndITrapDefenseChangeMiniMap(builder);
	}

	public static void StartITrapDefenseChangeMiniMap(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMiniMapId(FlatBufferBuilder builder, int miniMapId)
	{
		builder.AddInt(0, miniMapId, 0);
	}

	public static Offset<ITrapDefenseChangeMiniMap> EndITrapDefenseChangeMiniMap(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseChangeMiniMap>(builder.EndTable());
	}

	public ITrapDefenseChangeMiniMapT UnPack()
	{
		ITrapDefenseChangeMiniMapT trapDefenseChangeMiniMapT = new ITrapDefenseChangeMiniMapT();
		UnPackTo(trapDefenseChangeMiniMapT);
		return trapDefenseChangeMiniMapT;
	}

	public void UnPackTo(ITrapDefenseChangeMiniMapT _o)
	{
		_o.MiniMapId = MiniMapId;
	}

	public static Offset<ITrapDefenseChangeMiniMap> Pack(FlatBufferBuilder builder, ITrapDefenseChangeMiniMapT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseChangeMiniMap(builder, _o.MiniMapId);
	}
}
