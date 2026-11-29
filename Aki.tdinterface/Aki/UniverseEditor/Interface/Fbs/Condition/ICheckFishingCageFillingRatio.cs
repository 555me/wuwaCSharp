using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckFishingCageFillingRatio : IFlatbufferObject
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Ratio
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckFishingCageFillingRatio GetRootAsICheckFishingCageFillingRatio(ByteBuffer _bb)
	{
		return GetRootAsICheckFishingCageFillingRatio(_bb, default);
	}

	public static ICheckFishingCageFillingRatio GetRootAsICheckFishingCageFillingRatio(ByteBuffer _bb, ICheckFishingCageFillingRatio obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFishingCageFillingRatio __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckFishingCageFillingRatio> CreateICheckFishingCageFillingRatio(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, int Ratio = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRatio(builder, Ratio);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckFishingCageFillingRatio(builder);
	}

	public static void StartICheckFishingCageFillingRatio(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddRatio(FlatBufferBuilder builder, int ratio)
	{
		builder.AddInt(2, ratio, 0);
	}

	public static Offset<ICheckFishingCageFillingRatio> EndICheckFishingCageFillingRatio(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFishingCageFillingRatio>(builder.EndTable());
	}

	public ICheckFishingCageFillingRatioT UnPack()
	{
		ICheckFishingCageFillingRatioT checkFishingCageFillingRatioT = new ICheckFishingCageFillingRatioT();
		UnPackTo(checkFishingCageFillingRatioT);
		return checkFishingCageFillingRatioT;
	}

	public void UnPackTo(ICheckFishingCageFillingRatioT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Ratio = Ratio;
	}

	public static Offset<ICheckFishingCageFillingRatio> Pack(FlatBufferBuilder builder, ICheckFishingCageFillingRatioT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckFishingCageFillingRatio(builder, _o.Type, _o.Compare, _o.Ratio);
	}
}
