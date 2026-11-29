using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDarkTidePoisonCircleShrinkFinished : IFlatbufferObject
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

	public int Level
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ICheckDarkTidePoisonCircleShrinkFinished GetRootAsICheckDarkTidePoisonCircleShrinkFinished(ByteBuffer _bb)
	{
		return GetRootAsICheckDarkTidePoisonCircleShrinkFinished(_bb, default);
	}

	public static ICheckDarkTidePoisonCircleShrinkFinished GetRootAsICheckDarkTidePoisonCircleShrinkFinished(ByteBuffer _bb, ICheckDarkTidePoisonCircleShrinkFinished obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDarkTidePoisonCircleShrinkFinished __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDarkTidePoisonCircleShrinkFinished> CreateICheckDarkTidePoisonCircleShrinkFinished(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int Level = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevel(builder, Level);
		AddType(builder, Type);
		return EndICheckDarkTidePoisonCircleShrinkFinished(builder);
	}

	public static void StartICheckDarkTidePoisonCircleShrinkFinished(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(1, level, 0);
	}

	public static Offset<ICheckDarkTidePoisonCircleShrinkFinished> EndICheckDarkTidePoisonCircleShrinkFinished(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDarkTidePoisonCircleShrinkFinished>(builder.EndTable());
	}

	public ICheckDarkTidePoisonCircleShrinkFinishedT UnPack()
	{
		ICheckDarkTidePoisonCircleShrinkFinishedT checkDarkTidePoisonCircleShrinkFinishedT = new ICheckDarkTidePoisonCircleShrinkFinishedT();
		UnPackTo(checkDarkTidePoisonCircleShrinkFinishedT);
		return checkDarkTidePoisonCircleShrinkFinishedT;
	}

	public void UnPackTo(ICheckDarkTidePoisonCircleShrinkFinishedT _o)
	{
		_o.Type = Type;
		_o.Level = Level;
	}

	public static Offset<ICheckDarkTidePoisonCircleShrinkFinished> Pack(FlatBufferBuilder builder, ICheckDarkTidePoisonCircleShrinkFinishedT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDarkTidePoisonCircleShrinkFinished(builder, _o.Type, _o.Level);
	}
}
