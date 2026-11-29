using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAtomicProcess : IFlatbufferObject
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

	public IAtomicProcessStoveCoreFall? AtomicProcessType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAtomicProcessStoveCoreFall).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAtomicProcess GetRootAsIAtomicProcess(ByteBuffer _bb)
	{
		return GetRootAsIAtomicProcess(_bb, default);
	}

	public static IAtomicProcess GetRootAsIAtomicProcess(ByteBuffer _bb, IAtomicProcess obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAtomicProcess __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAtomicProcess> CreateIAtomicProcess(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<IAtomicProcessStoveCoreFall> AtomicProcessTypeOffset = default(Offset<IAtomicProcessStoveCoreFall>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAtomicProcessType(builder, AtomicProcessTypeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndIAtomicProcess(builder);
	}

	public static void StartIAtomicProcess(FlatBufferBuilder builder)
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

	public static void AddAtomicProcessType(FlatBufferBuilder builder, Offset<IAtomicProcessStoveCoreFall> atomicProcessTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, atomicProcessTypeOffset.Value, 0);
	}

	public static Offset<IAtomicProcess> EndIAtomicProcess(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAtomicProcess>(builder.EndTable());
	}

	public IAtomicProcessT UnPack()
	{
		IAtomicProcessT atomicProcessT = new IAtomicProcessT();
		UnPackTo(atomicProcessT);
		return atomicProcessT;
	}

	public void UnPackTo(IAtomicProcessT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.AtomicProcessType = (AtomicProcessType.HasValue ? AtomicProcessType.Value.UnPack() : null);
	}

	public static Offset<IAtomicProcess> Pack(FlatBufferBuilder builder, IAtomicProcessT _o)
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
		Offset<IAtomicProcessStoveCoreFall> atomicProcessTypeOffset = ((_o.AtomicProcessType == null) ? default(Offset<IAtomicProcessStoveCoreFall>) : IAtomicProcessStoveCoreFall.Pack(builder, _o.AtomicProcessType));
		return CreateIAtomicProcess(builder, _o.Type, preConditionsOffset, atomicProcessTypeOffset);
	}
}
