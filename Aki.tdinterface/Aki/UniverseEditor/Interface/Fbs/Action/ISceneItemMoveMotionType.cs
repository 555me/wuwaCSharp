using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneItemMoveMotionType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveMotion.UniformMotion;
			}
			return (EMoveMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemMoveMotionType GetRootAsISceneItemMoveMotionType(ByteBuffer _bb)
	{
		return GetRootAsISceneItemMoveMotionType(_bb, default);
	}

	public static ISceneItemMoveMotionType GetRootAsISceneItemMoveMotionType(ByteBuffer _bb, ISceneItemMoveMotionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemMoveMotionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemMoveMotionType> CreateISceneItemMoveMotionType(FlatBufferBuilder builder, EMoveMotion Type = EMoveMotion.UniformMotion)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISceneItemMoveMotionType(builder);
	}

	public static void StartISceneItemMoveMotionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISceneItemMoveMotionType> EndISceneItemMoveMotionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemMoveMotionType>(builder.EndTable());
	}

	public ISceneItemMoveMotionTypeT UnPack()
	{
		ISceneItemMoveMotionTypeT sceneItemMoveMotionTypeT = new ISceneItemMoveMotionTypeT();
		UnPackTo(sceneItemMoveMotionTypeT);
		return sceneItemMoveMotionTypeT;
	}

	public void UnPackTo(ISceneItemMoveMotionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISceneItemMoveMotionType> Pack(FlatBufferBuilder builder, ISceneItemMoveMotionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneItemMoveMotionType(builder, _o.Type);
	}
}
