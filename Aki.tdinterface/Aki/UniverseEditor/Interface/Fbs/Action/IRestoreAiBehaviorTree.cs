using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRestoreAiBehaviorTree : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRestoreAiBehaviorTree GetRootAsIRestoreAiBehaviorTree(ByteBuffer _bb)
	{
		return GetRootAsIRestoreAiBehaviorTree(_bb, default);
	}

	public static IRestoreAiBehaviorTree GetRootAsIRestoreAiBehaviorTree(ByteBuffer _bb, IRestoreAiBehaviorTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRestoreAiBehaviorTree __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IRestoreAiBehaviorTree> CreateIRestoreAiBehaviorTree(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddKey(builder, KeyOffset);
		return EndIRestoreAiBehaviorTree(builder);
	}

	public static void StartIRestoreAiBehaviorTree(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static Offset<IRestoreAiBehaviorTree> EndIRestoreAiBehaviorTree(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRestoreAiBehaviorTree>(builder.EndTable());
	}

	public IRestoreAiBehaviorTreeT UnPack()
	{
		IRestoreAiBehaviorTreeT restoreAiBehaviorTreeT = new IRestoreAiBehaviorTreeT();
		UnPackTo(restoreAiBehaviorTreeT);
		return restoreAiBehaviorTreeT;
	}

	public void UnPackTo(IRestoreAiBehaviorTreeT _o)
	{
		_o.Key = Key;
	}

	public static Offset<IRestoreAiBehaviorTree> Pack(FlatBufferBuilder builder, IRestoreAiBehaviorTreeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		return CreateIRestoreAiBehaviorTree(builder, keyOffset);
	}
}
