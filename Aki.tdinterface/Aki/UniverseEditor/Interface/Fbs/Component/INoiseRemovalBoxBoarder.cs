using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoiseRemovalBoxBoarder : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENoiseRemovalBoarderShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENoiseRemovalBoarderShape.Box;
			}
			return (ENoiseRemovalBoarderShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? BoxExtendPositive
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? BoxExtendNegative
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static INoiseRemovalBoxBoarder GetRootAsINoiseRemovalBoxBoarder(ByteBuffer _bb)
	{
		return GetRootAsINoiseRemovalBoxBoarder(_bb, default);
	}

	public static INoiseRemovalBoxBoarder GetRootAsINoiseRemovalBoxBoarder(ByteBuffer _bb, INoiseRemovalBoxBoarder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseRemovalBoxBoarder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
