using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IItemLockingConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EffectPath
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

	public ETeleControlLockingPerform TeleControlPerform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETeleControlLockingPerform.RightMatch;
			}
			return (ETeleControlLockingPerform)__p.bb.Get(num + __p.bb_pos);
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

	public static IItemLockingConfig GetRootAsIItemLockingConfig(ByteBuffer _bb)
	{
		return GetRootAsIItemLockingConfig(_bb, default);
	}

	public static IItemLockingConfig GetRootAsIItemLockingConfig(ByteBuffer _bb, IItemLockingConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemLockingConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IItemLockingConfig> CreateIItemLockingConfig(FlatBufferBuilder builder, StringOffset EffectPathOffset = default(StringOffset), ETeleControlLockingPerform TeleControlPerform = ETeleControlLockingPerform.RightMatch, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEffectPath(builder, EffectPathOffset);
		AddNullMask(builder, NullMask);
		AddTeleControlPerform(builder, TeleControlPerform);
		return EndIItemLockingConfig(builder);
	}

	public static void StartIItemLockingConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectPathOffset.Value, 0);
	}

	public static void AddTeleControlPerform(FlatBufferBuilder builder, ETeleControlLockingPerform teleControlPerform)
	{
		builder.AddByte(1, (byte)teleControlPerform, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IItemLockingConfig> EndIItemLockingConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemLockingConfig>(builder.EndTable());
	}

	public IItemLockingConfigT UnPack()
	{
		IItemLockingConfigT itemLockingConfigT = new IItemLockingConfigT();
		UnPackTo(itemLockingConfigT);
		return itemLockingConfigT;
	}

	public void UnPackTo(IItemLockingConfigT _o)
	{
		_o.EffectPath = EffectPath;
		_o.TeleControlPerform = TeleControlPerform;
		_o.NullMask = NullMask;
	}

	public static Offset<IItemLockingConfig> Pack(FlatBufferBuilder builder, IItemLockingConfigT _o)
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
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		return CreateIItemLockingConfig(builder, effectPathOffset, _o.TeleControlPerform, _o.NullMask);
	}
}
