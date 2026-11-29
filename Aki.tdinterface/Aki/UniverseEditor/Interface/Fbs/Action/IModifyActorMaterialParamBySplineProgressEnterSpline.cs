using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgressEnterSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModifyActorMaterialParamBySplineProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModifyActorMaterialParamBySplineProgressType.EnterSpline;
			}
			return (EModifyActorMaterialParamBySplineProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TModifyActorMaterialParamBySplineProgressTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModifyActorMaterialParamBySplineProgressTarget.NONE;
			}
			return (TModifyActorMaterialParamBySplineProgressTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActorRefsLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IModifyActorMaterialParamBySplineProgressEnterSpline GetRootAsIModifyActorMaterialParamBySplineProgressEnterSpline(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgressEnterSpline(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgressEnterSpline GetRootAsIModifyActorMaterialParamBySplineProgressEnterSpline(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgressEnterSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgressEnterSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IModifyActorMaterialParamByEntitySplineProgress MoveTargetAsIModifyActorMaterialParamByEntitySplineProgress()
	{
		return this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().Value;
	}

	public IModifyActorMaterialParamByPlayerSplineProgress MoveTargetAsIModifyActorMaterialParamByPlayerSplineProgress()
	{
		return this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().Value;
	}

	public IActorRefWithMaterialParam? ActorRefs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRefWithMaterialParam).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressEnterSpline> CreateIModifyActorMaterialParamBySplineProgressEnterSpline(FlatBufferBuilder builder, EModifyActorMaterialParamBySplineProgressType Type = EModifyActorMaterialParamBySplineProgressType.EnterSpline, TModifyActorMaterialParamBySplineProgressTarget MoveTarget_type = TModifyActorMaterialParamBySplineProgressTarget.NONE, int MoveTargetOffset = 0, int SplineEntityId = 0, VectorOffset ActorRefsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddActorRefs(builder, ActorRefsOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddMoveTarget(builder, MoveTargetOffset);
		AddMoveTargetType(builder, MoveTarget_type);
		AddType(builder, Type);
		return EndIModifyActorMaterialParamBySplineProgressEnterSpline(builder);
	}

	public static void StartIModifyActorMaterialParamBySplineProgressEnterSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EModifyActorMaterialParamBySplineProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMoveTargetType(FlatBufferBuilder builder, TModifyActorMaterialParamBySplineProgressTarget moveTargetType)
	{
		builder.AddByte(1, (byte)moveTargetType, (byte)0);
	}

	public static void AddMoveTarget(FlatBufferBuilder builder, int moveTargetOffset)
	{
		builder.AddOffset(2, moveTargetOffset, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static void AddActorRefs(FlatBufferBuilder builder, VectorOffset actorRefsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, actorRefsOffset.Value, 0);
	}

	public static VectorOffset CreateActorRefsVector(FlatBufferBuilder builder, Offset<IActorRefWithMaterialParam>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, Offset<IActorRefWithMaterialParam>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRefWithMaterialParam>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRefWithMaterialParam>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRefWithMaterialParam>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRefWithMaterialParam>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorRefsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressEnterSpline> EndIModifyActorMaterialParamBySplineProgressEnterSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyActorMaterialParamBySplineProgressEnterSpline>(builder.EndTable());
	}

	public IModifyActorMaterialParamBySplineProgressEnterSplineT UnPack()
	{
		IModifyActorMaterialParamBySplineProgressEnterSplineT modifyActorMaterialParamBySplineProgressEnterSplineT = new IModifyActorMaterialParamBySplineProgressEnterSplineT();
		UnPackTo(modifyActorMaterialParamBySplineProgressEnterSplineT);
		return modifyActorMaterialParamBySplineProgressEnterSplineT;
	}

	public void UnPackTo(IModifyActorMaterialParamBySplineProgressEnterSplineT _o)
	{
		_o.Type = Type;
		_o.MoveTarget = new TModifyActorMaterialParamBySplineProgressTargetUnion();
		_o.MoveTarget.Type = MoveTargetType;
		switch (MoveTargetType)
		{
		case TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByEntitySplineProgress:
			_o.MoveTarget.Value = (this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().HasValue ? this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().Value.UnPack() : null);
			break;
		case TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByPlayerSplineProgress:
			_o.MoveTarget.Value = (this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().HasValue ? this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().Value.UnPack() : null);
			break;
		}
		_o.SplineEntityId = SplineEntityId;
		_o.ActorRefs = new List<IActorRefWithMaterialParamT>();
		for (int i = 0; i < ActorRefsLength; i++)
		{
			_o.ActorRefs.Add(ActorRefs(i).HasValue ? ActorRefs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressEnterSpline> Pack(FlatBufferBuilder builder, IModifyActorMaterialParamBySplineProgressEnterSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TModifyActorMaterialParamBySplineProgressTarget moveTarget_type = ((_o.MoveTarget != null) ? _o.MoveTarget.Type : TModifyActorMaterialParamBySplineProgressTarget.NONE);
		int moveTargetOffset = ((_o.MoveTarget != null) ? TModifyActorMaterialParamBySplineProgressTargetUnion.Pack(builder, _o.MoveTarget) : 0);
		VectorOffset actorRefsOffset = default;
		if (_o.ActorRefs != null)
		{
			Offset<IActorRefWithMaterialParam>[] array = new Offset<IActorRefWithMaterialParam>[_o.ActorRefs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRefWithMaterialParam.Pack(builder, _o.ActorRefs[i]);
			}
			actorRefsOffset = CreateActorRefsVector(builder, array);
		}
		return CreateIModifyActorMaterialParamBySplineProgressEnterSpline(builder, _o.Type, moveTarget_type, moveTargetOffset, _o.SplineEntityId, actorRefsOffset);
	}
}
