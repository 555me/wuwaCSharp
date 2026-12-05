using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVisionCaptureComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int VisionCaptureId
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

	public int VisionCaptureProb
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisionCaptureComponent GetRootAsIVisionCaptureComponent(ByteBuffer _bb)
	{
		return GetRootAsIVisionCaptureComponent(_bb, default);
	}

	public static IVisionCaptureComponent GetRootAsIVisionCaptureComponent(ByteBuffer _bb, IVisionCaptureComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionCaptureComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisionCaptureComponent> CreateIVisionCaptureComponent(FlatBufferBuilder builder, bool Disabled = false, int VisionCaptureId = 0, int VisionCaptureProb = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddVisionCaptureProb(builder, VisionCaptureProb);
		AddVisionCaptureId(builder, VisionCaptureId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIVisionCaptureComponent(builder);
	}

	public static void StartIVisionCaptureComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddVisionCaptureId(FlatBufferBuilder builder, int visionCaptureId)
	{
		builder.AddInt(1, visionCaptureId, 0);
	}

	public static void AddVisionCaptureProb(FlatBufferBuilder builder, int visionCaptureProb)
	{
		builder.AddInt(2, visionCaptureProb, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisionCaptureComponent> EndIVisionCaptureComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionCaptureComponent>(builder.EndTable());
	}

	public IVisionCaptureComponentT UnPack()
	{
		IVisionCaptureComponentT visionCaptureComponentT = new IVisionCaptureComponentT();
		UnPackTo(visionCaptureComponentT);
		return visionCaptureComponentT;
	}

	public void UnPackTo(IVisionCaptureComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.VisionCaptureId = VisionCaptureId;
		_o.VisionCaptureProb = VisionCaptureProb;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisionCaptureComponent> Pack(FlatBufferBuilder builder, IVisionCaptureComponentT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisionCaptureComponent(builder, _o.Disabled, _o.VisionCaptureId, _o.VisionCaptureProb, _o.NullMask);
	}
}
