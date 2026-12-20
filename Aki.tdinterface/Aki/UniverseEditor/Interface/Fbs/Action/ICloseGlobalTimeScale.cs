using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICloseGlobalTimeScale : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetTimeScaleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetTimeScaleType.Open;
			}
			return (ESetTimeScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETimeScaleCloseSource TimeScaleCloseSource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETimeScaleCloseSource.All;
			}
			return (ETimeScaleCloseSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICloseGlobalTimeScale GetRootAsICloseGlobalTimeScale(ByteBuffer _bb)
	{
		return GetRootAsICloseGlobalTimeScale(_bb, default);
	}

	public static ICloseGlobalTimeScale GetRootAsICloseGlobalTimeScale(ByteBuffer _bb, ICloseGlobalTimeScale obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICloseGlobalTimeScale __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
