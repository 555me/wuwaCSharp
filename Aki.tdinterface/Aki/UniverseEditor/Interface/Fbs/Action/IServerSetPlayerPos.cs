using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IServerSetPlayerPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPosA? Pos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IServerSetPlayerPos GetRootAsIServerSetPlayerPos(ByteBuffer _bb)
	{
		return GetRootAsIServerSetPlayerPos(_bb, default);
	}

	public static IServerSetPlayerPos GetRootAsIServerSetPlayerPos(ByteBuffer _bb, IServerSetPlayerPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IServerSetPlayerPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IServerSetPlayerPos> CreateIServerSetPlayerPos(FlatBufferBuilder builder, Offset<IPosA> PosOffset = default(Offset<IPosA>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPos(builder, PosOffset);
		return EndIServerSetPlayerPos(builder);
	}

	public static void StartIServerSetPlayerPos(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IPosA> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, posOffset.Value, 0);
	}

	public static Offset<IServerSetPlayerPos> EndIServerSetPlayerPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IServerSetPlayerPos>(builder.EndTable());
	}

	public IServerSetPlayerPosT UnPack()
	{
		IServerSetPlayerPosT serverSetPlayerPosT = new IServerSetPlayerPosT();
		UnPackTo(serverSetPlayerPosT);
		return serverSetPlayerPosT;
	}

	public void UnPackTo(IServerSetPlayerPosT _o)
	{
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<IServerSetPlayerPos> Pack(FlatBufferBuilder builder, IServerSetPlayerPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> posOffset = ((_o.Pos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Pos));
		return CreateIServerSetPlayerPos(builder, posOffset);
	}
}
