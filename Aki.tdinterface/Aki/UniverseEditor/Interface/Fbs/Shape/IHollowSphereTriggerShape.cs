using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IHollowSphereTriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Center
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Radius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InnerRadius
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHollowSphereTriggerShape GetRootAsIHollowSphereTriggerShape(ByteBuffer _bb)
	{
		return GetRootAsIHollowSphereTriggerShape(_bb, default);
	}

	public static IHollowSphereTriggerShape GetRootAsIHollowSphereTriggerShape(ByteBuffer _bb, IHollowSphereTriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHollowSphereTriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHollowSphereTriggerShape> CreateIHollowSphereTriggerShape(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box, Offset<IVectorInfo> CenterOffset = default(Offset<IVectorInfo>), int Radius = 0, int InnerRadius = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddInnerRadius(builder, InnerRadius);
		AddRadius(builder, Radius);
		AddCenter(builder, CenterOffset);
		AddType(builder, Type);
		return EndIHollowSphereTriggerShape(builder);
	}

	public static void StartIHollowSphereTriggerShape(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenter(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, centerOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(2, radius, 0);
	}

	public static void AddInnerRadius(FlatBufferBuilder builder, int innerRadius)
	{
		builder.AddInt(3, innerRadius, 0);
	}

	public static Offset<IHollowSphereTriggerShape> EndIHollowSphereTriggerShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHollowSphereTriggerShape>(builder.EndTable());
	}

	public IHollowSphereTriggerShapeT UnPack()
	{
		IHollowSphereTriggerShapeT hollowSphereTriggerShapeT = new IHollowSphereTriggerShapeT();
		UnPackTo(hollowSphereTriggerShapeT);
		return hollowSphereTriggerShapeT;
	}

	public void UnPackTo(IHollowSphereTriggerShapeT _o)
	{
		_o.Type = Type;
		_o.Center = (Center.HasValue ? Center.Value.UnPack() : null);
		_o.Radius = Radius;
		_o.InnerRadius = InnerRadius;
	}

	public static Offset<IHollowSphereTriggerShape> Pack(FlatBufferBuilder builder, IHollowSphereTriggerShapeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> centerOffset = ((_o.Center == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Center));
		return CreateIHollowSphereTriggerShape(builder, _o.Type, centerOffset, _o.Radius, _o.InnerRadius);
	}
}
