using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowTemplateInitialLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TActorLookAtData TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorLookAtData.NONE;
			}
			return (TActorLookAtData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowTemplateInitialLookAt GetRootAsIFlowTemplateInitialLookAt(ByteBuffer _bb)
	{
		return GetRootAsIFlowTemplateInitialLookAt(_bb, default);
	}

	public static IFlowTemplateInitialLookAt GetRootAsIFlowTemplateInitialLookAt(ByteBuffer _bb, IFlowTemplateInitialLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTemplateInitialLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorLookAtEmptyData TargetAsIActorLookAtEmptyData()
	{
		return this.Target<IActorLookAtEmptyData>().Value;
	}

	public IActorLookAtEntityData TargetAsIActorLookAtEntityData()
	{
		return this.Target<IActorLookAtEntityData>().Value;
	}

	public IActorLookAtOtherActor TargetAsIActorLookAtOtherActor()
	{
		return this.Target<IActorLookAtOtherActor>().Value;
	}

	public IActorLookAtPlayerData TargetAsIActorLookAtPlayerData()
	{
		return this.Target<IActorLookAtPlayerData>().Value;
	}

	public IActorLookAtPositionData TargetAsIActorLookAtPositionData()
	{
		return this.Target<IActorLookAtPositionData>().Value;
	}

	public IActorLookAtTalkerData TargetAsIActorLookAtTalkerData()
	{
		return this.Target<IActorLookAtTalkerData>().Value;
	}

	public IActorLookAtUnLock TargetAsIActorLookAtUnLock()
	{
		return this.Target<IActorLookAtUnLock>().Value;
	}

	public static Offset<IFlowTemplateInitialLookAt> CreateIFlowTemplateInitialLookAt(FlatBufferBuilder builder, int ActorIndex = 0, TActorLookAtData Target_type = TActorLookAtData.NONE, int TargetOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTarget(builder, TargetOffset);
		AddActorIndex(builder, ActorIndex);
		AddTargetType(builder, Target_type);
		return EndIFlowTemplateInitialLookAt(builder);
	}

	public static void StartIFlowTemplateInitialLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TActorLookAtData targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static Offset<IFlowTemplateInitialLookAt> EndIFlowTemplateInitialLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTemplateInitialLookAt>(builder.EndTable());
	}

	public IFlowTemplateInitialLookAtT UnPack()
	{
		IFlowTemplateInitialLookAtT flowTemplateInitialLookAtT = new IFlowTemplateInitialLookAtT();
		UnPackTo(flowTemplateInitialLookAtT);
		return flowTemplateInitialLookAtT;
	}

	public void UnPackTo(IFlowTemplateInitialLookAtT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.Target = new TActorLookAtDataUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TActorLookAtData.IActorLookAtEmptyData:
			_o.Target.Value = (this.Target<IActorLookAtEmptyData>().HasValue ? this.Target<IActorLookAtEmptyData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtEntityData:
			_o.Target.Value = (this.Target<IActorLookAtEntityData>().HasValue ? this.Target<IActorLookAtEntityData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtOtherActor:
			_o.Target.Value = (this.Target<IActorLookAtOtherActor>().HasValue ? this.Target<IActorLookAtOtherActor>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtPlayerData:
			_o.Target.Value = (this.Target<IActorLookAtPlayerData>().HasValue ? this.Target<IActorLookAtPlayerData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtPositionData:
			_o.Target.Value = (this.Target<IActorLookAtPositionData>().HasValue ? this.Target<IActorLookAtPositionData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtTalkerData:
			_o.Target.Value = (this.Target<IActorLookAtTalkerData>().HasValue ? this.Target<IActorLookAtTalkerData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtUnLock:
			_o.Target.Value = (this.Target<IActorLookAtUnLock>().HasValue ? this.Target<IActorLookAtUnLock>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFlowTemplateInitialLookAt> Pack(FlatBufferBuilder builder, IFlowTemplateInitialLookAtT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TActorLookAtData target_type = ((_o.Target != null) ? _o.Target.Type : TActorLookAtData.NONE);
		int targetOffset = ((_o.Target != null) ? TActorLookAtDataUnion.Pack(builder, _o.Target) : 0);
		return CreateIFlowTemplateInitialLookAt(builder, _o.ActorIndex, target_type, targetOffset);
	}
}
