using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceBackgroundMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return (EVisualNovelPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTime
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

	public IVisualNovelPortraitTransform? StartTransform
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelPortraitTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVisualNovelPortraitTransform? TargetTransform
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelPortraitTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TEaseCurveType EaseCurveType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TEaseCurveType.NONE;
			}
			return (TEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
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

	public static IVisualNovelPerformanceBackgroundMove GetRootAsIVisualNovelPerformanceBackgroundMove(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceBackgroundMove(_bb, default);
	}

	public static IVisualNovelPerformanceBackgroundMove GetRootAsIVisualNovelPerformanceBackgroundMove(ByteBuffer _bb, IVisualNovelPerformanceBackgroundMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceBackgroundMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EaseCurve<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEaseCurveCustom EaseCurveAsIEaseCurveCustom()
	{
		return this.EaseCurve<IEaseCurveCustom>().Value;
	}

	public IEaseCurvePreset EaseCurveAsIEaseCurvePreset()
	{
		return this.EaseCurve<IEaseCurvePreset>().Value;
	}

	public static Offset<IVisualNovelPerformanceBackgroundMove> CreateIVisualNovelPerformanceBackgroundMove(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, Offset<IVisualNovelPortraitTransform> StartTransformOffset = default(Offset<IVisualNovelPortraitTransform>), Offset<IVisualNovelPortraitTransform> TargetTransformOffset = default(Offset<IVisualNovelPortraitTransform>), TEaseCurveType EaseCurve_type = TEaseCurveType.NONE, int EaseCurveOffset = 0, float Duration = 0f, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDuration(builder, Duration);
		AddEaseCurve(builder, EaseCurveOffset);
		AddTargetTransform(builder, TargetTransformOffset);
		AddStartTransform(builder, StartTransformOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddEaseCurveType(builder, EaseCurve_type);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceBackgroundMove(builder);
	}

	public static void StartIVisualNovelPerformanceBackgroundMove(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddStartTransform(FlatBufferBuilder builder, Offset<IVisualNovelPortraitTransform> startTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, startTransformOffset.Value, 0);
	}

	public static void AddTargetTransform(FlatBufferBuilder builder, Offset<IVisualNovelPortraitTransform> targetTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, targetTransformOffset.Value, 0);
	}

	public static void AddEaseCurveType(FlatBufferBuilder builder, TEaseCurveType easeCurveType)
	{
		builder.AddByte(4, (byte)easeCurveType, (byte)0);
	}

	public static void AddEaseCurve(FlatBufferBuilder builder, int easeCurveOffset)
	{
		builder.AddOffset(5, easeCurveOffset, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(6, duration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceBackgroundMove> EndIVisualNovelPerformanceBackgroundMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceBackgroundMove>(builder.EndTable());
	}

	public IVisualNovelPerformanceBackgroundMoveT UnPack()
	{
		IVisualNovelPerformanceBackgroundMoveT visualNovelPerformanceBackgroundMoveT = new IVisualNovelPerformanceBackgroundMoveT();
		UnPackTo(visualNovelPerformanceBackgroundMoveT);
		return visualNovelPerformanceBackgroundMoveT;
	}

	public void UnPackTo(IVisualNovelPerformanceBackgroundMoveT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.StartTransform = (StartTransform.HasValue ? StartTransform.Value.UnPack() : null);
		_o.TargetTransform = (TargetTransform.HasValue ? TargetTransform.Value.UnPack() : null);
		_o.EaseCurve = new TEaseCurveTypeUnion();
		_o.EaseCurve.Type = EaseCurveType;
		switch (EaseCurveType)
		{
		case TEaseCurveType.IEaseCurveCustom:
			_o.EaseCurve.Value = (this.EaseCurve<IEaseCurveCustom>().HasValue ? this.EaseCurve<IEaseCurveCustom>().Value.UnPack() : null);
			break;
		case TEaseCurveType.IEaseCurvePreset:
			_o.EaseCurve.Value = (this.EaseCurve<IEaseCurvePreset>().HasValue ? this.EaseCurve<IEaseCurvePreset>().Value.UnPack() : null);
			break;
		}
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceBackgroundMove> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceBackgroundMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelPortraitTransform> startTransformOffset = ((_o.StartTransform == null) ? default(Offset<IVisualNovelPortraitTransform>) : IVisualNovelPortraitTransform.Pack(builder, _o.StartTransform));
		Offset<IVisualNovelPortraitTransform> targetTransformOffset = ((_o.TargetTransform == null) ? default(Offset<IVisualNovelPortraitTransform>) : IVisualNovelPortraitTransform.Pack(builder, _o.TargetTransform));
		TEaseCurveType easeCurve_type = ((_o.EaseCurve != null) ? _o.EaseCurve.Type : TEaseCurveType.NONE);
		int easeCurveOffset = ((_o.EaseCurve != null) ? TEaseCurveTypeUnion.Pack(builder, _o.EaseCurve) : 0);
		return CreateIVisualNovelPerformanceBackgroundMove(builder, _o.Type, _o.StartTime, startTransformOffset, targetTransformOffset, easeCurve_type, easeCurveOffset, _o.Duration, _o.NullMask);
	}
}
