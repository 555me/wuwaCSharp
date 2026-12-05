using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupSequencePlaySetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Mark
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

	public bool IsLoop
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

	public bool IsWaitCurrentSequenceFinish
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcGroupSequencePlaySetting GetRootAsINpcGroupSequencePlaySetting(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupSequencePlaySetting(_bb, default);
	}

	public static INpcGroupSequencePlaySetting GetRootAsINpcGroupSequencePlaySetting(ByteBuffer _bb, INpcGroupSequencePlaySetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupSequencePlaySetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<INpcGroupSequencePlaySetting> CreateINpcGroupSequencePlaySetting(FlatBufferBuilder builder, StringOffset MarkOffset = default(StringOffset), bool IsLoop = false, bool IsWaitCurrentSequenceFinish = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMark(builder, MarkOffset);
		AddIsWaitCurrentSequenceFinish(builder, IsWaitCurrentSequenceFinish);
		AddIsLoop(builder, IsLoop);
		return EndINpcGroupSequencePlaySetting(builder);
	}

	public static void StartINpcGroupSequencePlaySetting(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, markOffset.Value, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(1, isLoop, false);
	}

	public static void AddIsWaitCurrentSequenceFinish(FlatBufferBuilder builder, bool isWaitCurrentSequenceFinish)
	{
		builder.AddBool(2, isWaitCurrentSequenceFinish, false);
	}

	public static Offset<INpcGroupSequencePlaySetting> EndINpcGroupSequencePlaySetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupSequencePlaySetting>(builder.EndTable());
	}

	public INpcGroupSequencePlaySettingT UnPack()
	{
		INpcGroupSequencePlaySettingT npcGroupSequencePlaySettingT = new INpcGroupSequencePlaySettingT();
		UnPackTo(npcGroupSequencePlaySettingT);
		return npcGroupSequencePlaySettingT;
	}

	public void UnPackTo(INpcGroupSequencePlaySettingT _o)
	{
		_o.Mark = Mark;
		_o.IsLoop = IsLoop;
		_o.IsWaitCurrentSequenceFinish = IsWaitCurrentSequenceFinish;
	}

	public static Offset<INpcGroupSequencePlaySetting> Pack(FlatBufferBuilder builder, INpcGroupSequencePlaySettingT _o)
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
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		return CreateINpcGroupSequencePlaySetting(builder, markOffset, _o.IsLoop, _o.IsWaitCurrentSequenceFinish);
	}
}
