using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableAlertAreaDungeonCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDisableAlertAreaCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDisableAlertAreaCondition.DungeonCondition;
			}
			return (EDisableAlertAreaCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RelatedDungeonId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDisableAlertAreaDungeonCondition GetRootAsIDisableAlertAreaDungeonCondition(ByteBuffer _bb)
	{
		return GetRootAsIDisableAlertAreaDungeonCondition(_bb, default);
	}

	public static IDisableAlertAreaDungeonCondition GetRootAsIDisableAlertAreaDungeonCondition(ByteBuffer _bb, IDisableAlertAreaDungeonCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableAlertAreaDungeonCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableAlertAreaDungeonCondition> CreateIDisableAlertAreaDungeonCondition(FlatBufferBuilder builder, EDisableAlertAreaCondition Type = EDisableAlertAreaCondition.DungeonCondition, int RelatedDungeonId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRelatedDungeonId(builder, RelatedDungeonId);
		AddType(builder, Type);
		return EndIDisableAlertAreaDungeonCondition(builder);
	}

	public static void StartIDisableAlertAreaDungeonCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDisableAlertAreaCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRelatedDungeonId(FlatBufferBuilder builder, int relatedDungeonId)
	{
		builder.AddInt(1, relatedDungeonId, 0);
	}

	public static Offset<IDisableAlertAreaDungeonCondition> EndIDisableAlertAreaDungeonCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableAlertAreaDungeonCondition>(builder.EndTable());
	}

	public IDisableAlertAreaDungeonConditionT UnPack()
	{
		IDisableAlertAreaDungeonConditionT disableAlertAreaDungeonConditionT = new IDisableAlertAreaDungeonConditionT();
		UnPackTo(disableAlertAreaDungeonConditionT);
		return disableAlertAreaDungeonConditionT;
	}

	public void UnPackTo(IDisableAlertAreaDungeonConditionT _o)
	{
		_o.Type = Type;
		_o.RelatedDungeonId = RelatedDungeonId;
	}

	public static Offset<IDisableAlertAreaDungeonCondition> Pack(FlatBufferBuilder builder, IDisableAlertAreaDungeonConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableAlertAreaDungeonCondition(builder, _o.Type, _o.RelatedDungeonId);
	}
}
