using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpawnSceneUiSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitleOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitleOperationType.Spawn;
			}
			return (ESceneUiSubtitleOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mark
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitleStyle StyleType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSceneUiSubtitleStyle.NONE;
			}
			return (TSceneUiSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitleText TextType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TSceneUiSubtitleText.NONE;
			}
			return (TSceneUiSubtitleText)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool RemoveAfterPlay
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISpawnSceneUiSubtitle GetRootAsISpawnSceneUiSubtitle(ByteBuffer _bb)
	{
		return GetRootAsISpawnSceneUiSubtitle(_bb, default);
	}

	public static ISpawnSceneUiSubtitle GetRootAsISpawnSceneUiSubtitle(ByteBuffer _bb, ISpawnSceneUiSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnSceneUiSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitleAppear StyleAsISceneUiSubtitleAppear()
	{
		return this.Style<ISceneUiSubtitleAppear>().Value;
	}

	public ISceneUiSubtitleScatter StyleAsISceneUiSubtitleScatter()
	{
		return this.Style<ISceneUiSubtitleScatter>().Value;
	}

	public TTable? Text<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitleTextFlow TextAsISceneUiSubtitleTextFlow()
	{
		return this.Text<ISceneUiSubtitleTextFlow>().Value;
	}

	public ISceneUiSubtitleTextKey TextAsISceneUiSubtitleTextKey()
	{
		return this.Text<ISceneUiSubtitleTextKey>().Value;
	}
}
