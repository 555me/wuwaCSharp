using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IThreeStageSplineMoveMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveMontageType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveMontageType.ThreeStageMontage;
			}
			return (ESplineMoveMontageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MontagePath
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

	public static IThreeStageSplineMoveMontage GetRootAsIThreeStageSplineMoveMontage(ByteBuffer _bb)
	{
		return GetRootAsIThreeStageSplineMoveMontage(_bb, default);
	}

	public static IThreeStageSplineMoveMontage GetRootAsIThreeStageSplineMoveMontage(ByteBuffer _bb, IThreeStageSplineMoveMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThreeStageSplineMoveMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontagePathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMontagePathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IThreeStageSplineMoveMontage> CreateIThreeStageSplineMoveMontage(FlatBufferBuilder builder, ESplineMoveMontageType Type = ESplineMoveMontageType.ThreeStageMontage, StringOffset MontagePathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMontagePath(builder, MontagePathOffset);
		AddType(builder, Type);
		return EndIThreeStageSplineMoveMontage(builder);
	}

	public static void StartIThreeStageSplineMoveMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveMontageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontagePath(FlatBufferBuilder builder, StringOffset montagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montagePathOffset.Value, 0);
	}

	public static Offset<IThreeStageSplineMoveMontage> EndIThreeStageSplineMoveMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThreeStageSplineMoveMontage>(builder.EndTable());
	}

	public IThreeStageSplineMoveMontageT UnPack()
	{
		IThreeStageSplineMoveMontageT threeStageSplineMoveMontageT = new IThreeStageSplineMoveMontageT();
		UnPackTo(threeStageSplineMoveMontageT);
		return threeStageSplineMoveMontageT;
	}

	public void UnPackTo(IThreeStageSplineMoveMontageT _o)
	{
		_o.Type = Type;
		_o.MontagePath = MontagePath;
	}

	public static Offset<IThreeStageSplineMoveMontage> Pack(FlatBufferBuilder builder, IThreeStageSplineMoveMontageT _o)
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
		StringOffset montagePathOffset = ((_o.MontagePath == null) ? default(StringOffset) : builder.CreateString(_o.MontagePath));
		return CreateIThreeStageSplineMoveMontage(builder, _o.Type, montagePathOffset);
	}
}
