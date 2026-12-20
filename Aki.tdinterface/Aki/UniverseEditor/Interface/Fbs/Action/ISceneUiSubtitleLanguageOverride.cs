using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleLanguageOverride : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Language
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitlePosition PositionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSceneUiSubtitlePosition.NONE;
			}
			return (TSceneUiSubtitlePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Scale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISceneUiSubtitleLanguageOverride GetRootAsISceneUiSubtitleLanguageOverride(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleLanguageOverride(_bb, default);
	}

	public static ISceneUiSubtitleLanguageOverride GetRootAsISceneUiSubtitleLanguageOverride(ByteBuffer _bb, ISceneUiSubtitleLanguageOverride obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleLanguageOverride __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Position<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitlePosition PositionAsISceneUiSubtitlePosition()
	{
		return this.Position<ISceneUiSubtitlePosition>().Value;
	}

	public ISceneUiSubtitlePositionEntity PositionAsISceneUiSubtitlePositionEntity()
	{
		return this.Position<ISceneUiSubtitlePositionEntity>().Value;
	}
}
