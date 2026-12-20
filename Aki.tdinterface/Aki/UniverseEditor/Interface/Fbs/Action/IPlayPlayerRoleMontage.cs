using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayPlayerRoleMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPlayerRoleMontageControl ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPlayerRoleMontageControl.NONE;
			}
			return (TPlayerRoleMontageControl)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPlayPlayerRoleMontage GetRootAsIPlayPlayerRoleMontage(ByteBuffer _bb)
	{
		return GetRootAsIPlayPlayerRoleMontage(_bb, default);
	}

	public static IPlayPlayerRoleMontage GetRootAsIPlayPlayerRoleMontage(ByteBuffer _bb, IPlayPlayerRoleMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayPlayerRoleMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerRoleMontagePlay ConfigAsIPlayerRoleMontagePlay()
	{
		return this.Config<IPlayerRoleMontagePlay>().Value;
	}

	public IPlayerRoleMontageStop ConfigAsIPlayerRoleMontageStop()
	{
		return this.Config<IPlayerRoleMontageStop>().Value;
	}
}
