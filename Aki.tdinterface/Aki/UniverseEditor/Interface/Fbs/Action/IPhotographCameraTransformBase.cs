using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhotographCameraTransformBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographCameraTransform Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographCameraTransform.Absolute;
			}
			return (EPhotographCameraTransform)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographCameraTransformBase GetRootAsIPhotographCameraTransformBase(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraTransformBase(_bb, default);
	}

	public static IPhotographCameraTransformBase GetRootAsIPhotographCameraTransformBase(ByteBuffer _bb, IPhotographCameraTransformBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraTransformBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraTransformBase> CreateIPhotographCameraTransformBase(FlatBufferBuilder builder, EPhotographCameraTransform Type = EPhotographCameraTransform.Absolute)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotographCameraTransformBase(builder);
	}

	public static void StartIPhotographCameraTransformBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographCameraTransform type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotographCameraTransformBase> EndIPhotographCameraTransformBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraTransformBase>(builder.EndTable());
	}

	public IPhotographCameraTransformBaseT UnPack()
	{
		IPhotographCameraTransformBaseT photographCameraTransformBaseT = new IPhotographCameraTransformBaseT();
		UnPackTo(photographCameraTransformBaseT);
		return photographCameraTransformBaseT;
	}

	public void UnPackTo(IPhotographCameraTransformBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotographCameraTransformBase> Pack(FlatBufferBuilder builder, IPhotographCameraTransformBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographCameraTransformBase(builder, _o.Type);
	}
}
