using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IElementalBoxTargetPrefabPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalBoxTargetPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
			}
			return (EElementalBoxTargetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TargetKey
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

	public static IElementalBoxTargetPrefabPos GetRootAsIElementalBoxTargetPrefabPos(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxTargetPrefabPos(_bb, default);
	}

	public static IElementalBoxTargetPrefabPos GetRootAsIElementalBoxTargetPrefabPos(ByteBuffer _bb, IElementalBoxTargetPrefabPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxTargetPrefabPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTargetKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTargetKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IElementalBoxTargetPrefabPos> CreateIElementalBoxTargetPrefabPos(FlatBufferBuilder builder, EElementalBoxTargetPosType Type = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos, StringOffset TargetKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetKey(builder, TargetKeyOffset);
		AddType(builder, Type);
		return EndIElementalBoxTargetPrefabPos(builder);
	}

	public static void StartIElementalBoxTargetPrefabPos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalBoxTargetPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetKey(FlatBufferBuilder builder, StringOffset targetKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetKeyOffset.Value, 0);
	}

	public static Offset<IElementalBoxTargetPrefabPos> EndIElementalBoxTargetPrefabPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxTargetPrefabPos>(builder.EndTable());
	}

	public IElementalBoxTargetPrefabPosT UnPack()
	{
		IElementalBoxTargetPrefabPosT elementalBoxTargetPrefabPosT = new IElementalBoxTargetPrefabPosT();
		UnPackTo(elementalBoxTargetPrefabPosT);
		return elementalBoxTargetPrefabPosT;
	}

	public void UnPackTo(IElementalBoxTargetPrefabPosT _o)
	{
		_o.Type = Type;
		_o.TargetKey = TargetKey;
	}

	public static Offset<IElementalBoxTargetPrefabPos> Pack(FlatBufferBuilder builder, IElementalBoxTargetPrefabPosT _o)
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
		StringOffset targetKeyOffset = ((_o.TargetKey == null) ? default(StringOffset) : builder.CreateString(_o.TargetKey));
		return CreateIElementalBoxTargetPrefabPos(builder, _o.Type, targetKeyOffset);
	}
}
