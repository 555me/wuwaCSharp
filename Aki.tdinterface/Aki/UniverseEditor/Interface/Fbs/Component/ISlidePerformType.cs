using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISlidePerformType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlidePerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlidePerformType.SlopeSlide;
			}
			return (ESlidePerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlidePerformType GetRootAsISlidePerformType(ByteBuffer _bb)
	{
		return GetRootAsISlidePerformType(_bb, default);
	}

	public static ISlidePerformType GetRootAsISlidePerformType(ByteBuffer _bb, ISlidePerformType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlidePerformType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISlidePerformType> CreateISlidePerformType(FlatBufferBuilder builder, ESlidePerformType Type = ESlidePerformType.SlopeSlide)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISlidePerformType(builder);
	}

	public static void StartISlidePerformType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESlidePerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISlidePerformType> EndISlidePerformType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlidePerformType>(builder.EndTable());
	}

	public ISlidePerformTypeT UnPack()
	{
		ISlidePerformTypeT slidePerformTypeT = new ISlidePerformTypeT();
		UnPackTo(slidePerformTypeT);
		return slidePerformTypeT;
	}

	public void UnPackTo(ISlidePerformTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISlidePerformType> Pack(FlatBufferBuilder builder, ISlidePerformTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISlidePerformType(builder, _o.Type);
	}
}
