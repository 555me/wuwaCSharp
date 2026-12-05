using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowDefineNpcGroupPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TFlowDefineNpcGroupPerformType PerformTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TFlowDefineNpcGroupPerformType.NONE;
			}
			return (TFlowDefineNpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowDefineNpcGroupPerform GetRootAsIFlowDefineNpcGroupPerform(ByteBuffer _bb)
	{
		return GetRootAsIFlowDefineNpcGroupPerform(_bb, default);
	}

	public static IFlowDefineNpcGroupPerform GetRootAsIFlowDefineNpcGroupPerform(ByteBuffer _bb, IFlowDefineNpcGroupPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowDefineNpcGroupPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PerformType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFlowDefineNpcCancelMotorcycleSharingPerform PerformTypeAsIFlowDefineNpcCancelMotorcycleSharingPerform()
	{
		return this.PerformType<IFlowDefineNpcCancelMotorcycleSharingPerform>().Value;
	}

	public IFlowDefineNpcCancelSupportedWalkingPerform PerformTypeAsIFlowDefineNpcCancelSupportedWalkingPerform()
	{
		return this.PerformType<IFlowDefineNpcCancelSupportedWalkingPerform>().Value;
	}

	public IFlowDefineNpcHandInHandPerform PerformTypeAsIFlowDefineNpcHandInHandPerform()
	{
		return this.PerformType<IFlowDefineNpcHandInHandPerform>().Value;
	}

	public IFlowDefineNpcMotorcycleSharingPerform PerformTypeAsIFlowDefineNpcMotorcycleSharingPerform()
	{
		return this.PerformType<IFlowDefineNpcMotorcycleSharingPerform>().Value;
	}

	public IFlowDefineNpcSupportedWalkingPerform PerformTypeAsIFlowDefineNpcSupportedWalkingPerform()
	{
		return this.PerformType<IFlowDefineNpcSupportedWalkingPerform>().Value;
	}

	public static Offset<IFlowDefineNpcGroupPerform> CreateIFlowDefineNpcGroupPerform(FlatBufferBuilder builder, TFlowDefineNpcGroupPerformType PerformType_type = TFlowDefineNpcGroupPerformType.NONE, int PerformTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPerformType(builder, PerformTypeOffset);
		AddPerformTypeType(builder, PerformType_type);
		return EndIFlowDefineNpcGroupPerform(builder);
	}

	public static void StartIFlowDefineNpcGroupPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPerformTypeType(FlatBufferBuilder builder, TFlowDefineNpcGroupPerformType performTypeType)
	{
		builder.AddByte(0, (byte)performTypeType, (byte)0);
	}

	public static void AddPerformType(FlatBufferBuilder builder, int performTypeOffset)
	{
		builder.AddOffset(1, performTypeOffset, 0);
	}

	public static Offset<IFlowDefineNpcGroupPerform> EndIFlowDefineNpcGroupPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowDefineNpcGroupPerform>(builder.EndTable());
	}

	public IFlowDefineNpcGroupPerformT UnPack()
	{
		IFlowDefineNpcGroupPerformT flowDefineNpcGroupPerformT = new IFlowDefineNpcGroupPerformT();
		UnPackTo(flowDefineNpcGroupPerformT);
		return flowDefineNpcGroupPerformT;
	}

	public void UnPackTo(IFlowDefineNpcGroupPerformT _o)
	{
		_o.PerformType = new TFlowDefineNpcGroupPerformTypeUnion();
		_o.PerformType.Type = PerformTypeType;
		switch (PerformTypeType)
		{
		case TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelMotorcycleSharingPerform:
			_o.PerformType.Value = (this.PerformType<IFlowDefineNpcCancelMotorcycleSharingPerform>().HasValue ? this.PerformType<IFlowDefineNpcCancelMotorcycleSharingPerform>().Value.UnPack() : null);
			break;
		case TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelSupportedWalkingPerform:
			_o.PerformType.Value = (this.PerformType<IFlowDefineNpcCancelSupportedWalkingPerform>().HasValue ? this.PerformType<IFlowDefineNpcCancelSupportedWalkingPerform>().Value.UnPack() : null);
			break;
		case TFlowDefineNpcGroupPerformType.IFlowDefineNpcHandInHandPerform:
			_o.PerformType.Value = (this.PerformType<IFlowDefineNpcHandInHandPerform>().HasValue ? this.PerformType<IFlowDefineNpcHandInHandPerform>().Value.UnPack() : null);
			break;
		case TFlowDefineNpcGroupPerformType.IFlowDefineNpcMotorcycleSharingPerform:
			_o.PerformType.Value = (this.PerformType<IFlowDefineNpcMotorcycleSharingPerform>().HasValue ? this.PerformType<IFlowDefineNpcMotorcycleSharingPerform>().Value.UnPack() : null);
			break;
		case TFlowDefineNpcGroupPerformType.IFlowDefineNpcSupportedWalkingPerform:
			_o.PerformType.Value = (this.PerformType<IFlowDefineNpcSupportedWalkingPerform>().HasValue ? this.PerformType<IFlowDefineNpcSupportedWalkingPerform>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFlowDefineNpcGroupPerform> Pack(FlatBufferBuilder builder, IFlowDefineNpcGroupPerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFlowDefineNpcGroupPerformType performType_type = ((_o.PerformType != null) ? _o.PerformType.Type : TFlowDefineNpcGroupPerformType.NONE);
		int performTypeOffset = ((_o.PerformType != null) ? TFlowDefineNpcGroupPerformTypeUnion.Pack(builder, _o.PerformType) : 0);
		return CreateIFlowDefineNpcGroupPerform(builder, performType_type, performTypeOffset);
	}
}
