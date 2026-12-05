using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonBtOverrideActionInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonBtPlaceholderTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonBtPlaceholderTargetType.Action;
			}
			return (ECommonBtPlaceholderTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActionInfo? Action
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

	public static ICommonBtOverrideActionInfo GetRootAsICommonBtOverrideActionInfo(ByteBuffer _bb)
	{
		return GetRootAsICommonBtOverrideActionInfo(_bb, default);
	}

	public static ICommonBtOverrideActionInfo GetRootAsICommonBtOverrideActionInfo(ByteBuffer _bb, ICommonBtOverrideActionInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtOverrideActionInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtOverrideActionInfo> CreateICommonBtOverrideActionInfo(FlatBufferBuilder builder, ECommonBtPlaceholderTargetType Type = ECommonBtPlaceholderTargetType.Action, Offset<IActionInfo> ActionOffset = default(Offset<IActionInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAction(builder, ActionOffset);
		AddType(builder, Type);
		return EndICommonBtOverrideActionInfo(builder);
	}

	public static void StartICommonBtOverrideActionInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtPlaceholderTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAction(FlatBufferBuilder builder, Offset<IActionInfo> actionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionOffset.Value, 0);
	}

	public static Offset<ICommonBtOverrideActionInfo> EndICommonBtOverrideActionInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtOverrideActionInfo>(builder.EndTable());
	}

	public ICommonBtOverrideActionInfoT UnPack()
	{
		ICommonBtOverrideActionInfoT commonBtOverrideActionInfoT = new ICommonBtOverrideActionInfoT();
		UnPackTo(commonBtOverrideActionInfoT);
		return commonBtOverrideActionInfoT;
	}

	public void UnPackTo(ICommonBtOverrideActionInfoT _o)
	{
		_o.Type = Type;
		_o.Action = (Action.HasValue ? Action.Value.UnPack() : null);
	}

	public static Offset<ICommonBtOverrideActionInfo> Pack(FlatBufferBuilder builder, ICommonBtOverrideActionInfoT _o)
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
		Offset<IActionInfo> actionOffset = ((_o.Action == null) ? default(Offset<IActionInfo>) : IActionInfo.Pack(builder, _o.Action));
		return CreateICommonBtOverrideActionInfo(builder, _o.Type, actionOffset);
	}
}
