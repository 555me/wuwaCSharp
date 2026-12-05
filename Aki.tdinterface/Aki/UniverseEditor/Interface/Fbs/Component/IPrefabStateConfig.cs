using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPrefabStateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelTag
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ESceneInteractionState SceneInteractionState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESceneInteractionState.State1;
			}
			return (ESceneInteractionState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPrefabStateConfig GetRootAsIPrefabStateConfig(ByteBuffer _bb)
	{
		return GetRootAsIPrefabStateConfig(_bb, default);
	}

	public static IPrefabStateConfig GetRootAsIPrefabStateConfig(ByteBuffer _bb, IPrefabStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPrefabStateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPrefabStateConfig> CreateIPrefabStateConfig(FlatBufferBuilder builder, int LevelTag = 0, ESceneInteractionState SceneInteractionState = ESceneInteractionState.State1)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelTag(builder, LevelTag);
		AddSceneInteractionState(builder, SceneInteractionState);
		return EndIPrefabStateConfig(builder);
	}

	public static void StartIPrefabStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelTag(FlatBufferBuilder builder, int levelTag)
	{
		builder.AddInt(0, levelTag, 0);
	}

	public static void AddSceneInteractionState(FlatBufferBuilder builder, ESceneInteractionState sceneInteractionState)
	{
		builder.AddByte(1, (byte)sceneInteractionState, (byte)0);
	}

	public static Offset<IPrefabStateConfig> EndIPrefabStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPrefabStateConfig>(builder.EndTable());
	}

	public IPrefabStateConfigT UnPack()
	{
		IPrefabStateConfigT prefabStateConfigT = new IPrefabStateConfigT();
		UnPackTo(prefabStateConfigT);
		return prefabStateConfigT;
	}

	public void UnPackTo(IPrefabStateConfigT _o)
	{
		_o.LevelTag = LevelTag;
		_o.SceneInteractionState = SceneInteractionState;
	}

	public static Offset<IPrefabStateConfig> Pack(FlatBufferBuilder builder, IPrefabStateConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPrefabStateConfig(builder, _o.LevelTag, _o.SceneInteractionState);
	}
}
