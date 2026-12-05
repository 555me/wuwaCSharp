using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerInput : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerInputType Input
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerInputType.None;
			}
			return (EPlayerInputType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerInput GetRootAsIPlayerInput(ByteBuffer _bb)
	{
		return GetRootAsIPlayerInput(_bb, default);
	}

	public static IPlayerInput GetRootAsIPlayerInput(ByteBuffer _bb, IPlayerInput obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerInput __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerInput> CreateIPlayerInput(FlatBufferBuilder builder, EPlayerInputType Input = EPlayerInputType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddInput(builder, Input);
		return EndIPlayerInput(builder);
	}

	public static void StartIPlayerInput(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddInput(FlatBufferBuilder builder, EPlayerInputType input)
	{
		builder.AddByte(0, (byte)input, (byte)0);
	}

	public static Offset<IPlayerInput> EndIPlayerInput(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerInput>(builder.EndTable());
	}

	public IPlayerInputT UnPack()
	{
		IPlayerInputT playerInputT = new IPlayerInputT();
		UnPackTo(playerInputT);
		return playerInputT;
	}

	public void UnPackTo(IPlayerInputT _o)
	{
		_o.Input = Input;
	}

	public static Offset<IPlayerInput> Pack(FlatBufferBuilder builder, IPlayerInputT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerInput(builder, _o.Input);
	}
}
