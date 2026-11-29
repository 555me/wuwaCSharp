using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRandomInteractOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Weight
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

	public IInteractOption? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRandomInteractOption GetRootAsIRandomInteractOption(ByteBuffer _bb)
	{
		return GetRootAsIRandomInteractOption(_bb, default);
	}

	public static IRandomInteractOption GetRootAsIRandomInteractOption(ByteBuffer _bb, IRandomInteractOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomInteractOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRandomInteractOption> CreateIRandomInteractOption(FlatBufferBuilder builder, int Weight = 0, Offset<IInteractOption> OptionOffset = default(Offset<IInteractOption>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddWeight(builder, Weight);
		return EndIRandomInteractOption(builder);
	}

	public static void StartIRandomInteractOption(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(0, weight, 0);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IInteractOption> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionOffset.Value, 0);
	}

	public static Offset<IRandomInteractOption> EndIRandomInteractOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomInteractOption>(builder.EndTable());
	}

	public IRandomInteractOptionT UnPack()
	{
		IRandomInteractOptionT randomInteractOptionT = new IRandomInteractOptionT();
		UnPackTo(randomInteractOptionT);
		return randomInteractOptionT;
	}

	public void UnPackTo(IRandomInteractOptionT _o)
	{
		_o.Weight = Weight;
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
	}

	public static Offset<IRandomInteractOption> Pack(FlatBufferBuilder builder, IRandomInteractOptionT _o)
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
		Offset<IInteractOption> optionOffset = ((_o.Option == null) ? default(Offset<IInteractOption>) : IInteractOption.Pack(builder, _o.Option));
		return CreateIRandomInteractOption(builder, _o.Weight, optionOffset);
	}
}
