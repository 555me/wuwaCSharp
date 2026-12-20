using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IInformationViewConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TInformationView InformationViewType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TInformationView.NONE;
			}
			return (TInformationView)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IInformationViewConfig GetRootAsIInformationViewConfig(ByteBuffer _bb)
	{
		return GetRootAsIInformationViewConfig(_bb, default);
	}

	public static IInformationViewConfig GetRootAsIInformationViewConfig(ByteBuffer _bb, IInformationViewConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInformationViewConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InformationView<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBossRushBuffInfoView InformationViewAsIBossRushBuffInfoView()
	{
		return this.InformationView<IBossRushBuffInfoView>().Value;
	}

	public IDangoAbyssInformationView InformationViewAsIDangoAbyssInformationView()
	{
		return this.InformationView<IDangoAbyssInformationView>().Value;
	}

	public ILevelPlayInformationView InformationViewAsILevelPlayInformationView()
	{
		return this.InformationView<ILevelPlayInformationView>().Value;
	}
}
