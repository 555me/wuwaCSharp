using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IItemFoundationMatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MatchEntityId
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

	public static IItemFoundationMatch GetRootAsIItemFoundationMatch(ByteBuffer _bb)
	{
		return GetRootAsIItemFoundationMatch(_bb, default);
	}

	public static IItemFoundationMatch GetRootAsIItemFoundationMatch(ByteBuffer _bb, IItemFoundationMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemFoundationMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IItemFoundationMatch> CreateIItemFoundationMatch(FlatBufferBuilder builder, int MatchEntityId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMatchEntityId(builder, MatchEntityId);
		return EndIItemFoundationMatch(builder);
	}

	public static void StartIItemFoundationMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMatchEntityId(FlatBufferBuilder builder, int matchEntityId)
	{
		builder.AddInt(0, matchEntityId, 0);
	}

	public static Offset<IItemFoundationMatch> EndIItemFoundationMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemFoundationMatch>(builder.EndTable());
	}

	public IItemFoundationMatchT UnPack()
	{
		IItemFoundationMatchT itemFoundationMatchT = new IItemFoundationMatchT();
		UnPackTo(itemFoundationMatchT);
		return itemFoundationMatchT;
	}

	public void UnPackTo(IItemFoundationMatchT _o)
	{
		_o.MatchEntityId = MatchEntityId;
	}

	public static Offset<IItemFoundationMatch> Pack(FlatBufferBuilder builder, IItemFoundationMatchT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIItemFoundationMatch(builder, _o.MatchEntityId);
	}
}
