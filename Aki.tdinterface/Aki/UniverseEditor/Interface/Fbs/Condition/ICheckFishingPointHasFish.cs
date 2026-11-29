using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckFishingPointHasFish : IFlatbufferObject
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

	public bool HasFish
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

	public static ICheckFishingPointHasFish GetRootAsICheckFishingPointHasFish(ByteBuffer _bb)
	{
		return GetRootAsICheckFishingPointHasFish(_bb, default);
	}

	public static ICheckFishingPointHasFish GetRootAsICheckFishingPointHasFish(ByteBuffer _bb, ICheckFishingPointHasFish obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFishingPointHasFish __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckFishingPointHasFish> CreateICheckFishingPointHasFish(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool HasFish = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHasFish(builder, HasFish);
		AddType(builder, Type);
		return EndICheckFishingPointHasFish(builder);
	}

	public static void StartICheckFishingPointHasFish(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHasFish(FlatBufferBuilder builder, bool hasFish)
	{
		builder.AddBool(1, hasFish, false);
	}

	public static Offset<ICheckFishingPointHasFish> EndICheckFishingPointHasFish(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFishingPointHasFish>(builder.EndTable());
	}

	public ICheckFishingPointHasFishT UnPack()
	{
		ICheckFishingPointHasFishT checkFishingPointHasFishT = new ICheckFishingPointHasFishT();
		UnPackTo(checkFishingPointHasFishT);
		return checkFishingPointHasFishT;
	}

	public void UnPackTo(ICheckFishingPointHasFishT _o)
	{
		_o.Type = Type;
		_o.HasFish = HasFish;
	}

	public static Offset<ICheckFishingPointHasFish> Pack(FlatBufferBuilder builder, ICheckFishingPointHasFishT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckFishingPointHasFish(builder, _o.Type, _o.HasFish);
	}
}
