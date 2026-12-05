using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionSystemCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionPreConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionPreConditionType.PreOption;
			}
			return (ETalkOptionPreConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITalkOptionConditionSolarSchool? System
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkOptionConditionSolarSchool).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool HideWhenUnmet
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

	public bool HideConditionTextWhenUnmet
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

	public string TidReplaceTextWhenUnmet
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static ITalkOptionSystemCondition GetRootAsITalkOptionSystemCondition(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionSystemCondition(_bb, default);
	}

	public static ITalkOptionSystemCondition GetRootAsITalkOptionSystemCondition(ByteBuffer _bb, ITalkOptionSystemCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionSystemCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidReplaceTextWhenUnmetBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTidReplaceTextWhenUnmetArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<ITalkOptionSystemCondition> CreateITalkOptionSystemCondition(FlatBufferBuilder builder, ETalkOptionPreConditionType Type = ETalkOptionPreConditionType.PreOption, Offset<ITalkOptionConditionSolarSchool> SystemOffset = default(Offset<ITalkOptionConditionSolarSchool>), bool HideWhenUnmet = false, bool HideConditionTextWhenUnmet = false, StringOffset TidReplaceTextWhenUnmetOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTidReplaceTextWhenUnmet(builder, TidReplaceTextWhenUnmetOffset);
		AddSystem(builder, SystemOffset);
		AddNullMask(builder, NullMask);
		AddHideConditionTextWhenUnmet(builder, HideConditionTextWhenUnmet);
		AddHideWhenUnmet(builder, HideWhenUnmet);
		AddType(builder, Type);
		return EndITalkOptionSystemCondition(builder);
	}

	public static void StartITalkOptionSystemCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionPreConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSystem(FlatBufferBuilder builder, Offset<ITalkOptionConditionSolarSchool> systemOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, systemOffset.Value, 0);
	}

	public static void AddHideWhenUnmet(FlatBufferBuilder builder, bool hideWhenUnmet)
	{
		builder.AddBool(2, hideWhenUnmet, false);
	}

	public static void AddHideConditionTextWhenUnmet(FlatBufferBuilder builder, bool hideConditionTextWhenUnmet)
	{
		builder.AddBool(3, hideConditionTextWhenUnmet, false);
	}

	public static void AddTidReplaceTextWhenUnmet(FlatBufferBuilder builder, StringOffset tidReplaceTextWhenUnmetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tidReplaceTextWhenUnmetOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ITalkOptionSystemCondition> EndITalkOptionSystemCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionSystemCondition>(builder.EndTable());
	}

	public ITalkOptionSystemConditionT UnPack()
	{
		ITalkOptionSystemConditionT talkOptionSystemConditionT = new ITalkOptionSystemConditionT();
		UnPackTo(talkOptionSystemConditionT);
		return talkOptionSystemConditionT;
	}

	public void UnPackTo(ITalkOptionSystemConditionT _o)
	{
		_o.Type = Type;
		_o.System = (System.HasValue ? System.Value.UnPack() : null);
		_o.HideWhenUnmet = HideWhenUnmet;
		_o.HideConditionTextWhenUnmet = HideConditionTextWhenUnmet;
		_o.TidReplaceTextWhenUnmet = TidReplaceTextWhenUnmet;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkOptionSystemCondition> Pack(FlatBufferBuilder builder, ITalkOptionSystemConditionT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITalkOptionConditionSolarSchool> systemOffset = ((_o.System == null) ? default(Offset<ITalkOptionConditionSolarSchool>) : ITalkOptionConditionSolarSchool.Pack(builder, _o.System));
		StringOffset tidReplaceTextWhenUnmetOffset = ((_o.TidReplaceTextWhenUnmet == null) ? default(StringOffset) : builder.CreateString(_o.TidReplaceTextWhenUnmet));
		return CreateITalkOptionSystemCondition(builder, _o.Type, systemOffset, _o.HideWhenUnmet, _o.HideConditionTextWhenUnmet, tidReplaceTextWhenUnmetOffset, _o.NullMask);
	}
}
