using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGrabComponent : IFlatbufferObject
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

	public IVectorInfo? GrabPos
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

	public int ThrowPow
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

	public int ThrowHight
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IGrabComponent GetRootAsIGrabComponent(ByteBuffer _bb)
	{
		return GetRootAsIGrabComponent(_bb, default);
	}

	public static IGrabComponent GetRootAsIGrabComponent(ByteBuffer _bb, IGrabComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGrabComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGrabComponent> CreateIGrabComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IVectorInfo> GrabPosOffset = default(Offset<IVectorInfo>), int ThrowPow = 0, int ThrowHight = 0, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddThrowHight(builder, ThrowHight);
		AddThrowPow(builder, ThrowPow);
		AddGrabPos(builder, GrabPosOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIGrabComponent(builder);
	}

	public static void StartIGrabComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddGrabPos(FlatBufferBuilder builder, Offset<IVectorInfo> grabPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, grabPosOffset.Value, 0);
	}

	public static void AddThrowPow(FlatBufferBuilder builder, int throwPow)
	{
		builder.AddInt(2, throwPow, 0);
	}

	public static void AddThrowHight(FlatBufferBuilder builder, int throwHight)
	{
		builder.AddInt(3, throwHight, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IGrabComponent> EndIGrabComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGrabComponent>(builder.EndTable());
	}

	public IGrabComponentT UnPack()
	{
		IGrabComponentT grabComponentT = new IGrabComponentT();
		UnPackTo(grabComponentT);
		return grabComponentT;
	}

	public void UnPackTo(IGrabComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.GrabPos = (GrabPos.HasValue ? GrabPos.Value.UnPack() : null);
		_o.ThrowPow = ThrowPow;
		_o.ThrowHight = ThrowHight;
		_o.NullMask = NullMask;
	}

	public static Offset<IGrabComponent> Pack(FlatBufferBuilder builder, IGrabComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> grabPosOffset = ((_o.GrabPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.GrabPos));
		return CreateIGrabComponent(builder, _o.Disabled, grabPosOffset, _o.ThrowPow, _o.ThrowHight, _o.NullMask);
	}
}
