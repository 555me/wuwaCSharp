using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILowMemorySceneSwitch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialProcess.LowMemorySceneSwitch;
			}
			return (ESpecialProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OperationsTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OperationsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static ILowMemorySceneSwitch GetRootAsILowMemorySceneSwitch(ByteBuffer _bb)
	{
		return GetRootAsILowMemorySceneSwitch(_bb, default);
	}

	public static ILowMemorySceneSwitch GetRootAsILowMemorySceneSwitch(ByteBuffer _bb, ILowMemorySceneSwitch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILowMemorySceneSwitch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TOperation OperationsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TOperation.NONE;
		}
		return (TOperation)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Operations<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
