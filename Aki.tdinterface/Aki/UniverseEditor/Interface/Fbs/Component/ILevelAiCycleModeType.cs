using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAiCycleModeType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelAiCycleMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelAiCycleMode.Loop;
			}
			return (ELevelAiCycleMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelAiCycleModeType GetRootAsILevelAiCycleModeType(ByteBuffer _bb)
	{
		return GetRootAsILevelAiCycleModeType(_bb, default);
	}

	public static ILevelAiCycleModeType GetRootAsILevelAiCycleModeType(ByteBuffer _bb, ILevelAiCycleModeType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAiCycleModeType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelAiCycleModeType> CreateILevelAiCycleModeType(FlatBufferBuilder builder, ELevelAiCycleMode Type = ELevelAiCycleMode.Loop)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILevelAiCycleModeType(builder);
	}

	public static void StartILevelAiCycleModeType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelAiCycleMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILevelAiCycleModeType> EndILevelAiCycleModeType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAiCycleModeType>(builder.EndTable());
	}

	public ILevelAiCycleModeTypeT UnPack()
	{
		ILevelAiCycleModeTypeT levelAiCycleModeTypeT = new ILevelAiCycleModeTypeT();
		UnPackTo(levelAiCycleModeTypeT);
		return levelAiCycleModeTypeT;
	}

	public void UnPackTo(ILevelAiCycleModeTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILevelAiCycleModeType> Pack(FlatBufferBuilder builder, ILevelAiCycleModeTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelAiCycleModeType(builder, _o.Type);
	}
}
