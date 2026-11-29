using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAiCycleLooply : IFlatbufferObject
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

	public bool IsCircle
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

	public static ILevelAiCycleLooply GetRootAsILevelAiCycleLooply(ByteBuffer _bb)
	{
		return GetRootAsILevelAiCycleLooply(_bb, default);
	}

	public static ILevelAiCycleLooply GetRootAsILevelAiCycleLooply(ByteBuffer _bb, ILevelAiCycleLooply obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAiCycleLooply __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelAiCycleLooply> CreateILevelAiCycleLooply(FlatBufferBuilder builder, ELevelAiCycleMode Type = ELevelAiCycleMode.Loop, bool IsCircle = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsCircle(builder, IsCircle);
		AddType(builder, Type);
		return EndILevelAiCycleLooply(builder);
	}

	public static void StartILevelAiCycleLooply(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelAiCycleMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsCircle(FlatBufferBuilder builder, bool isCircle)
	{
		builder.AddBool(1, isCircle, false);
	}

	public static Offset<ILevelAiCycleLooply> EndILevelAiCycleLooply(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAiCycleLooply>(builder.EndTable());
	}

	public ILevelAiCycleLooplyT UnPack()
	{
		ILevelAiCycleLooplyT levelAiCycleLooplyT = new ILevelAiCycleLooplyT();
		UnPackTo(levelAiCycleLooplyT);
		return levelAiCycleLooplyT;
	}

	public void UnPackTo(ILevelAiCycleLooplyT _o)
	{
		_o.Type = Type;
		_o.IsCircle = IsCircle;
	}

	public static Offset<ILevelAiCycleLooply> Pack(FlatBufferBuilder builder, ILevelAiCycleLooplyT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelAiCycleLooply(builder, _o.Type, _o.IsCircle);
	}
}
