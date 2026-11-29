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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IInformationViewConfig> CreateIInformationViewConfig(FlatBufferBuilder builder, TInformationView InformationView_type = TInformationView.NONE, int InformationViewOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInformationView(builder, InformationViewOffset);
		AddInformationViewType(builder, InformationView_type);
		return EndIInformationViewConfig(builder);
	}

	public static void StartIInformationViewConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInformationViewType(FlatBufferBuilder builder, TInformationView informationViewType)
	{
		builder.AddByte(0, (byte)informationViewType, (byte)0);
	}

	public static void AddInformationView(FlatBufferBuilder builder, int informationViewOffset)
	{
		builder.AddOffset(1, informationViewOffset, 0);
	}

	public static Offset<IInformationViewConfig> EndIInformationViewConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInformationViewConfig>(builder.EndTable());
	}

	public IInformationViewConfigT UnPack()
	{
		IInformationViewConfigT informationViewConfigT = new IInformationViewConfigT();
		UnPackTo(informationViewConfigT);
		return informationViewConfigT;
	}

	public void UnPackTo(IInformationViewConfigT _o)
	{
		_o.InformationView = new TInformationViewUnion();
		_o.InformationView.Type = InformationViewType;
		switch (InformationViewType)
		{
		case TInformationView.IBossRushBuffInfoView:
			_o.InformationView.Value = (this.InformationView<IBossRushBuffInfoView>().HasValue ? this.InformationView<IBossRushBuffInfoView>().Value.UnPack() : null);
			break;
		case TInformationView.IDangoAbyssInformationView:
			_o.InformationView.Value = (this.InformationView<IDangoAbyssInformationView>().HasValue ? this.InformationView<IDangoAbyssInformationView>().Value.UnPack() : null);
			break;
		case TInformationView.ILevelPlayInformationView:
			_o.InformationView.Value = (this.InformationView<ILevelPlayInformationView>().HasValue ? this.InformationView<ILevelPlayInformationView>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IInformationViewConfig> Pack(FlatBufferBuilder builder, IInformationViewConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TInformationView informationView_type = ((_o.InformationView != null) ? _o.InformationView.Type : TInformationView.NONE);
		int informationViewOffset = ((_o.InformationView != null) ? TInformationViewUnion.Pack(builder, _o.InformationView) : 0);
		return CreateIInformationViewConfig(builder, informationView_type, informationViewOffset);
	}
}
