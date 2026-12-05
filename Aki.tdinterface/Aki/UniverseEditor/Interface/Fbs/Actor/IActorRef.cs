using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Actor;

public struct IActorRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ActorName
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

	public string PathName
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

	public EActorPlatform Platform
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EActorPlatform.Desktop;
			}
			return (EActorPlatform)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IActorRef GetRootAsIActorRef(ByteBuffer _bb)
	{
		return GetRootAsIActorRef(_bb, default);
	}

	public static IActorRef GetRootAsIActorRef(ByteBuffer _bb, IActorRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActorNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetActorNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetPathNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IActorRef> CreateIActorRef(FlatBufferBuilder builder, StringOffset ActorNameOffset = default(StringOffset), StringOffset PathNameOffset = default(StringOffset), EActorPlatform Platform = EActorPlatform.Desktop, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPathName(builder, PathNameOffset);
		AddActorName(builder, ActorNameOffset);
		AddNullMask(builder, NullMask);
		AddPlatform(builder, Platform);
		return EndIActorRef(builder);
	}

	public static void StartIActorRef(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddActorName(FlatBufferBuilder builder, StringOffset actorNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actorNameOffset.Value, 0);
	}

	public static void AddPathName(FlatBufferBuilder builder, StringOffset pathNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathNameOffset.Value, 0);
	}

	public static void AddPlatform(FlatBufferBuilder builder, EActorPlatform platform)
	{
		builder.AddByte(2, (byte)platform, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IActorRef> EndIActorRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorRef>(builder.EndTable());
	}

	public IActorRefT UnPack()
	{
		IActorRefT actorRefT = new IActorRefT();
		UnPackTo(actorRefT);
		return actorRefT;
	}

	public void UnPackTo(IActorRefT _o)
	{
		_o.ActorName = ActorName;
		_o.PathName = PathName;
		_o.Platform = Platform;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorRef> Pack(FlatBufferBuilder builder, IActorRefT _o)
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
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actorNameOffset = ((_o.ActorName == null) ? default(StringOffset) : builder.CreateString(_o.ActorName));
		StringOffset pathNameOffset = ((_o.PathName == null) ? default(StringOffset) : builder.CreateString(_o.PathName));
		return CreateIActorRef(builder, actorNameOffset, pathNameOffset, _o.Platform, _o.NullMask);
	}
}
