using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IAbsoluteTipsActorTransformResult : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAbsoluteTipsActorTransformResult GetRootAsIAbsoluteTipsActorTransformResult(ByteBuffer _bb)
	{
		return GetRootAsIAbsoluteTipsActorTransformResult(_bb, default);
	}

	public static IAbsoluteTipsActorTransformResult GetRootAsIAbsoluteTipsActorTransformResult(ByteBuffer _bb, IAbsoluteTipsActorTransformResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAbsoluteTipsActorTransformResult __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IAbsoluteTipsActorTransformResult> CreateIAbsoluteTipsActorTransformResult(FlatBufferBuilder builder, bool IsSuccess = false, StringOffset ReasonOffset = default(StringOffset), ETipsActorTransformType Type = ETipsActorTransformType.Absolute, Offset<IShapeTransform> TransformWorldOffset = default(Offset<IShapeTransform>), Offset<IHollowTipsActorComponent> HollowTipsActorComponentOffset = default(Offset<IHollowTipsActorComponent>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHollowTipsActorComponent(builder, HollowTipsActorComponentOffset);
		AddTransformWorld(builder, TransformWorldOffset);
		AddReason(builder, ReasonOffset);
		AddType(builder, Type);
		AddIsSuccess(builder, IsSuccess);
		return EndIAbsoluteTipsActorTransformResult(builder);
	}

	public static void StartIAbsoluteTipsActorTransformResult(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static Offset<IAbsoluteTipsActorTransformResult> EndIAbsoluteTipsActorTransformResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAbsoluteTipsActorTransformResult>(builder.EndTable());
	}

	public IAbsoluteTipsActorTransformResultT UnPack()
	{
		IAbsoluteTipsActorTransformResultT absoluteTipsActorTransformResultT = new IAbsoluteTipsActorTransformResultT();
		UnPackTo(absoluteTipsActorTransformResultT);
		return absoluteTipsActorTransformResultT;
	}

	public void UnPackTo(IAbsoluteTipsActorTransformResultT _o)
	{
		_o.IsSuccess = IsSuccess;
		_o.Reason = Reason;
		_o.Type = Type;
		_o.TransformWorld = (TransformWorld.HasValue ? TransformWorld.Value.UnPack() : null);
		_o.HollowTipsActorComponent = (HollowTipsActorComponent.HasValue ? HollowTipsActorComponent.Value.UnPack() : null);
	}

	public static Offset<IAbsoluteTipsActorTransformResult> Pack(FlatBufferBuilder builder, IAbsoluteTipsActorTransformResultT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset reasonOffset = ((_o.Reason == null) ? default(StringOffset) : builder.CreateString(_o.Reason));
		Offset<IShapeTransform> transformWorldOffset = ((_o.TransformWorld == null) ? default(Offset<IShapeTransform>) : IShapeTransform.Pack(builder, _o.TransformWorld));
		Offset<IHollowTipsActorComponent> hollowTipsActorComponentOffset = ((_o.HollowTipsActorComponent == null) ? default(Offset<IHollowTipsActorComponent>) : IHollowTipsActorComponent.Pack(builder, _o.HollowTipsActorComponent));
		return CreateIAbsoluteTipsActorTransformResult(builder, _o.IsSuccess, reasonOffset, _o.Type, transformWorldOffset, hollowTipsActorComponentOffset);
	}
}
