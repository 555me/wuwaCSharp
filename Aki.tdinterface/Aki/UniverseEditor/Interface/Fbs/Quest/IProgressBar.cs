using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IProgressBar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProgressBarStyle ProgressStyle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProgressBarStyle.Default;
			}
			return (EProgressBarStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IProgressCalculate? ProgressCalculate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IProgressCalculate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IProgressBar GetRootAsIProgressBar(ByteBuffer _bb)
	{
		return GetRootAsIProgressBar(_bb, default);
	}

	public static IProgressBar GetRootAsIProgressBar(ByteBuffer _bb, IProgressBar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProgressBar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
