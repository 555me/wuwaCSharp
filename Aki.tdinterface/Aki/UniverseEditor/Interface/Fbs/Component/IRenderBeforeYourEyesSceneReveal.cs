using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderBeforeYourEyesSceneReveal : IFlatbufferObject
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

	public TTargetEntity CenterTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StateRadiusConfigsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRenderBeforeYourEyesSceneReveal GetRootAsIRenderBeforeYourEyesSceneReveal(ByteBuffer _bb)
	{
		return GetRootAsIRenderBeforeYourEyesSceneReveal(_bb, default);
	}

	public static IRenderBeforeYourEyesSceneReveal GetRootAsIRenderBeforeYourEyesSceneReveal(ByteBuffer _bb, IRenderBeforeYourEyesSceneReveal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderBeforeYourEyesSceneReveal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CenterTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public IRenderStateRadiusConfig? StateRadiusConfigs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IRenderStateRadiusConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRenderBeforeYourEyesSceneReveal> CreateIRenderBeforeYourEyesSceneReveal(FlatBufferBuilder builder, ERenderSpecifiedRangeType Type = ERenderSpecifiedRangeType.FlowerBridge, TTargetEntity CenterTarget_type = TTargetEntity.NONE, int CenterTargetOffset = 0, VectorOffset StateRadiusConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddStateRadiusConfigs(builder, StateRadiusConfigsOffset);
		AddCenterTarget(builder, CenterTargetOffset);
		AddCenterTargetType(builder, CenterTarget_type);
		AddType(builder, Type);
		return EndIRenderBeforeYourEyesSceneReveal(builder);
	}

	public static void StartIRenderBeforeYourEyesSceneReveal(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ERenderSpecifiedRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenterTargetType(FlatBufferBuilder builder, TTargetEntity centerTargetType)
	{
		builder.AddByte(1, (byte)centerTargetType, (byte)0);
	}

	public static void AddCenterTarget(FlatBufferBuilder builder, int centerTargetOffset)
	{
		builder.AddOffset(2, centerTargetOffset, 0);
	}

	public static void AddStateRadiusConfigs(FlatBufferBuilder builder, VectorOffset stateRadiusConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, stateRadiusConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStateRadiusConfigsVector(FlatBufferBuilder builder, Offset<IRenderStateRadiusConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateRadiusConfigsVectorBlock(FlatBufferBuilder builder, Offset<IRenderStateRadiusConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRenderStateRadiusConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateRadiusConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRenderStateRadiusConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRenderStateRadiusConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateRadiusConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRenderStateRadiusConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateRadiusConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRenderBeforeYourEyesSceneReveal> EndIRenderBeforeYourEyesSceneReveal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderBeforeYourEyesSceneReveal>(builder.EndTable());
	}

	public IRenderBeforeYourEyesSceneRevealT UnPack()
	{
		IRenderBeforeYourEyesSceneRevealT renderBeforeYourEyesSceneRevealT = new IRenderBeforeYourEyesSceneRevealT();
		UnPackTo(renderBeforeYourEyesSceneRevealT);
		return renderBeforeYourEyesSceneRevealT;
	}

	public void UnPackTo(IRenderBeforeYourEyesSceneRevealT _o)
	{
		_o.Type = Type;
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
		_o.StateRadiusConfigs = new List<IRenderStateRadiusConfigT>();
		for (int i = 0; i < StateRadiusConfigsLength; i++)
		{
			_o.StateRadiusConfigs.Add(StateRadiusConfigs(i).HasValue ? StateRadiusConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IRenderBeforeYourEyesSceneReveal> Pack(FlatBufferBuilder builder, IRenderBeforeYourEyesSceneRevealT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity centerTarget_type = ((_o.CenterTarget != null) ? _o.CenterTarget.Type : TTargetEntity.NONE);
		int centerTargetOffset = ((_o.CenterTarget != null) ? TTargetEntityUnion.Pack(builder, _o.CenterTarget) : 0);
		VectorOffset stateRadiusConfigsOffset = default;
		if (_o.StateRadiusConfigs != null)
		{
			Offset<IRenderStateRadiusConfig>[] array = new Offset<IRenderStateRadiusConfig>[_o.StateRadiusConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRenderStateRadiusConfig.Pack(builder, _o.StateRadiusConfigs[i]);
			}
			stateRadiusConfigsOffset = CreateStateRadiusConfigsVector(builder, array);
		}
		return CreateIRenderBeforeYourEyesSceneReveal(builder, _o.Type, centerTarget_type, centerTargetOffset, stateRadiusConfigsOffset);
	}
}
