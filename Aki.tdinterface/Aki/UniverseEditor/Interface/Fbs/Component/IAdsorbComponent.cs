using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAdsorbComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float StartVelocity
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

	public float Acceleration
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IEntityState? ActiveStateCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AdsorbLimitedTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IAdsorbComponent GetRootAsIAdsorbComponent(ByteBuffer _bb)
	{
		return GetRootAsIAdsorbComponent(_bb, default);
	}

	public static IAdsorbComponent GetRootAsIAdsorbComponent(ByteBuffer _bb, IAdsorbComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdsorbComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdsorbComponent> CreateIAdsorbComponent(FlatBufferBuilder builder, bool Disabled = false, float Range = 0f, float StartVelocity = 0f, float Acceleration = 0f, Offset<IEntityState> ActiveStateConditionOffset = default(Offset<IEntityState>), int AdsorbLimitedTime = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddAdsorbLimitedTime(builder, AdsorbLimitedTime);
		AddActiveStateCondition(builder, ActiveStateConditionOffset);
		AddAcceleration(builder, Acceleration);
		AddStartVelocity(builder, StartVelocity);
		AddRange(builder, Range);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIAdsorbComponent(builder);
	}

	public static void StartIAdsorbComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(1, range, 0.0);
	}

	public static void AddStartVelocity(FlatBufferBuilder builder, float startVelocity)
	{
		builder.AddFloat(2, startVelocity, 0.0);
	}

	public static void AddAcceleration(FlatBufferBuilder builder, float acceleration)
	{
		builder.AddFloat(3, acceleration, 0.0);
	}

	public static void AddActiveStateCondition(FlatBufferBuilder builder, Offset<IEntityState> activeStateConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, activeStateConditionOffset.Value, 0);
	}

	public static void AddAdsorbLimitedTime(FlatBufferBuilder builder, int adsorbLimitedTime)
	{
		builder.AddInt(5, adsorbLimitedTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IAdsorbComponent> EndIAdsorbComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdsorbComponent>(builder.EndTable());
	}

	public IAdsorbComponentT UnPack()
	{
		IAdsorbComponentT adsorbComponentT = new IAdsorbComponentT();
		UnPackTo(adsorbComponentT);
		return adsorbComponentT;
	}

	public void UnPackTo(IAdsorbComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Range = Range;
		_o.StartVelocity = StartVelocity;
		_o.Acceleration = Acceleration;
		_o.ActiveStateCondition = (ActiveStateCondition.HasValue ? ActiveStateCondition.Value.UnPack() : null);
		_o.AdsorbLimitedTime = AdsorbLimitedTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IAdsorbComponent> Pack(FlatBufferBuilder builder, IAdsorbComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityState> activeStateConditionOffset = ((_o.ActiveStateCondition == null) ? default(Offset<IEntityState>) : IEntityState.Pack(builder, _o.ActiveStateCondition));
		return CreateIAdsorbComponent(builder, _o.Disabled, _o.Range, _o.StartVelocity, _o.Acceleration, activeStateConditionOffset, _o.AdsorbLimitedTime, _o.NullMask);
	}
}
