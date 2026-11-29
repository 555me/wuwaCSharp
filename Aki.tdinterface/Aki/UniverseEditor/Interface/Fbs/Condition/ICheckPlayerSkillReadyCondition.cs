using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerSkillReadyCondition : IFlatbufferObject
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

	public TSkillReadyOption SkillOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSkillReadyOption.NONE;
			}
			return (TSkillReadyOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerSkillReadyCondition GetRootAsICheckPlayerSkillReadyCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerSkillReadyCondition(_bb, default);
	}

	public static ICheckPlayerSkillReadyCondition GetRootAsICheckPlayerSkillReadyCondition(ByteBuffer _bb, ICheckPlayerSkillReadyCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerSkillReadyCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SkillOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IESkillReady SkillOptionAsIESkillReady()
	{
		return this.SkillOption<IESkillReady>().Value;
	}

	public IUltimateSkillReady SkillOptionAsIUltimateSkillReady()
	{
		return this.SkillOption<IUltimateSkillReady>().Value;
	}

	public IVisionSkillReady SkillOptionAsIVisionSkillReady()
	{
		return this.SkillOption<IVisionSkillReady>().Value;
	}

	public static Offset<ICheckPlayerSkillReadyCondition> CreateICheckPlayerSkillReadyCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TSkillReadyOption SkillOption_type = TSkillReadyOption.NONE, int SkillOptionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSkillOption(builder, SkillOptionOffset);
		AddSkillOptionType(builder, SkillOption_type);
		AddType(builder, Type);
		return EndICheckPlayerSkillReadyCondition(builder);
	}

	public static void StartICheckPlayerSkillReadyCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillOptionType(FlatBufferBuilder builder, TSkillReadyOption skillOptionType)
	{
		builder.AddByte(1, (byte)skillOptionType, (byte)0);
	}

	public static void AddSkillOption(FlatBufferBuilder builder, int skillOptionOffset)
	{
		builder.AddOffset(2, skillOptionOffset, 0);
	}

	public static Offset<ICheckPlayerSkillReadyCondition> EndICheckPlayerSkillReadyCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerSkillReadyCondition>(builder.EndTable());
	}

	public ICheckPlayerSkillReadyConditionT UnPack()
	{
		ICheckPlayerSkillReadyConditionT checkPlayerSkillReadyConditionT = new ICheckPlayerSkillReadyConditionT();
		UnPackTo(checkPlayerSkillReadyConditionT);
		return checkPlayerSkillReadyConditionT;
	}

	public void UnPackTo(ICheckPlayerSkillReadyConditionT _o)
	{
		_o.Type = Type;
		_o.SkillOption = new TSkillReadyOptionUnion();
		_o.SkillOption.Type = SkillOptionType;
		switch (SkillOptionType)
		{
		case TSkillReadyOption.IESkillReady:
			_o.SkillOption.Value = (this.SkillOption<IESkillReady>().HasValue ? this.SkillOption<IESkillReady>().Value.UnPack() : null);
			break;
		case TSkillReadyOption.IUltimateSkillReady:
			_o.SkillOption.Value = (this.SkillOption<IUltimateSkillReady>().HasValue ? this.SkillOption<IUltimateSkillReady>().Value.UnPack() : null);
			break;
		case TSkillReadyOption.IVisionSkillReady:
			_o.SkillOption.Value = (this.SkillOption<IVisionSkillReady>().HasValue ? this.SkillOption<IVisionSkillReady>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckPlayerSkillReadyCondition> Pack(FlatBufferBuilder builder, ICheckPlayerSkillReadyConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSkillReadyOption skillOption_type = ((_o.SkillOption != null) ? _o.SkillOption.Type : TSkillReadyOption.NONE);
		int skillOptionOffset = ((_o.SkillOption != null) ? TSkillReadyOptionUnion.Pack(builder, _o.SkillOption) : 0);
		return CreateICheckPlayerSkillReadyCondition(builder, _o.Type, skillOption_type, skillOptionOffset);
	}
}
