using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPhotographCameraParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECommonMatchType CheckType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECommonMatchType.MatchAll;
			}
			return (ECommonMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CameraParamTypeLength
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

	public int CameraParamLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static ICheckPhotographCameraParam GetRootAsICheckPhotographCameraParam(ByteBuffer _bb)
	{
		return GetRootAsICheckPhotographCameraParam(_bb, default);
	}

	public static ICheckPhotographCameraParam GetRootAsICheckPhotographCameraParam(ByteBuffer _bb, ICheckPhotographCameraParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPhotographCameraParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPhotographCameraCheckType CameraParamType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TPhotographCameraCheckType.NONE;
		}
		return (TPhotographCameraCheckType)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? CameraParam<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
