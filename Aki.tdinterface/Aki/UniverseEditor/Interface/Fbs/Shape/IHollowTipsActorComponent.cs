using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IHollowTipsActorComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IShapeTransform? InnerShapeCompTransform
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IShapeTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IShapeTransform? OuterShapeCompTransform
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IHollowTipsActorComponent GetRootAsIHollowTipsActorComponent(ByteBuffer _bb)
	{
		return GetRootAsIHollowTipsActorComponent(_bb, default);
	}

	public static IHollowTipsActorComponent GetRootAsIHollowTipsActorComponent(ByteBuffer _bb, IHollowTipsActorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHollowTipsActorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHollowTipsActorComponent> CreateIHollowTipsActorComponent(FlatBufferBuilder builder, Offset<IShapeTransform> InnerShapeCompTransformOffset = default(Offset<IShapeTransform>), Offset<IShapeTransform> OuterShapeCompTransformOffset = default(Offset<IShapeTransform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOuterShapeCompTransform(builder, OuterShapeCompTransformOffset);
		AddInnerShapeCompTransform(builder, InnerShapeCompTransformOffset);
		return EndIHollowTipsActorComponent(builder);
	}

	public static void StartIHollowTipsActorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInnerShapeCompTransform(FlatBufferBuilder builder, Offset<IShapeTransform> innerShapeCompTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, innerShapeCompTransformOffset.Value, 0);
	}

	public static void AddOuterShapeCompTransform(FlatBufferBuilder builder, Offset<IShapeTransform> outerShapeCompTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, outerShapeCompTransformOffset.Value, 0);
	}

	public static Offset<IHollowTipsActorComponent> EndIHollowTipsActorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHollowTipsActorComponent>(builder.EndTable());
	}

	public IHollowTipsActorComponentT UnPack()
	{
		IHollowTipsActorComponentT hollowTipsActorComponentT = new IHollowTipsActorComponentT();
		UnPackTo(hollowTipsActorComponentT);
		return hollowTipsActorComponentT;
	}

	public void UnPackTo(IHollowTipsActorComponentT _o)
	{
		_o.InnerShapeCompTransform = (InnerShapeCompTransform.HasValue ? InnerShapeCompTransform.Value.UnPack() : null);
		_o.OuterShapeCompTransform = (OuterShapeCompTransform.HasValue ? OuterShapeCompTransform.Value.UnPack() : null);
	}

	public static Offset<IHollowTipsActorComponent> Pack(FlatBufferBuilder builder, IHollowTipsActorComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IShapeTransform> innerShapeCompTransformOffset = ((_o.InnerShapeCompTransform == null) ? default(Offset<IShapeTransform>) : IShapeTransform.Pack(builder, _o.InnerShapeCompTransform));
		Offset<IShapeTransform> outerShapeCompTransformOffset = ((_o.OuterShapeCompTransform == null) ? default(Offset<IShapeTransform>) : IShapeTransform.Pack(builder, _o.OuterShapeCompTransform));
		return CreateIHollowTipsActorComponent(builder, innerShapeCompTransformOffset, outerShapeCompTransformOffset);
	}
}
