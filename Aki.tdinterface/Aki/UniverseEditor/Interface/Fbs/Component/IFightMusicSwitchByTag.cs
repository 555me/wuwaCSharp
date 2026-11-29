using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFightMusicSwitchByTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string FightMusic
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

	public string ActivateTag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFightMusicSwitchByTag GetRootAsIFightMusicSwitchByTag(ByteBuffer _bb)
	{
		return GetRootAsIFightMusicSwitchByTag(_bb, default);
	}

	public static IFightMusicSwitchByTag GetRootAsIFightMusicSwitchByTag(ByteBuffer _bb, IFightMusicSwitchByTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFightMusicSwitchByTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFightMusicBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetFightMusicArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetActivateTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActivateTagArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFightMusicSwitchByTag> CreateIFightMusicSwitchByTag(FlatBufferBuilder builder, StringOffset FightMusicOffset = default(StringOffset), StringOffset ActivateTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActivateTag(builder, ActivateTagOffset);
		AddFightMusic(builder, FightMusicOffset);
		return EndIFightMusicSwitchByTag(builder);
	}

	public static void StartIFightMusicSwitchByTag(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFightMusic(FlatBufferBuilder builder, StringOffset fightMusicOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, fightMusicOffset.Value, 0);
	}

	public static void AddActivateTag(FlatBufferBuilder builder, StringOffset activateTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, activateTagOffset.Value, 0);
	}

	public static Offset<IFightMusicSwitchByTag> EndIFightMusicSwitchByTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFightMusicSwitchByTag>(builder.EndTable());
	}

	public IFightMusicSwitchByTagT UnPack()
	{
		IFightMusicSwitchByTagT fightMusicSwitchByTagT = new IFightMusicSwitchByTagT();
		UnPackTo(fightMusicSwitchByTagT);
		return fightMusicSwitchByTagT;
	}

	public void UnPackTo(IFightMusicSwitchByTagT _o)
	{
		_o.FightMusic = FightMusic;
		_o.ActivateTag = ActivateTag;
	}

	public static Offset<IFightMusicSwitchByTag> Pack(FlatBufferBuilder builder, IFightMusicSwitchByTagT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset fightMusicOffset = ((_o.FightMusic == null) ? default(StringOffset) : builder.CreateString(_o.FightMusic));
		StringOffset activateTagOffset = ((_o.ActivateTag == null) ? default(StringOffset) : builder.CreateString(_o.ActivateTag));
		return CreateIFightMusicSwitchByTag(builder, fightMusicOffset, activateTagOffset);
	}
}
