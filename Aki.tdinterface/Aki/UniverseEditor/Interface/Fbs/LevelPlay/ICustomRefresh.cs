using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ICustomRefresh : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRefreshType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRefreshType.None;
			}
			return (ELevelPlayRefreshType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CompletedRefreshTime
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

	public int ChildDestroyRefreshTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AwardedRefreshTime
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static ICustomRefresh GetRootAsICustomRefresh(ByteBuffer _bb)
	{
		return GetRootAsICustomRefresh(_bb, default);
	}

	public static ICustomRefresh GetRootAsICustomRefresh(ByteBuffer _bb, ICustomRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomRefresh> CreateICustomRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None, Offset<IConditionGroup> PreConditionOffset = default(Offset<IConditionGroup>), int CompletedRefreshTime = 0, int ChildDestroyRefreshTime = 0, int AwardedRefreshTime = 0, byte NullMask = 0)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddAwardedRefreshTime(builder, AwardedRefreshTime);
		AddChildDestroyRefreshTime(builder, ChildDestroyRefreshTime);
		AddCompletedRefreshTime(builder, CompletedRefreshTime);
		AddPreCondition(builder, PreConditionOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICustomRefresh(builder);
	}

	public static void StartICustomRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreCondition(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionOffset.Value, 0);
	}

	public static void AddCompletedRefreshTime(FlatBufferBuilder builder, int completedRefreshTime)
	{
		builder.AddInt(2, completedRefreshTime, 0);
	}

	public static void AddChildDestroyRefreshTime(FlatBufferBuilder builder, int childDestroyRefreshTime)
	{
		builder.AddInt(3, childDestroyRefreshTime, 0);
	}

	public static void AddAwardedRefreshTime(FlatBufferBuilder builder, int awardedRefreshTime)
	{
		builder.AddInt(4, awardedRefreshTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICustomRefresh> EndICustomRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomRefresh>(builder.EndTable());
	}

	public ICustomRefreshT UnPack()
	{
		ICustomRefreshT customRefreshT = new ICustomRefreshT();
		UnPackTo(customRefreshT);
		return customRefreshT;
	}

	public void UnPackTo(ICustomRefreshT _o)
	{
		_o.Type = Type;
		_o.PreCondition = (PreCondition.HasValue ? PreCondition.Value.UnPack() : null);
		_o.CompletedRefreshTime = CompletedRefreshTime;
		_o.ChildDestroyRefreshTime = ChildDestroyRefreshTime;
		_o.AwardedRefreshTime = AwardedRefreshTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ICustomRefresh> Pack(FlatBufferBuilder builder, ICustomRefreshT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionOffset = ((_o.PreCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreCondition));
		return CreateICustomRefresh(builder, _o.Type, preConditionOffset, _o.CompletedRefreshTime, _o.ChildDestroyRefreshTime, _o.AwardedRefreshTime, _o.NullMask);
	}
}
