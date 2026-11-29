using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceExit : IFlatbufferObject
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

	public bool AllExit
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

	public float FadeOutTime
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

	public static IVisualNovelPerformanceExit GetRootAsIVisualNovelPerformanceExit(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceExit(_bb, default);
	}

	public static IVisualNovelPerformanceExit GetRootAsIVisualNovelPerformanceExit(ByteBuffer _bb, IVisualNovelPerformanceExit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceExit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPerformanceExit> CreateIVisualNovelPerformanceExit(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, int WhoId = 0, bool AllExit = false, float FadeOutTime = 0f, Offset<IVisualNovelRoleConfig> RoleConfigOffset = default(Offset<IVisualNovelRoleConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRoleConfig(builder, RoleConfigOffset);
		AddFadeOutTime(builder, FadeOutTime);
		AddWhoId(builder, WhoId);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddAllExit(builder, AllExit);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceExit(builder);
	}

	public static void StartIVisualNovelPerformanceExit(FlatBufferBuilder builder)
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

	public static void AddAllExit(FlatBufferBuilder builder, bool allExit)
	{
		builder.AddBool(3, allExit, false);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(4, fadeOutTime, 0.0);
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

	public static Offset<IVisualNovelPerformanceExit> EndIVisualNovelPerformanceExit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceExit>(builder.EndTable());
	}

	public IVisualNovelPerformanceExitT UnPack()
	{
		IVisualNovelPerformanceExitT visualNovelPerformanceExitT = new IVisualNovelPerformanceExitT();
		UnPackTo(visualNovelPerformanceExitT);
		return visualNovelPerformanceExitT;
	}

	public void UnPackTo(IVisualNovelPerformanceExitT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.WhoId = WhoId;
		_o.AllExit = AllExit;
		_o.FadeOutTime = FadeOutTime;
		_o.RoleConfig = (RoleConfig.HasValue ? RoleConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceExit> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceExitT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelRoleConfig> roleConfigOffset = ((_o.RoleConfig == null) ? default(Offset<IVisualNovelRoleConfig>) : IVisualNovelRoleConfig.Pack(builder, _o.RoleConfig));
		return CreateIVisualNovelPerformanceExit(builder, _o.Type, _o.StartTime, _o.WhoId, _o.AllExit, _o.FadeOutTime, roleConfigOffset, _o.NullMask);
	}
}
