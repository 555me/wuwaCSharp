using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerIsControlledByAi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsControlledByAi
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerIsControlledByAi GetRootAsICheckPlayerIsControlledByAi(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerIsControlledByAi(_bb, default);
	}

	public static ICheckPlayerIsControlledByAi GetRootAsICheckPlayerIsControlledByAi(ByteBuffer _bb, ICheckPlayerIsControlledByAi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerIsControlledByAi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerIsControlledByAi> CreateICheckPlayerIsControlledByAi(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsControlledByAi = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsControlledByAi(builder, IsControlledByAi);
		AddType(builder, Type);
		return EndICheckPlayerIsControlledByAi(builder);
	}

	public static void StartICheckPlayerIsControlledByAi(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsControlledByAi(FlatBufferBuilder builder, bool isControlledByAi)
	{
		builder.AddBool(1, isControlledByAi, false);
	}

	public static Offset<ICheckPlayerIsControlledByAi> EndICheckPlayerIsControlledByAi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerIsControlledByAi>(builder.EndTable());
	}

	public ICheckPlayerIsControlledByAiT UnPack()
	{
		ICheckPlayerIsControlledByAiT checkPlayerIsControlledByAiT = new ICheckPlayerIsControlledByAiT();
		UnPackTo(checkPlayerIsControlledByAiT);
		return checkPlayerIsControlledByAiT;
	}

	public void UnPackTo(ICheckPlayerIsControlledByAiT _o)
	{
		_o.Type = Type;
		_o.IsControlledByAi = IsControlledByAi;
	}

	public static Offset<ICheckPlayerIsControlledByAi> Pack(FlatBufferBuilder builder, ICheckPlayerIsControlledByAiT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerIsControlledByAi(builder, _o.Type, _o.IsControlledByAi);
	}
}
