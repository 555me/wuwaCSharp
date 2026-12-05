using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishSplineState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnergyFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnergyFishState.Spline;
			}
			return (EEnergyFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineId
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

	public float NiagaraOrbitSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool NiagaraOrbitDirection
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float NiagaraOrbitTrackWidth
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float NiagaraOrbitTrackHeight
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float NiagaraOrbitCaptureStrength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnergyFishSplineState GetRootAsIEnergyFishSplineState(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishSplineState(_bb, default);
	}

	public static IEnergyFishSplineState GetRootAsIEnergyFishSplineState(ByteBuffer _bb, IEnergyFishSplineState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishSplineState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnergyFishSplineState> CreateIEnergyFishSplineState(FlatBufferBuilder builder, EEnergyFishState Type = EEnergyFishState.Spline, int SplineId = 0, float NiagaraOrbitSpeed = 0f, bool NiagaraOrbitDirection = false, float NiagaraOrbitTrackWidth = 0f, float NiagaraOrbitTrackHeight = 0f, float NiagaraOrbitCaptureStrength = 0f, byte NullMask = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddNiagaraOrbitCaptureStrength(builder, NiagaraOrbitCaptureStrength);
		AddNiagaraOrbitTrackHeight(builder, NiagaraOrbitTrackHeight);
		AddNiagaraOrbitTrackWidth(builder, NiagaraOrbitTrackWidth);
		AddNiagaraOrbitSpeed(builder, NiagaraOrbitSpeed);
		AddSplineId(builder, SplineId);
		AddNullMask(builder, NullMask);
		AddNiagaraOrbitDirection(builder, NiagaraOrbitDirection);
		AddType(builder, Type);
		return EndIEnergyFishSplineState(builder);
	}

	public static void StartIEnergyFishSplineState(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EEnergyFishState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineId(FlatBufferBuilder builder, int splineId)
	{
		builder.AddInt(1, splineId, 0);
	}

	public static void AddNiagaraOrbitSpeed(FlatBufferBuilder builder, float niagaraOrbitSpeed)
	{
		builder.AddFloat(2, niagaraOrbitSpeed, 0.0);
	}

	public static void AddNiagaraOrbitDirection(FlatBufferBuilder builder, bool niagaraOrbitDirection)
	{
		builder.AddBool(3, niagaraOrbitDirection, false);
	}

	public static void AddNiagaraOrbitTrackWidth(FlatBufferBuilder builder, float niagaraOrbitTrackWidth)
	{
		builder.AddFloat(4, niagaraOrbitTrackWidth, 0.0);
	}

	public static void AddNiagaraOrbitTrackHeight(FlatBufferBuilder builder, float niagaraOrbitTrackHeight)
	{
		builder.AddFloat(5, niagaraOrbitTrackHeight, 0.0);
	}

	public static void AddNiagaraOrbitCaptureStrength(FlatBufferBuilder builder, float niagaraOrbitCaptureStrength)
	{
		builder.AddFloat(6, niagaraOrbitCaptureStrength, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IEnergyFishSplineState> EndIEnergyFishSplineState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnergyFishSplineState>(builder.EndTable());
	}

	public IEnergyFishSplineStateT UnPack()
	{
		IEnergyFishSplineStateT energyFishSplineStateT = new IEnergyFishSplineStateT();
		UnPackTo(energyFishSplineStateT);
		return energyFishSplineStateT;
	}

	public void UnPackTo(IEnergyFishSplineStateT _o)
	{
		_o.Type = Type;
		_o.SplineId = SplineId;
		_o.NiagaraOrbitSpeed = NiagaraOrbitSpeed;
		_o.NiagaraOrbitDirection = NiagaraOrbitDirection;
		_o.NiagaraOrbitTrackWidth = NiagaraOrbitTrackWidth;
		_o.NiagaraOrbitTrackHeight = NiagaraOrbitTrackHeight;
		_o.NiagaraOrbitCaptureStrength = NiagaraOrbitCaptureStrength;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnergyFishSplineState> Pack(FlatBufferBuilder builder, IEnergyFishSplineStateT _o)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnergyFishSplineState(builder, _o.Type, _o.SplineId, _o.NiagaraOrbitSpeed, _o.NiagaraOrbitDirection, _o.NiagaraOrbitTrackWidth, _o.NiagaraOrbitTrackHeight, _o.NiagaraOrbitCaptureStrength, _o.NullMask);
	}
}
