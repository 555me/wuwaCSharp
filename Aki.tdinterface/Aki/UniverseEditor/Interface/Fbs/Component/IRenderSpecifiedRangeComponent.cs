using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderSpecifiedRangeComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TRenderSpecifiedRangeConfig RenderConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRenderSpecifiedRangeConfig.NONE;
			}
			return (TRenderSpecifiedRangeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRenderSpecifiedRangeComponent GetRootAsIRenderSpecifiedRangeComponent(ByteBuffer _bb)
	{
		return GetRootAsIRenderSpecifiedRangeComponent(_bb, default);
	}

	public static IRenderSpecifiedRangeComponent GetRootAsIRenderSpecifiedRangeComponent(ByteBuffer _bb, IRenderSpecifiedRangeComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderSpecifiedRangeComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RenderConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRenderBeforeYourEyesSceneReveal RenderConfigAsIRenderBeforeYourEyesSceneReveal()
	{
		return this.RenderConfig<IRenderBeforeYourEyesSceneReveal>().Value;
	}

	public IRenderBookPage RenderConfigAsIRenderBookPage()
	{
		return this.RenderConfig<IRenderBookPage>().Value;
	}

	public IRenderFlowerBridge RenderConfigAsIRenderFlowerBridge()
	{
		return this.RenderConfig<IRenderFlowerBridge>().Value;
	}

	public IRenderFogBarrier RenderConfigAsIRenderFogBarrier()
	{
		return this.RenderConfig<IRenderFogBarrier>().Value;
	}

	public IRenderQuantumFollowShooter RenderConfigAsIRenderQuantumFollowShooter()
	{
		return this.RenderConfig<IRenderQuantumFollowShooter>().Value;
	}

	public static Offset<IRenderSpecifiedRangeComponent> CreateIRenderSpecifiedRangeComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), TRenderSpecifiedRangeConfig RenderConfig_type = TRenderSpecifiedRangeConfig.NONE, int RenderConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRenderConfig(builder, RenderConfigOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddRenderConfigType(builder, RenderConfig_type);
		AddDisabled(builder, Disabled);
		return EndIRenderSpecifiedRangeComponent(builder);
	}

	public static void StartIRenderSpecifiedRangeComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddRenderConfigType(FlatBufferBuilder builder, TRenderSpecifiedRangeConfig renderConfigType)
	{
		builder.AddByte(2, (byte)renderConfigType, (byte)0);
	}

	public static void AddRenderConfig(FlatBufferBuilder builder, int renderConfigOffset)
	{
		builder.AddOffset(3, renderConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IRenderSpecifiedRangeComponent> EndIRenderSpecifiedRangeComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderSpecifiedRangeComponent>(builder.EndTable());
	}

	public IRenderSpecifiedRangeComponentT UnPack()
	{
		IRenderSpecifiedRangeComponentT renderSpecifiedRangeComponentT = new IRenderSpecifiedRangeComponentT();
		UnPackTo(renderSpecifiedRangeComponentT);
		return renderSpecifiedRangeComponentT;
	}

	public void UnPackTo(IRenderSpecifiedRangeComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.RenderConfig = new TRenderSpecifiedRangeConfigUnion();
		_o.RenderConfig.Type = RenderConfigType;
		switch (RenderConfigType)
		{
		case TRenderSpecifiedRangeConfig.IRenderBeforeYourEyesSceneReveal:
			_o.RenderConfig.Value = (this.RenderConfig<IRenderBeforeYourEyesSceneReveal>().HasValue ? this.RenderConfig<IRenderBeforeYourEyesSceneReveal>().Value.UnPack() : null);
			break;
		case TRenderSpecifiedRangeConfig.IRenderBookPage:
			_o.RenderConfig.Value = (this.RenderConfig<IRenderBookPage>().HasValue ? this.RenderConfig<IRenderBookPage>().Value.UnPack() : null);
			break;
		case TRenderSpecifiedRangeConfig.IRenderFlowerBridge:
			_o.RenderConfig.Value = (this.RenderConfig<IRenderFlowerBridge>().HasValue ? this.RenderConfig<IRenderFlowerBridge>().Value.UnPack() : null);
			break;
		case TRenderSpecifiedRangeConfig.IRenderFogBarrier:
			_o.RenderConfig.Value = (this.RenderConfig<IRenderFogBarrier>().HasValue ? this.RenderConfig<IRenderFogBarrier>().Value.UnPack() : null);
			break;
		case TRenderSpecifiedRangeConfig.IRenderQuantumFollowShooter:
			_o.RenderConfig.Value = (this.RenderConfig<IRenderQuantumFollowShooter>().HasValue ? this.RenderConfig<IRenderQuantumFollowShooter>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IRenderSpecifiedRangeComponent> Pack(FlatBufferBuilder builder, IRenderSpecifiedRangeComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		TRenderSpecifiedRangeConfig renderConfig_type = ((_o.RenderConfig != null) ? _o.RenderConfig.Type : TRenderSpecifiedRangeConfig.NONE);
		int renderConfigOffset = ((_o.RenderConfig != null) ? TRenderSpecifiedRangeConfigUnion.Pack(builder, _o.RenderConfig) : 0);
		return CreateIRenderSpecifiedRangeComponent(builder, _o.Disabled, conditionOffset, renderConfig_type, renderConfigOffset, _o.NullMask);
	}
}
