using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDungeonEventType_UnionUnion
{
	public IDungeonEventType_Union Type { get; set; }

	public object Value { get; set; }

	public IDungeonEventType_UnionUnion()
	{
		Type = IDungeonEventType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDungeonEventTypeT AsIDungeonEventType()
	{
		return As<IDungeonEventTypeT>();
	}

	public static IDungeonEventType_UnionUnion FromIDungeonEventType(IDungeonEventTypeT _idungeoneventtype)
	{
		return new IDungeonEventType_UnionUnion
		{
			Type = IDungeonEventType_Union.IDungeonEventType,
			Value = _idungeoneventtype
		};
	}

	public IRecordTimeStampTypeT AsIRecordTimeStampType()
	{
		return As<IRecordTimeStampTypeT>();
	}

	public static IDungeonEventType_UnionUnion FromIRecordTimeStampType(IRecordTimeStampTypeT _irecordtimestamptype)
	{
		return new IDungeonEventType_UnionUnion
		{
			Type = IDungeonEventType_Union.IRecordTimeStampType,
			Value = _irecordtimestamptype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDungeonEventType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDungeonEventType_Union.IDungeonEventType => IDungeonEventType.Pack(builder, _o.AsIDungeonEventType()).Value, 
			IDungeonEventType_Union.IRecordTimeStampType => IRecordTimeStampType.Pack(builder, _o.AsIRecordTimeStampType()).Value, 
			_ => 0, 
		};
	}
}
