using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IImmediateStartCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterStartCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterStartCondition.Immediate;
			}
			return (ESpawnMonsterStartCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IImmediateStartCondition GetRootAsIImmediateStartCondition(ByteBuffer _bb)
	{
		return GetRootAsIImmediateStartCondition(_bb, default);
	}

	public static IImmediateStartCondition GetRootAsIImmediateStartCondition(ByteBuffer _bb, IImmediateStartCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IImmediateStartCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IImmediateStartCondition> CreateIImmediateStartCondition(FlatBufferBuilder builder, ESpawnMonsterStartCondition Type = ESpawnMonsterStartCondition.Immediate)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIImmediateStartCondition(builder);
	}

	public static void StartIImmediateStartCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterStartCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IImmediateStartCondition> EndIImmediateStartCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IImmediateStartCondition>(builder.EndTable());
	}

	public IImmediateStartConditionT UnPack()
	{
		IImmediateStartConditionT immediateStartConditionT = new IImmediateStartConditionT();
		UnPackTo(immediateStartConditionT);
		return immediateStartConditionT;
	}

	public void UnPackTo(IImmediateStartConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IImmediateStartCondition> Pack(FlatBufferBuilder builder, IImmediateStartConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIImmediateStartCondition(builder, _o.Type);
	}
}
