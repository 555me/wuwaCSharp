using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcGroupPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSetNpcGroupPerformType PerformTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSetNpcGroupPerformType.NONE;
			}
			return (TSetNpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsWaitActionFinish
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

	public static ISetNpcGroupPerform GetRootAsISetNpcGroupPerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcGroupPerform(_bb, default);
	}

	public static ISetNpcGroupPerform GetRootAsISetNpcGroupPerform(ByteBuffer _bb, ISetNpcGroupPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcGroupPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? PerformType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetNpcHandInHandPerform PerformTypeAsISetNpcHandInHandPerform()
	{
		return this.PerformType<ISetNpcHandInHandPerform>().Value;
	}

	public ISetNpcHighFivePerform PerformTypeAsISetNpcHighFivePerform()
	{
		return this.PerformType<ISetNpcHighFivePerform>().Value;
	}

	public ISetNpcHuggingBearPerform PerformTypeAsISetNpcHuggingBearPerform()
	{
		return this.PerformType<ISetNpcHuggingBearPerform>().Value;
	}

	public ISetNpcSequencePerform PerformTypeAsISetNpcSequencePerform()
	{
		return this.PerformType<ISetNpcSequencePerform>().Value;
	}

	public ISetNpcSupportedWalkingPerform PerformTypeAsISetNpcSupportedWalkingPerform()
	{
		return this.PerformType<ISetNpcSupportedWalkingPerform>().Value;
	}

	public ISetNpcTwoPersonPerform PerformTypeAsISetNpcTwoPersonPerform()
	{
		return this.PerformType<ISetNpcTwoPersonPerform>().Value;
	}

	public static Offset<ISetNpcGroupPerform> CreateISetNpcGroupPerform(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), TSetNpcGroupPerformType PerformType_type = TSetNpcGroupPerformType.NONE, int PerformTypeOffset = 0, bool IsWaitActionFinish = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPerformType(builder, PerformTypeOffset);
		AddKey(builder, KeyOffset);
		AddNullMask(builder, NullMask);
		AddIsWaitActionFinish(builder, IsWaitActionFinish);
		AddPerformTypeType(builder, PerformType_type);
		return EndISetNpcGroupPerform(builder);
	}

	public static void StartISetNpcGroupPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddPerformTypeType(FlatBufferBuilder builder, TSetNpcGroupPerformType performTypeType)
	{
		builder.AddByte(1, (byte)performTypeType, (byte)0);
	}

	public static void AddPerformType(FlatBufferBuilder builder, int performTypeOffset)
	{
		builder.AddOffset(2, performTypeOffset, 0);
	}

	public static void AddIsWaitActionFinish(FlatBufferBuilder builder, bool isWaitActionFinish)
	{
		builder.AddBool(3, isWaitActionFinish, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISetNpcGroupPerform> EndISetNpcGroupPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetNpcGroupPerform>(builder.EndTable());
	}

	public ISetNpcGroupPerformT UnPack()
	{
		ISetNpcGroupPerformT setNpcGroupPerformT = new ISetNpcGroupPerformT();
		UnPackTo(setNpcGroupPerformT);
		return setNpcGroupPerformT;
	}

	public void UnPackTo(ISetNpcGroupPerformT _o)
	{
		_o.Key = Key;
		_o.PerformType = new TSetNpcGroupPerformTypeUnion();
		_o.PerformType.Type = PerformTypeType;
		switch (PerformTypeType)
		{
		case TSetNpcGroupPerformType.ISetNpcHandInHandPerform:
			_o.PerformType.Value = (this.PerformType<ISetNpcHandInHandPerform>().HasValue ? this.PerformType<ISetNpcHandInHandPerform>().Value.UnPack() : null);
			break;
		case TSetNpcGroupPerformType.ISetNpcHighFivePerform:
			_o.PerformType.Value = (this.PerformType<ISetNpcHighFivePerform>().HasValue ? this.PerformType<ISetNpcHighFivePerform>().Value.UnPack() : null);
			break;
		case TSetNpcGroupPerformType.ISetNpcHuggingBearPerform:
			_o.PerformType.Value = (this.PerformType<ISetNpcHuggingBearPerform>().HasValue ? this.PerformType<ISetNpcHuggingBearPerform>().Value.UnPack() : null);
			break;
		case TSetNpcGroupPerformType.ISetNpcSequencePerform:
			_o.PerformType.Value = (this.PerformType<ISetNpcSequencePerform>().HasValue ? this.PerformType<ISetNpcSequencePerform>().Value.UnPack() : null);
			break;
		case TSetNpcGroupPerformType.ISetNpcSupportedWalkingPerform:
			_o.PerformType.Value = (this.PerformType<ISetNpcSupportedWalkingPerform>().HasValue ? this.PerformType<ISetNpcSupportedWalkingPerform>().Value.UnPack() : null);
			break;
		case TSetNpcGroupPerformType.ISetNpcTwoPersonPerform:
			_o.PerformType.Value = (this.PerformType<ISetNpcTwoPersonPerform>().HasValue ? this.PerformType<ISetNpcTwoPersonPerform>().Value.UnPack() : null);
			break;
		}
		_o.IsWaitActionFinish = IsWaitActionFinish;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetNpcGroupPerform> Pack(FlatBufferBuilder builder, ISetNpcGroupPerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		TSetNpcGroupPerformType performType_type = ((_o.PerformType != null) ? _o.PerformType.Type : TSetNpcGroupPerformType.NONE);
		int performTypeOffset = ((_o.PerformType != null) ? TSetNpcGroupPerformTypeUnion.Pack(builder, _o.PerformType) : 0);
		return CreateISetNpcGroupPerform(builder, keyOffset, performType_type, performTypeOffset, _o.IsWaitActionFinish, _o.NullMask);
	}
}
