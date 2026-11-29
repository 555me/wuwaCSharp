using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerInitiator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformInitiatorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformInitiatorType.Player;
			}
			return (ENpcGroupPerformInitiatorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerInitiator GetRootAsIPlayerInitiator(ByteBuffer _bb)
	{
		return GetRootAsIPlayerInitiator(_bb, default);
	}

	public static IPlayerInitiator GetRootAsIPlayerInitiator(ByteBuffer _bb, IPlayerInitiator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerInitiator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerInitiator> CreateIPlayerInitiator(FlatBufferBuilder builder, ENpcGroupPerformInitiatorType Type = ENpcGroupPerformInitiatorType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerInitiator(builder);
	}

	public static void StartIPlayerInitiator(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformInitiatorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerInitiator> EndIPlayerInitiator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerInitiator>(builder.EndTable());
	}

	public IPlayerInitiatorT UnPack()
	{
		IPlayerInitiatorT playerInitiatorT = new IPlayerInitiatorT();
		UnPackTo(playerInitiatorT);
		return playerInitiatorT;
	}

	public void UnPackTo(IPlayerInitiatorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerInitiator> Pack(FlatBufferBuilder builder, IPlayerInitiatorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerInitiator(builder, _o.Type);
	}
}
