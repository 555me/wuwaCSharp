using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadResourceAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TRemovePreloadResourceConfig RemovePreloadResourceObjectTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TRemovePreloadResourceConfig.NONE;
			}
			return (TRemovePreloadResourceConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRemovePreloadResourceAction GetRootAsIRemovePreloadResourceAction(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadResourceAction(_bb, default);
	}

	public static IRemovePreloadResourceAction GetRootAsIRemovePreloadResourceAction(ByteBuffer _bb, IRemovePreloadResourceAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadResourceAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RemovePreloadResourceObjectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRemovePreloadFightDataTable RemovePreloadResourceObjectTypeAsIRemovePreloadFightDataTable()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadFightDataTable>().Value;
	}

	public IRemovePreloadFlows RemovePreloadResourceObjectTypeAsIRemovePreloadFlows()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadFlows>().Value;
	}

	public IRemovePreloadLinkResource RemovePreloadResourceObjectTypeAsIRemovePreloadLinkResource()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadLinkResource>().Value;
	}

	public IRemovePreloadResourcePhantomCharacter RemovePreloadResourceObjectTypeAsIRemovePreloadResourcePhantomCharacter()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadResourcePhantomCharacter>().Value;
	}

	public IRemovePreloadResourceTrialCharacter RemovePreloadResourceObjectTypeAsIRemovePreloadResourceTrialCharacter()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadResourceTrialCharacter>().Value;
	}
}
