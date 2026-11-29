using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerSpecificScanEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSpecificScanEffect ScanEffectType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSpecificScanEffect.NONE;
			}
			return (TSpecificScanEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITriggerSpecificScanEffect GetRootAsITriggerSpecificScanEffect(ByteBuffer _bb)
	{
		return GetRootAsITriggerSpecificScanEffect(_bb, default);
	}

	public static ITriggerSpecificScanEffect GetRootAsITriggerSpecificScanEffect(ByteBuffer _bb, ITriggerSpecificScanEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerSpecificScanEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScanEffect<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChargeSlashScanEffect ScanEffectAsIChargeSlashScanEffect()
	{
		return this.ScanEffect<IChargeSlashScanEffect>().Value;
	}

	public IFlyingFeatherScanEffect ScanEffectAsIFlyingFeatherScanEffect()
	{
		return this.ScanEffect<IFlyingFeatherScanEffect>().Value;
	}

	public static Offset<ITriggerSpecificScanEffect> CreateITriggerSpecificScanEffect(FlatBufferBuilder builder, TSpecificScanEffect ScanEffect_type = TSpecificScanEffect.NONE, int ScanEffectOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScanEffect(builder, ScanEffectOffset);
		AddScanEffectType(builder, ScanEffect_type);
		return EndITriggerSpecificScanEffect(builder);
	}

	public static void StartITriggerSpecificScanEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddScanEffectType(FlatBufferBuilder builder, TSpecificScanEffect scanEffectType)
	{
		builder.AddByte(0, (byte)scanEffectType, (byte)0);
	}

	public static void AddScanEffect(FlatBufferBuilder builder, int scanEffectOffset)
	{
		builder.AddOffset(1, scanEffectOffset, 0);
	}

	public static Offset<ITriggerSpecificScanEffect> EndITriggerSpecificScanEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerSpecificScanEffect>(builder.EndTable());
	}

	public ITriggerSpecificScanEffectT UnPack()
	{
		ITriggerSpecificScanEffectT triggerSpecificScanEffectT = new ITriggerSpecificScanEffectT();
		UnPackTo(triggerSpecificScanEffectT);
		return triggerSpecificScanEffectT;
	}

	public void UnPackTo(ITriggerSpecificScanEffectT _o)
	{
		_o.ScanEffect = new TSpecificScanEffectUnion();
		_o.ScanEffect.Type = ScanEffectType;
		switch (ScanEffectType)
		{
		case TSpecificScanEffect.IChargeSlashScanEffect:
			_o.ScanEffect.Value = (this.ScanEffect<IChargeSlashScanEffect>().HasValue ? this.ScanEffect<IChargeSlashScanEffect>().Value.UnPack() : null);
			break;
		case TSpecificScanEffect.IFlyingFeatherScanEffect:
			_o.ScanEffect.Value = (this.ScanEffect<IFlyingFeatherScanEffect>().HasValue ? this.ScanEffect<IFlyingFeatherScanEffect>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ITriggerSpecificScanEffect> Pack(FlatBufferBuilder builder, ITriggerSpecificScanEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSpecificScanEffect scanEffect_type = ((_o.ScanEffect != null) ? _o.ScanEffect.Type : TSpecificScanEffect.NONE);
		int scanEffectOffset = ((_o.ScanEffect != null) ? TSpecificScanEffectUnion.Pack(builder, _o.ScanEffect) : 0);
		return CreateITriggerSpecificScanEffect(builder, scanEffect_type, scanEffectOffset);
	}
}
