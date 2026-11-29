using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IStartCombatOperationReplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string FileId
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

	public static IStartCombatOperationReplay GetRootAsIStartCombatOperationReplay(ByteBuffer _bb)
	{
		return GetRootAsIStartCombatOperationReplay(_bb, default);
	}

	public static IStartCombatOperationReplay GetRootAsIStartCombatOperationReplay(ByteBuffer _bb, IStartCombatOperationReplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStartCombatOperationReplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFileIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetFileIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IStartCombatOperationReplay> CreateIStartCombatOperationReplay(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, StringOffset FileIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFileId(builder, FileIdOffset);
		AddType(builder, Type);
		return EndIStartCombatOperationReplay(builder);
	}

	public static void StartIStartCombatOperationReplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFileId(FlatBufferBuilder builder, StringOffset fileIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, fileIdOffset.Value, 0);
	}

	public static Offset<IStartCombatOperationReplay> EndIStartCombatOperationReplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStartCombatOperationReplay>(builder.EndTable());
	}

	public IStartCombatOperationReplayT UnPack()
	{
		IStartCombatOperationReplayT startCombatOperationReplayT = new IStartCombatOperationReplayT();
		UnPackTo(startCombatOperationReplayT);
		return startCombatOperationReplayT;
	}

	public void UnPackTo(IStartCombatOperationReplayT _o)
	{
		_o.Type = Type;
		_o.FileId = FileId;
	}

	public static Offset<IStartCombatOperationReplay> Pack(FlatBufferBuilder builder, IStartCombatOperationReplayT _o)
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
		StringOffset fileIdOffset = ((_o.FileId == null) ? default(StringOffset) : builder.CreateString(_o.FileId));
		return CreateIStartCombatOperationReplay(builder, _o.Type, fileIdOffset);
	}
}
