using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderFlowerBridge : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERenderSpecifiedRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return (ERenderSpecifiedRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Radius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TTargetEntity CenterTargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string AkEvent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRenderFlowerBridge GetRootAsIRenderFlowerBridge(ByteBuffer _bb)
	{
		return GetRootAsIRenderFlowerBridge(_bb, default);
	}

	public static IRenderFlowerBridge GetRootAsIRenderFlowerBridge(ByteBuffer _bb, IRenderFlowerBridge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderFlowerBridge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CenterTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity CenterTargetAsIPlayerEntity()
	{
		return this.CenterTarget<IPlayerEntity>().Value;
	}

	public ISelfEntity CenterTargetAsISelfEntity()
	{
		return this.CenterTarget<ISelfEntity>().Value;
	}

	public ITargetEntity CenterTargetAsITargetEntity()
	{
		return this.CenterTarget<ITargetEntity>().Value;
	}

	public ITriggeredEntity CenterTargetAsITriggeredEntity()
	{
		return this.CenterTarget<ITriggeredEntity>().Value;
	}

	public IVehicleEntity CenterTargetAsIVehicleEntity()
	{
		return this.CenterTarget<IVehicleEntity>().Value;
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IRenderFlowerBridge> CreateIRenderFlowerBridge(FlatBufferBuilder builder, ERenderSpecifiedRangeType Type = ERenderSpecifiedRangeType.FlowerBridge, int Radius = 0, TTargetEntity CenterTarget_type = TTargetEntity.NONE, int CenterTargetOffset = 0, StringOffset AkEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAkEvent(builder, AkEventOffset);
		AddCenterTarget(builder, CenterTargetOffset);
		AddRadius(builder, Radius);
		AddCenterTargetType(builder, CenterTarget_type);
		AddType(builder, Type);
		return EndIRenderFlowerBridge(builder);
	}

	public static void StartIRenderFlowerBridge(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ERenderSpecifiedRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(1, radius, 0);
	}

	public static void AddCenterTargetType(FlatBufferBuilder builder, TTargetEntity centerTargetType)
	{
		builder.AddByte(2, (byte)centerTargetType, (byte)0);
	}

	public static void AddCenterTarget(FlatBufferBuilder builder, int centerTargetOffset)
	{
		builder.AddOffset(3, centerTargetOffset, 0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, akEventOffset.Value, 0);
	}

	public static Offset<IRenderFlowerBridge> EndIRenderFlowerBridge(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderFlowerBridge>(builder.EndTable());
	}

	public IRenderFlowerBridgeT UnPack()
	{
		IRenderFlowerBridgeT renderFlowerBridgeT = new IRenderFlowerBridgeT();
		UnPackTo(renderFlowerBridgeT);
		return renderFlowerBridgeT;
	}

	public void UnPackTo(IRenderFlowerBridgeT _o)
	{
		_o.Type = Type;
		_o.Radius = Radius;
		_o.CenterTarget = new TTargetEntityUnion();
		_o.CenterTarget.Type = CenterTargetType;
		switch (CenterTargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.CenterTarget.Value = (this.CenterTarget<IPlayerEntity>().HasValue ? this.CenterTarget<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.CenterTarget.Value = (this.CenterTarget<ISelfEntity>().HasValue ? this.CenterTarget<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.CenterTarget.Value = (this.CenterTarget<ITargetEntity>().HasValue ? this.CenterTarget<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.CenterTarget.Value = (this.CenterTarget<ITriggeredEntity>().HasValue ? this.CenterTarget<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.CenterTarget.Value = (this.CenterTarget<IVehicleEntity>().HasValue ? this.CenterTarget<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.AkEvent = AkEvent;
	}

	public static Offset<IRenderFlowerBridge> Pack(FlatBufferBuilder builder, IRenderFlowerBridgeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity centerTarget_type = ((_o.CenterTarget != null) ? _o.CenterTarget.Type : TTargetEntity.NONE);
		int centerTargetOffset = ((_o.CenterTarget != null) ? TTargetEntityUnion.Pack(builder, _o.CenterTarget) : 0);
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		return CreateIRenderFlowerBridge(builder, _o.Type, _o.Radius, centerTarget_type, centerTargetOffset, akEventOffset);
	}
}
