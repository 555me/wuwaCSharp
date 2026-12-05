using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPrefabEffectConfig : IFlatbufferObject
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

	public ESceneInteractionEffectState SceneInteractionEffectState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESceneInteractionEffectState.Effect0;
			}
			return (ESceneInteractionEffectState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPrefabEffectConfig GetRootAsIPrefabEffectConfig(ByteBuffer _bb)
	{
		return GetRootAsIPrefabEffectConfig(_bb, default);
	}

	public static IPrefabEffectConfig GetRootAsIPrefabEffectConfig(ByteBuffer _bb, IPrefabEffectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPrefabEffectConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPrefabEffectConfig> CreateIPrefabEffectConfig(FlatBufferBuilder builder, int LevelTag = 0, ESceneInteractionEffectState SceneInteractionEffectState = ESceneInteractionEffectState.Effect0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelTag(builder, LevelTag);
		AddSceneInteractionEffectState(builder, SceneInteractionEffectState);
		return EndIPrefabEffectConfig(builder);
	}

	public static void StartIPrefabEffectConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelTag(FlatBufferBuilder builder, int levelTag)
	{
		builder.AddInt(0, levelTag, 0);
	}

	public static void AddSceneInteractionEffectState(FlatBufferBuilder builder, ESceneInteractionEffectState sceneInteractionEffectState)
	{
		builder.AddByte(1, (byte)sceneInteractionEffectState, (byte)0);
	}

	public static Offset<IPrefabEffectConfig> EndIPrefabEffectConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPrefabEffectConfig>(builder.EndTable());
	}

	public IPrefabEffectConfigT UnPack()
	{
		IPrefabEffectConfigT prefabEffectConfigT = new IPrefabEffectConfigT();
		UnPackTo(prefabEffectConfigT);
		return prefabEffectConfigT;
	}

	public void UnPackTo(IPrefabEffectConfigT _o)
	{
		_o.LevelTag = LevelTag;
		_o.SceneInteractionEffectState = SceneInteractionEffectState;
	}

	public static Offset<IPrefabEffectConfig> Pack(FlatBufferBuilder builder, IPrefabEffectConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPrefabEffectConfig(builder, _o.LevelTag, _o.SceneInteractionEffectState);
	}
}
