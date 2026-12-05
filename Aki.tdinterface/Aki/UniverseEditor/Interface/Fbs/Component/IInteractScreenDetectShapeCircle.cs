using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractScreenDetectShapeCircle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractScreenDetectShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractScreenDetectShape.Circle;
			}
			return (EInteractScreenDetectShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float RadiusRatio
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractScreenDetectShapeCircle GetRootAsIInteractScreenDetectShapeCircle(ByteBuffer _bb)
	{
		return GetRootAsIInteractScreenDetectShapeCircle(_bb, default);
	}

	public static IInteractScreenDetectShapeCircle GetRootAsIInteractScreenDetectShapeCircle(ByteBuffer _bb, IInteractScreenDetectShapeCircle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractScreenDetectShapeCircle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractScreenDetectShapeCircle> CreateIInteractScreenDetectShapeCircle(FlatBufferBuilder builder, EInteractScreenDetectShape Type = EInteractScreenDetectShape.Circle, float RadiusRatio = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRadiusRatio(builder, RadiusRatio);
		AddType(builder, Type);
		return EndIInteractScreenDetectShapeCircle(builder);
	}

	public static void StartIInteractScreenDetectShapeCircle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractScreenDetectShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRadiusRatio(FlatBufferBuilder builder, float radiusRatio)
	{
		builder.AddFloat(1, radiusRatio, 0.0);
	}

	public static Offset<IInteractScreenDetectShapeCircle> EndIInteractScreenDetectShapeCircle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractScreenDetectShapeCircle>(builder.EndTable());
	}

	public IInteractScreenDetectShapeCircleT UnPack()
	{
		IInteractScreenDetectShapeCircleT interactScreenDetectShapeCircleT = new IInteractScreenDetectShapeCircleT();
		UnPackTo(interactScreenDetectShapeCircleT);
		return interactScreenDetectShapeCircleT;
	}

	public void UnPackTo(IInteractScreenDetectShapeCircleT _o)
	{
		_o.Type = Type;
		_o.RadiusRatio = RadiusRatio;
	}

	public static Offset<IInteractScreenDetectShapeCircle> Pack(FlatBufferBuilder builder, IInteractScreenDetectShapeCircleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractScreenDetectShapeCircle(builder, _o.Type, _o.RadiusRatio);
	}
}
