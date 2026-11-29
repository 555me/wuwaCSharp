using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSubLevelStateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SubLevelName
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

	public ESubLevelState SubLevelState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESubLevelState.Enable;
			}
			return (ESubLevelState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSubLevelStateConfig GetRootAsICheckSubLevelStateConfig(ByteBuffer _bb)
	{
		return GetRootAsICheckSubLevelStateConfig(_bb, default);
	}

	public static ICheckSubLevelStateConfig GetRootAsICheckSubLevelStateConfig(ByteBuffer _bb, ICheckSubLevelStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSubLevelStateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSubLevelNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ICheckSubLevelStateConfig> CreateICheckSubLevelStateConfig(FlatBufferBuilder builder, StringOffset SubLevelNameOffset = default(StringOffset), ESubLevelState SubLevelState = ESubLevelState.Enable)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubLevelName(builder, SubLevelNameOffset);
		AddSubLevelState(builder, SubLevelState);
		return EndICheckSubLevelStateConfig(builder);
	}

	public static void StartICheckSubLevelStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSubLevelName(FlatBufferBuilder builder, StringOffset subLevelNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, subLevelNameOffset.Value, 0);
	}

	public static void AddSubLevelState(FlatBufferBuilder builder, ESubLevelState subLevelState)
	{
		builder.AddByte(1, (byte)subLevelState, (byte)0);
	}

	public static Offset<ICheckSubLevelStateConfig> EndICheckSubLevelStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSubLevelStateConfig>(builder.EndTable());
	}

	public ICheckSubLevelStateConfigT UnPack()
	{
		ICheckSubLevelStateConfigT checkSubLevelStateConfigT = new ICheckSubLevelStateConfigT();
		UnPackTo(checkSubLevelStateConfigT);
		return checkSubLevelStateConfigT;
	}

	public void UnPackTo(ICheckSubLevelStateConfigT _o)
	{
		_o.SubLevelName = SubLevelName;
		_o.SubLevelState = SubLevelState;
	}

	public static Offset<ICheckSubLevelStateConfig> Pack(FlatBufferBuilder builder, ICheckSubLevelStateConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset subLevelNameOffset = ((_o.SubLevelName == null) ? default(StringOffset) : builder.CreateString(_o.SubLevelName));
		return CreateICheckSubLevelStateConfig(builder, subLevelNameOffset, _o.SubLevelState);
	}
}
