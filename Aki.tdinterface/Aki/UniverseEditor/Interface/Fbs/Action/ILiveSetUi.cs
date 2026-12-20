using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveUiConfig UiConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveUiConfig.NONE;
			}
			return (TLiveUiConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILiveSetUi GetRootAsILiveSetUi(ByteBuffer _bb)
	{
		return GetRootAsILiveSetUi(_bb, default);
	}

	public static ILiveSetUi GetRootAsILiveSetUi(ByteBuffer _bb, ILiveSetUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UiConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILiveUiFinishConfig UiConfigAsILiveUiFinishConfig()
	{
		return this.UiConfig<ILiveUiFinishConfig>().Value;
	}

	public ILiveUiHideConfig UiConfigAsILiveUiHideConfig()
	{
		return this.UiConfig<ILiveUiHideConfig>().Value;
	}

	public ILiveUiPauseConfig UiConfigAsILiveUiPauseConfig()
	{
		return this.UiConfig<ILiveUiPauseConfig>().Value;
	}

	public ILiveUiResumeConfig UiConfigAsILiveUiResumeConfig()
	{
		return this.UiConfig<ILiveUiResumeConfig>().Value;
	}

	public ILiveUiShowConfig UiConfigAsILiveUiShowConfig()
	{
		return this.UiConfig<ILiveUiShowConfig>().Value;
	}

	public ILiveUiStartConfig UiConfigAsILiveUiStartConfig()
	{
		return this.UiConfig<ILiveUiStartConfig>().Value;
	}
}
