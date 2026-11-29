using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICheckFlowLookAtPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckFlowLookAtTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckFlowLookAtTargetType.Entity;
			}
			return (ECheckFlowLookAtTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckFlowLookAtPlayer GetRootAsICheckFlowLookAtPlayer(ByteBuffer _bb)
	{
		return GetRootAsICheckFlowLookAtPlayer(_bb, default);
	}

	public static ICheckFlowLookAtPlayer GetRootAsICheckFlowLookAtPlayer(ByteBuffer _bb, ICheckFlowLookAtPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFlowLookAtPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckFlowLookAtPlayer> CreateICheckFlowLookAtPlayer(FlatBufferBuilder builder, ECheckFlowLookAtTargetType Type = ECheckFlowLookAtTargetType.Entity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckFlowLookAtPlayer(builder);
	}

	public static void StartICheckFlowLookAtPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckFlowLookAtTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckFlowLookAtPlayer> EndICheckFlowLookAtPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFlowLookAtPlayer>(builder.EndTable());
	}

	public ICheckFlowLookAtPlayerT UnPack()
	{
		ICheckFlowLookAtPlayerT checkFlowLookAtPlayerT = new ICheckFlowLookAtPlayerT();
		UnPackTo(checkFlowLookAtPlayerT);
		return checkFlowLookAtPlayerT;
	}

	public void UnPackTo(ICheckFlowLookAtPlayerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckFlowLookAtPlayer> Pack(FlatBufferBuilder builder, ICheckFlowLookAtPlayerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckFlowLookAtPlayer(builder, _o.Type);
	}
}
