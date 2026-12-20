using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotAudioConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPlotVoiceFadeOutOnInterrupt? VoiceFadeOutOnInterrupt
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPlotVoiceFadeOutOnInterrupt).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IPlotAudioConfig GetRootAsIPlotAudioConfig(ByteBuffer _bb)
	{
		return GetRootAsIPlotAudioConfig(_bb, default);
	}

	public static IPlotAudioConfig GetRootAsIPlotAudioConfig(ByteBuffer _bb, IPlotAudioConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotAudioConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
