using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEnterDungeonSubTypeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDungeonConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDungeonConditionType.DungeonSubType;
			}
			return (EDungeonConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDungeonSubType DungeonSubType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDungeonSubType.Test;
			}
			return (EDungeonSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterDungeonSubTypeCondition GetRootAsIEnterDungeonSubTypeCondition(ByteBuffer _bb)
	{
		return GetRootAsIEnterDungeonSubTypeCondition(_bb, default);
	}

	public static IEnterDungeonSubTypeCondition GetRootAsIEnterDungeonSubTypeCondition(ByteBuffer _bb, IEnterDungeonSubTypeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterDungeonSubTypeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterDungeonSubTypeCondition> CreateIEnterDungeonSubTypeCondition(FlatBufferBuilder builder, EDungeonConditionType Type = EDungeonConditionType.DungeonSubType, EDungeonSubType DungeonSubType = EDungeonSubType.Test)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDungeonSubType(builder, DungeonSubType);
		AddType(builder, Type);
		return EndIEnterDungeonSubTypeCondition(builder);
	}

	public static void StartIEnterDungeonSubTypeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDungeonConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonSubType(FlatBufferBuilder builder, EDungeonSubType dungeonSubType)
	{
		builder.AddByte(1, (byte)dungeonSubType, (byte)0);
	}

	public static Offset<IEnterDungeonSubTypeCondition> EndIEnterDungeonSubTypeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterDungeonSubTypeCondition>(builder.EndTable());
	}

	public IEnterDungeonSubTypeConditionT UnPack()
	{
		IEnterDungeonSubTypeConditionT enterDungeonSubTypeConditionT = new IEnterDungeonSubTypeConditionT();
		UnPackTo(enterDungeonSubTypeConditionT);
		return enterDungeonSubTypeConditionT;
	}

	public void UnPackTo(IEnterDungeonSubTypeConditionT _o)
	{
		_o.Type = Type;
		_o.DungeonSubType = DungeonSubType;
	}

	public static Offset<IEnterDungeonSubTypeCondition> Pack(FlatBufferBuilder builder, IEnterDungeonSubTypeConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterDungeonSubTypeCondition(builder, _o.Type, _o.DungeonSubType);
	}
}
