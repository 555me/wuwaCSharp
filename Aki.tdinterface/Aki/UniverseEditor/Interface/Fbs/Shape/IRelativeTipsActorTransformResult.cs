using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IRelativeTipsActorTransformResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSuccess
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

	public string Reason
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ETipsActorTransformType Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETipsActorTransformType.Absolute;
			}
			return (ETipsActorTransformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IShapeTransform? TransformWorld
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IShapeTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHollowTipsActorComponent? HollowTipsActorComponent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IHollowTipsActorComponent).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IShapeTransform? TransformEntity
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IShapeTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRelativeTipsActorTransformResult GetRootAsIRelativeTipsActorTransformResult(ByteBuffer _bb)
	{
		return GetRootAsIRelativeTipsActorTransformResult(_bb, default);
	}

	public static IRelativeTipsActorTransformResult GetRootAsIRelativeTipsActorTransformResult(ByteBuffer _bb, IRelativeTipsActorTransformResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRelativeTipsActorTransformResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReasonBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetReasonArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IRelativeTipsActorTransformResult> CreateIRelativeTipsActorTransformResult(FlatBufferBuilder builder, bool IsSuccess = false, StringOffset ReasonOffset = default(StringOffset), ETipsActorTransformType Type = ETipsActorTransformType.Absolute, Offset<IShapeTransform> TransformWorldOffset = default(Offset<IShapeTransform>), Offset<IHollowTipsActorComponent> HollowTipsActorComponentOffset = default(Offset<IHollowTipsActorComponent>), Offset<IShapeTransform> TransformEntityOffset = default(Offset<IShapeTransform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTransformEntity(builder, TransformEntityOffset);
		AddHollowTipsActorComponent(builder, HollowTipsActorComponentOffset);
		AddTransformWorld(builder, TransformWorldOffset);
		AddReason(builder, ReasonOffset);
		AddType(builder, Type);
		AddIsSuccess(builder, IsSuccess);
		return EndIRelativeTipsActorTransformResult(builder);
	}

	public static void StartIRelativeTipsActorTransformResult(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddIsSuccess(FlatBufferBuilder builder, bool isSuccess)
	{
		builder.AddBool(0, isSuccess, false);
	}

	public static void AddReason(FlatBufferBuilder builder, StringOffset reasonOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, reasonOffset.Value, 0);
	}

	public static void AddType(FlatBufferBuilder builder, ETipsActorTransformType type)
	{
		builder.AddByte(2, (byte)type, (byte)0);
	}

	public static void AddTransformWorld(FlatBufferBuilder builder, Offset<IShapeTransform> transformWorldOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, transformWorldOffset.Value, 0);
	}

	public static void AddHollowTipsActorComponent(FlatBufferBuilder builder, Offset<IHollowTipsActorComponent> hollowTipsActorComponentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, hollowTipsActorComponentOffset.Value, 0);
	}

	public static void AddTransformEntity(FlatBufferBuilder builder, Offset<IShapeTransform> transformEntityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, transformEntityOffset.Value, 0);
	}

	public static Offset<IRelativeTipsActorTransformResult> EndIRelativeTipsActorTransformResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRelativeTipsActorTransformResult>(builder.EndTable());
	}

	public IRelativeTipsActorTransformResultT UnPack()
	{
		IRelativeTipsActorTransformResultT relativeTipsActorTransformResultT = new IRelativeTipsActorTransformResultT();
		UnPackTo(relativeTipsActorTransformResultT);
		return relativeTipsActorTransformResultT;
	}

	public void UnPackTo(IRelativeTipsActorTransformResultT _o)
	{
		_o.IsSuccess = IsSuccess;
		_o.Reason = Reason;
		_o.Type = Type;
		_o.TransformWorld = (TransformWorld.HasValue ? TransformWorld.Value.UnPack() : null);
		_o.HollowTipsActorComponent = (HollowTipsActorComponent.HasValue ? HollowTipsActorComponent.Value.UnPack() : null);
		_o.TransformEntity = (TransformEntity.HasValue ? TransformEntity.Value.UnPack() : null);
	}

	public static Offset<IRelativeTipsActorTransformResult> Pack(FlatBufferBuilder builder, IRelativeTipsActorTransformResultT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset reasonOffset = ((_o.Reason == null) ? default(StringOffset) : builder.CreateString(_o.Reason));
		Offset<IShapeTransform> transformWorldOffset = ((_o.TransformWorld == null) ? default(Offset<IShapeTransform>) : IShapeTransform.Pack(builder, _o.TransformWorld));
		Offset<IHollowTipsActorComponent> hollowTipsActorComponentOffset = ((_o.HollowTipsActorComponent == null) ? default(Offset<IHollowTipsActorComponent>) : IHollowTipsActorComponent.Pack(builder, _o.HollowTipsActorComponent));
		Offset<IShapeTransform> transformEntityOffset = ((_o.TransformEntity == null) ? default(Offset<IShapeTransform>) : IShapeTransform.Pack(builder, _o.TransformEntity));
		return CreateIRelativeTipsActorTransformResult(builder, _o.IsSuccess, reasonOffset, _o.Type, transformWorldOffset, hollowTipsActorComponentOffset, transformEntityOffset);
	}
}
