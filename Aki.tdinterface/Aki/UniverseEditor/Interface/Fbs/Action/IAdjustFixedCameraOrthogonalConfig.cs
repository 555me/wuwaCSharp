using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustFixedCameraOrthogonalConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? BasePoint
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IAdjustFixedCameraOrthogonalConfig GetRootAsIAdjustFixedCameraOrthogonalConfig(ByteBuffer _bb)
	{
		return GetRootAsIAdjustFixedCameraOrthogonalConfig(_bb, default);
	}

	public static IAdjustFixedCameraOrthogonalConfig GetRootAsIAdjustFixedCameraOrthogonalConfig(ByteBuffer _bb, IAdjustFixedCameraOrthogonalConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustFixedCameraOrthogonalConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdjustFixedCameraOrthogonalConfig> CreateIAdjustFixedCameraOrthogonalConfig(FlatBufferBuilder builder, Offset<IVectorInfo> BasePointOffset = default(Offset<IVectorInfo>), float FadeInTime = 0f, float FadeOutTime = 0f, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddBasePoint(builder, BasePointOffset);
		AddNullMask(builder, NullMask);
		return EndIAdjustFixedCameraOrthogonalConfig(builder);
	}

	public static void StartIAdjustFixedCameraOrthogonalConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddBasePoint(FlatBufferBuilder builder, Offset<IVectorInfo> basePointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, basePointOffset.Value, 0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(1, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(2, fadeOutTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IAdjustFixedCameraOrthogonalConfig> EndIAdjustFixedCameraOrthogonalConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustFixedCameraOrthogonalConfig>(builder.EndTable());
	}

	public IAdjustFixedCameraOrthogonalConfigT UnPack()
	{
		IAdjustFixedCameraOrthogonalConfigT adjustFixedCameraOrthogonalConfigT = new IAdjustFixedCameraOrthogonalConfigT();
		UnPackTo(adjustFixedCameraOrthogonalConfigT);
		return adjustFixedCameraOrthogonalConfigT;
	}

	public void UnPackTo(IAdjustFixedCameraOrthogonalConfigT _o)
	{
		_o.BasePoint = (BasePoint.HasValue ? BasePoint.Value.UnPack() : null);
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IAdjustFixedCameraOrthogonalConfig> Pack(FlatBufferBuilder builder, IAdjustFixedCameraOrthogonalConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> basePointOffset = ((_o.BasePoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.BasePoint));
		return CreateIAdjustFixedCameraOrthogonalConfig(builder, basePointOffset, _o.FadeInTime, _o.FadeOutTime, _o.NullMask);
	}
}
