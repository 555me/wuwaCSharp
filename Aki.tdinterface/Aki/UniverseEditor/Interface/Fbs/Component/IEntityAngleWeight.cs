using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityAngleWeight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Angle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IEntityAngleWeight GetRootAsIEntityAngleWeight(ByteBuffer _bb)
	{
		return GetRootAsIEntityAngleWeight(_bb, default);
	}

	public static IEntityAngleWeight GetRootAsIEntityAngleWeight(ByteBuffer _bb, IEntityAngleWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityAngleWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityAngleWeight> CreateIEntityAngleWeight(FlatBufferBuilder builder, int Angle = 0, int Weight = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWeight(builder, Weight);
		AddAngle(builder, Angle);
		return EndIEntityAngleWeight(builder);
	}

	public static void StartIEntityAngleWeight(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddAngle(FlatBufferBuilder builder, int angle)
	{
		builder.AddInt(0, angle, 0);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(1, weight, 0);
	}

	public static Offset<IEntityAngleWeight> EndIEntityAngleWeight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityAngleWeight>(builder.EndTable());
	}

	public IEntityAngleWeightT UnPack()
	{
		IEntityAngleWeightT entityAngleWeightT = new IEntityAngleWeightT();
		UnPackTo(entityAngleWeightT);
		return entityAngleWeightT;
	}

	public void UnPackTo(IEntityAngleWeightT _o)
	{
		_o.Angle = Angle;
		_o.Weight = Weight;
	}

	public static Offset<IEntityAngleWeight> Pack(FlatBufferBuilder builder, IEntityAngleWeightT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityAngleWeight(builder, _o.Angle, _o.Weight);
	}
}
