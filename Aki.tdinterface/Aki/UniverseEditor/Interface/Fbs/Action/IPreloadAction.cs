using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPreloadAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPreloadObjectTypeConfig PreloadObjectTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPreloadObjectTypeConfig.NONE;
			}
			return (TPreloadObjectTypeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPreloadAction GetRootAsIPreloadAction(ByteBuffer _bb)
	{
		return GetRootAsIPreloadAction(_bb, default);
	}

	public static IPreloadAction GetRootAsIPreloadAction(ByteBuffer _bb, IPreloadAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreloadAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PreloadObjectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPreloadFightDataTable PreloadObjectTypeAsIPreloadFightDataTable()
	{
		return this.PreloadObjectType<IPreloadFightDataTable>().Value;
	}

	public IPreloadFlows PreloadObjectTypeAsIPreloadFlows()
	{
		return this.PreloadObjectType<IPreloadFlows>().Value;
	}

	public IPreloadLinkResource PreloadObjectTypeAsIPreloadLinkResource()
	{
		return this.PreloadObjectType<IPreloadLinkResource>().Value;
	}

	public IPreloadMp4s PreloadObjectTypeAsIPreloadMp4s()
	{
		return this.PreloadObjectType<IPreloadMp4s>().Value;
	}

	public IPreloadPhantomCharacterForSkill PreloadObjectTypeAsIPreloadPhantomCharacterForSkill()
	{
		return this.PreloadObjectType<IPreloadPhantomCharacterForSkill>().Value;
	}

	public IPreloadTrialCharacterForSkill PreloadObjectTypeAsIPreloadTrialCharacterForSkill()
	{
		return this.PreloadObjectType<IPreloadTrialCharacterForSkill>().Value;
	}
}
