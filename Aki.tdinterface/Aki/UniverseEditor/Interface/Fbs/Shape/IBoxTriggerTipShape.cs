using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IBoxTriggerTipShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerTipShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerTipShape.Box;
			}
			return (ETriggerTipShape)__p.bb.Get(num + __p.bb_pos);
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

	public IVectorInfo? Size
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rotator
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBoxTriggerTipShape GetRootAsIBoxTriggerTipShape(ByteBuffer _bb)
	{
		return GetRootAsIBoxTriggerTipShape(_bb, default);
	}

	public static IBoxTriggerTipShape GetRootAsIBoxTriggerTipShape(ByteBuffer _bb, IBoxTriggerTipShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBoxTriggerTipShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBoxTriggerTipShape> CreateIBoxTriggerTipShape(FlatBufferBuilder builder, ETriggerTipShape Type = ETriggerTipShape.Box, Offset<IVectorInfo> CenterOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> SizeOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotatorOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRotator(builder, RotatorOffset);
		AddSize(builder, SizeOffset);
		AddCenter(builder, CenterOffset);
		AddType(builder, Type);
		return EndIBoxTriggerTipShape(builder);
	}

	public static void StartIBoxTriggerTipShape(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerTipShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenter(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, centerOffset.Value, 0);
	}

	public static void AddSize(FlatBufferBuilder builder, Offset<IVectorInfo> sizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, sizeOffset.Value, 0);
	}

	public static void AddRotator(FlatBufferBuilder builder, Offset<IVectorInfo> rotatorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotatorOffset.Value, 0);
	}

	public static Offset<IBoxTriggerTipShape> EndIBoxTriggerTipShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBoxTriggerTipShape>(builder.EndTable());
	}

	public IBoxTriggerTipShapeT UnPack()
	{
		IBoxTriggerTipShapeT boxTriggerTipShapeT = new IBoxTriggerTipShapeT();
		UnPackTo(boxTriggerTipShapeT);
		return boxTriggerTipShapeT;
	}

	public void UnPackTo(IBoxTriggerTipShapeT _o)
	{
		_o.Type = Type;
		_o.Center = (Center.HasValue ? Center.Value.UnPack() : null);
		_o.Size = (Size.HasValue ? Size.Value.UnPack() : null);
		_o.Rotator = (Rotator.HasValue ? Rotator.Value.UnPack() : null);
	}

	public static Offset<IBoxTriggerTipShape> Pack(FlatBufferBuilder builder, IBoxTriggerTipShapeT _o)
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
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> centerOffset = ((_o.Center == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Center));
		Offset<IVectorInfo> sizeOffset = ((_o.Size == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Size));
		Offset<IVectorInfo> rotatorOffset = ((_o.Rotator == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotator));
		return CreateIBoxTriggerTipShape(builder, _o.Type, centerOffset, sizeOffset, rotatorOffset);
	}
}
