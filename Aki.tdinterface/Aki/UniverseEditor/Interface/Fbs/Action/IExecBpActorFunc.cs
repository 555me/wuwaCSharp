using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecBpActorFunc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TBpActorFuncType ExecFuncTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TBpActorFuncType.NONE;
			}
			return (TBpActorFuncType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExecBpActorFunc GetRootAsIExecBpActorFunc(ByteBuffer _bb)
	{
		return GetRootAsIExecBpActorFunc(_bb, default);
	}

	public static IExecBpActorFunc GetRootAsIExecBpActorFunc(ByteBuffer _bb, IExecBpActorFunc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecBpActorFunc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExecFuncType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBrokenBridgeEffectInMobileBpActorFunc ExecFuncTypeAsIBrokenBridgeEffectInMobileBpActorFunc()
	{
		return this.ExecFuncType<IBrokenBridgeEffectInMobileBpActorFunc>().Value;
	}

	public ICarPaintChangeBpActorFunc ExecFuncTypeAsICarPaintChangeBpActorFunc()
	{
		return this.ExecFuncType<ICarPaintChangeBpActorFunc>().Value;
	}

	public static Offset<IExecBpActorFunc> CreateIExecBpActorFunc(FlatBufferBuilder builder, TBpActorFuncType ExecFuncType_type = TBpActorFuncType.NONE, int ExecFuncTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddExecFuncType(builder, ExecFuncTypeOffset);
		AddExecFuncTypeType(builder, ExecFuncType_type);
		return EndIExecBpActorFunc(builder);
	}

	public static void StartIExecBpActorFunc(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddExecFuncTypeType(FlatBufferBuilder builder, TBpActorFuncType execFuncTypeType)
	{
		builder.AddByte(0, (byte)execFuncTypeType, (byte)0);
	}

	public static void AddExecFuncType(FlatBufferBuilder builder, int execFuncTypeOffset)
	{
		builder.AddOffset(1, execFuncTypeOffset, 0);
	}

	public static Offset<IExecBpActorFunc> EndIExecBpActorFunc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecBpActorFunc>(builder.EndTable());
	}

	public IExecBpActorFuncT UnPack()
	{
		IExecBpActorFuncT execBpActorFuncT = new IExecBpActorFuncT();
		UnPackTo(execBpActorFuncT);
		return execBpActorFuncT;
	}

	public void UnPackTo(IExecBpActorFuncT _o)
	{
		_o.ExecFuncType = new TBpActorFuncTypeUnion();
		_o.ExecFuncType.Type = ExecFuncTypeType;
		switch (ExecFuncTypeType)
		{
		case TBpActorFuncType.IBrokenBridgeEffectInMobileBpActorFunc:
			_o.ExecFuncType.Value = (this.ExecFuncType<IBrokenBridgeEffectInMobileBpActorFunc>().HasValue ? this.ExecFuncType<IBrokenBridgeEffectInMobileBpActorFunc>().Value.UnPack() : null);
			break;
		case TBpActorFuncType.ICarPaintChangeBpActorFunc:
			_o.ExecFuncType.Value = (this.ExecFuncType<ICarPaintChangeBpActorFunc>().HasValue ? this.ExecFuncType<ICarPaintChangeBpActorFunc>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IExecBpActorFunc> Pack(FlatBufferBuilder builder, IExecBpActorFuncT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TBpActorFuncType execFuncType_type = ((_o.ExecFuncType != null) ? _o.ExecFuncType.Type : TBpActorFuncType.NONE);
		int execFuncTypeOffset = ((_o.ExecFuncType != null) ? TBpActorFuncTypeUnion.Pack(builder, _o.ExecFuncType) : 0);
		return CreateIExecBpActorFunc(builder, execFuncType_type, execFuncTypeOffset);
	}
}
