using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographTargetRolesOnScene : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographTargetType.Player;
			}
			return (EPhotographTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographTargetRolesOnScene GetRootAsIPhotographTargetRolesOnScene(ByteBuffer _bb)
	{
		return GetRootAsIPhotographTargetRolesOnScene(_bb, default);
	}

	public static IPhotographTargetRolesOnScene GetRootAsIPhotographTargetRolesOnScene(ByteBuffer _bb, IPhotographTargetRolesOnScene obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographTargetRolesOnScene __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographTargetRolesOnScene> CreateIPhotographTargetRolesOnScene(FlatBufferBuilder builder, EPhotographTargetType Type = EPhotographTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotographTargetRolesOnScene(builder);
	}

	public static void StartIPhotographTargetRolesOnScene(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotographTargetRolesOnScene> EndIPhotographTargetRolesOnScene(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographTargetRolesOnScene>(builder.EndTable());
	}

	public IPhotographTargetRolesOnSceneT UnPack()
	{
		IPhotographTargetRolesOnSceneT photographTargetRolesOnSceneT = new IPhotographTargetRolesOnSceneT();
		UnPackTo(photographTargetRolesOnSceneT);
		return photographTargetRolesOnSceneT;
	}

	public void UnPackTo(IPhotographTargetRolesOnSceneT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotographTargetRolesOnScene> Pack(FlatBufferBuilder builder, IPhotographTargetRolesOnSceneT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographTargetRolesOnScene(builder, _o.Type);
	}
}
