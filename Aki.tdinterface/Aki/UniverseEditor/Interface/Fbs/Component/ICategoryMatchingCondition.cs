using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDynamicEntityMatch? EntityMatch
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SelfState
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

	public static ICategoryMatchingCondition GetRootAsICategoryMatchingCondition(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingCondition(_bb, default);
	}

	public static ICategoryMatchingCondition GetRootAsICategoryMatchingCondition(ByteBuffer _bb, ICategoryMatchingCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSelfStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSelfStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICategoryMatchingCondition> CreateICategoryMatchingCondition(FlatBufferBuilder builder, Offset<IDynamicEntityMatch> EntityMatchOffset = default(Offset<IDynamicEntityMatch>), StringOffset SelfStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSelfState(builder, SelfStateOffset);
		AddEntityMatch(builder, EntityMatchOffset);
		return EndICategoryMatchingCondition(builder);
	}

	public static void StartICategoryMatchingCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityMatch(FlatBufferBuilder builder, Offset<IDynamicEntityMatch> entityMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityMatchOffset.Value, 0);
	}

	public static void AddSelfState(FlatBufferBuilder builder, StringOffset selfStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, selfStateOffset.Value, 0);
	}

	public static Offset<ICategoryMatchingCondition> EndICategoryMatchingCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICategoryMatchingCondition>(builder.EndTable());
	}

	public ICategoryMatchingConditionT UnPack()
	{
		ICategoryMatchingConditionT categoryMatchingConditionT = new ICategoryMatchingConditionT();
		UnPackTo(categoryMatchingConditionT);
		return categoryMatchingConditionT;
	}

	public void UnPackTo(ICategoryMatchingConditionT _o)
	{
		_o.EntityMatch = (EntityMatch.HasValue ? EntityMatch.Value.UnPack() : null);
		_o.SelfState = SelfState;
	}

	public static Offset<ICategoryMatchingCondition> Pack(FlatBufferBuilder builder, ICategoryMatchingConditionT _o)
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
		Offset<IDynamicEntityMatch> entityMatchOffset = ((_o.EntityMatch == null) ? default(Offset<IDynamicEntityMatch>) : IDynamicEntityMatch.Pack(builder, _o.EntityMatch));
		StringOffset selfStateOffset = ((_o.SelfState == null) ? default(StringOffset) : builder.CreateString(_o.SelfState));
		return CreateICategoryMatchingCondition(builder, entityMatchOffset, selfStateOffset);
	}
}
