using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterNavigationMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAssistCharacterMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAssistCharacterMoveType.Navigation;
			}
			return (EAssistCharacterMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPosA? Destination
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMoveState MoveState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EMoveState.None;
			}
			return (EMoveState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAssistCharacterNavigationMove GetRootAsIAssistCharacterNavigationMove(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterNavigationMove(_bb, default);
	}

	public static IAssistCharacterNavigationMove GetRootAsIAssistCharacterNavigationMove(ByteBuffer _bb, IAssistCharacterNavigationMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterNavigationMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAssistCharacterNavigationMove> CreateIAssistCharacterNavigationMove(FlatBufferBuilder builder, EAssistCharacterMoveType Type = EAssistCharacterMoveType.Navigation, Offset<IPosA> DestinationOffset = default(Offset<IPosA>), EMoveState MoveState = EMoveState.None)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDestination(builder, DestinationOffset);
		AddMoveState(builder, MoveState);
		AddType(builder, Type);
		return EndIAssistCharacterNavigationMove(builder);
	}

	public static void StartIAssistCharacterNavigationMove(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EAssistCharacterMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDestination(FlatBufferBuilder builder, Offset<IPosA> destinationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, destinationOffset.Value, 0);
	}

	public static void AddMoveState(FlatBufferBuilder builder, EMoveState moveState)
	{
		builder.AddByte(2, (byte)moveState, (byte)0);
	}

	public static Offset<IAssistCharacterNavigationMove> EndIAssistCharacterNavigationMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterNavigationMove>(builder.EndTable());
	}

	public IAssistCharacterNavigationMoveT UnPack()
	{
		IAssistCharacterNavigationMoveT assistCharacterNavigationMoveT = new IAssistCharacterNavigationMoveT();
		UnPackTo(assistCharacterNavigationMoveT);
		return assistCharacterNavigationMoveT;
	}

	public void UnPackTo(IAssistCharacterNavigationMoveT _o)
	{
		_o.Type = Type;
		_o.Destination = (Destination.HasValue ? Destination.Value.UnPack() : null);
		_o.MoveState = MoveState;
	}

	public static Offset<IAssistCharacterNavigationMove> Pack(FlatBufferBuilder builder, IAssistCharacterNavigationMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> destinationOffset = ((_o.Destination == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Destination));
		return CreateIAssistCharacterNavigationMove(builder, _o.Type, destinationOffset, _o.MoveState);
	}
}
