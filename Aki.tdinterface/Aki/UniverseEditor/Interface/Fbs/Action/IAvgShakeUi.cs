using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAvgShakeUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAvgShakeUiIntensity Intensity
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAvgShakeUiIntensity.Weak;
			}
			return (EAvgShakeUiIntensity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RepeatCount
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

	public static IAvgShakeUi GetRootAsIAvgShakeUi(ByteBuffer _bb)
	{
		return GetRootAsIAvgShakeUi(_bb, default);
	}

	public static IAvgShakeUi GetRootAsIAvgShakeUi(ByteBuffer _bb, IAvgShakeUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgShakeUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAvgShakeUi> CreateIAvgShakeUi(FlatBufferBuilder builder, EAvgShakeUiIntensity Intensity = EAvgShakeUiIntensity.Weak, int RepeatCount = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRepeatCount(builder, RepeatCount);
		AddIntensity(builder, Intensity);
		return EndIAvgShakeUi(builder);
	}

	public static void StartIAvgShakeUi(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIntensity(FlatBufferBuilder builder, EAvgShakeUiIntensity intensity)
	{
		builder.AddByte(0, (byte)intensity, (byte)0);
	}

	public static void AddRepeatCount(FlatBufferBuilder builder, int repeatCount)
	{
		builder.AddInt(1, repeatCount, 0);
	}

	public static Offset<IAvgShakeUi> EndIAvgShakeUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgShakeUi>(builder.EndTable());
	}

	public IAvgShakeUiT UnPack()
	{
		IAvgShakeUiT avgShakeUiT = new IAvgShakeUiT();
		UnPackTo(avgShakeUiT);
		return avgShakeUiT;
	}

	public void UnPackTo(IAvgShakeUiT _o)
	{
		_o.Intensity = Intensity;
		_o.RepeatCount = RepeatCount;
	}

	public static Offset<IAvgShakeUi> Pack(FlatBufferBuilder builder, IAvgShakeUiT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAvgShakeUi(builder, _o.Intensity, _o.RepeatCount);
	}
}
