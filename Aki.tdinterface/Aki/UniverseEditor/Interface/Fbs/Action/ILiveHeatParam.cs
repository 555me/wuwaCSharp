using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveHeatParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveParamType.Heat;
			}
			return (ELiveParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MinHeat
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

	public int MaxHeat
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

	public static ILiveHeatParam GetRootAsILiveHeatParam(ByteBuffer _bb)
	{
		return GetRootAsILiveHeatParam(_bb, default);
	}

	public static ILiveHeatParam GetRootAsILiveHeatParam(ByteBuffer _bb, ILiveHeatParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveHeatParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveHeatParam> CreateILiveHeatParam(FlatBufferBuilder builder, ELiveParamType Type = ELiveParamType.Heat, int MinHeat = 0, int MaxHeat = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMaxHeat(builder, MaxHeat);
		AddMinHeat(builder, MinHeat);
		AddType(builder, Type);
		return EndILiveHeatParam(builder);
	}

	public static void StartILiveHeatParam(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinHeat(FlatBufferBuilder builder, int minHeat)
	{
		builder.AddInt(1, minHeat, 0);
	}

	public static void AddMaxHeat(FlatBufferBuilder builder, int maxHeat)
	{
		builder.AddInt(2, maxHeat, 0);
	}

	public static Offset<ILiveHeatParam> EndILiveHeatParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveHeatParam>(builder.EndTable());
	}

	public ILiveHeatParamT UnPack()
	{
		ILiveHeatParamT liveHeatParamT = new ILiveHeatParamT();
		UnPackTo(liveHeatParamT);
		return liveHeatParamT;
	}

	public void UnPackTo(ILiveHeatParamT _o)
	{
		_o.Type = Type;
		_o.MinHeat = MinHeat;
		_o.MaxHeat = MaxHeat;
	}

	public static Offset<ILiveHeatParam> Pack(FlatBufferBuilder builder, ILiveHeatParamT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveHeatParam(builder, _o.Type, _o.MinHeat, _o.MaxHeat);
	}
}
