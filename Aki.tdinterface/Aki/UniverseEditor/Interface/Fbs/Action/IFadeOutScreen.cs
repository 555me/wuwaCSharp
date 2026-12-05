using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeOutScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEaseData? Ease
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool OnlyLowMemoryDeviceExecute
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IFadeOutScreen GetRootAsIFadeOutScreen(ByteBuffer _bb)
	{
		return GetRootAsIFadeOutScreen(_bb, default);
	}

	public static IFadeOutScreen GetRootAsIFadeOutScreen(ByteBuffer _bb, IFadeOutScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeOutScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFadeOutScreen> CreateIFadeOutScreen(FlatBufferBuilder builder, Offset<IEaseData> EaseOffset = default(Offset<IEaseData>), bool OnlyLowMemoryDeviceExecute = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEase(builder, EaseOffset);
		AddNullMask(builder, NullMask);
		AddOnlyLowMemoryDeviceExecute(builder, OnlyLowMemoryDeviceExecute);
		return EndIFadeOutScreen(builder);
	}

	public static void StartIFadeOutScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEase(FlatBufferBuilder builder, Offset<IEaseData> easeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, easeOffset.Value, 0);
	}

	public static void AddOnlyLowMemoryDeviceExecute(FlatBufferBuilder builder, bool onlyLowMemoryDeviceExecute)
	{
		builder.AddBool(1, onlyLowMemoryDeviceExecute, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IFadeOutScreen> EndIFadeOutScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeOutScreen>(builder.EndTable());
	}

	public IFadeOutScreenT UnPack()
	{
		IFadeOutScreenT fadeOutScreenT = new IFadeOutScreenT();
		UnPackTo(fadeOutScreenT);
		return fadeOutScreenT;
	}

	public void UnPackTo(IFadeOutScreenT _o)
	{
		_o.Ease = (Ease.HasValue ? Ease.Value.UnPack() : null);
		_o.OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute;
		_o.NullMask = NullMask;
	}

	public static Offset<IFadeOutScreen> Pack(FlatBufferBuilder builder, IFadeOutScreenT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEaseData> easeOffset = ((_o.Ease == null) ? default(Offset<IEaseData>) : IEaseData.Pack(builder, _o.Ease));
		return CreateIFadeOutScreen(builder, easeOffset, _o.OnlyLowMemoryDeviceExecute, _o.NullMask);
	}
}
