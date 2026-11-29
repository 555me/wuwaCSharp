using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEnterDungeonCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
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

	public TEnterDungeon EnterTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TEnterDungeon.NONE;
			}
			return (TEnterDungeon)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterDungeonCondition GetRootAsIEnterDungeonCondition(ByteBuffer _bb)
	{
		return GetRootAsIEnterDungeonCondition(_bb, default);
	}

	public static IEnterDungeonCondition GetRootAsIEnterDungeonCondition(ByteBuffer _bb, IEnterDungeonCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterDungeonCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EnterType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnterDungeonIdCondition EnterTypeAsIEnterDungeonIdCondition()
	{
		return this.EnterType<IEnterDungeonIdCondition>().Value;
	}

	public IEnterDungeonSubTypeCondition EnterTypeAsIEnterDungeonSubTypeCondition()
	{
		return this.EnterType<IEnterDungeonSubTypeCondition>().Value;
	}

	public static Offset<IEnterDungeonCondition> CreateIEnterDungeonCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TEnterDungeon EnterType_type = TEnterDungeon.NONE, int EnterTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEnterType(builder, EnterTypeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddEnterTypeType(builder, EnterType_type);
		AddType(builder, Type);
		return EndIEnterDungeonCondition(builder);
	}

	public static void StartIEnterDungeonCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddEnterTypeType(FlatBufferBuilder builder, TEnterDungeon enterTypeType)
	{
		builder.AddByte(2, (byte)enterTypeType, (byte)0);
	}

	public static void AddEnterType(FlatBufferBuilder builder, int enterTypeOffset)
	{
		builder.AddOffset(3, enterTypeOffset, 0);
	}

	public static Offset<IEnterDungeonCondition> EndIEnterDungeonCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterDungeonCondition>(builder.EndTable());
	}

	public IEnterDungeonConditionT UnPack()
	{
		IEnterDungeonConditionT enterDungeonConditionT = new IEnterDungeonConditionT();
		UnPackTo(enterDungeonConditionT);
		return enterDungeonConditionT;
	}

	public void UnPackTo(IEnterDungeonConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.EnterType = new TEnterDungeonUnion();
		_o.EnterType.Type = EnterTypeType;
		switch (EnterTypeType)
		{
		case TEnterDungeon.IEnterDungeonIdCondition:
			_o.EnterType.Value = (this.EnterType<IEnterDungeonIdCondition>().HasValue ? this.EnterType<IEnterDungeonIdCondition>().Value.UnPack() : null);
			break;
		case TEnterDungeon.IEnterDungeonSubTypeCondition:
			_o.EnterType.Value = (this.EnterType<IEnterDungeonSubTypeCondition>().HasValue ? this.EnterType<IEnterDungeonSubTypeCondition>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnterDungeonCondition> Pack(FlatBufferBuilder builder, IEnterDungeonConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TEnterDungeon enterType_type = ((_o.EnterType != null) ? _o.EnterType.Type : TEnterDungeon.NONE);
		int enterTypeOffset = ((_o.EnterType != null) ? TEnterDungeonUnion.Pack(builder, _o.EnterType) : 0);
		return CreateIEnterDungeonCondition(builder, _o.Type, preConditionsOffset, enterType_type, enterTypeOffset);
	}
}
