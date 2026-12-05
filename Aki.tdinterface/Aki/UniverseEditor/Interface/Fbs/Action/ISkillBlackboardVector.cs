using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISkillBlackboardVector : IFlatbufferObject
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

	public IVectorInfo? Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkillBlackboardVector GetRootAsISkillBlackboardVector(ByteBuffer _bb)
	{
		return GetRootAsISkillBlackboardVector(_bb, default);
	}

	public static ISkillBlackboardVector GetRootAsISkillBlackboardVector(ByteBuffer _bb, ISkillBlackboardVector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkillBlackboardVector __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ISkillBlackboardVector> CreateISkillBlackboardVector(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), Offset<IVectorInfo> ValueOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, ValueOffset);
		AddKey(builder, KeyOffset);
		return EndISkillBlackboardVector(builder);
	}

	public static void StartISkillBlackboardVector(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<IVectorInfo> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valueOffset.Value, 0);
	}

	public static Offset<ISkillBlackboardVector> EndISkillBlackboardVector(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkillBlackboardVector>(builder.EndTable());
	}

	public ISkillBlackboardVectorT UnPack()
	{
		ISkillBlackboardVectorT skillBlackboardVectorT = new ISkillBlackboardVectorT();
		UnPackTo(skillBlackboardVectorT);
		return skillBlackboardVectorT;
	}

	public void UnPackTo(ISkillBlackboardVectorT _o)
	{
		_o.Key = Key;
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<ISkillBlackboardVector> Pack(FlatBufferBuilder builder, ISkillBlackboardVectorT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		Offset<IVectorInfo> valueOffset = ((_o.Value == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Value));
		return CreateISkillBlackboardVector(builder, keyOffset, valueOffset);
	}
}
