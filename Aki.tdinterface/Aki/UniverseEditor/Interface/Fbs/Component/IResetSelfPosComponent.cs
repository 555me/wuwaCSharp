using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IResetSelfPosComponent : IFlatbufferObject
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

	public float ResetRadius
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

	public bool IsDisableResetPosAfterThrow
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsResetPosAfterThrow
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float ResetPosDelayTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IResetSelfPosComponent GetRootAsIResetSelfPosComponent(ByteBuffer _bb)
	{
		return GetRootAsIResetSelfPosComponent(_bb, default);
	}

	public static IResetSelfPosComponent GetRootAsIResetSelfPosComponent(ByteBuffer _bb, IResetSelfPosComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetSelfPosComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResetSelfPosComponent> CreateIResetSelfPosComponent(FlatBufferBuilder builder, bool Disabled = false, float ResetRadius = 0f, bool IsDisableResetPosAfterThrow = false, bool IsResetPosAfterThrow = false, float ResetPosDelayTime = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddResetPosDelayTime(builder, ResetPosDelayTime);
		AddResetRadius(builder, ResetRadius);
		AddNullMask(builder, NullMask);
		AddIsResetPosAfterThrow(builder, IsResetPosAfterThrow);
		AddIsDisableResetPosAfterThrow(builder, IsDisableResetPosAfterThrow);
		AddDisabled(builder, Disabled);
		return EndIResetSelfPosComponent(builder);
	}

	public static void StartIResetSelfPosComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddResetRadius(FlatBufferBuilder builder, float resetRadius)
	{
		builder.AddFloat(1, resetRadius, 0.0);
	}

	public static void AddIsDisableResetPosAfterThrow(FlatBufferBuilder builder, bool isDisableResetPosAfterThrow)
	{
		builder.AddBool(2, isDisableResetPosAfterThrow, false);
	}

	public static void AddIsResetPosAfterThrow(FlatBufferBuilder builder, bool isResetPosAfterThrow)
	{
		builder.AddBool(3, isResetPosAfterThrow, false);
	}

	public static void AddResetPosDelayTime(FlatBufferBuilder builder, float resetPosDelayTime)
	{
		builder.AddFloat(4, resetPosDelayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IResetSelfPosComponent> EndIResetSelfPosComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetSelfPosComponent>(builder.EndTable());
	}

	public IResetSelfPosComponentT UnPack()
	{
		IResetSelfPosComponentT resetSelfPosComponentT = new IResetSelfPosComponentT();
		UnPackTo(resetSelfPosComponentT);
		return resetSelfPosComponentT;
	}

	public void UnPackTo(IResetSelfPosComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ResetRadius = ResetRadius;
		_o.IsDisableResetPosAfterThrow = IsDisableResetPosAfterThrow;
		_o.IsResetPosAfterThrow = IsResetPosAfterThrow;
		_o.ResetPosDelayTime = ResetPosDelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IResetSelfPosComponent> Pack(FlatBufferBuilder builder, IResetSelfPosComponentT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIResetSelfPosComponent(builder, _o.Disabled, _o.ResetRadius, _o.IsDisableResetPosAfterThrow, _o.IsResetPosAfterThrow, _o.ResetPosDelayTime, _o.NullMask);
	}
}
