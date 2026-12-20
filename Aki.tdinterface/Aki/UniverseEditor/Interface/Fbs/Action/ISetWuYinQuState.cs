using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetWuYinQuState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string WuYinQuName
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

	public EWuYinQuState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EWuYinQuState.End;
			}
			return (EWuYinQuState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetWuYinQuState GetRootAsISetWuYinQuState(ByteBuffer _bb)
	{
		return GetRootAsISetWuYinQuState(_bb, default);
	}

	public static ISetWuYinQuState GetRootAsISetWuYinQuState(ByteBuffer _bb, ISetWuYinQuState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetWuYinQuState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
