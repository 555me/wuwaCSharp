using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPhotoTargetComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RequiredPointsLength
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

	public TPhotoTargetCaptureUi TargetCapturePromptUiType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPhotoTargetCaptureUi.NONE;
			}
			return (TPhotoTargetCaptureUi)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RayCastIgnoreEntitiesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPhotoTargetComponent GetRootAsIPhotoTargetComponent(ByteBuffer _bb)
	{
		return GetRootAsIPhotoTargetComponent(_bb, default);
	}

	public static IPhotoTargetComponent GetRootAsIPhotoTargetComponent(ByteBuffer _bb, IPhotoTargetComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotoTargetComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? RequiredPoints(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? TargetCapturePromptUi<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPhotoTargetCaptureUiCustomPoints TargetCapturePromptUiAsIPhotoTargetCaptureUiCustomPoints()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiCustomPoints>().Value;
	}

	public IPhotoTargetCaptureUiEachRequiredPoints TargetCapturePromptUiAsIPhotoTargetCaptureUiEachRequiredPoints()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiEachRequiredPoints>().Value;
	}

	public IPhotoTargetCaptureUiEntityZero TargetCapturePromptUiAsIPhotoTargetCaptureUiEntityZero()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiEntityZero>().Value;
	}

	public IPhotoTargetCaptureUiRequiredPointsCenter TargetCapturePromptUiAsIPhotoTargetCaptureUiRequiredPointsCenter()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiRequiredPointsCenter>().Value;
	}

	public int RayCastIgnoreEntities(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
