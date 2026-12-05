using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICylinder : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsUse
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

	public int Height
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

	public IPosA? CylinderPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICylinder GetRootAsICylinder(ByteBuffer _bb)
	{
		return GetRootAsICylinder(_bb, default);
	}

	public static ICylinder GetRootAsICylinder(ByteBuffer _bb, ICylinder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICylinder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICylinder> CreateICylinder(FlatBufferBuilder builder, bool IsUse = false, int Radius = 0, int Height = 0, Offset<IPosA> CylinderPosOffset = default(Offset<IPosA>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCylinderPos(builder, CylinderPosOffset);
		AddHeight(builder, Height);
		AddRadius(builder, Radius);
		AddIsUse(builder, IsUse);
		return EndICylinder(builder);
	}

	public static void StartICylinder(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsUse(FlatBufferBuilder builder, bool isUse)
	{
		builder.AddBool(0, isUse, false);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(1, radius, 0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(2, height, 0);
	}

	public static void AddCylinderPos(FlatBufferBuilder builder, Offset<IPosA> cylinderPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cylinderPosOffset.Value, 0);
	}

	public static Offset<ICylinder> EndICylinder(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICylinder>(builder.EndTable());
	}

	public ICylinderT UnPack()
	{
		ICylinderT cylinderT = new ICylinderT();
		UnPackTo(cylinderT);
		return cylinderT;
	}

	public void UnPackTo(ICylinderT _o)
	{
		_o.IsUse = IsUse;
		_o.Radius = Radius;
		_o.Height = Height;
		_o.CylinderPos = (CylinderPos.HasValue ? CylinderPos.Value.UnPack() : null);
	}

	public static Offset<ICylinder> Pack(FlatBufferBuilder builder, ICylinderT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> cylinderPosOffset = ((_o.CylinderPos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.CylinderPos));
		return CreateICylinder(builder, _o.IsUse, _o.Radius, _o.Height, cylinderPosOffset);
	}
}
