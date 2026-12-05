using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct INewHandInItemsCondition : IFlatbufferObject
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

	public INewHandInItemsProjectionMachine? HandIn
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(INewHandInItemsProjectionMachine).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INewHandInItemsCondition GetRootAsINewHandInItemsCondition(ByteBuffer _bb)
	{
		return GetRootAsINewHandInItemsCondition(_bb, default);
	}

	public static INewHandInItemsCondition GetRootAsINewHandInItemsCondition(ByteBuffer _bb, INewHandInItemsCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INewHandInItemsCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INewHandInItemsCondition> CreateINewHandInItemsCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<INewHandInItemsProjectionMachine> HandInOffset = default(Offset<INewHandInItemsProjectionMachine>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHandIn(builder, HandInOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndINewHandInItemsCondition(builder);
	}

	public static void StartINewHandInItemsCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static void AddHandIn(FlatBufferBuilder builder, Offset<INewHandInItemsProjectionMachine> handInOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, handInOffset.Value, 0);
	}

	public static Offset<INewHandInItemsCondition> EndINewHandInItemsCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INewHandInItemsCondition>(builder.EndTable());
	}

	public INewHandInItemsConditionT UnPack()
	{
		INewHandInItemsConditionT newHandInItemsConditionT = new INewHandInItemsConditionT();
		UnPackTo(newHandInItemsConditionT);
		return newHandInItemsConditionT;
	}

	public void UnPackTo(INewHandInItemsConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.HandIn = (HandIn.HasValue ? HandIn.Value.UnPack() : null);
	}

	public static Offset<INewHandInItemsCondition> Pack(FlatBufferBuilder builder, INewHandInItemsConditionT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<INewHandInItemsProjectionMachine> handInOffset = ((_o.HandIn == null) ? default(Offset<INewHandInItemsProjectionMachine>) : INewHandInItemsProjectionMachine.Pack(builder, _o.HandIn));
		return CreateINewHandInItemsCondition(builder, _o.Type, preConditionsOffset, handInOffset);
	}
}
