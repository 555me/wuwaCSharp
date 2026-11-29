using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawPieceMatch : IFlatbufferObject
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

	public IPieceIndex? Index
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPieceIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IJigsawPieceMatch GetRootAsIJigsawPieceMatch(ByteBuffer _bb)
	{
		return GetRootAsIJigsawPieceMatch(_bb, default);
	}

	public static IJigsawPieceMatch GetRootAsIJigsawPieceMatch(ByteBuffer _bb, IJigsawPieceMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawPieceMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IJigsawPieceMatch> CreateIJigsawPieceMatch(FlatBufferBuilder builder, int EntityId = 0, Offset<IPieceIndex> IndexOffset = default(Offset<IPieceIndex>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIndex(builder, IndexOffset);
		AddEntityId(builder, EntityId);
		return EndIJigsawPieceMatch(builder);
	}

	public static void StartIJigsawPieceMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddIndex(FlatBufferBuilder builder, Offset<IPieceIndex> indexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, indexOffset.Value, 0);
	}

	public static Offset<IJigsawPieceMatch> EndIJigsawPieceMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawPieceMatch>(builder.EndTable());
	}

	public IJigsawPieceMatchT UnPack()
	{
		IJigsawPieceMatchT jigsawPieceMatchT = new IJigsawPieceMatchT();
		UnPackTo(jigsawPieceMatchT);
		return jigsawPieceMatchT;
	}

	public void UnPackTo(IJigsawPieceMatchT _o)
	{
		_o.EntityId = EntityId;
		_o.Index = (Index.HasValue ? Index.Value.UnPack() : null);
	}

	public static Offset<IJigsawPieceMatch> Pack(FlatBufferBuilder builder, IJigsawPieceMatchT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> indexOffset = ((_o.Index == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.Index));
		return CreateIJigsawPieceMatch(builder, _o.EntityId, indexOffset);
	}
}
