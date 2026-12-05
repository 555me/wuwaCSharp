using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAxisLockScreenConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float TriggerAngle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FadeInTime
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

	public float FadeOutTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAxisLockScreenConfig GetRootAsIAxisLockScreenConfig(ByteBuffer _bb)
	{
		return GetRootAsIAxisLockScreenConfig(_bb, default);
	}

	public static IAxisLockScreenConfig GetRootAsIAxisLockScreenConfig(ByteBuffer _bb, IAxisLockScreenConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAxisLockScreenConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAxisLockScreenConfig> CreateIAxisLockScreenConfig(FlatBufferBuilder builder, float TriggerAngle = 0f, float FadeInTime = 0f, float FadeOutTime = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddTriggerAngle(builder, TriggerAngle);
		return EndIAxisLockScreenConfig(builder);
	}

	public static void StartIAxisLockScreenConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTriggerAngle(FlatBufferBuilder builder, float triggerAngle)
	{
		builder.AddFloat(0, triggerAngle, 0.0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(1, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(2, fadeOutTime, 0.0);
	}

	public static Offset<IAxisLockScreenConfig> EndIAxisLockScreenConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAxisLockScreenConfig>(builder.EndTable());
	}

	public IAxisLockScreenConfigT UnPack()
	{
		IAxisLockScreenConfigT axisLockScreenConfigT = new IAxisLockScreenConfigT();
		UnPackTo(axisLockScreenConfigT);
		return axisLockScreenConfigT;
	}

	public void UnPackTo(IAxisLockScreenConfigT _o)
	{
		_o.TriggerAngle = TriggerAngle;
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
	}

	public static Offset<IAxisLockScreenConfig> Pack(FlatBufferBuilder builder, IAxisLockScreenConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAxisLockScreenConfig(builder, _o.TriggerAngle, _o.FadeInTime, _o.FadeOutTime);
	}
}
