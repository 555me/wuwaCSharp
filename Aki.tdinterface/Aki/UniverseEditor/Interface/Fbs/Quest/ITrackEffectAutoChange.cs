using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackEffectAutoChange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackEffectType.AutoChange;
			}
			return (ETrackEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EnterRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LeaveRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static ITrackEffectAutoChange GetRootAsITrackEffectAutoChange(ByteBuffer _bb)
	{
		return GetRootAsITrackEffectAutoChange(_bb, default);
	}

	public static ITrackEffectAutoChange GetRootAsITrackEffectAutoChange(ByteBuffer _bb, ITrackEffectAutoChange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackEffectAutoChange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
