using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEnterScreenWeight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillSearchTargetCfg Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillSearchTargetCfg.AngleWeight;
			}
			return (EExploreSkillSearchTargetCfg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Weight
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

	public static IEnterScreenWeight GetRootAsIEnterScreenWeight(ByteBuffer _bb)
	{
		return GetRootAsIEnterScreenWeight(_bb, default);
	}

	public static IEnterScreenWeight GetRootAsIEnterScreenWeight(ByteBuffer _bb, IEnterScreenWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterScreenWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterScreenWeight> CreateIEnterScreenWeight(FlatBufferBuilder builder, EExploreSkillSearchTargetCfg Type = EExploreSkillSearchTargetCfg.AngleWeight, int Weight = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWeight(builder, Weight);
		AddType(builder, Type);
		return EndIEnterScreenWeight(builder);
	}

	public static void StartIEnterScreenWeight(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillSearchTargetCfg type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(1, weight, 0);
	}

	public static Offset<IEnterScreenWeight> EndIEnterScreenWeight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterScreenWeight>(builder.EndTable());
	}

	public IEnterScreenWeightT UnPack()
	{
		IEnterScreenWeightT enterScreenWeightT = new IEnterScreenWeightT();
		UnPackTo(enterScreenWeightT);
		return enterScreenWeightT;
	}

	public void UnPackTo(IEnterScreenWeightT _o)
	{
		_o.Type = Type;
		_o.Weight = Weight;
	}

	public static Offset<IEnterScreenWeight> Pack(FlatBufferBuilder builder, IEnterScreenWeightT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterScreenWeight(builder, _o.Type, _o.Weight);
	}
}
