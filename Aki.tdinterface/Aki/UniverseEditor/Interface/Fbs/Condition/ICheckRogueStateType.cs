using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRogueStateType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERogueStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERogueStateType.Talent;
			}
			return (ERogueStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckRogueStateType GetRootAsICheckRogueStateType(ByteBuffer _bb)
	{
		return GetRootAsICheckRogueStateType(_bb, default);
	}

	public static ICheckRogueStateType GetRootAsICheckRogueStateType(ByteBuffer _bb, ICheckRogueStateType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRogueStateType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckRogueStateType> CreateICheckRogueStateType(FlatBufferBuilder builder, ERogueStateType Type = ERogueStateType.Talent)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckRogueStateType(builder);
	}

	public static void StartICheckRogueStateType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERogueStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckRogueStateType> EndICheckRogueStateType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckRogueStateType>(builder.EndTable());
	}

	public ICheckRogueStateTypeT UnPack()
	{
		ICheckRogueStateTypeT checkRogueStateTypeT = new ICheckRogueStateTypeT();
		UnPackTo(checkRogueStateTypeT);
		return checkRogueStateTypeT;
	}

	public void UnPackTo(ICheckRogueStateTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckRogueStateType> Pack(FlatBufferBuilder builder, ICheckRogueStateTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckRogueStateType(builder, _o.Type);
	}
}
