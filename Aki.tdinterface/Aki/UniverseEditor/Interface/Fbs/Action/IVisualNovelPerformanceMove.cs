using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceMove : IFlatbufferObject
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

	public int WhoId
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

	public IVisualNovelPortraitTransform? Transform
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

	public IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelRoleConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IVisualNovelPerformanceMove GetRootAsIVisualNovelPerformanceMove(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceMove(_bb, default);
	}

	public static IVisualNovelPerformanceMove GetRootAsIVisualNovelPerformanceMove(ByteBuffer _bb, IVisualNovelPerformanceMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceMove __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IVisualNovelPerformanceMove> CreateIVisualNovelPerformanceMove(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, int WhoId = 0, Offset<IVisualNovelPortraitTransform> TransformOffset = default(Offset<IVisualNovelPortraitTransform>), TEaseCurveType EaseCurve_type = TEaseCurveType.NONE, int EaseCurveOffset = 0, float Duration = 0f, Offset<IVisualNovelRoleConfig> RoleConfigOffset = default(Offset<IVisualNovelRoleConfig>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddRoleConfig(builder, RoleConfigOffset);
		AddDuration(builder, Duration);
		AddEaseCurve(builder, EaseCurveOffset);
		AddTransform(builder, TransformOffset);
		AddWhoId(builder, WhoId);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddEaseCurveType(builder, EaseCurve_type);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceMove(builder);
	}

	public static void StartIVisualNovelPerformanceMove(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddWhoId(FlatBufferBuilder builder, int whoId)
	{
		builder.AddInt(2, whoId, 0);
	}

	public static void AddTransform(FlatBufferBuilder builder, Offset<IVisualNovelPortraitTransform> transformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, transformOffset.Value, 0);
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

	public static void AddRoleConfig(FlatBufferBuilder builder, Offset<IVisualNovelRoleConfig> roleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, roleConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceMove> EndIVisualNovelPerformanceMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceMove>(builder.EndTable());
	}

	public IVisualNovelPerformanceMoveT UnPack()
	{
		IVisualNovelPerformanceMoveT visualNovelPerformanceMoveT = new IVisualNovelPerformanceMoveT();
		UnPackTo(visualNovelPerformanceMoveT);
		return visualNovelPerformanceMoveT;
	}

	public void UnPackTo(IVisualNovelPerformanceMoveT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.WhoId = WhoId;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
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
		_o.RoleConfig = (RoleConfig.HasValue ? RoleConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceMove> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelPortraitTransform> transformOffset = ((_o.Transform == null) ? default(Offset<IVisualNovelPortraitTransform>) : IVisualNovelPortraitTransform.Pack(builder, _o.Transform));
		TEaseCurveType easeCurve_type = ((_o.EaseCurve != null) ? _o.EaseCurve.Type : TEaseCurveType.NONE);
		int easeCurveOffset = ((_o.EaseCurve != null) ? TEaseCurveTypeUnion.Pack(builder, _o.EaseCurve) : 0);
		Offset<IVisualNovelRoleConfig> roleConfigOffset = ((_o.RoleConfig == null) ? default(Offset<IVisualNovelRoleConfig>) : IVisualNovelRoleConfig.Pack(builder, _o.RoleConfig));
		return CreateIVisualNovelPerformanceMove(builder, _o.Type, _o.StartTime, _o.WhoId, transformOffset, easeCurve_type, easeCurveOffset, _o.Duration, roleConfigOffset, _o.NullMask);
	}
}
