using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayActive : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayActiveType ActiveType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayActiveType.Default;
			}
			return (ELevelPlayActiveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? ActiveCondition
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayActive GetRootAsILevelPlayActive(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayActive(_bb, default);
	}

	public static ILevelPlayActive GetRootAsILevelPlayActive(ByteBuffer _bb, ILevelPlayActive obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayActive __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayActive> CreateILevelPlayActive(FlatBufferBuilder builder, ELevelPlayActiveType ActiveType = ELevelPlayActiveType.Default, Offset<IConditionGroup> ActiveConditionOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActiveCondition(builder, ActiveConditionOffset);
		AddActiveType(builder, ActiveType);
		return EndILevelPlayActive(builder);
	}

	public static void StartILevelPlayActive(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddActiveType(FlatBufferBuilder builder, ELevelPlayActiveType activeType)
	{
		builder.AddByte(0, (byte)activeType, (byte)0);
	}

	public static void AddActiveCondition(FlatBufferBuilder builder, Offset<IConditionGroup> activeConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, activeConditionOffset.Value, 0);
	}

	public static Offset<ILevelPlayActive> EndILevelPlayActive(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayActive>(builder.EndTable());
	}

	public ILevelPlayActiveT UnPack()
	{
		ILevelPlayActiveT levelPlayActiveT = new ILevelPlayActiveT();
		UnPackTo(levelPlayActiveT);
		return levelPlayActiveT;
	}

	public void UnPackTo(ILevelPlayActiveT _o)
	{
		_o.ActiveType = ActiveType;
		_o.ActiveCondition = (ActiveCondition.HasValue ? ActiveCondition.Value.UnPack() : null);
	}

	public static Offset<ILevelPlayActive> Pack(FlatBufferBuilder builder, ILevelPlayActiveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> activeConditionOffset = ((_o.ActiveCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.ActiveCondition));
		return CreateILevelPlayActive(builder, _o.ActiveType, activeConditionOffset);
	}
}
