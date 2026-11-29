using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveSceneItemType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveSceneItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return (EMoveSceneItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveSceneItemType GetRootAsIMoveSceneItemType(ByteBuffer _bb)
	{
		return GetRootAsIMoveSceneItemType(_bb, default);
	}

	public static IMoveSceneItemType GetRootAsIMoveSceneItemType(ByteBuffer _bb, IMoveSceneItemType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveSceneItemType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMoveSceneItemType> CreateIMoveSceneItemType(FlatBufferBuilder builder, EMoveSceneItemType Type = EMoveSceneItemType.MoveToPoint)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMoveSceneItemType(builder);
	}

	public static void StartIMoveSceneItemType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveSceneItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMoveSceneItemType> EndIMoveSceneItemType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveSceneItemType>(builder.EndTable());
	}

	public IMoveSceneItemTypeT UnPack()
	{
		IMoveSceneItemTypeT moveSceneItemTypeT = new IMoveSceneItemTypeT();
		UnPackTo(moveSceneItemTypeT);
		return moveSceneItemTypeT;
	}

	public void UnPackTo(IMoveSceneItemTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMoveSceneItemType> Pack(FlatBufferBuilder builder, IMoveSceneItemTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMoveSceneItemType(builder, _o.Type);
	}
}
