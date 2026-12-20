using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableAllPlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerOperationType.EnableAll;
			}
			return (EPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDisplayModeInPlayerOp DisplayMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDisplayModeInPlayerOp.ShowUi;
			}
			return (EDisplayModeInPlayerOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsUiFadeEffect
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDisableAllPlayerOperation GetRootAsIDisableAllPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableAllPlayerOperation(_bb, default);
	}

	public static IDisableAllPlayerOperation GetRootAsIDisableAllPlayerOperation(ByteBuffer _bb, IDisableAllPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableAllPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
