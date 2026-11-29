using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceEnter : IFlatbufferObject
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

	public float FadeInTime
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

	public IVisualNovelRoleConfig? RoleConfig
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IVisualNovelPerformanceEnter GetRootAsIVisualNovelPerformanceEnter(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceEnter(_bb, default);
	}

	public static IVisualNovelPerformanceEnter GetRootAsIVisualNovelPerformanceEnter(ByteBuffer _bb, IVisualNovelPerformanceEnter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceEnter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformanceEnter> CreateIVisualNovelPerformanceEnter(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, int WhoId = 0, Offset<IVisualNovelPortraitTransform> TransformOffset = default(Offset<IVisualNovelPortraitTransform>), float FadeInTime = 0f, Offset<IVisualNovelRoleConfig> RoleConfigOffset = default(Offset<IVisualNovelRoleConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRoleConfig(builder, RoleConfigOffset);
		AddFadeInTime(builder, FadeInTime);
		AddTransform(builder, TransformOffset);
		AddWhoId(builder, WhoId);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceEnter(builder);
	}

	public static void StartIVisualNovelPerformanceEnter(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(4, fadeInTime, 0.0);
	}

	public static void AddRoleConfig(FlatBufferBuilder builder, Offset<IVisualNovelRoleConfig> roleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, roleConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceEnter> EndIVisualNovelPerformanceEnter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceEnter>(builder.EndTable());
	}

	public IVisualNovelPerformanceEnterT UnPack()
	{
		IVisualNovelPerformanceEnterT visualNovelPerformanceEnterT = new IVisualNovelPerformanceEnterT();
		UnPackTo(visualNovelPerformanceEnterT);
		return visualNovelPerformanceEnterT;
	}

	public void UnPackTo(IVisualNovelPerformanceEnterT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.WhoId = WhoId;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
		_o.FadeInTime = FadeInTime;
		_o.RoleConfig = (RoleConfig.HasValue ? RoleConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceEnter> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceEnterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelPortraitTransform> transformOffset = ((_o.Transform == null) ? default(Offset<IVisualNovelPortraitTransform>) : IVisualNovelPortraitTransform.Pack(builder, _o.Transform));
		Offset<IVisualNovelRoleConfig> roleConfigOffset = ((_o.RoleConfig == null) ? default(Offset<IVisualNovelRoleConfig>) : IVisualNovelRoleConfig.Pack(builder, _o.RoleConfig));
		return CreateIVisualNovelPerformanceEnter(builder, _o.Type, _o.StartTime, _o.WhoId, transformOffset, _o.FadeInTime, roleConfigOffset, _o.NullMask);
	}
}
