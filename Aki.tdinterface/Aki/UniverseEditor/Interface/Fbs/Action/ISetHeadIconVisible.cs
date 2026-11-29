using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetHeadIconVisible : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THeadStyle HeadStyleConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THeadStyle.NONE;
			}
			return (THeadStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Visible
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetHeadIconVisible GetRootAsISetHeadIconVisible(ByteBuffer _bb)
	{
		return GetRootAsISetHeadIconVisible(_bb, default);
	}

	public static ISetHeadIconVisible GetRootAsISetHeadIconVisible(ByteBuffer _bb, ISetHeadIconVisible obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetHeadIconVisible __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HeadStyleConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHeadStyleMonsterDisplay HeadStyleConfigAsIHeadStyleMonsterDisplay()
	{
		return this.HeadStyleConfig<IHeadStyleMonsterDisplay>().Value;
	}

	public IHeadStyleNormal HeadStyleConfigAsIHeadStyleNormal()
	{
		return this.HeadStyleConfig<IHeadStyleNormal>().Value;
	}

	public IHeadStyleVoiceOnly HeadStyleConfigAsIHeadStyleVoiceOnly()
	{
		return this.HeadStyleConfig<IHeadStyleVoiceOnly>().Value;
	}

	public IHeadStyleWarning HeadStyleConfigAsIHeadStyleWarning()
	{
		return this.HeadStyleConfig<IHeadStyleWarning>().Value;
	}

	public IHeadStyleWeakSignal HeadStyleConfigAsIHeadStyleWeakSignal()
	{
		return this.HeadStyleConfig<IHeadStyleWeakSignal>().Value;
	}

	public static Offset<ISetHeadIconVisible> CreateISetHeadIconVisible(FlatBufferBuilder builder, THeadStyle HeadStyleConfig_type = THeadStyle.NONE, int HeadStyleConfigOffset = 0, bool Visible = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHeadStyleConfig(builder, HeadStyleConfigOffset);
		AddVisible(builder, Visible);
		AddHeadStyleConfigType(builder, HeadStyleConfig_type);
		return EndISetHeadIconVisible(builder);
	}

	public static void StartISetHeadIconVisible(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddHeadStyleConfigType(FlatBufferBuilder builder, THeadStyle headStyleConfigType)
	{
		builder.AddByte(0, (byte)headStyleConfigType, (byte)0);
	}

	public static void AddHeadStyleConfig(FlatBufferBuilder builder, int headStyleConfigOffset)
	{
		builder.AddOffset(1, headStyleConfigOffset, 0);
	}

	public static void AddVisible(FlatBufferBuilder builder, bool visible)
	{
		builder.AddBool(2, visible, false);
	}

	public static Offset<ISetHeadIconVisible> EndISetHeadIconVisible(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetHeadIconVisible>(builder.EndTable());
	}

	public ISetHeadIconVisibleT UnPack()
	{
		ISetHeadIconVisibleT setHeadIconVisibleT = new ISetHeadIconVisibleT();
		UnPackTo(setHeadIconVisibleT);
		return setHeadIconVisibleT;
	}

	public void UnPackTo(ISetHeadIconVisibleT _o)
	{
		_o.HeadStyleConfig = new THeadStyleUnion();
		_o.HeadStyleConfig.Type = HeadStyleConfigType;
		switch (HeadStyleConfigType)
		{
		case THeadStyle.IHeadStyleMonsterDisplay:
			_o.HeadStyleConfig.Value = (this.HeadStyleConfig<IHeadStyleMonsterDisplay>().HasValue ? this.HeadStyleConfig<IHeadStyleMonsterDisplay>().Value.UnPack() : null);
			break;
		case THeadStyle.IHeadStyleNormal:
			_o.HeadStyleConfig.Value = (this.HeadStyleConfig<IHeadStyleNormal>().HasValue ? this.HeadStyleConfig<IHeadStyleNormal>().Value.UnPack() : null);
			break;
		case THeadStyle.IHeadStyleVoiceOnly:
			_o.HeadStyleConfig.Value = (this.HeadStyleConfig<IHeadStyleVoiceOnly>().HasValue ? this.HeadStyleConfig<IHeadStyleVoiceOnly>().Value.UnPack() : null);
			break;
		case THeadStyle.IHeadStyleWarning:
			_o.HeadStyleConfig.Value = (this.HeadStyleConfig<IHeadStyleWarning>().HasValue ? this.HeadStyleConfig<IHeadStyleWarning>().Value.UnPack() : null);
			break;
		case THeadStyle.IHeadStyleWeakSignal:
			_o.HeadStyleConfig.Value = (this.HeadStyleConfig<IHeadStyleWeakSignal>().HasValue ? this.HeadStyleConfig<IHeadStyleWeakSignal>().Value.UnPack() : null);
			break;
		}
		_o.Visible = Visible;
	}

	public static Offset<ISetHeadIconVisible> Pack(FlatBufferBuilder builder, ISetHeadIconVisibleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		THeadStyle headStyleConfig_type = ((_o.HeadStyleConfig != null) ? _o.HeadStyleConfig.Type : THeadStyle.NONE);
		int headStyleConfigOffset = ((_o.HeadStyleConfig != null) ? THeadStyleUnion.Pack(builder, _o.HeadStyleConfig) : 0);
		return CreateISetHeadIconVisible(builder, headStyleConfig_type, headStyleConfigOffset, _o.Visible);
	}
}
