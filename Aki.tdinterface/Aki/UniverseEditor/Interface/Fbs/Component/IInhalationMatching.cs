using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhalationMatching : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InhalationStrength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ICategoryMatchingCondition? EntityMatch
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInhalationMatching GetRootAsIInhalationMatching(ByteBuffer _bb)
	{
		return GetRootAsIInhalationMatching(_bb, default);
	}

	public static IInhalationMatching GetRootAsIInhalationMatching(ByteBuffer _bb, IInhalationMatching obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhalationMatching __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInhalationMatching> CreateIInhalationMatching(FlatBufferBuilder builder, int InhalationStrength = 0, Offset<ICategoryMatchingCondition> EntityMatchOffset = default(Offset<ICategoryMatchingCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityMatch(builder, EntityMatchOffset);
		AddInhalationStrength(builder, InhalationStrength);
		return EndIInhalationMatching(builder);
	}

	public static void StartIInhalationMatching(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInhalationStrength(FlatBufferBuilder builder, int inhalationStrength)
	{
		builder.AddInt(0, inhalationStrength, 0);
	}

	public static void AddEntityMatch(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> entityMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityMatchOffset.Value, 0);
	}

	public static Offset<IInhalationMatching> EndIInhalationMatching(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInhalationMatching>(builder.EndTable());
	}

	public IInhalationMatchingT UnPack()
	{
		IInhalationMatchingT inhalationMatchingT = new IInhalationMatchingT();
		UnPackTo(inhalationMatchingT);
		return inhalationMatchingT;
	}

	public void UnPackTo(IInhalationMatchingT _o)
	{
		_o.InhalationStrength = InhalationStrength;
		_o.EntityMatch = (EntityMatch.HasValue ? EntityMatch.Value.UnPack() : null);
	}

	public static Offset<IInhalationMatching> Pack(FlatBufferBuilder builder, IInhalationMatchingT _o)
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
		Offset<ICategoryMatchingCondition> entityMatchOffset = ((_o.EntityMatch == null) ? default(Offset<ICategoryMatchingCondition>) : ICategoryMatchingCondition.Pack(builder, _o.EntityMatch));
		return CreateIInhalationMatching(builder, _o.InhalationStrength, entityMatchOffset);
	}
}
