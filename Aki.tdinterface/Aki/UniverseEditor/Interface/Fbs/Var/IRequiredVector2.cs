using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IRequiredVector2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float X
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Y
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

	public static IRequiredVector2 GetRootAsIRequiredVector2(ByteBuffer _bb)
	{
		return GetRootAsIRequiredVector2(_bb, default);
	}

	public static IRequiredVector2 GetRootAsIRequiredVector2(ByteBuffer _bb, IRequiredVector2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRequiredVector2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRequiredVector2> CreateIRequiredVector2(FlatBufferBuilder builder, float X = 0f, float Y = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddY(builder, Y);
		AddX(builder, X);
		return EndIRequiredVector2(builder);
	}

	public static void StartIRequiredVector2(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddX(FlatBufferBuilder builder, float x)
	{
		builder.AddFloat(0, x, 0.0);
	}

	public static void AddY(FlatBufferBuilder builder, float y)
	{
		builder.AddFloat(1, y, 0.0);
	}

	public static Offset<IRequiredVector2> EndIRequiredVector2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRequiredVector2>(builder.EndTable());
	}

	public IRequiredVector2T UnPack()
	{
		IRequiredVector2T requiredVector2T = new IRequiredVector2T();
		UnPackTo(requiredVector2T);
		return requiredVector2T;
	}

	public void UnPackTo(IRequiredVector2T _o)
	{
		_o.X = X;
		_o.Y = Y;
	}

	public static Offset<IRequiredVector2> Pack(FlatBufferBuilder builder, IRequiredVector2T _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRequiredVector2(builder, _o.X, _o.Y);
	}
}
