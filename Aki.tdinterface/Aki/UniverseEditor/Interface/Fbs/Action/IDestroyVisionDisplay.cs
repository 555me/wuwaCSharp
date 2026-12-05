using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyVisionDisplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicEntityType.VisionDisplay;
			}
			return (EDynamicEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDestroyVisionDisplay GetRootAsIDestroyVisionDisplay(ByteBuffer _bb)
	{
		return GetRootAsIDestroyVisionDisplay(_bb, default);
	}

	public static IDestroyVisionDisplay GetRootAsIDestroyVisionDisplay(ByteBuffer _bb, IDestroyVisionDisplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyVisionDisplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDestroyVisionDisplay> CreateIDestroyVisionDisplay(FlatBufferBuilder builder, EDynamicEntityType Type = EDynamicEntityType.VisionDisplay)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDestroyVisionDisplay(builder);
	}

	public static void StartIDestroyVisionDisplay(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDestroyVisionDisplay> EndIDestroyVisionDisplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyVisionDisplay>(builder.EndTable());
	}

	public IDestroyVisionDisplayT UnPack()
	{
		IDestroyVisionDisplayT destroyVisionDisplayT = new IDestroyVisionDisplayT();
		UnPackTo(destroyVisionDisplayT);
		return destroyVisionDisplayT;
	}

	public void UnPackTo(IDestroyVisionDisplayT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDestroyVisionDisplay> Pack(FlatBufferBuilder builder, IDestroyVisionDisplayT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDestroyVisionDisplay(builder, _o.Type);
	}
}
