using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveNpcGroupPerform : IFlatbufferObject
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

	public static IRemoveNpcGroupPerform GetRootAsIRemoveNpcGroupPerform(ByteBuffer _bb)
	{
		return GetRootAsIRemoveNpcGroupPerform(_bb, default);
	}

	public static IRemoveNpcGroupPerform GetRootAsIRemoveNpcGroupPerform(ByteBuffer _bb, IRemoveNpcGroupPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveNpcGroupPerform __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IRemoveNpcGroupPerform> CreateIRemoveNpcGroupPerform(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddKey(builder, KeyOffset);
		return EndIRemoveNpcGroupPerform(builder);
	}

	public static void StartIRemoveNpcGroupPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static Offset<IRemoveNpcGroupPerform> EndIRemoveNpcGroupPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveNpcGroupPerform>(builder.EndTable());
	}

	public IRemoveNpcGroupPerformT UnPack()
	{
		IRemoveNpcGroupPerformT removeNpcGroupPerformT = new IRemoveNpcGroupPerformT();
		UnPackTo(removeNpcGroupPerformT);
		return removeNpcGroupPerformT;
	}

	public void UnPackTo(IRemoveNpcGroupPerformT _o)
	{
		_o.Key = Key;
	}

	public static Offset<IRemoveNpcGroupPerform> Pack(FlatBufferBuilder builder, IRemoveNpcGroupPerformT _o)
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
		return CreateIRemoveNpcGroupPerform(builder, keyOffset);
	}
}
