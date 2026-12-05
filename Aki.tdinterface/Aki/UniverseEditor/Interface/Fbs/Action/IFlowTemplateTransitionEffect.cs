using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowTemplateTransitionEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFlowTemplateTransitionEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFlowTemplateTransitionEffectType.Blur;
			}
			return (EFlowTemplateTransitionEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowTemplateTransitionEffect GetRootAsIFlowTemplateTransitionEffect(ByteBuffer _bb)
	{
		return GetRootAsIFlowTemplateTransitionEffect(_bb, default);
	}

	public static IFlowTemplateTransitionEffect GetRootAsIFlowTemplateTransitionEffect(ByteBuffer _bb, IFlowTemplateTransitionEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTemplateTransitionEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowTemplateTransitionEffect> CreateIFlowTemplateTransitionEffect(FlatBufferBuilder builder, EFlowTemplateTransitionEffectType Type = EFlowTemplateTransitionEffectType.Blur)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFlowTemplateTransitionEffect(builder);
	}

	public static void StartIFlowTemplateTransitionEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFlowTemplateTransitionEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFlowTemplateTransitionEffect> EndIFlowTemplateTransitionEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTemplateTransitionEffect>(builder.EndTable());
	}

	public IFlowTemplateTransitionEffectT UnPack()
	{
		IFlowTemplateTransitionEffectT flowTemplateTransitionEffectT = new IFlowTemplateTransitionEffectT();
		UnPackTo(flowTemplateTransitionEffectT);
		return flowTemplateTransitionEffectT;
	}

	public void UnPackTo(IFlowTemplateTransitionEffectT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFlowTemplateTransitionEffect> Pack(FlatBufferBuilder builder, IFlowTemplateTransitionEffectT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlowTemplateTransitionEffect(builder, _o.Type);
	}
}
