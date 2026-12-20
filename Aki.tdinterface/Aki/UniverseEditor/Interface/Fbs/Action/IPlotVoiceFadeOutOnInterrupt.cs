using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotVoiceFadeOutOnInterrupt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeDuration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EAudioFadeCurveType FadeCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAudioFadeCurveType.Log3;
			}
			return (EAudioFadeCurveType)__p.bb.Get(num + __p.bb_pos);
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

	public static IPlotVoiceFadeOutOnInterrupt GetRootAsIPlotVoiceFadeOutOnInterrupt(ByteBuffer _bb)
	{
		return GetRootAsIPlotVoiceFadeOutOnInterrupt(_bb, default);
	}

	public static IPlotVoiceFadeOutOnInterrupt GetRootAsIPlotVoiceFadeOutOnInterrupt(ByteBuffer _bb, IPlotVoiceFadeOutOnInterrupt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotVoiceFadeOutOnInterrupt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
