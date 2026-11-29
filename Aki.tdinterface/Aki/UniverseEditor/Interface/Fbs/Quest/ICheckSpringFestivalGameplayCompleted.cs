using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckSpringFestivalGameplayCompleted : IFlatbufferObject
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

	public TCheckSpringFestivalGameplayType GameplayTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TCheckSpringFestivalGameplayType.NONE;
			}
			return (TCheckSpringFestivalGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSpringFestivalGameplayCompleted GetRootAsICheckSpringFestivalGameplayCompleted(ByteBuffer _bb)
	{
		return GetRootAsICheckSpringFestivalGameplayCompleted(_bb, default);
	}

	public static ICheckSpringFestivalGameplayCompleted GetRootAsICheckSpringFestivalGameplayCompleted(ByteBuffer _bb, ICheckSpringFestivalGameplayCompleted obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSpringFestivalGameplayCompleted __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GameplayType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckSpringFestivalGuessJokerCompleted GameplayTypeAsICheckSpringFestivalGuessJokerCompleted()
	{
		return this.GameplayType<ICheckSpringFestivalGuessJokerCompleted>().Value;
	}

	public ICheckSpringFestivalMixDrinksCompleted GameplayTypeAsICheckSpringFestivalMixDrinksCompleted()
	{
		return this.GameplayType<ICheckSpringFestivalMixDrinksCompleted>().Value;
	}

	public static Offset<ICheckSpringFestivalGameplayCompleted> CreateICheckSpringFestivalGameplayCompleted(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TCheckSpringFestivalGameplayType GameplayType_type = TCheckSpringFestivalGameplayType.NONE, int GameplayTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGameplayType(builder, GameplayTypeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddGameplayTypeType(builder, GameplayType_type);
		AddType(builder, Type);
		return EndICheckSpringFestivalGameplayCompleted(builder);
	}

	public static void StartICheckSpringFestivalGameplayCompleted(FlatBufferBuilder builder)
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

	public static void AddGameplayTypeType(FlatBufferBuilder builder, TCheckSpringFestivalGameplayType gameplayTypeType)
	{
		builder.AddByte(2, (byte)gameplayTypeType, (byte)0);
	}

	public static void AddGameplayType(FlatBufferBuilder builder, int gameplayTypeOffset)
	{
		builder.AddOffset(3, gameplayTypeOffset, 0);
	}

	public static Offset<ICheckSpringFestivalGameplayCompleted> EndICheckSpringFestivalGameplayCompleted(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSpringFestivalGameplayCompleted>(builder.EndTable());
	}

	public ICheckSpringFestivalGameplayCompletedT UnPack()
	{
		ICheckSpringFestivalGameplayCompletedT checkSpringFestivalGameplayCompletedT = new ICheckSpringFestivalGameplayCompletedT();
		UnPackTo(checkSpringFestivalGameplayCompletedT);
		return checkSpringFestivalGameplayCompletedT;
	}

	public void UnPackTo(ICheckSpringFestivalGameplayCompletedT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.GameplayType = new TCheckSpringFestivalGameplayTypeUnion();
		_o.GameplayType.Type = GameplayTypeType;
		switch (GameplayTypeType)
		{
		case TCheckSpringFestivalGameplayType.ICheckSpringFestivalGuessJokerCompleted:
			_o.GameplayType.Value = (this.GameplayType<ICheckSpringFestivalGuessJokerCompleted>().HasValue ? this.GameplayType<ICheckSpringFestivalGuessJokerCompleted>().Value.UnPack() : null);
			break;
		case TCheckSpringFestivalGameplayType.ICheckSpringFestivalMixDrinksCompleted:
			_o.GameplayType.Value = (this.GameplayType<ICheckSpringFestivalMixDrinksCompleted>().HasValue ? this.GameplayType<ICheckSpringFestivalMixDrinksCompleted>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckSpringFestivalGameplayCompleted> Pack(FlatBufferBuilder builder, ICheckSpringFestivalGameplayCompletedT _o)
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
		TCheckSpringFestivalGameplayType gameplayType_type = ((_o.GameplayType != null) ? _o.GameplayType.Type : TCheckSpringFestivalGameplayType.NONE);
		int gameplayTypeOffset = ((_o.GameplayType != null) ? TCheckSpringFestivalGameplayTypeUnion.Pack(builder, _o.GameplayType) : 0);
		return CreateICheckSpringFestivalGameplayCompleted(builder, _o.Type, preConditionsOffset, gameplayType_type, gameplayTypeOffset);
	}
}
