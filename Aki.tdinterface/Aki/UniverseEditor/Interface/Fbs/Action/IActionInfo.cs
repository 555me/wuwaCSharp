using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActionInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAction Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAction.Undefined;
			}
			return (EAction)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public bool Async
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

	public IActionParams_Union? Params
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IActionParams_Union).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActionId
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

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ActionGuid
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Timeout
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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

	public static IActionInfo GetRootAsIActionInfo(ByteBuffer _bb)
	{
		return GetRootAsIActionInfo(_bb, default);
	}

	public static IActionInfo GetRootAsIActionInfo(ByteBuffer _bb, IActionInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActionInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionGuidBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetActionGuidArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IActionInfo> CreateIActionInfo(FlatBufferBuilder builder, EAction Name = EAction.Undefined, bool Async = false, Offset<IActionParams_Union> ParamsOffset = default(Offset<IActionParams_Union>), int ActionId = 0, bool Disabled = false, StringOffset ActionGuidOffset = default(StringOffset), float Timeout = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddTimeout(builder, Timeout);
		AddActionGuid(builder, ActionGuidOffset);
		AddActionId(builder, ActionId);
		AddParams(builder, ParamsOffset);
		AddName(builder, Name);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		AddAsync(builder, Async);
		return EndIActionInfo(builder);
	}

	public static void StartIActionInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddName(FlatBufferBuilder builder, EAction name)
	{
		builder.AddUshort(0, (ushort)name, (ushort)0);
	}

	public static void AddAsync(FlatBufferBuilder builder, bool async)
	{
		builder.AddBool(1, async, false);
	}

	public static void AddParams(FlatBufferBuilder builder, Offset<IActionParams_Union> paramsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, paramsOffset.Value, 0);
	}

	public static void AddActionId(FlatBufferBuilder builder, int actionId)
	{
		builder.AddInt(3, actionId, 0);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(4, disabled, false);
	}

	public static void AddActionGuid(FlatBufferBuilder builder, StringOffset actionGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, actionGuidOffset.Value, 0);
	}

	public static void AddTimeout(FlatBufferBuilder builder, float timeout)
	{
		builder.AddFloat(6, timeout, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IActionInfo> EndIActionInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActionInfo>(builder.EndTable());
	}

	public IActionInfoT UnPack()
	{
		IActionInfoT actionInfoT = new IActionInfoT();
		UnPackTo(actionInfoT);
		return actionInfoT;
	}

	public void UnPackTo(IActionInfoT _o)
	{
		_o.Name = Name;
		_o.Async = Async;
		_o.Params = (Params.HasValue ? Params.Value.UnPack() : null);
		_o.ActionId = ActionId;
		_o.Disabled = Disabled;
		_o.ActionGuid = ActionGuid;
		_o.Timeout = Timeout;
		_o.NullMask = NullMask;
	}

	public static Offset<IActionInfo> Pack(FlatBufferBuilder builder, IActionInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActionParams_Union> paramsOffset = ((_o.Params == null) ? default(Offset<IActionParams_Union>) : IActionParams_Union.Pack(builder, _o.Params));
		StringOffset actionGuidOffset = ((_o.ActionGuid == null) ? default(StringOffset) : builder.CreateString(_o.ActionGuid));
		return CreateIActionInfo(builder, _o.Name, _o.Async, paramsOffset, _o.ActionId, _o.Disabled, actionGuidOffset, _o.Timeout, _o.NullMask);
	}
}
