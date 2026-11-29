using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INextSlideRail : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerKey TriggerKey
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerKey.Left;
			}
			return (ETriggerKey)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetRailEntityId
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

	public bool IsFallbackRail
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

	public static INextSlideRail GetRootAsINextSlideRail(ByteBuffer _bb)
	{
		return GetRootAsINextSlideRail(_bb, default);
	}

	public static INextSlideRail GetRootAsINextSlideRail(ByteBuffer _bb, INextSlideRail obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INextSlideRail __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INextSlideRail> CreateINextSlideRail(FlatBufferBuilder builder, ETriggerKey TriggerKey = ETriggerKey.Left, int TargetRailEntityId = 0, bool IsFallbackRail = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetRailEntityId(builder, TargetRailEntityId);
		AddNullMask(builder, NullMask);
		AddIsFallbackRail(builder, IsFallbackRail);
		AddTriggerKey(builder, TriggerKey);
		return EndINextSlideRail(builder);
	}

	public static void StartINextSlideRail(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTriggerKey(FlatBufferBuilder builder, ETriggerKey triggerKey)
	{
		builder.AddByte(0, (byte)triggerKey, (byte)0);
	}

	public static void AddTargetRailEntityId(FlatBufferBuilder builder, int targetRailEntityId)
	{
		builder.AddInt(1, targetRailEntityId, 0);
	}

	public static void AddIsFallbackRail(FlatBufferBuilder builder, bool isFallbackRail)
	{
		builder.AddBool(2, isFallbackRail, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<INextSlideRail> EndINextSlideRail(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INextSlideRail>(builder.EndTable());
	}

	public INextSlideRailT UnPack()
	{
		INextSlideRailT nextSlideRailT = new INextSlideRailT();
		UnPackTo(nextSlideRailT);
		return nextSlideRailT;
	}

	public void UnPackTo(INextSlideRailT _o)
	{
		_o.TriggerKey = TriggerKey;
		_o.TargetRailEntityId = TargetRailEntityId;
		_o.IsFallbackRail = IsFallbackRail;
		_o.NullMask = NullMask;
	}

	public static Offset<INextSlideRail> Pack(FlatBufferBuilder builder, INextSlideRailT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINextSlideRail(builder, _o.TriggerKey, _o.TargetRailEntityId, _o.IsFallbackRail, _o.NullMask);
	}
}
