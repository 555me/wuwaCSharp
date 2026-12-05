using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeadeyeEnergyConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MaxEnergy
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

	public int BulletConsumption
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

	public int TimeConsumption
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

	public static IDeadeyeEnergyConfig GetRootAsIDeadeyeEnergyConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeadeyeEnergyConfig(_bb, default);
	}

	public static IDeadeyeEnergyConfig GetRootAsIDeadeyeEnergyConfig(ByteBuffer _bb, IDeadeyeEnergyConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeadeyeEnergyConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDeadeyeEnergyConfig> CreateIDeadeyeEnergyConfig(FlatBufferBuilder builder, int MaxEnergy = 0, int BulletConsumption = 0, int TimeConsumption = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimeConsumption(builder, TimeConsumption);
		AddBulletConsumption(builder, BulletConsumption);
		AddMaxEnergy(builder, MaxEnergy);
		return EndIDeadeyeEnergyConfig(builder);
	}

	public static void StartIDeadeyeEnergyConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMaxEnergy(FlatBufferBuilder builder, int maxEnergy)
	{
		builder.AddInt(0, maxEnergy, 0);
	}

	public static void AddBulletConsumption(FlatBufferBuilder builder, int bulletConsumption)
	{
		builder.AddInt(1, bulletConsumption, 0);
	}

	public static void AddTimeConsumption(FlatBufferBuilder builder, int timeConsumption)
	{
		builder.AddInt(2, timeConsumption, 0);
	}

	public static Offset<IDeadeyeEnergyConfig> EndIDeadeyeEnergyConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeadeyeEnergyConfig>(builder.EndTable());
	}

	public IDeadeyeEnergyConfigT UnPack()
	{
		IDeadeyeEnergyConfigT deadeyeEnergyConfigT = new IDeadeyeEnergyConfigT();
		UnPackTo(deadeyeEnergyConfigT);
		return deadeyeEnergyConfigT;
	}

	public void UnPackTo(IDeadeyeEnergyConfigT _o)
	{
		_o.MaxEnergy = MaxEnergy;
		_o.BulletConsumption = BulletConsumption;
		_o.TimeConsumption = TimeConsumption;
	}

	public static Offset<IDeadeyeEnergyConfig> Pack(FlatBufferBuilder builder, IDeadeyeEnergyConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDeadeyeEnergyConfig(builder, _o.MaxEnergy, _o.BulletConsumption, _o.TimeConsumption);
	}
}
