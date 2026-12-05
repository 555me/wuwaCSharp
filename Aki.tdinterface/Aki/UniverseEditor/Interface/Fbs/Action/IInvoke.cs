using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInvoke : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Who
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IActionInfo? ActionInfo
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActionInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInvoke GetRootAsIInvoke(ByteBuffer _bb)
	{
		return GetRootAsIInvoke(_bb, default);
	}

	public static IInvoke GetRootAsIInvoke(ByteBuffer _bb, IInvoke obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInvoke __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInvoke> CreateIInvoke(FlatBufferBuilder builder, int Who = 0, Offset<IActionInfo> ActionInfoOffset = default(Offset<IActionInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActionInfo(builder, ActionInfoOffset);
		AddWho(builder, Who);
		return EndIInvoke(builder);
	}

	public static void StartIInvoke(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWho(FlatBufferBuilder builder, int who)
	{
		builder.AddInt(0, who, 0);
	}

	public static void AddActionInfo(FlatBufferBuilder builder, Offset<IActionInfo> actionInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionInfoOffset.Value, 0);
	}

	public static Offset<IInvoke> EndIInvoke(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInvoke>(builder.EndTable());
	}

	public IInvokeT UnPack()
	{
		IInvokeT invokeT = new IInvokeT();
		UnPackTo(invokeT);
		return invokeT;
	}

	public void UnPackTo(IInvokeT _o)
	{
		_o.Who = Who;
		_o.ActionInfo = (ActionInfo.HasValue ? ActionInfo.Value.UnPack() : null);
	}

	public static Offset<IInvoke> Pack(FlatBufferBuilder builder, IInvokeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActionInfo> actionInfoOffset = ((_o.ActionInfo == null) ? default(Offset<IActionInfo>) : IActionInfo.Pack(builder, _o.ActionInfo));
		return CreateIInvoke(builder, _o.Who, actionInfoOffset);
	}
}
