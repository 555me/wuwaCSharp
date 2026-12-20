using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPlayerPosWithPresentation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IResetPresentationFailure? Presentation
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IResetPresentationFailure).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TResetPosType ResetPosConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TResetPosType.NONE;
			}
			return (TResetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NeedWaitResetPos
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IResetPlayerPosWithPresentation GetRootAsIResetPlayerPosWithPresentation(ByteBuffer _bb)
	{
		return GetRootAsIResetPlayerPosWithPresentation(_bb, default);
	}

	public static IResetPlayerPosWithPresentation GetRootAsIResetPlayerPosWithPresentation(ByteBuffer _bb, IResetPlayerPosWithPresentation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPlayerPosWithPresentation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ResetPosConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IResetPosByPosEntity ResetPosConfigAsIResetPosByPosEntity()
	{
		return this.ResetPosConfig<IResetPosByPosEntity>().Value;
	}

	public IResetPosByResetPoint ResetPosConfigAsIResetPosByResetPoint()
	{
		return this.ResetPosConfig<IResetPosByResetPoint>().Value;
	}
}
