using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRogueSelectRoomType_UnionUnion
{
	public IRogueSelectRoomType_Union Type { get; set; }

	public object Value { get; set; }

	public IRogueSelectRoomType_UnionUnion()
	{
		Type = IRogueSelectRoomType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRogueSelectRoomTypeT AsIRogueSelectRoomType()
	{
		return As<IRogueSelectRoomTypeT>();
	}

	public static IRogueSelectRoomType_UnionUnion FromIRogueSelectRoomType(IRogueSelectRoomTypeT _irogueselectroomtype)
	{
		return new IRogueSelectRoomType_UnionUnion
		{
			Type = IRogueSelectRoomType_Union.IRogueSelectRoomType,
			Value = _irogueselectroomtype
		};
	}

	public IRogueRoleSelectRoomT AsIRogueRoleSelectRoom()
	{
		return As<IRogueRoleSelectRoomT>();
	}

	public static IRogueSelectRoomType_UnionUnion FromIRogueRoleSelectRoom(IRogueRoleSelectRoomT _irogueroleselectroom)
	{
		return new IRogueSelectRoomType_UnionUnion
		{
			Type = IRogueSelectRoomType_Union.IRogueRoleSelectRoom,
			Value = _irogueroleselectroom
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRogueSelectRoomType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRogueSelectRoomType_Union.IRogueSelectRoomType => IRogueSelectRoomType.Pack(builder, _o.AsIRogueSelectRoomType()).Value, 
			IRogueSelectRoomType_Union.IRogueRoleSelectRoom => IRogueRoleSelectRoom.Pack(builder, _o.AsIRogueRoleSelectRoom()).Value, 
			_ => 0, 
		};
	}
}
