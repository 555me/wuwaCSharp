using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDistributeParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InformationViewCheck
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

	public IItemConfig? UseItem
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDistributeParams GetRootAsIDistributeParams(ByteBuffer _bb)
	{
		return GetRootAsIDistributeParams(_bb, default);
	}

	public static IDistributeParams GetRootAsIDistributeParams(ByteBuffer _bb, IDistributeParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDistributeParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDistributeParams> CreateIDistributeParams(FlatBufferBuilder builder, int InformationViewCheck = 0, Offset<IItemConfig> UseItemOffset = default(Offset<IItemConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddUseItem(builder, UseItemOffset);
		AddInformationViewCheck(builder, InformationViewCheck);
		AddNullMask(builder, NullMask);
		return EndIDistributeParams(builder);
	}

	public static void StartIDistributeParams(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddInformationViewCheck(FlatBufferBuilder builder, int informationViewCheck)
	{
		builder.AddInt(0, informationViewCheck, 0);
	}

	public static void AddUseItem(FlatBufferBuilder builder, Offset<IItemConfig> useItemOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, useItemOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDistributeParams> EndIDistributeParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDistributeParams>(builder.EndTable());
	}

	public IDistributeParamsT UnPack()
	{
		IDistributeParamsT distributeParamsT = new IDistributeParamsT();
		UnPackTo(distributeParamsT);
		return distributeParamsT;
	}

	public void UnPackTo(IDistributeParamsT _o)
	{
		_o.InformationViewCheck = InformationViewCheck;
		_o.UseItem = (UseItem.HasValue ? UseItem.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDistributeParams> Pack(FlatBufferBuilder builder, IDistributeParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IItemConfig> useItemOffset = ((_o.UseItem == null) ? default(Offset<IItemConfig>) : IItemConfig.Pack(builder, _o.UseItem));
		return CreateIDistributeParams(builder, _o.InformationViewCheck, useItemOffset, _o.NullMask);
	}
}
