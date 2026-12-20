using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcLeisureInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNpcLeisureInteractOp OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNpcLeisureInteractOp.NONE;
			}
			return (TNpcLeisureInteractOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INpcLeisureInteract GetRootAsINpcLeisureInteract(ByteBuffer _bb)
	{
		return GetRootAsINpcLeisureInteract(_bb, default);
	}

	public static INpcLeisureInteract GetRootAsINpcLeisureInteract(ByteBuffer _bb, INpcLeisureInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcLeisureInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcBezierMove OptionAsINpcBezierMove()
	{
		return this.Option<INpcBezierMove>().Value;
	}

	public INpcExitCurrentInteract OptionAsINpcExitCurrentInteract()
	{
		return this.Option<INpcExitCurrentInteract>().Value;
	}

	public INpcSitDown OptionAsINpcSitDown()
	{
		return this.Option<INpcSitDown>().Value;
	}

	public INpcSwing OptionAsINpcSwing()
	{
		return this.Option<INpcSwing>().Value;
	}

	public INpcSwingGetUp OptionAsINpcSwingGetUp()
	{
		return this.Option<INpcSwingGetUp>().Value;
	}
}
