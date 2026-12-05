using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishArcadeGameplay : IFlatbufferObject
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

	public TArcadeGameplay ArcadeGameplayType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TArcadeGameplay.NONE;
			}
			return (TArcadeGameplay)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishArcadeGameplay GetRootAsIFinishArcadeGameplay(ByteBuffer _bb)
	{
		return GetRootAsIFinishArcadeGameplay(_bb, default);
	}

	public static IFinishArcadeGameplay GetRootAsIFinishArcadeGameplay(ByteBuffer _bb, IFinishArcadeGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishArcadeGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ArcadeGameplay<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IArcadeGameplayDropCatch ArcadeGameplayAsIArcadeGameplayDropCatch()
	{
		return this.ArcadeGameplay<IArcadeGameplayDropCatch>().Value;
	}

	public IArcadeGameplayTetrisBoardGame ArcadeGameplayAsIArcadeGameplayTetrisBoardGame()
	{
		return this.ArcadeGameplay<IArcadeGameplayTetrisBoardGame>().Value;
	}

	public static Offset<IFinishArcadeGameplay> CreateIFinishArcadeGameplay(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TArcadeGameplay ArcadeGameplay_type = TArcadeGameplay.NONE, int ArcadeGameplayOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddArcadeGameplay(builder, ArcadeGameplayOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddArcadeGameplayType(builder, ArcadeGameplay_type);
		AddType(builder, Type);
		return EndIFinishArcadeGameplay(builder);
	}

	public static void StartIFinishArcadeGameplay(FlatBufferBuilder builder)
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

	public static void AddArcadeGameplayType(FlatBufferBuilder builder, TArcadeGameplay arcadeGameplayType)
	{
		builder.AddByte(2, (byte)arcadeGameplayType, (byte)0);
	}

	public static void AddArcadeGameplay(FlatBufferBuilder builder, int arcadeGameplayOffset)
	{
		builder.AddOffset(3, arcadeGameplayOffset, 0);
	}

	public static Offset<IFinishArcadeGameplay> EndIFinishArcadeGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishArcadeGameplay>(builder.EndTable());
	}

	public IFinishArcadeGameplayT UnPack()
	{
		IFinishArcadeGameplayT finishArcadeGameplayT = new IFinishArcadeGameplayT();
		UnPackTo(finishArcadeGameplayT);
		return finishArcadeGameplayT;
	}

	public void UnPackTo(IFinishArcadeGameplayT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.ArcadeGameplay = new TArcadeGameplayUnion();
		_o.ArcadeGameplay.Type = ArcadeGameplayType;
		switch (ArcadeGameplayType)
		{
		case TArcadeGameplay.IArcadeGameplayDropCatch:
			_o.ArcadeGameplay.Value = (this.ArcadeGameplay<IArcadeGameplayDropCatch>().HasValue ? this.ArcadeGameplay<IArcadeGameplayDropCatch>().Value.UnPack() : null);
			break;
		case TArcadeGameplay.IArcadeGameplayTetrisBoardGame:
			_o.ArcadeGameplay.Value = (this.ArcadeGameplay<IArcadeGameplayTetrisBoardGame>().HasValue ? this.ArcadeGameplay<IArcadeGameplayTetrisBoardGame>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFinishArcadeGameplay> Pack(FlatBufferBuilder builder, IFinishArcadeGameplayT _o)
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
		TArcadeGameplay arcadeGameplay_type = ((_o.ArcadeGameplay != null) ? _o.ArcadeGameplay.Type : TArcadeGameplay.NONE);
		int arcadeGameplayOffset = ((_o.ArcadeGameplay != null) ? TArcadeGameplayUnion.Pack(builder, _o.ArcadeGameplay) : 0);
		return CreateIFinishArcadeGameplay(builder, _o.Type, preConditionsOffset, arcadeGameplay_type, arcadeGameplayOffset);
	}
}
