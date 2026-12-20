using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlopeSlidePerformStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlidePerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlidePerformType.SlopeSlide;
			}
			return (ESlidePerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SlopeSlidePerformDaPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static ISlopeSlidePerformStart GetRootAsISlopeSlidePerformStart(ByteBuffer _bb)
	{
		return GetRootAsISlopeSlidePerformStart(_bb, default);
	}

	public static ISlopeSlidePerformStart GetRootAsISlopeSlidePerformStart(ByteBuffer _bb, ISlopeSlidePerformStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlopeSlidePerformStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
