using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDrinksPreferenceLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDrinksPreferenceLevel Level
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EDrinksPreferenceLevel.DisLike;
			}
			return (EDrinksPreferenceLevel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDrinksPreferenceLevel GetRootAsICheckDrinksPreferenceLevel(ByteBuffer _bb)
	{
		return GetRootAsICheckDrinksPreferenceLevel(_bb, default);
	}

	public static ICheckDrinksPreferenceLevel GetRootAsICheckDrinksPreferenceLevel(ByteBuffer _bb, ICheckDrinksPreferenceLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDrinksPreferenceLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDrinksPreferenceLevel> CreateICheckDrinksPreferenceLevel(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, EDrinksPreferenceLevel Level = EDrinksPreferenceLevel.DisLike)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevel(builder, Level);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckDrinksPreferenceLevel(builder);
	}

	public static void StartICheckDrinksPreferenceLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddLevel(FlatBufferBuilder builder, EDrinksPreferenceLevel level)
	{
		builder.AddByte(2, (byte)level, (byte)0);
	}

	public static Offset<ICheckDrinksPreferenceLevel> EndICheckDrinksPreferenceLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDrinksPreferenceLevel>(builder.EndTable());
	}

	public ICheckDrinksPreferenceLevelT UnPack()
	{
		ICheckDrinksPreferenceLevelT checkDrinksPreferenceLevelT = new ICheckDrinksPreferenceLevelT();
		UnPackTo(checkDrinksPreferenceLevelT);
		return checkDrinksPreferenceLevelT;
	}

	public void UnPackTo(ICheckDrinksPreferenceLevelT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Level = Level;
	}

	public static Offset<ICheckDrinksPreferenceLevel> Pack(FlatBufferBuilder builder, ICheckDrinksPreferenceLevelT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDrinksPreferenceLevel(builder, _o.Type, _o.Compare, _o.Level);
	}
}
