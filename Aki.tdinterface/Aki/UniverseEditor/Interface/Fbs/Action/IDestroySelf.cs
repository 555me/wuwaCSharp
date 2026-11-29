using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroySelf : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool DelayDestroy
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IDestroySelf GetRootAsIDestroySelf(ByteBuffer _bb)
	{
		return GetRootAsIDestroySelf(_bb, default);
	}

	public static IDestroySelf GetRootAsIDestroySelf(ByteBuffer _bb, IDestroySelf obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroySelf __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDestroySelf> CreateIDestroySelf(FlatBufferBuilder builder, bool DelayDestroy = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddDelayDestroy(builder, DelayDestroy);
		return EndIDestroySelf(builder);
	}

	public static void StartIDestroySelf(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDelayDestroy(FlatBufferBuilder builder, bool delayDestroy)
	{
		builder.AddBool(0, delayDestroy, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IDestroySelf> EndIDestroySelf(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroySelf>(builder.EndTable());
	}

	public IDestroySelfT UnPack()
	{
		IDestroySelfT destroySelfT = new IDestroySelfT();
		UnPackTo(destroySelfT);
		return destroySelfT;
	}

	public void UnPackTo(IDestroySelfT _o)
	{
		_o.DelayDestroy = DelayDestroy;
		_o.NullMask = NullMask;
	}

	public static Offset<IDestroySelf> Pack(FlatBufferBuilder builder, IDestroySelfT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDestroySelf(builder, _o.DelayDestroy, _o.NullMask);
	}
}
